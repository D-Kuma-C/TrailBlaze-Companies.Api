using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using company.Shared.Events;
using Dafda.Consuming; 
using company.Shared.Models;
using Marten;

namespace company.EventDispatcher.Properties
{
    public class EmployeeHandler : IMessageHandler<StudentCompanyConnected>
    {
        private readonly IDocumentStore documentStore;
        private readonly IQuerySession querySession; 
        private readonly ILogger <EmployeeHandler> logger;
        public Task Handle(StudentCompanyConnected message, MessageHandlerContext context)
        {
            throw new NotImplementedException();
        }
    }
}