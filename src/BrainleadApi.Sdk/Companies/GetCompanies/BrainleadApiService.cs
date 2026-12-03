using BrainleadApi.Sdk.Companies;
using BrainleadApi.Sdk.Companies.GetCompanies;
using fbognini.Sdk;
using fbognini.Sdk.Utils;

namespace BrainleadApi.Sdk;

internal partial class BrainLeadApiService : BaseApiService, IBrainleadApiService
{
    public async Task<List<Company>> GetCompanies(GetCompaniesRequest request, CancellationToken cancellationToken = default)
    {
        return await GetApiAsync<List<Company>>(request.ToQueryString("companies/", QueryStringBuilderFromJsonOptions), cancellationToken: cancellationToken);
    }
}
