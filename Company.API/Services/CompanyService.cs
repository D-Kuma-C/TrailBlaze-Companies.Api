using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using company.Infrastructure;
using company.Shared.Events;
using company.Shared.Models;
using company.API.DTO;
using Marten;
using static company.API.DTO.CompanyDTOs;
using company.API.Services;
using JasperFx.Core;
using ImTools;
using EF = Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions;

namespace company.API.Services
{
    public class Result<T>
    {
        public bool IsSuccess { get; }
        public T? Value { get; }
        public string? Error { get; }
        public string? ErrorCode { get; }

        private Result(T value)
        {
            IsSuccess = true;
            Value = value;
        }

        private Result(string error, string? errorCode = null)
        {
            IsSuccess = false;
            Error = error;
            ErrorCode = errorCode;
        }

        public static Result<T> Success(T value) => new(value);
        public static Result<T> Failure(string error, string? errorCode = null) => new(error, errorCode);
    }

    public static class Result
    {
        public static Result<T> Success<T>(T value) => Result<T>.Success(value);
        public static Result<T> Failure<T>(string error, string? errorCode = null) => Result<T>.Failure(error, errorCode);
    }

    // ?? Domain exceptions (kept for internal classification) ?????????????????

    public class CompanyNotFoundException : Exception
    {
        public Guid CompanyId { get; }
        public CompanyNotFoundException(Guid id)
            : base($"Company with ID {id} was not found.")
        {
            CompanyId = id;
        }
    }

    public class InvalidPaymentInformationException : Exception
    {
        public string Field { get; }
        public InvalidPaymentInformationException(string field, string reason)
            : base($"Invalid {field}: {reason}")
        {
            Field = field;
        }
    }
    public interface ICompanyServiceInterface
    {
        Task<Result<CompanyCreated>> CreateCompanyAsync(CompanyCreatedRequest companyCreated);
        Task<Result<Company>> GetCompany(Guid id);
        Task<Result<CompanyDeleted>> DeleteCompany(Guid id);
        Task<Result<CompanyGeneralInformationUpdate>> UpdateCompanyGeneralInformationAsync(Guid id, CompanyGeneralInformationUpdateRequest companyGeneralInformationUpdateRequest);
        Task<Result<CompanyPaymentinformationUpdated>> UpdateCompanyPaymentInformation(Guid id, UpdateCompanyPaymentinformationRequest updateCompanyPaymentinformationRequest);
        Task<Result<RequirementsUpdated>> UpdateCompanyRequirements(Guid id, UpdateRequirementsRequest updateRequirementsRequest);
    }
    public class CompanyService : ICompanyServiceInterface
    {
        private readonly IDocumentStore _store;
        private readonly IQuerySession _querySession;
        private readonly ICompanyValidationService _companyValidationService;
        private readonly IOutboxRepository _outboxRepository;
        private readonly CompanyDbContext _dbContext;

        public CompanyService(IDocumentStore store, IQuerySession querySession, IOutboxRepository outboxRepository, ICompanyValidationService companyValidationService, CompanyDbContext dbContext)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _querySession = querySession ?? throw new ArgumentNullException(nameof(querySession));
            _outboxRepository = outboxRepository ?? throw new ArgumentNullException(nameof(outboxRepository));
            _companyValidationService = companyValidationService ?? throw new ArgumentNullException(nameof(companyValidationService));
            _dbContext = dbContext;
        }

        public async Task<Result<CompanyCreated>> CreateCompanyAsync(CompanyCreatedRequest companyCreatedRequest)
        {
            //this request takes the provided companycreatedRequest and uses it to create and save the company in the database.
            try
            {
                var company = new CompanyCreated()
                {
                    Name = companyCreatedRequest.name,
                    CVR = companyCreatedRequest.CVR,
                    Status = companyCreatedRequest.Status,
                    contact_name = companyCreatedRequest.contact_name,
                    contact_email = companyCreatedRequest.contract_email,
                    contact_phone = companyCreatedRequest.contract_phone,
                    Street = companyCreatedRequest.street,
                    City = companyCreatedRequest.city,
                    Zip = companyCreatedRequest.zip,
                    PreliminaryNotes = companyCreatedRequest.Preliminarynotes,
                    Id = Guid.CreateVersion7()
                };
                if (company.Name.IsEmpty())
                {
                    return Result.Failure<CompanyCreated>("Company name cannot be empty", "VALIDATION_ERROR");
                } 
                
                
                  var CVRResult =  _companyValidationService.ValidateCVR(company.CVR); 
                    if (!CVRResult.IsValid)
                    {
                        return Result.Failure<CompanyCreated>($"Invalid CVR: {CVRResult.Error}", "VALIDATION_ERROR");
                    }
                
                await using var session = _store.LightweightSession();
                session.Events.StartStream(company.Id, company);

                _outboxRepository.AddOutboxMessage(new OutboxMessage(company));
                await _outboxRepository.SaveChangesAsync();
                //outbox repository is used to save the event to the outbox table in the database, which will then be picked up by a
                //background service and published to the message broker. This is done to ensure that the event is not lost if there is
                //a failure in the process of publishing the event to the message broker. 
                //only use the outbox repository if you intend to send a message.

                await session.SaveChangesAsync();
                return Result.Success(company);
            }
            catch (Exception ex)
            {
                return Result.Failure<CompanyCreated>($"Failed to create company: {ex.Message}");

            }
        }

        public async Task<Result<CompanyDeleted>> DeleteCompany(Guid id)
        {
            try
            {
                //uses the received id to delete a company from the database
                await using var session = _store.LightweightSession();
                var company = await _querySession.LoadAsync<Company>(id);
                if (company == null)
                {
                    return Result.Failure<CompanyDeleted>($"Company with ID: {id} not found for deletion");
                }
                var companyDeletedEvent = new CompanyDeleted
                {
                    Id = id,
                    Name = company.Name,
                    CVR = company.CVR
                };
                session.Events.ArchiveStream(id);
                session.HardDelete(company);

                await session.SaveChangesAsync();
                return Result.Success(companyDeletedEvent);
            }
            catch (Exception ex)
            {
                return Result.Failure<CompanyDeleted>(
                    $"Failed to delete company {id}: {ex.Message}",
                    "DELETE_FAILED");

            }

        }

        public async Task<Result<Company>> GetCompany(Guid id)
        {
            try
            {
                var company = await _querySession.LoadAsync<Company>(id);
                if (company == null)
                {
                    return Result.Failure<Company>(
             $"Company with ID {id} was not found.",
             "NOT_FOUND");
                }
                return Result.Success(company);
            }
            catch (System.Exception)
            {
                return Result.Failure<Company>($"Failed to retrieve company with ID: {id}");
            }

        }

        public async Task<Result<CompanyGeneralInformationUpdate>> UpdateCompanyGeneralInformationAsync(Guid id, CompanyGeneralInformationUpdateRequest companyGeneralInformationUpdateRequest)
        {
            //this method updates the generalinformation of the Company. To update requirements use the UpdateCompanyRequirements for paymentinformation use UpdateCompanyPaymentInformation method.
            await using var session = _store.LightweightSession();
            var company = await _querySession.LoadAsync<Company>(id);
            if (company == null)
            {
                return Result.Failure<CompanyGeneralInformationUpdate>($"Company with ID: {id} not found for update");
            }
            try
            {
                var companyGeneralInfoUpdateEvent = new CompanyGeneralInformationUpdate
                {

                    Name = companyGeneralInformationUpdateRequest.Name,
                    CVR = companyGeneralInformationUpdateRequest.CVR,
                    Status = companyGeneralInformationUpdateRequest.Status,
                    contact_name = companyGeneralInformationUpdateRequest.contact_name,
                    contact_email = companyGeneralInformationUpdateRequest.contact_email,
                    contact_phone = companyGeneralInformationUpdateRequest.contact_phone,
                    Street = companyGeneralInformationUpdateRequest.Street,
                    City = companyGeneralInformationUpdateRequest.City,
                    Zip = companyGeneralInformationUpdateRequest.Zip,
                    PreliminaryNotes = companyGeneralInformationUpdateRequest.PreliminaryNotes
                };
                session.Events.Append(id, companyGeneralInfoUpdateEvent);

                await session.SaveChangesAsync();
                return Result.Success(companyGeneralInfoUpdateEvent);
            }
            catch (Exception ex)
            {
                return Result.Failure<CompanyGeneralInformationUpdate>(
                    $"Failed to update company general information for ID {id}: {ex.Message}",
                    "UPDATE_FAILED");
            }
        }

        public async Task<Result<CompanyPaymentinformationUpdated>> UpdateCompanyPaymentInformation(Guid id, UpdateCompanyPaymentinformationRequest updateCompanyPaymentinformationRequest)
        {
            //this method updates the payment information of the Company. To update requirements or general information use another method.
            //it also validates the provided payment information using the company validation service before updating it.
            //If the provided payment information is not valid, it will throw an exception and not update the payment information.
            await using var session = _store.LightweightSession();
            var company = await _querySession.LoadAsync<Company>(id);
            if (company == null)
            {
                return Result.Failure<CompanyPaymentinformationUpdated>($"Company with ID: {id} not found for payment information update");
            }

            if (updateCompanyPaymentinformationRequest.BIC.IsNotEmpty())
            {
                var result = _companyValidationService.ValidateBIC(updateCompanyPaymentinformationRequest.BIC);
                if (!result.IsValid)
                    throw new InvalidPaymentInformationException("BIC", result.Error!);
            }

            if (updateCompanyPaymentinformationRequest.EAN.IsNotEmpty())
            {
                var result = _companyValidationService.ValidateEAN(updateCompanyPaymentinformationRequest.EAN);
                if (!result.IsValid)
                    throw new InvalidPaymentInformationException("EAN", result.Error!);
            }

            if (updateCompanyPaymentinformationRequest.IBAN.IsNotEmpty())
            {
                var result = _companyValidationService.ValidateIBAN(updateCompanyPaymentinformationRequest.IBAN);
                if (!result.IsValid)
                    throw new InvalidPaymentInformationException("IBAN", result.Error!);
            }
            try
            {

                var paymentInfoUpdateEvent = new CompanyPaymentinformationUpdated
                {
                    IBAN = updateCompanyPaymentinformationRequest.IBAN,
                    BIC = updateCompanyPaymentinformationRequest.BIC,
                    EAN = updateCompanyPaymentinformationRequest.EAN,
                    AccountNumber = updateCompanyPaymentinformationRequest.AccountNumber,
                    RegNumber = updateCompanyPaymentinformationRequest.RegNumber,
                    VatCode = updateCompanyPaymentinformationRequest.VatCode
                };

                session.Events.Append(id, paymentInfoUpdateEvent);
                //_outboxRepository.AddOutboxMessage(new OutboxMessage(paymentInfoUpdateEvent));
                //await _outboxRepository.SaveChangesAsync(); 
                // saved in case we need to do events with payment in the future.

                await session.SaveChangesAsync();
                return Result.Success(paymentInfoUpdateEvent);
            }
            catch (Exception ex)
            {
                return Result.Failure<CompanyPaymentinformationUpdated>($"Failed to persist company event for ID {id}", ex.ToString());
            }

        }

        public async Task<Result<RequirementsUpdated>> UpdateCompanyRequirements(Guid id, UpdateRequirementsRequest updateRequirementsRequest)
        {
            //this method updates the requirements the Company has of studdents.
            await using var session = _store.LightweightSession();
            var company = await _querySession.LoadAsync<Company>(id);


            if (company == null)
            {
                throw new KeyNotFoundException($"Company with ID: {id} not found for requirements update");
            }
            try
            {
                var incomingSkills = updateRequirementsRequest.Skills.Select(s => new Skill
                {
                    SkillId = Guid.CreateVersion7(),
                    SkillName = s.SkillName,
                    SkillGroup = s.SkillGroup
                }).ToList();
                //takes the received skills and gives them a new id

                var existingSkills = await EF.ToListAsync(_dbContext.Skills);

                var existingSkillNames = new HashSet<String>(
                    existingSkills.Select(x => x.SkillName),
                    StringComparer.OrdinalIgnoreCase);
                //makes a hash set of all the skill names in the database and tells it to use the string comparer and for that string comparer to ignore the case of what it compares.

                var newSkills = incomingSkills
                .Where(s => !existingSkillNames.Contains(s.SkillName))
                .ToList();
                //checks if there are any skills in incomingSkills that are NOT in existingSkillNames and puts the ones that are not in it into the list that becomes newSkills
                var requirementsUpdateEvent = new RequirementsUpdated
                {
                    Skills = incomingSkills,
                    Personality = updateRequirementsRequest.Personality,
                    work_style = updateRequirementsRequest.work_style
                };



                if (newSkills.Any())
                {
                    _dbContext.Skills.AddRange(newSkills);
                }
                if (newSkills.Count > 0)
                {
                    _dbContext.OutboxMessages.Add(new OutboxMessage(new SkillsUpdated
                    {
                        Guid = id,
                        Skills = newSkills.Select(s => new SkillDto
                        {
                            SkillGroup = s.SkillGroup,
                            SkillId = s.SkillId,
                            SkillName = s.SkillName,

                        }).ToList()
                    }));
                    await _dbContext.SaveChangesAsync();
                }

                session.Events.Append(id, requirementsUpdateEvent);
                // _outboxRepository.AddOutboxMessage(new OutboxMessage())         

                await session.SaveChangesAsync();
                return Result.Success(requirementsUpdateEvent);
            }
            catch (Exception ex)
            {
                return Result.Failure<RequirementsUpdated>($"Failed to persist company event for ID {id}", ex.ToString());
            }

        }
    }
}