using System;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using Microsoft.Office.Web.Common.Async;

namespace Microsoft.Office.Web.Common;

public class ServiceToServiceAzureADAuthTokenManager : IServiceToServiceAuthManager
{
	private readonly string _audienceUrl;

	protected AuthenticationContext AuthContext { get; }

	protected ClientAssertionCertificate ClientCertificate { get; }

	public ServiceToServiceAzureADAuthTokenManager(string audienceUrl, string applicationId, string tenantId, X509Certificate2 certificate)
		: this(GetDefaultAadAuthority(tenantId), audienceUrl, applicationId, tenantId, certificate)
	{
	}

	public ServiceToServiceAzureADAuthTokenManager(string aadAuthority, string audienceUrl, string applicationId, string tenantId, X509Certificate2 certificate)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		if (audienceUrl == null)
		{
			throw new ArgumentNullException("audienceUrl");
		}
		if (string.IsNullOrEmpty(applicationId))
		{
			throw new ArgumentNullException("applicationId");
		}
		if (string.IsNullOrEmpty(tenantId))
		{
			throw new ArgumentNullException("tenantId");
		}
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		ClientCertificate = new ClientAssertionCertificate(applicationId, certificate);
		AuthContext = new AuthenticationContext(aadAuthority);
		_audienceUrl = audienceUrl;
	}

	public async Task<S2SAuthToken> GetToken()
	{
		AuthenticationResult val;
		if (Config.GetValue("S2SAzureADAuthUseAcquireTokenAsync", defaultValue: false))
		{
			Log.TraceTag(20717731u, (LogCategory)840, Log.Level.Info, "GetToken: Call to AcquireToken [Async]");
			val = await AuthContext.AcquireTokenAsync(_audienceUrl, ClientCertificate);
		}
		else
		{
			Log.TraceTag(20717760u, (LogCategory)840, Log.Level.Info, "GetToken: Call to AcquireToken [Sync]");
			val = await AsyncCorrelationHelper.RunInBackground(() => AuthContext.AcquireToken(_audienceUrl, ClientCertificate)).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (val == null)
		{
			Log.TraceTag(8753570u, (LogCategory)840, Log.Level.Error, "GetToken: Retrieved token was null");
			return null;
		}
		Log.TraceTag(20717761u, (LogCategory)840, Log.Level.Info, "GetToken: AuthToken retrieved successfully. Expires at {0}", val.ExpiresOn.UtcDateTime);
		return new S2SAuthToken(val.AccessToken, val.ExpiresOn.UtcDateTime);
	}

	private static string GetDefaultAadAuthority(string tenantId)
	{
		if (string.IsNullOrEmpty(tenantId))
		{
			throw new ArgumentNullException("tenantId");
		}
		string settingName = (Config.IsProductionEnvironment() ? "S2SAzureADAuthAuthorityEndpointProd" : "S2SAzureADAuthAuthorityEndpointTest");
		return string.Format(CultureInfo.InvariantCulture, Config.GetClusterSpecificValueWithFallback(settingName, string.Empty), new object[1] { tenantId });
	}
}
