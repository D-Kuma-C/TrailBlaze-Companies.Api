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

namespace company.API.Services
{
    public interface ICompanyServiceInterface
    {
        Task<CompanyCreated> CreateCompanyAsync(CompanyCreatedRequest companyCreated);
        Task<Company> GetCompany(Guid id);  
        Task<CompanyDeleted> DeleteCompany(Guid id); 
        Task<CompanyGeneralInformationUpdate>UpdateCompanyGeneralInformationAsync(Guid id, CompanyGeneralInformationUpdateRequest companyGeneralInformationUpdateRequest); 
        Task<CompanyPaymentinformationUpdated>UpdateCompanyPaymentInformation(Guid id, UpdateCompanyPaymentinformationRequest updateCompanyPaymentinformationRequest); 
        Task<RequirementsUpdated> UpdateCompanyRequirements(Guid id, UpdateRequirementsRequest updateRequirementsRequest);
    }
    public class CompanyService : ICompanyServiceInterface
    {
        private readonly IDocumentStore _store;
        private readonly IQuerySession _querySession; 
        private readonly ICompanyValidationService _companyValidationService;
        private readonly IOutboxRepository _outboxRepository;

        public CompanyService(IDocumentStore store, IQuerySession querySession, IOutboxRepository outboxRepository, ICompanyValidationService companyValidationService)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _querySession = querySession ?? throw new ArgumentNullException(nameof(querySession));
            _outboxRepository = outboxRepository ?? throw new ArgumentNullException(nameof(outboxRepository));
            _companyValidationService = companyValidationService ?? throw new ArgumentNullException(nameof(companyValidationService));
        }
        public async Task<CompanyCreated> CreateCompanyAsync(CompanyCreatedRequest companyCreatedRequest)
        { 
            //this request takes the provided companycreatedRequest and uses it to create and save the company in the database.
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
            
            await using var session = _store.LightweightSession();
            session.Events.StartStream(company.Id, company);

            _outboxRepository.AddOutboxMessage(new OutboxMessage(company));
            await _outboxRepository.SaveChangesAsync();

            await session.SaveChangesAsync();
            return company;
        }

        public async Task<CompanyDeleted> DeleteCompany(Guid id)
        { 
            //uses the received id to delete a company from the database
            await using var session = _store.LightweightSession();
            var company = await _querySession.LoadAsync<Company>(id);
            if (company == null)
            {
                throw new KeyNotFoundException($"Company with ID: {id} not found for deletion");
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
            return companyDeletedEvent;
        }

        public async Task<Company> GetCompany(Guid id)
        {
           
            return await _querySession.LoadAsync<Company>(id);
            
        }

        public async Task<CompanyGeneralInformationUpdate> UpdateCompanyGeneralInformationAsync(Guid id, CompanyGeneralInformationUpdateRequest companyGeneralInformationUpdateRequest)
        { 
            //this method updates the generalinformation of the Company. To update requirements or paymentinformation use another method.
             await using var session = _store.LightweightSession();
            var company = await _querySession.LoadAsync<Company>(id);
            if (company == null)
            {
               throw new KeyNotFoundException($"Company with ID: {id} not found for update");
                
            }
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
            _outboxRepository.AddOutboxMessage(new OutboxMessage(companyGeneralInfoUpdateEvent));
            await _outboxRepository.SaveChangesAsync();
            await session.SaveChangesAsync(); 
            return companyGeneralInfoUpdateEvent;
            }

        public async Task<CompanyPaymentinformationUpdated> UpdateCompanyPaymentInformation(Guid id, UpdateCompanyPaymentinformationRequest updateCompanyPaymentinformationRequest)
        {
             await using var session = _store.LightweightSession();
            var company = await _querySession.LoadAsync<Company>(id);
            if (company == null)
            {
                throw new KeyNotFoundException($"Company with ID: {id} not found for payment information update");
                
            }
            if (updateCompanyPaymentinformationRequest.BIC.IsNotEmpty())
            {
                _companyValidationService.ValidateBIC(updateCompanyPaymentinformationRequest.BIC);
            }
            if (updateCompanyPaymentinformationRequest.EAN.IsNotEmpty())
            {
                _companyValidationService.ValidateEAN(updateCompanyPaymentinformationRequest.EAN);
            }
            
            
            if (updateCompanyPaymentinformationRequest.IBAN.IsNotEmpty())
            {
             _companyValidationService.ValidateIBAN(updateCompanyPaymentinformationRequest.IBAN);
            }
                           
            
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
            _outboxRepository.AddOutboxMessage(new OutboxMessage(paymentInfoUpdateEvent));
            await _outboxRepository.SaveChangesAsync();
            await session.SaveChangesAsync(); 
            return paymentInfoUpdateEvent;
        }

        public async Task<RequirementsUpdated> UpdateCompanyRequirements(Guid id, UpdateRequirementsRequest updateRequirementsRequest)
        {
            // List<Skills> incomingSkills = updateRequirementsRequest.Skills;
            var incomingSkills = updateRequirementsRequest.Skills;
    

            await using var session = _store.LightweightSession(); 
            var company = await _querySession.LoadAsync<Company>(id);
            var existingSkills = _querySession.Query<Skills>().ToList();
            // Determine which skills are new by comparing incoming skills with existing skills
            List<Skills> newSkills = incomingSkills
            .Where(s => !existingSkills.Any(es => es.skillName == s.skillName)).ToList();
            


            if (company == null)
            {
                 throw new KeyNotFoundException($"Company with ID: {id} not found for requirements update");
            }
            var requirementsUpdateEvent = new RequirementsUpdated
            {
                Skills = incomingSkills,
                Personality = updateRequirementsRequest.Personality,
                work_style = updateRequirementsRequest.work_style
            };
            foreach (var skill in newSkills)
            {
                if (!skill.skill_id.HasValue || skill.skill_id == Guid.Empty)
                {
                    skill.skill_id = Guid.NewGuid(); // or Guid.CreateVersion7() if you want
                }
            }
            foreach (var item in requirementsUpdateEvent.Skills)
            {
                item.skill_id = Guid.NewGuid();
            }


            if (newSkills.Any())
            {
               session.StoreObjects(newSkills);
            }
            session.Events.Append(id, requirementsUpdateEvent);
            _outboxRepository.AddOutboxMessage(new OutboxMessage(requirementsUpdateEvent));
           // _outboxRepository.AddOutboxMessage(new OutboxMessage())
            await _outboxRepository.SaveChangesAsync();
            await session.SaveChangesAsync(); 
            return requirementsUpdateEvent;
        }
    }
}