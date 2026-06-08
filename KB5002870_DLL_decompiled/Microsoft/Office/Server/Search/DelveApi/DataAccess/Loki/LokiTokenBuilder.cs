using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Loki;

public class LokiTokenBuilder
{
	private const string DmtAppId = "94c63fef-13a3-47bc-8074-75af8c65887a";

	private const string AzureAdObjectId = "oid";

	private const string AzureAdTenantId = "tid";

	private const string Version = "ver";

	private const string AppId = "appid";

	private const string Email = "upn";

	private const string Puid = "puid";

	private const string Scp = "scp";

	private const string CurrentVersion = "1.0";

	private const string TokenIssuer = "C52301E4-0449-49D4-8E50-2511C628F717";

	private const string SharePointRootUrl = "SharePointRootUrl";

	private const string TokenAudience = "https://loki.delve.office.com/";

	private const string TokenScope = "Loki.Read.All";

	private readonly IDelveApiContext ApiContext;

	private readonly SPUser User;

	internal LokiTokenBuilder(IDelveApiContext apiContext)
	{
		ApiContext = apiContext;
	}

	internal LokiTokenBuilder(SPUser user)
	{
		User = user;
	}

	public string GetToken()
	{
		string aadObjectId = ApiContext.UserAadObjectId.ToString().ToLowerInvariant();
		string tenantId = GetAadTenantId(ApiContext.SiteSubscriptionId).ToString().ToLowerInvariant();
		string userPrincipalName = ApiContext.UserPrincipalName.ToLowerInvariant();
		string puid = GetPuid();
		string absoluteUri = ApiContext.SharePointServerUrl.AbsoluteUri;
		JwtHeader header = CreateHeader();
		JwtPayload payload = CreatePayload(aadObjectId, tenantId, userPrincipalName, puid, absoluteUri);
		return SignedIdentityToken(header, payload, ApiContext.ApiRootUrl);
	}

	public string GetTokenBySPUser()
	{
		throw new NotImplementedException();
	}

	private Guid GetAadTenantId(Guid siteSubscriptionId)
	{
		Guid guid = Guid.Empty;
		SPTenantStore val = SPTenantStore.LoadFromSiteSubscriptionId(siteSubscriptionId, true);
		if (val != null)
		{
			if (val.CompanyId != Guid.Empty)
			{
				guid = val.CompanyId;
			}
			val.Dispose();
		}
		if (guid == Guid.Empty)
		{
			ULS.SendTraceTag(18378882u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Unexpected, "Unable to retrieve tenant Id from SPTenantStore for SiteSubscriptionId={0}.", siteSubscriptionId);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Unable to retrieve tenant Id.");
		}
		return guid;
	}

	private JwtHeader CreateHeader()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		JwtHeader val = new JwtHeader();
		((Dictionary<string, object>)(object)val).Add("typ", (object)"JWT");
		((Dictionary<string, object>)(object)val).Add("alg", (object)"RS256");
		return val;
	}

	private JwtPayload CreatePayload(string aadObjectId, string tenantId, string userPrincipalName, string userPuid, string sharePointRootUrl)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		DateTime value = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
		DateTime utcNow = DateTime.UtcNow;
		long num = (long)utcNow.Subtract(value).TotalSeconds;
		long num2 = (long)utcNow.AddMinutes(60.0).Subtract(value).TotalSeconds;
		string value2 = GenerateRandomLong().ToString("D");
		JwtPayload val = new JwtPayload();
		((Dictionary<string, object>)(object)val).Add("oid", (object)aadObjectId);
		((Dictionary<string, object>)(object)val).Add("tid", (object)tenantId);
		((Dictionary<string, object>)(object)val).Add("upn", (object)userPrincipalName);
		((Dictionary<string, object>)(object)val).Add("puid", (object)userPuid);
		((Dictionary<string, object>)(object)val).Add("scp", (object)"Loki.Read.All");
		((Dictionary<string, object>)(object)val).Add("SharePointRootUrl", (object)sharePointRootUrl);
		((Dictionary<string, object>)(object)val).Add("iss", (object)"C52301E4-0449-49D4-8E50-2511C628F717");
		((Dictionary<string, object>)(object)val).Add("iat", (object)num);
		((Dictionary<string, object>)(object)val).Add("nbf", (object)num);
		((Dictionary<string, object>)(object)val).Add("exp", (object)num2);
		((Dictionary<string, object>)(object)val).Add("aud", (object)"https://loki.delve.office.com/");
		((Dictionary<string, object>)(object)val).Add("jti", (object)value2);
		return val;
	}

	private string GetPuid()
	{
		if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null)
		{
			SPUser currentUser = SPContext.Current.Web.CurrentUser;
			if (currentUser.UserId != null && currentUser.UserId.NameId != null)
			{
				return currentUser.UserId.NameId;
			}
			ULS.SendTraceTag(20281410u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Unexpected, "SPUser doesn't contain the PUID.");
			return string.Empty;
		}
		ULS.SendTraceTag(18385104u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Unexpected, "SPUser not found.");
		return string.Empty;
	}

	private long GenerateRandomLong()
	{
		Random random = new Random();
		byte[] array = new byte[8];
		random.NextBytes(array);
		return BitConverter.ToInt64(array, 0);
	}

	private string SignedIdentityToken(JwtHeader header, JwtPayload payload, Uri apiRootUrl)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		string headerEncoded = header.Base64UrlEncode();
		string payloadEncoded = payload.Base64UrlEncode();
		string result = null;
		ULS.SendTraceTag(18478169u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "Get certificate and private key.");
		RSACryptoServiceProvider rsaCryptoServiceProvider;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			X509Certificate2 certificate = GetCertificate(apiRootUrl);
			try
			{
				rsaCryptoServiceProvider = (RSACryptoServiceProvider)certificate.PrivateKey;
			}
			catch (CryptographicException ex)
			{
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Private key not accessible. Exception: {0}", ex);
			}
			if (rsaCryptoServiceProvider == null)
			{
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Private key is null.");
			}
			ULS.SendTraceTag(18478170u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "Private key acquired.");
			string s = string.Join(".", headerEncoded, payloadEncoded);
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			CspParameters cspParameters = new CspParameters
			{
				ProviderType = 24,
				KeyContainerName = rsaCryptoServiceProvider.CspKeyContainerInfo.KeyContainerName,
				KeyNumber = (int)rsaCryptoServiceProvider.CspKeyContainerInfo.KeyNumber
			};
			if (rsaCryptoServiceProvider.CspKeyContainerInfo.MachineKeyStore)
			{
				cspParameters.Flags = CspProviderFlags.UseMachineKeyStore;
			}
			ULS.SendTraceTag(18491604u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "Signing data.");
			byte[] array;
			using (RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(2048, cspParameters))
			{
				array = rSACryptoServiceProvider.SignData(bytes, "SHA256");
			}
			ULS.SendTraceTag(18491605u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "Data was signed.");
			string text = Base64UrlEncoder.Encode(array);
			result = string.Join(".", headerEncoded, payloadEncoded, text);
		});
		return result;
	}

	private X509Certificate2 GetCertificate(Uri apiRootUrl)
	{
		AppAssertedAuthenticationEnv appAssertedAuthenticationEnv = new AppAssertedAuthenticationEnv(apiRootUrl);
		if (appAssertedAuthenticationEnv.Certificate == null)
		{
			ULS.SendTraceTag(18378883u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Unexpected, "No certificate found.");
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "No certificate found.");
		}
		return appAssertedAuthenticationEnv.Certificate;
	}

	private Guid GetAADObjectId(string loginName, SPServiceContext serviceContext)
	{
		try
		{
			List<string> list = new List<string>();
			list.Add(loginName);
			IList<string> upns = list;
			UserProfileManager userProfileManager = ProfileLoader.GetProfileLoader(serviceContext).GetUserProfileManager();
			IDictionary<string, Guid?> userDirectoryIds = userProfileManager.GetUserDirectoryIds(upns);
			if (userDirectoryIds != null && userDirectoryIds.TryGetValue(loginName, out var value) && value.HasValue && value != Guid.Empty)
			{
				return value ?? Guid.Empty;
			}
			ULS.SendTraceTag(22426714u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "LokiTokenBuilder::GetAADObjectId : couldn't get user object Id for user.");
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Couldn't get user object Id for user.");
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(TaggingUtilities.ReserveTag(36716549u), ULSCat.msoulscat_SEARCH_DelveMiddleTier, ex, "LokiTokenBuilder::GetAADObjectId : Exception occurred.");
			throw;
		}
	}
}
