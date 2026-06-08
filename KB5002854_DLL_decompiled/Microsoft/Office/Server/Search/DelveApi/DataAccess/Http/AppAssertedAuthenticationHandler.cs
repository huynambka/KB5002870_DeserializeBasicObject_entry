using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IdentityModel.Tokens;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;

internal class AppAssertedAuthenticationHandler : HttpClientHandler
{
	private struct TokenCacheEntry
	{
		internal string AppToken { get; set; }

		internal long EpochExpiryTime { get; set; }
	}

	private const string AadInstancePpe = "https://login.windows-ppe.net/";

	private const string EdogTenantDns = "spoppe.com";

	private const string AadInstanceProd = "https://login.windows.net/";

	private const string ProdTenantDns = "microsoft.com";

	private const string ClientId = "b4114287-89e4-4209-bd99-b7d4919bcf64";

	private const int MaxAppTokenCacheItems = 150000;

	private const long CacheThresholdSeconds = 240L;

	private static readonly object AppTokenLock = new object();

	private static Dictionary<string, TokenCacheEntry> appTokenCache = new Dictionary<string, TokenCacheEntry>();

	private readonly IDelveApiContext apiContext;

	private readonly AppAssertedAuthenticationEnv appAssertedEnv;

	private readonly string aadResource;

	private readonly string aadScopes;

	private readonly string aadTokenType;

	private readonly bool wiredTenant;

	private readonly Guid tenantId;

	public AppAssertedAuthenticationHandler(IDelveApiContext apiContext, string aadResource, string aadScopes, string aadTokenType, bool wiredTenant, bool useAadTenantId)
	{
		this.apiContext = apiContext;
		this.aadResource = aadResource;
		this.aadScopes = aadScopes;
		this.aadTokenType = aadTokenType;
		this.wiredTenant = wiredTenant;
		if (useAadTenantId)
		{
			tenantId = GetAadTenantId(apiContext);
		}
		else
		{
			tenantId = apiContext.SiteSubscriptionId;
		}
		appAssertedEnv = new AppAssertedAuthenticationEnv(apiContext.ApiRootUrl);
	}

	public string GetMintedAuthToken()
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		string appToken = string.Empty;
		lock (AppTokenLock)
		{
			CodeToRunElevated val = null;
			long num = ToTokenEpochTime(DateTime.UtcNow);
			string cacheKey = aadResource + tenantId.ToString();
			if (appTokenCache.ContainsKey(cacheKey))
			{
				TokenCacheEntry tokenCacheEntry = appTokenCache[cacheKey];
				if (num < tokenCacheEntry.EpochExpiryTime)
				{
					appToken = tokenCacheEntry.AppToken;
				}
				else
				{
					appTokenCache.Remove(cacheKey);
				}
			}
			if (string.IsNullOrEmpty(appToken))
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						appToken = RetrieveAppTokenFromAad();
						if (!string.IsNullOrEmpty(appToken))
						{
							if (appTokenCache.Count > 150000)
							{
								appTokenCache.Clear();
							}
							appTokenCache[cacheKey] = new TokenCacheEntry
							{
								AppToken = appToken,
								EpochExpiryTime = GetTokenExpiryEpoch(appToken)
							};
						}
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
		}
		ULS.SendTraceTag(17356291u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "GetMintedAuthToken - token='{0}' - wired='{1}'", string.IsNullOrEmpty(appToken) ? "empty" : "set", wiredTenant);
		return MintOuterToken(appToken);
	}

	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		string mintedAuthToken = GetMintedAuthToken();
		request.Headers.Authorization = new AuthenticationHeaderValue(aadTokenType, mintedAuthToken);
		return base.SendAsync(request, cancellationToken);
	}

	private long ToTokenEpochTime(DateTime date)
	{
		return Convert.ToInt64((date - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds);
	}

	private long GetTokenExpiryEpoch(string token)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		if (string.IsNullOrEmpty(token))
		{
			return 0L;
		}
		JwtSecurityToken val = new JwtSecurityToken(token);
		string value = val.Claims.Single((Claim a) => a.Type == "exp").Value;
		if (!string.IsNullOrEmpty(value))
		{
			long result = 0L;
			if (long.TryParse(value, out result))
			{
				return result - 240;
			}
		}
		return ToTokenEpochTime(DateTime.UtcNow.AddSeconds(240.0));
	}

	private string RetrieveAppTokenFromAad()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		AuthenticationResult val = null;
		try
		{
			string text = (appAssertedEnv.IsPpeEnvironment ? "https://login.windows-ppe.net/" : "https://login.windows.net/");
			string text2 = (wiredTenant ? (appAssertedEnv.IsPpeEnvironment ? "spoppe.com" : "microsoft.com") : tenantId.ToString());
			text += text2;
			AuthenticationContext val2 = new AuthenticationContext(text, false);
			if (appAssertedEnv.Certificate != null)
			{
				ClientAssertionCertificate val3 = new ClientAssertionCertificate("b4114287-89e4-4209-bd99-b7d4919bcf64", appAssertedEnv.Certificate);
				val = val2.AcquireToken(aadResource, val3);
			}
			else
			{
				ULS.SendTraceTag(17356292u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "No certificate found.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17356293u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed to acquire token: {0}", ex);
		}
		if (val != null)
		{
			return val.AccessToken;
		}
		return string.Empty;
	}

	private string MintOuterToken(string actorToken)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected O, but got Unknown
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Expected O, but got Unknown
		JwtSecurityToken val = new JwtSecurityToken(actorToken);
		string text = val.Audiences.FirstOrDefault();
		string value = val.Claims.Single((Claim a) => a.Type == "appid").Value;
		string value2 = val.Claims.Single((Claim a) => a.Type == "tid").Value;
		string text2 = value + "@" + value2;
		string value3 = tenantId.ToString();
		if (tenantId.Equals(Guid.Empty))
		{
			value3 = Guid.Parse(value2).ToString();
		}
		string value4 = apiContext.UserPrincipalName;
		if (string.IsNullOrEmpty(value4))
		{
			value4 = apiContext.UserName;
		}
		List<Claim> list = new List<Claim>();
		list.Add(new Claim("ver", "app_asserted_user_v1"));
		list.Add(new Claim("appid", value));
		list.Add(new Claim("tid", value3));
		list.Add(new Claim("appidacr", "2"));
		list.Add(new Claim("acr", "1"));
		list.Add(new Claim("smtp", value4));
		list.Add(new Claim("actortoken", actorToken));
		list.Add(new Claim("delveenv", appAssertedEnv.IsPpeEnvironment ? "ppe" : "prod"));
		list.Add(new Claim("scp", aadScopes));
		IList<Claim> list2 = list;
		JwtSecurityToken token = new JwtSecurityToken(text2, text, (IEnumerable<Claim>)list2, (DateTime?)DateTime.UtcNow, (DateTime?)DateTime.UtcNow.AddHours(1.0), (SigningCredentials)null);
		return ((SecurityTokenHandler)new JwtSecurityTokenHandler()).WriteToken((SecurityToken)(object)token);
	}

	private Guid GetAadTenantId(IDelveApiContext apiContext)
	{
		Guid result = apiContext.SiteSubscriptionId;
		if (apiContext.SiteSubscriptionId != Guid.Empty)
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			SPTenantStore val = SPTenantStore.LoadFromSiteSubscriptionId(apiContext.SiteSubscriptionId, true);
			if (val != null)
			{
				if (val.CompanyId != Guid.Empty)
				{
					result = val.CompanyId;
				}
				val.Dispose();
			}
			ULS.SendTraceTag(18114321u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "AppAssertedAuth - GetAadTenantId took {0} ms", stopwatch.ElapsedMilliseconds);
		}
		return result;
	}
}
