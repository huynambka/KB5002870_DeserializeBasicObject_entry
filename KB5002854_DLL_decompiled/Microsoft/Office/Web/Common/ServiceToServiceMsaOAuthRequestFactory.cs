namespace Microsoft.Office.Web.Common;

internal class ServiceToServiceMsaOAuthRequestFactory : IServiceToServiceMsaOAuthRequestFactory
{
	public IServiceToServiceMsaOAuthRequest Create()
	{
		string configValue = GetConfigValue("S2SOAuthEndPoint");
		string configValue2 = GetConfigValue("S2SOAuthPolicy");
		string configValue3 = GetConfigValue("S2SOAuthScope");
		string configValue4 = GetConfigValue("S2SOAuthSiteId");
		return new ServiceToServiceMsaOAuthRequest(CertificateManager.GetCertificate("S2SOAuthCert"), configValue, configValue4, configValue2, configValue3);
	}

	private string GetConfigValue(string configName)
	{
		string clusterSpecificValueWithFallback = Config.GetClusterSpecificValueWithFallback<string>(configName, null);
		if (clusterSpecificValueWithFallback == null)
		{
			Log.TraceTag(8241754u, (LogCategory)840, Log.Level.Error, "Configuration value " + configName + " is missing");
		}
		return clusterSpecificValueWithFallback;
	}
}
