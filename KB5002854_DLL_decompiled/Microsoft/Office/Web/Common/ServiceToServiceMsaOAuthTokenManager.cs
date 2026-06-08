using System;
using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common;

public class ServiceToServiceMsaOAuthTokenManager : IServiceToServiceAuthManager
{
	public const string ConfigKeyOfCert = "S2SOAuthCert";

	private readonly ServiceToServiceMsaOAuthTokenCacheManager _cacheManager;

	private static readonly Lazy<ServiceToServiceMsaOAuthTokenManager> _instance = new Lazy<ServiceToServiceMsaOAuthTokenManager>(() => new ServiceToServiceMsaOAuthTokenManager());

	public static ServiceToServiceMsaOAuthTokenManager Instance => _instance.Value;

	private ServiceToServiceMsaOAuthTokenManager()
	{
		int clusterSpecificValueWithFallback = Config.GetClusterSpecificValueWithFallback("S2SOAuthSuccessfulRequestRefreshIntervals", 21600);
		int clusterSpecificValueWithFallback2 = Config.GetClusterSpecificValueWithFallback("S2SOAuthFailureRequestRefreshIntervals", 300);
		ServiceToServiceMsaOAuthRequestFactory requestFactory = new ServiceToServiceMsaOAuthRequestFactory();
		_cacheManager = new ServiceToServiceMsaOAuthTokenCacheManager(requestFactory, clusterSpecificValueWithFallback, clusterSpecificValueWithFallback2);
	}

	public async Task<S2SAuthToken> GetToken()
	{
		return await _cacheManager.GetCurrentToken();
	}
}
