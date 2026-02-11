using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Marten;

namespace company.API.Services
{
    public class CompanyMaskingService
    {
        private readonly IDocumentStore _store;

        public CompanyMaskingService(IDocumentStore store)
        {
            _store = store;
        }

        public async Task MaskCompanyEvents(Guid CompanyId)
        {
            await _store.Advanced.ApplyEventDataMasking(x =>
            {
                x.IncludeStream(CompanyId);
            });
    }
}
}