using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.Threading;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityServices;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

[ServiceBehavior(Name = "Microsoft.SharePoint.IdentityModel.ApplicationSecurityTokenService", ConfigurationName = "Microsoft.SharePoint.IdentityModel.ApplicationSecurityTokenService", Namespace = "http://schemas.microsoft.com/sharepoint/2011/05/securitytokenservice", InstanceContextMode = InstanceContextMode.Single, ConcurrencyMode = ConcurrencyMode.Multiple)]
internal sealed class SPApplicationSecurityTokenService : IApplicationSecurityTokenServiceContract
{
	private static readonly JsonWebTokenClaim TrustedForDelegationClaim = new JsonWebTokenClaim("trustedfordelegation", "true");

	private static readonly JsonWebTokenClaim[] EmptyClaims = (JsonWebTokenClaim[])(object)new JsonWebTokenClaim[0];

	private static readonly Guid EvoTokenRetryKillSwitch = new Guid("13756103-f777-4aa4-9cc6-be6be35f513b");

	private static readonly Guid ServicepointSettingsForOutgoingCalls = new Guid("116ec109-a954-4143-a9b9-e3431160dd6d");

	private static readonly int EvoTokenRetryCount = 1;

	private SPApplicationSecurityTokenServiceConfiguration configuration;

	internal SPApplicationSecurityTokenService(SPApplicationSecurityTokenServiceConfiguration configuration)
	{
		if (configuration == null)
		{
			throw new ArgumentNullException("configuration");
		}
		this.configuration = configuration;
	}

	public byte[] DecryptProofKeyClaimValue(string proofKey)
	{
		if (string.IsNullOrEmpty(proofKey))
		{
			throw new ArgumentNullException("proofKey");
		}
		IEnumerable<SecurityTokenHandler> securityTokenHandlers = SPSecurityTokenServiceConfiguration.GetSecurityTokenHandlers();
		if (securityTokenHandlers == null)
		{
			ULS.SendTraceTag(18473610u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "Security handlers don't exist.");
			throw new InvalidOperationException("Security handlers don't exist.");
		}
		SecurityTokenHandler val = securityTokenHandlers.Where((SecurityTokenHandler h) => h.TokenType == typeof(SPIdentityProofToken)).FirstOrDefault();
		if (val == null)
		{
			ULS.SendTraceTag(18473611u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "Proof token handler does not exist.");
			throw new InvalidOperationException("Proof token handler does not exist.");
		}
		SPIdentityProofTokenHandler val2 = (SPIdentityProofTokenHandler)(object)((val is SPIdentityProofTokenHandler) ? val : null);
		if (val2 == null)
		{
			ULS.SendTraceTag(18473612u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "Unable to cast to SPIdentityProofTokenHandler.");
			throw new InvalidOperationException("Unable to cast to SPIdentityProofTokenHandler.");
		}
		return val2.DecryptProofKeyClaimValue(proofKey);
	}

	public RequestApplicationSecurityTokenResponse Issue(RequestApplicationSecurityToken request)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Expected O, but got Unknown
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Expected O, but got Unknown
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Expected O, but got Unknown
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Expected O, but got Unknown
		try
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			SPMonitoredScope val = new SPMonitoredScope("SelfIssuedTokenResponse", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				string text = configuration.IssuerName;
				if (!string.IsNullOrEmpty(request.NameId))
				{
					text = request.NameId;
				}
				TimeSpan timeSpan = default(TimeSpan);
				IEnumerable<JsonWebTokenClaim> enumerable = null;
				string requestedProofKey = string.Empty;
				if (string.CompareOrdinal(request.RequestType, "application/issue") == 0)
				{
					timeSpan = configuration.AccessTokenLifetime;
					enumerable = GetOutboundClaimsForApplicationToken(text);
				}
				else if (string.CompareOrdinal(request.RequestType, "delegation/issue") == 0)
				{
					timeSpan = configuration.AccessTokenLifetime;
					enumerable = GetOutboundClaimsForDelegationToken(text);
				}
				else if (string.CompareOrdinal(request.RequestType, "authenticator/issue") == 0)
				{
					timeSpan = configuration.AuthenticatorTokenLifetime;
					enumerable = GetOutboundClaimsForAuthenticatorToken();
				}
				else if (string.CompareOrdinal(request.RequestType, "loopback/issue") == 0)
				{
					if (request.LoopbackLifetime != 0)
					{
						ULS.SendTraceTag(18923550u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Loopback lifetime set to:{0}", new object[1] { request.LoopbackLifetime });
						timeSpan = TimeSpan.FromMinutes(request.LoopbackLifetime);
					}
					else
					{
						ULS.SendTraceTag(18923551u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "Loopback lifetime set to default configuration");
						timeSpan = configuration.LoopbackTokenLifetime;
					}
					enumerable = GetOutboundClaimsForLoopbackToken(request);
				}
				else if (string.CompareOrdinal(request.RequestType, "impersonation/issue") == 0)
				{
					timeSpan = configuration.ImpersonationTokenLifetime;
					enumerable = GetOutboundClaimsForImpersonationToken(request);
				}
				else if (string.CompareOrdinal(request.RequestType, "preauthwopi/issue") == 0)
				{
					timeSpan = configuration.PreAuthWopiTokenLifetime;
					enumerable = GetOutboundClaimsForAppPlusUserWopiToken(request, shortLived: true, isAppOnly: false);
				}
				else if (string.CompareOrdinal(request.RequestType, "appplususerwopi/issue") == 0)
				{
					if (request.LoopbackLifetime != 0)
					{
						ULS.SendTraceTag(18923552u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Loopback lifetime set to:{0}", new object[1] { request.LoopbackLifetime });
						timeSpan = TimeSpan.FromMinutes(request.LoopbackLifetime);
					}
					else
					{
						ULS.SendTraceTag(18923553u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "Loopback lifetime set to default configuration");
						timeSpan = configuration.AppPlusUserWopiTokenLifetime;
					}
					enumerable = GetOutboundClaimsForAppPlusUserWopiToken(request, shortLived: false, isAppOnly: false);
				}
				else if (string.CompareOrdinal(request.RequestType, "apponlywopi/issue") == 0)
				{
					if (!SPKillSwitch.IsActivated(SPWOPIHost.WopiAppOnlyTokenFeature, "05/31/2016", "WopiAppOnlyTokenFeature"))
					{
						if (request.LoopbackLifetime != 0)
						{
							ULS.SendTraceTag(19171286u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Loopback lifetime set to:{0}", new object[1] { request.LoopbackLifetime });
							timeSpan = TimeSpan.FromMinutes(request.LoopbackLifetime);
						}
						else
						{
							ULS.SendTraceTag(19171287u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "Loopback lifetime set to default configuration");
							timeSpan = configuration.AppPlusUserWopiTokenLifetime;
						}
						enumerable = GetOutboundClaimsForAppPlusUserWopiToken(request, shortLived: false, isAppOnly: true);
					}
				}
				else if (string.CompareOrdinal(request.RequestType, "proof/issue") == 0)
				{
					SPSymmetricKeyClaim securityKey = null;
					timeSpan = configuration.ProofTokenLifetime;
					enumerable = GetOutboundClaimsForProofToken(request, out securityKey);
					if (securityKey != null)
					{
						requestedProofKey = Convert.ToBase64String(securityKey.SymmetricKey);
					}
				}
				else
				{
					if (string.CompareOrdinal(request.RequestType, "ests/issue") == 0)
					{
						AuthenticationResult val2 = IssueEstsToken(request.AppliesTo, request.ApplicationContext);
						Guid guid = new Guid("6fb777bd-5db3-4e81-ad55-06708dc49e1f");
						RequestApplicationSecurityTokenResponse val3 = null;
						return SPKillSwitch.IsActivated(guid, "05/31/2017", "SPPOP_ESTSTokenCacheFeature") ? new RequestApplicationSecurityTokenResponse(val2.AccessToken, val2.ExpiresOn.DateTime, val2.ExpiresOn.DateTime) : new RequestApplicationSecurityTokenResponse(val2.AccessToken, val2.ExpiresOn.UtcDateTime, val2.ExpiresOn.UtcDateTime);
					}
					if (string.CompareOrdinal(request.RequestType, "assertion/issue") == 0)
					{
						timeSpan = configuration.AuthenticatorTokenLifetime;
						enumerable = GetOutboundClaimsForAssertionToken(text, Guid.NewGuid().ToString());
					}
					else
					{
						if (string.CompareOrdinal(request.RequestType, "crosstenant/issue") != 0)
						{
							throw new InvalidOperationException("Invalid request type.");
						}
						timeSpan = configuration.AccessTokenLifetime;
						enumerable = GetOutboundClaimsForCrossTenantToken(text, request.HomeRealm, request.TargetRealm);
					}
				}
				DateTime utcNow = DateTime.UtcNow;
				DateTime dateTime = utcNow + timeSpan;
				string text2 = text;
				string appliesTo = request.AppliesTo;
				SigningCredentials signingCredentials = (SigningCredentials)(object)configuration.SigningCredentials;
				JsonWebSecurityToken val4 = new JsonWebSecurityToken(text2, appliesTo, utcNow, dateTime, enumerable, signingCredentials);
				string text3 = configuration.TokenHandler.WriteTokenAsString((SecurityToken)(object)val4);
				RequestApplicationSecurityTokenResponse val5 = new RequestApplicationSecurityTokenResponse(text3, utcNow, dateTime);
				val5.RequestedProofKey = requestedProofKey;
				ULS.PerfmonIncrement((PCIDBase)(object)PCID.OAuth2TokenIssueCount, 1L);
				ULS.PerfmonSet((PCIDBase)(object)PCID.OAuth2TokenIssueLatency, (long)val.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
				return val5;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.PerfmonIncrement((PCIDBase)(object)PCID.OAuth2TokenIssueErrors, 1L);
			if (!(ex is ThreadAbortException))
			{
				ULS.SendExceptionTag(1050381u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
			}
			throw;
		}
	}

	private AuthenticationResult IssueEstsToken(string estsEndpoint, string resource)
	{
		//IL_01b7: Expected O, but got Unknown
		//IL_02b4: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(estsEndpoint))
		{
			throw new ArgumentNullException("estsEndpoint");
		}
		if (string.IsNullOrEmpty(resource))
		{
			throw new ArgumentNullException("resource");
		}
		AuthenticationContext val = new AuthenticationContext(estsEndpoint);
		string text = "00000003-0000-0ff1-ce00-000000000000";
		ULS.SendTraceTag(19273037u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SharePoint Client ID {0}.", new object[1] { text });
		X509Certificate2 signingCertificate = ((SPTrustedProviderBase)SPSecurityTokenServiceManager.LocalOrThrow.LocalLoginProviderOrThrow).SigningCertificate;
		if (signingCertificate == null)
		{
			throw new InvalidOperationException("STS Signing Cert");
		}
		ULS.SendTraceTag(19273038u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Selected cert Thumbprint: {0}, Friendly Name {1}.", new object[2] { signingCertificate.Thumbprint, signingCertificate.FriendlyName });
		ClientAssertionCertificate val2 = new ClientAssertionCertificate(text, signingCertificate);
		if (val2 == null)
		{
			ULS.SendTraceTag(19273039u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "ClientAssertionCertificate is Null.");
			throw new ArgumentNullException("ClientAssertionCertificate");
		}
		AuthenticationResult val3 = null;
		if (!SPKillSwitch.IsActivated(EvoTokenRetryKillSwitch, "09/13/2016", "SPPOP_EvoTokenRetry"))
		{
			Guid guid = (val.CorrelationId = new Guid(ULS.CorrelationGet().ToString("D")));
			ULS.SendTraceTag(24925784u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Current correlation Id '{0}'.", new object[1] { guid.ToString() });
			int num = 0;
			while (true)
			{
				try
				{
					ULS.SendTraceTag(24925785u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Acquire ESTS Token for resource {0}.", new object[1] { resource });
					val3 = val.AcquireToken(resource, val2);
					if (val3 == null)
					{
						string text2 = "ESTS did not return result of token acquisition.";
						ULS.SendTraceTag(24925786u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "{0}", new object[1] { text2 });
						throw new SPException(text2);
					}
				}
				catch (AdalServiceException ex)
				{
					AdalServiceException ex2 = ex;
					num++;
					ULS.SendTraceTag(24925787u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "Retry Count: '{0}' Exception {1}.", new object[2]
					{
						num,
						((object)ex2).ToString()
					});
					if (num > EvoTokenRetryCount)
					{
						ULS.SendTraceTag(24925788u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "Retry Count exceeded than threshold.");
						throw;
					}
					continue;
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(24925789u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "Exception {0}.", new object[1] { ex3.ToString() });
					throw;
				}
				break;
			}
		}
		else
		{
			try
			{
				ULS.SendTraceTag(19273040u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Acquire ESTS Token for resource {0}.", new object[1] { resource });
				val3 = val.AcquireToken(resource, val2);
				if (val3 == null)
				{
					string text3 = "ESTS did not return result of token acquisition.";
					ULS.SendTraceTag(19273041u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "{0}", new object[1] { text3 });
					throw new SPException(text3);
				}
			}
			catch (AdalServiceException ex4)
			{
				AdalServiceException ex5 = ex4;
				ULS.SendTraceTag(19273042u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "Exception {0}.", new object[1] { ((object)ex5).ToString() });
				throw;
			}
			catch (Exception ex6)
			{
				ULS.SendTraceTag(19273043u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "Exception {0}.", new object[1] { ex6.ToString() });
				throw;
			}
		}
		return val3;
	}

	private IEnumerable<JsonWebTokenClaim> GetOutboundClaimsForApplicationToken(string nameIdentifier)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		return (IEnumerable<JsonWebTokenClaim>)(object)new JsonWebTokenClaim[1]
		{
			new JsonWebTokenClaim("nameid", nameIdentifier)
		};
	}

	private IEnumerable<JsonWebTokenClaim> GetOutboundClaimsForCrossTenantToken(string nameIdentifier, string homeRealm, string targetRealm)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		string text = nameIdentifier.Split('@')[0];
		string text2 = $"https://sharepoint.com/{homeRealm}/";
		return (IEnumerable<JsonWebTokenClaim>)(object)new JsonWebTokenClaim[3]
		{
			new JsonWebTokenClaim("appid", text),
			new JsonWebTokenClaim("tid", targetRealm),
			new JsonWebTokenClaim("idp", text2)
		};
	}

	private IEnumerable<JsonWebTokenClaim> GetOutboundClaimsForDelegationToken(string nameIdentifier)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		return (IEnumerable<JsonWebTokenClaim>)(object)new JsonWebTokenClaim[2]
		{
			new JsonWebTokenClaim("nameid", nameIdentifier),
			TrustedForDelegationClaim
		};
	}

	private IEnumerable<JsonWebTokenClaim> GetOutboundClaimsForAuthenticatorToken()
	{
		return EmptyClaims;
	}

	private IEnumerable<JsonWebTokenClaim> GetOutboundClaimsForAssertionToken(string subject, string jwtId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		return (IEnumerable<JsonWebTokenClaim>)(object)new JsonWebTokenClaim[2]
		{
			new JsonWebTokenClaim("sub", subject),
			new JsonWebTokenClaim("jti", jwtId)
		};
	}

	private IEnumerable<JsonWebTokenClaim> GetOutboundClaimsForLoopbackToken(RequestApplicationSecurityToken request)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		JsonWebSecurityToken onBehalfOf = request.OnBehalfOf;
		if (onBehalfOf == null)
		{
			throw new InvalidOperationException("Required OnBehalfOf parameter not specified.");
		}
		List<JsonWebTokenClaim> list = new List<JsonWebTokenClaim>(onBehalfOf.Claims);
		list.Add(new JsonWebTokenClaim("isloopback", true.ToString()));
		if (request.ApplicationContext != null)
		{
			list.Add(new JsonWebTokenClaim("appctx", request.ApplicationContext));
		}
		return list;
	}

	private IEnumerable<JsonWebTokenClaim> GetOutboundClaimsForProofToken(RequestApplicationSecurityToken request, out SPSymmetricKeyClaim securityKey)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		List<JsonWebTokenClaim> list = new List<JsonWebTokenClaim>();
		SPSymmetricKeyClaimHandler sPSymmetricKeyClaimHandler = new SPSymmetricKeyClaimHandler(configuration.EncryptingCredentials);
		securityKey = sPSymmetricKeyClaimHandler.GenerateSymmetricKey();
		Claim val = securityKey.CreateClaim();
		list.Add(new JsonWebTokenClaim(val.ClaimType, val.Value));
		list.Add(new JsonWebTokenClaim("isuser", "true"));
		return list;
	}

	private IEnumerable<JsonWebTokenClaim> GetOutboundClaimsForImpersonationToken(RequestApplicationSecurityToken request)
	{
		JsonWebSecurityToken onBehalfOf = request.OnBehalfOf;
		if (onBehalfOf == null)
		{
			throw new InvalidOperationException("Required OnBehalfOf parameter not specified.");
		}
		return new List<JsonWebTokenClaim>(onBehalfOf.Claims);
	}

	private IEnumerable<JsonWebTokenClaim> GetOutboundClaimsForAppPlusUserWopiToken(RequestApplicationSecurityToken request, bool shortLived, bool isAppOnly)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		JsonWebSecurityToken onBehalfOf = request.OnBehalfOf;
		if (onBehalfOf == null)
		{
			throw new InvalidOperationException("Required OnBehalfOf parameter not specified.");
		}
		List<JsonWebTokenClaim> list = new List<JsonWebTokenClaim>(onBehalfOf.Claims);
		if (!SPKillSwitch.IsActivated(SPWOPIHost.WopiTokenCreationForConsolidationFeature, "04/19/2016", "WopiTokenCreationConsolidationFeature"))
		{
			if (shortLived)
			{
				list.Add(new JsonWebTokenClaim(SPServerToServerProtocolConstants.WopiTokenTypeClaimType, ((object)(WopiTokenType)2).ToString()));
			}
			else if (isAppOnly)
			{
				list.Add(new JsonWebTokenClaim(SPServerToServerProtocolConstants.WopiTokenTypeClaimType, ((object)(WopiTokenType)3).ToString()));
			}
			else
			{
				list.Add(new JsonWebTokenClaim(SPServerToServerProtocolConstants.WopiTokenTypeClaimType, ((object)(WopiTokenType)1).ToString()));
			}
		}
		else if (shortLived)
		{
			list.Add(new JsonWebTokenClaim(SPServerToServerProtocolConstants.PreAuthTokenClaimType, true.ToString()));
		}
		else
		{
			list.Add(new JsonWebTokenClaim(SPServerToServerProtocolConstants.AppPlusUserWopiTokenClaimType, true.ToString()));
		}
		if (request.ApplicationContext != null)
		{
			list.Add(new JsonWebTokenClaim("appctx", request.ApplicationContext));
		}
		return list;
	}
}
