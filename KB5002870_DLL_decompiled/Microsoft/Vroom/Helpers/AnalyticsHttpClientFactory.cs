using System.Net;
using System.Threading.Tasks;

namespace Microsoft.Vroom.Helpers;

public class AnalyticsHttpClientFactory : IAnalyticsHttpClientFactory
{
	public async Task<IAnalyticsHttpClient> CreateHttpClientForRequest(Request request)
	{
		await Task.Yield();
		ProviderAuthenticationData providerAuthenticationData = new ProviderAuthenticationData();
		TokenData tokenData = new TokenData();
		providerAuthenticationData.TokenData = tokenData;
		switch (request.DataProvider)
		{
		case DataProvider.Substrate:
		case DataProvider.SubstrateAdminApi:
		case DataProvider.SubstrateOrgPartition:
		case DataProvider.Teams:
			providerAuthenticationData.AuthType = AuthenticationType.Bearer;
			return new SubstrateHttpClient(providerAuthenticationData);
		default:
		{
			AnalyticsWebRequestException ex = new AnalyticsWebRequestException("Client not found", HttpStatusCode.InternalServerError);
			ex.ErrorCode = "HttpClientNotDefined";
			ex.ExpectedError = false;
			throw ex;
		}
		}
	}
}
