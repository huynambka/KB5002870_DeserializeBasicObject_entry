using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.Server.Search.WebServices.Authentication;

public class ChameleonChallenge
{
	internal class AuthenticationConstants
	{
		public const string BearerAuthenticationType = "Bearer";

		public const string RealmBearerHeader = "realm";

		public const string ClientIdBearerHeader = "client_id";

		public const string TrustedIssuersBearerHeader = "trusted_issuers";

		public const string AuthorizationUriHeader = "authorization_uri";

		public const string NullBearerHeaderValue = "null";

		public const string RealmAuthorizationEndPointTemplate = "/{0}/";

		public const string CommonRealmValue = "common";
	}

	private List<string> m_TrustedIssuers = new List<string>();

	public List<string> TrustedIssuers => m_TrustedIssuers;

	public string Realm { get; set; }

	public Uri AuthorizationEndPoint { get; private set; }

	private static Uri GetAuthorizationEndPoint(string realm)
	{
		SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
		SPTrustedSecurityTokenService defaultTrustedSecurityTokenIssuer = local.DefaultTrustedSecurityTokenIssuer;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)defaultTrustedSecurityTokenIssuer)
		{
			return defaultTrustedSecurityTokenIssuer.AuthorizationEndPointUri;
		}
		return null;
	}

	public ChameleonChallenge(string realm)
	{
		Realm = realm;
		AuthorizationEndPoint = GetAuthorizationEndPoint(Realm);
		SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
		foreach (SPTrustedSecurityTokenService item in (SPPersistedObjectCollection<SPTrustedSecurityTokenService>)(object)local.TrustedSecurityTokenServices)
		{
			if (!string.IsNullOrWhiteSpace(((SPTrustedProviderBase)item).RegisteredIssuerName))
			{
				TrustedIssuers.Add(((SPTrustedProviderBase)item).RegisteredIssuerName);
			}
		}
		TrustedIssuers.Add(local.NameIdentifier);
	}

	private static string EncodeForBearerChallenge(string stringToEncode)
	{
		if (stringToEncode == null)
		{
			throw new ArgumentNullException("stringToEncode");
		}
		if (string.IsNullOrWhiteSpace(stringToEncode))
		{
			throw new ArgumentException(null, "stringToEncode");
		}
		return "\"" + stringToEncode.Trim('"') + "\"";
	}

	public string EncodeBearerChallenge()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("{0} ", "Bearer");
		stringBuilder.AppendFormat("{0}={1}", "realm", EncodeForBearerChallenge(Realm));
		SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
		if (local.HybridStsSelectionEnabled)
		{
			stringBuilder.Append(',');
			stringBuilder.AppendFormat("{0}={1}", "trusted_issuers", EncodeForBearerChallenge(TrustedIssuers.Any() ? string.Join(",", TrustedIssuers) : "null"));
		}
		if (null != AuthorizationEndPoint)
		{
			stringBuilder.Append(',');
			stringBuilder.AppendFormat("{0}={1}", "authorization_uri", EncodeForBearerChallenge(AuthorizationEndPoint.ToString()));
		}
		return stringBuilder.ToString();
	}
}
