using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.ExchangeApi;

public class ExchangeAuthHelper : IExchangeAuthHelper
{
	private static readonly DateTime UnixEpochTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	private static string ServiceAssertedAppV1TokenVersion = "service_asserted_app_v1";

	private static string AppAssertedUserV1TokenVersion = "app_asserted_user_v1";

	private readonly IServiceToServiceAuthManager _oAuthTokenManager;

	private readonly string _exchangeAudience;

	private readonly string _serviceAppId;

	private readonly string _tenantId;

	public ExchangeAuthHelper(IServiceToServiceAuthManager oAuthTokenManager, string exchangeAudience, string serviceAppId, string tenantId)
	{
		_oAuthTokenManager = oAuthTokenManager;
		_exchangeAudience = exchangeAudience;
		_serviceAppId = serviceAppId;
		_tenantId = tenantId;
	}

	public async Task<string> GetServiceAssertedAppV1Token(string roles)
	{
		List<Claim> claimsList = new List<Claim>
		{
			new Claim("ver", ServiceAssertedAppV1TokenVersion),
			new Claim("roles", roles)
		};
		string appToken = await GetOAuthToken();
		Log.TraceTag(24933645u, (LogCategory)29, Log.Level.Info, $"Requesting for Exchange access token with roles: {roles}.");
		return GetExchangeAccessToken(appToken, claimsList);
	}

	public async Task<string> GetAppAssertedUserV1Token(string userPrincipalName, string puid, string[] scopes, string originalCallerAppId = null)
	{
		Log.TraceTag(37333216u, (LogCategory)840, Log.Level.Info, "length of puid:{0} and length of upn:{1}", puid?.Length, userPrincipalName?.Length);
		string scopesClaimStr = string.Join(" ", scopes);
		bool flag = Config.IsProductionEnvironment() && DogfoodUtil.IsDogfoodEnvironment();
		List<Claim> claimsList;
		if (Config.GetClusterSpecificValueWithFallback("DoNotIncludePuidClaimsInExchangeAuthTokens", defaultValue: false) && flag)
		{
			Log.TraceTag(37521281u, (LogCategory)29, Log.Level.Info, "Exchange auth not contains the puid claim");
			claimsList = new List<Claim>
			{
				new Claim("ver", AppAssertedUserV1TokenVersion),
				new Claim("upn", userPrincipalName),
				new Claim("scp", scopesClaimStr)
			};
		}
		else
		{
			claimsList = new List<Claim>
			{
				new Claim("ver", AppAssertedUserV1TokenVersion),
				new Claim("upn", userPrincipalName),
				new Claim("puid", puid),
				new Claim("scp", scopesClaimStr)
			};
		}
		if (originalCallerAppId != null)
		{
			claimsList.Add(new Claim("clientappid", originalCallerAppId));
		}
		string appToken = await GetOAuthToken();
		Log.TraceTag(24933646u, (LogCategory)29, Log.Level.Info, $"Requesting for Exchange access token with roles: {scopesClaimStr}.");
		return GetExchangeAccessToken(appToken, claimsList);
	}

	private string GetExchangeAccessToken(string appToken, List<Claim> tokenTypeClaimsList)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Expected O, but got Unknown
		JwtSecurityTokenHandler val = new JwtSecurityTokenHandler();
		JwtSecurityToken val2 = new JwtSecurityToken(appToken);
		string text = val2.Audiences.FirstOrDefault();
		if (string.IsNullOrEmpty(text))
		{
			Log.TraceTag(25022920u, (LogCategory)29, Log.Level.Error, "aud claim token can not be null.");
		}
		string text2 = val2.Claims.Single((Claim a) => a.Type == "appid").Value;
		if (string.IsNullOrEmpty(text2))
		{
			Log.TraceTag(25022921u, (LogCategory)29, Log.Level.Warning, "appid claim of the token can not be null.");
			text2 = _serviceAppId;
		}
		else if (text2.ToUpperInvariant() != _serviceAppId.ToUpperInvariant())
		{
			Log.TraceTag(25022922u, (LogCategory)29, Log.Level.Error, "appid claim of the token can not be null.");
			return null;
		}
		string text3 = val2.Claims.Single((Claim a) => a.Type == "tid").Value;
		if (string.IsNullOrEmpty(text3))
		{
			Log.TraceTag(25022923u, (LogCategory)29, Log.Level.Warning, "appTid claim of the token can not be null.");
			text3 = _tenantId;
		}
		else if (text3.ToUpperInvariant() != _tenantId.ToUpperInvariant())
		{
			Log.TraceTag(25022924u, (LogCategory)29, Log.Level.Error, $"tenantid of the client token does not match the tenantid we expected from the token {text3}!={_tenantId}");
			return null;
		}
		string text4 = $"{text2}@{text3}";
		string timeStampClaim = GetTimeStampClaim("iat", val2.Claims, 0);
		string timeStampClaim2 = GetTimeStampClaim("nbf", val2.Claims, 0);
		string timeStampClaim3 = GetTimeStampClaim("exp", val2.Claims, 1);
		List<Claim> list = new List<Claim>
		{
			new Claim("tid", text3),
			new Claim("appid", text2),
			new Claim("actortoken", appToken),
			new Claim("iat", timeStampClaim),
			new Claim("nbf", timeStampClaim2),
			new Claim("exp", timeStampClaim3)
		};
		list.AddRange(tokenTypeClaimsList);
		JwtSecurityToken token = new JwtSecurityToken(text4, text, (IEnumerable<Claim>)list, (DateTime?)null, (DateTime?)null, (SigningCredentials)null);
		return ((SecurityTokenHandler)(object)val).WriteToken((SecurityToken)(object)token);
	}

	private static int FromEpochTime(DateTime currentDateTime)
	{
		return checked((int)(currentDateTime - UnixEpochTime).TotalSeconds);
	}

	private async Task<string> GetOAuthToken()
	{
		S2SAuthToken s2SAuthToken = await _oAuthTokenManager.GetToken();
		if (s2SAuthToken == null || string.IsNullOrEmpty(s2SAuthToken.Token))
		{
			Log.TraceTag(24933647u, (LogCategory)29, Log.Level.Error, "{ExchangeAuthHelper}: Could not obtain a valid OAuth token.");
			return null;
		}
		return s2SAuthToken.Token;
	}

	internal static string GetTimeStampClaim(string claimName, IEnumerable<Claim> claims, int offsetHours)
	{
		if (claims == null)
		{
			throw new ArgumentException("Empty claims collection", "claims");
		}
		Claim claim = claims.SingleOrDefault((Claim a) => a.Type == claimName);
		if (claim == null)
		{
			Log.TraceTag(25022925u, (LogCategory)29, Log.Level.Warning, $"{claimName}: was not found in the oauth token. using th utcNow instead");
		}
		if (claim == null)
		{
			return ToTokenEpochTime(DateTime.UtcNow.AddHours(offsetHours)).ToString();
		}
		return claim.Value;
	}

	private static long ToTokenEpochTime(DateTime date)
	{
		return Convert.ToInt64((date - UnixEpochTime).TotalSeconds);
	}
}
