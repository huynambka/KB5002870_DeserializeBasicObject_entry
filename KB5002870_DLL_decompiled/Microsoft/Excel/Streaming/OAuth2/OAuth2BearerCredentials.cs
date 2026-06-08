using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens;
using System.Net;
using Microsoft.AnalysisServices.Streaming;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.IdentityModel.S2S.Web;

namespace Microsoft.Excel.Streaming.OAuth2;

public sealed class OAuth2BearerCredentials : ICredentials
{
	internal class SecurityTokenServiceInformation
	{
		private S2SClientProperties _clientProperties;

		public string Realm { get; set; }

		public string NameIdentifier => _clientProperties.ClientId + "@" + Realm;

		public string Audience => _clientProperties.AcsClientId + "/" + new Uri(_clientProperties.AcsTokenUrl, UriKind.Absolute).Authority + "@" + Realm;

		public SecurityTokenServiceInformation(S2SClientProperties clientProperties)
		{
			if (clientProperties == null)
			{
				throw new ArgumentNullException("clientProperties");
			}
			_clientProperties = clientProperties;
		}
	}

	private readonly S2SClientProperties _clientProperties;

	static OAuth2BearerCredentials()
	{
		ServerPool.Diagnostics.LogInformationWithoutPII("Streaming::OAuth2BearerCredentials Ctor");
		AuthenticationManager.Register(new OAuth2BearerAuthenticationModule());
	}

	public OAuth2BearerCredentials(S2SClientProperties clientProperties)
	{
		ServerPool.Diagnostics.LogInformationWithoutPII("Streaming::OAuth2BearerCredentials Ctor");
		if (clientProperties == null)
		{
			throw new ArgumentNullException("clientProperties");
		}
		_clientProperties = clientProperties;
	}

	internal Authorization Authenticate(HttpAuthenticationChallenge[] challenges, WebRequest webRequest)
	{
		if (challenges == null)
		{
			throw new ArgumentNullException("challenge");
		}
		if (webRequest == null)
		{
			throw new ArgumentNullException("webRequest");
		}
		string bearerToken = GetBearerToken(challenges, webRequest);
		string token = OAuth2ProtectedResourceUtility.WriteAuthorizationHeader(bearerToken);
		return new Authorization(token, finished: true);
	}

	private string GetBearerToken(HttpAuthenticationChallenge[] challenges, WebRequest webRequest)
	{
		SelectTokenIssuer(challenges, out var stsInfo, out var selectedChallenge);
		if (selectedChallenge == null)
		{
			return null;
		}
		string audience = DiscoverEndpointIdentity(selectedChallenge, webRequest);
		string result = IssueBearerToken(audience, stsInfo);
		webRequest?.Headers.Remove(HttpRequestHeader.Authorization);
		return result;
	}

	private string IssueBearerToken(string audience, SecurityTokenServiceInformation stsInfo)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		SigningCredentials signingCredentials = _clientProperties.SigningCredentials;
		string onPremNameIdentifier = _clientProperties.OnPremNameIdentifier;
		JsonWebSecurityToken val = new JsonWebSecurityToken(onPremNameIdentifier, audience, DateTime.UtcNow, DateTime.UtcNow.AddHours(12.0), (IEnumerable<JsonWebTokenClaim>)(object)new JsonWebTokenClaim[2]
		{
			new JsonWebTokenClaim("nameid", onPremNameIdentifier),
			new JsonWebTokenClaim("trustedfordelegation", "true")
		}, signingCredentials);
		return new JsonWebSecurityTokenHandler().WriteTokenAsString((SecurityToken)(object)val);
	}

	private JsonWebTokenClaim[] GenerateClaims(string actorToken)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		List<JsonWebTokenClaim> list = new List<JsonWebTokenClaim>();
		list.Add(new JsonWebTokenClaim("actortoken", actorToken));
		return list.ToArray();
	}

	public NetworkCredential GetCredential(Uri uri, string authType)
	{
		return null;
	}

	private void SelectTokenIssuer(HttpAuthenticationChallenge[] challenges, out SecurityTokenServiceInformation stsInfo, out HttpAuthenticationChallenge selectedChallenge)
	{
		stsInfo = null;
		selectedChallenge = null;
		if (challenges == null)
		{
			return;
		}
		string onPremNameIdentifier = _clientProperties.OnPremNameIdentifier;
		foreach (HttpAuthenticationChallenge httpAuthenticationChallenge in challenges)
		{
			if (httpAuthenticationChallenge == null)
			{
				continue;
			}
			if (selectedChallenge == null)
			{
				selectedChallenge = httpAuthenticationChallenge;
			}
			foreach (string trustedIssuer in httpAuthenticationChallenge.TrustedIssuers)
			{
				if (string.Equals(trustedIssuer, onPremNameIdentifier, StringComparison.OrdinalIgnoreCase))
				{
					selectedChallenge = httpAuthenticationChallenge;
					stsInfo = null;
					return;
				}
			}
		}
		stsInfo = new SecurityTokenServiceInformation(_clientProperties)
		{
			Realm = selectedChallenge.Realm
		};
	}

	private string DiscoverEndpointIdentity(HttpAuthenticationChallenge challenge, WebRequest webRequest)
	{
		string realm = challenge.Realm;
		string parameter = challenge.GetParameter("client_id");
		return parameter + "/" + webRequest.RequestUri.Authority + "@" + realm;
	}
}
