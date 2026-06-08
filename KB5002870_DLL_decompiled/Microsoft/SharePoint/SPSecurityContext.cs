using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Claims;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Security;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.IdentityModel;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Protocols.WSTrust;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.WindowsTokenService;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint;

[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPSecurityContext
{
	private const string CachedTokenKey = "WFE_CachedToken";

	private const string IsWindowsTokenCachedKey = "WFE_WindowsTokenCachedKey";

	private static Guid GenevaLogForSTSSwitch = new Guid("A278B0D3-0DAF-4086-8D5C-6AEE1242F962");

	private static readonly bool s_IsEvalMode = SPServer.LocalServerRole == SPServerRole.SingleServer;

	private static RSA s_RsaUseKeyAlgorithm;

	private static object s_RsaInitLock = new object();

	private static WSTrustChannelFactory s_StsChannelFactory;

	private static readonly object s_StsChannelFactoryLockObject = new object();

	private static WSTrustChannelFactory s_StsAsymmetricChannelFactory;

	private static readonly object s_StsAsymmetricChannelFactoryLockObject = new object();

	private static SecurityToken s_ProcessToken;

	private static object s_ProcessTokenSyncObject = new object();

	private static SPSecurityTokenCache s_ServiceSecurityTokenCache;

	private static readonly object s_ServiceSecurityTokenCacheLockObject = new object();

	private static bool s_ClaimsToWindowsTokenServiceEnabled;

	private static bool s_ClaimsToWindowsTokenServiceSatusChecked;

	[ThreadStatic]
	private static bool s_ContextCacheHandleInProgress;

	private static bool ClaimsToWindowsTokenServiceEnabled
	{
		get
		{
			bool result = true;
			if (s_ClaimsToWindowsTokenServiceSatusChecked)
			{
				result = s_ClaimsToWindowsTokenServiceEnabled;
			}
			return result;
		}
		set
		{
			bool flag = s_ClaimsToWindowsTokenServiceSatusChecked;
			bool flag2 = s_ClaimsToWindowsTokenServiceEnabled;
			s_ClaimsToWindowsTokenServiceSatusChecked = true;
			s_ClaimsToWindowsTokenServiceEnabled = value;
			if (!value && (!flag || flag2))
			{
				ULS.SendTraceTag(1591139u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Claims to Windows Service is not started. Do not start unless truly needed.");
			}
		}
	}

	private static SPSecurityTokenCache ServiceSecurityTokenCache
	{
		get
		{
			if (s_ServiceSecurityTokenCache == null)
			{
				lock (s_ServiceSecurityTokenCacheLockObject)
				{
					if (s_ServiceSecurityTokenCache == null)
					{
						SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
						SPSecurityTokenCache sPSecurityTokenCache = new SPSecurityTokenCache("Service", localOrThrow.MaxServiceTokenCacheItems, localOrThrow.MaxServiceTokenOptimisticCacheItems, localOrThrow.ServiceTokenCacheExpirationWindow, SPSecurityTokenCacheOptions.EnableHttpContextCache);
						Thread.MemoryBarrier();
						s_ServiceSecurityTokenCache = sPSecurityTokenCache;
					}
				}
			}
			return s_ServiceSecurityTokenCache;
		}
	}

	public static bool IsWindowsIdentityAvailable
	{
		get
		{
			bool result = false;
			IIdentity identity = Thread.CurrentPrincipal.Identity;
			IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
			if (val == null || !((IIdentity)val).IsAuthenticated)
			{
				return false;
			}
			foreach (Claim claim in val.Claims)
			{
				if (SPClaimTypes.Equals(SPClaimTypes.IdentityProvider, claim.ClaimType))
				{
					result = SPClaim.EqualClaimValues(claim.Value, SPIdentityProviderTypes.Windows);
					break;
				}
			}
			return result;
		}
	}

	private static SecurityToken SecurityTokenFromContext()
	{
		SecurityToken result = null;
		if (SPSecurity.ImpersonatingSelf)
		{
			return null;
		}
		IClaimsIdentity claimsIdentityFromContext = GetClaimsIdentityFromContext();
		if (claimsIdentityFromContext != null)
		{
			result = claimsIdentityFromContext.BootstrapToken;
		}
		return result;
	}

	private static WSTrustChannel GetTrustChannel()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		WSTrustChannel val = null;
		if (ShouldRefreshChannelFactory(s_StsChannelFactory))
		{
			lock (s_StsChannelFactoryLockObject)
			{
				if (ShouldRefreshChannelFactory(s_StsChannelFactory))
				{
					WSTrustChannelFactory val2 = new WSTrustChannelFactory(SPSecurityTokenServiceApplication.Binding, SPSecurityTokenServiceApplication.EndpointAddress);
					val2.TrustVersion = TrustVersion.WSTrust13;
					val2.SecurityTokenHandlerCollectionManager[""].AddOrReplace((SecurityTokenHandler)new JsonWebSecurityTokenHandler());
					ULS.SendTraceTag(832277u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "SPSecurityContext: Added JsonWebSecurityTokenHandler to trust channel factory");
					val2.SecurityTokenHandlerCollectionManager[""].AddOrReplace((SecurityTokenHandler)(object)new SPIdentityProofTokenHandler());
					ULS.SendTraceTag(3536854u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "SPSecurityContext: Added SPIdentityAndProofTokenHandler to trust channel factory");
					val2.WSTrustRequestSerializer = (WSTrustRequestSerializer)(object)new SPTrust13RequestSerializer();
					ULS.SendTraceTag(832278u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "SPSecurityContext: Replaced WSTrustRequestSerializer with SPTrust13RequestSerializer");
					if (SPSecurityTokenServiceBehavior.AttacheBhaviour())
					{
						SPSecurityTokenServiceBehavior.Attach((ChannelFactory)(object)val2);
						ULS.SendTraceTag(1050079u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Medium, "SPSecurityContext: The SecurityTokenServiceBehavior is attached to the TrustChannel.");
					}
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenIncludeNewSecurityTokenServiceHeader))
					{
						SPSecurityTokenServiceBehaviorV2.Attach((ChannelFactory)(object)val2);
						ULS.SendTraceTag(25031360u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Medium, "SPSecurityContext: The SPSecurityTokenServiceBehaviorV2 is attached to the TrustChannel.");
					}
					s_StsChannelFactory = val2;
				}
			}
		}
		IWSTrustChannelContract obj = ((ChannelFactory<IWSTrustChannelContract>)(object)s_StsChannelFactory).CreateChannel();
		return (WSTrustChannel)(object)((obj is WSTrustChannel) ? obj : null);
	}

	private static WSTrustChannel GetAsymmetricTrustChannel()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		WSTrustChannel val = null;
		if (ShouldRefreshChannelFactory(s_StsAsymmetricChannelFactory))
		{
			lock (s_StsAsymmetricChannelFactoryLockObject)
			{
				if (ShouldRefreshChannelFactory(s_StsAsymmetricChannelFactory))
				{
					WSTrustChannelFactory val2 = new WSTrustChannelFactory(SPSecurityTokenServiceApplication.ActAsBinding, SPSecurityTokenServiceApplication.ActAsEndpointAddress);
					RSA rsaUseKeyAlgorithm = GetRsaUseKeyAlgorithm();
					RsaSecurityToken rsaSecurityToken = new RsaSecurityToken(rsaUseKeyAlgorithm);
					SPRsaFederatedClientCredentials sPRsaFederatedClientCredentials = new SPRsaFederatedClientCredentials(rsaSecurityToken);
					((ChannelFactory)(object)val2).Endpoint.Behaviors.Remove(typeof(ClientCredentials));
					((ChannelFactory)(object)val2).Endpoint.Behaviors.Add((IEndpointBehavior)(object)sPRsaFederatedClientCredentials);
					if (((ClientCredentials)(object)sPRsaFederatedClientCredentials).ClientCertificate != null && ((ClientCredentials)(object)sPRsaFederatedClientCredentials).ClientCertificate.Certificate != null)
					{
						List<SecurityToken> list = new List<SecurityToken>();
						list.Add(new X509SecurityToken(((ClientCredentials)(object)sPRsaFederatedClientCredentials).ClientCertificate.Certificate));
						val2.SecurityTokenResolver = SecurityTokenResolver.CreateDefaultSecurityTokenResolver(list.AsReadOnly(), canMatchLocalId: false);
					}
					val2.WSTrustRequestSerializer = (WSTrustRequestSerializer)(object)new SPTrust13RequestSerializer();
					ULS.SendTraceTag(18944994u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "SPSecurityContext: Replaced WSTrustRequestSerializer with SPTrust13RequestSerializer");
					if (SPSecurityTokenServiceBehavior.AttacheBhaviour())
					{
						SPSecurityTokenServiceBehavior.Attach((ChannelFactory)(object)val2);
						ULS.SendTraceTag(1050080u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Medium, "SPSecurityContext: The SecurityTokenServiceBehavior is attached to the AsymmetricTrustChannel.");
					}
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenIncludeNewSecurityTokenServiceHeader))
					{
						SPSecurityTokenServiceBehaviorV2.Attach((ChannelFactory)(object)val2);
						ULS.SendTraceTag(25031361u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Medium, "SPSecurityContext: The SPSecurityTokenServiceBehaviorV2 is attached to the AsymmetricTrustChannel.");
					}
					s_StsAsymmetricChannelFactory = val2;
				}
			}
		}
		IWSTrustChannelContract obj = ((ChannelFactory<IWSTrustChannelContract>)(object)s_StsAsymmetricChannelFactory).CreateChannel();
		return (WSTrustChannel)(object)((obj is WSTrustChannel) ? obj : null);
	}

	private static bool ShouldRefreshChannelFactory(WSTrustChannelFactory channelFactory)
	{
		bool flag = false;
		if (channelFactory == null)
		{
			flag = true;
		}
		else if (CommunicationState.Closed == ((CommunicationObject)(object)channelFactory).State || CommunicationState.Faulted == ((CommunicationObject)(object)channelFactory).State)
		{
			flag = true;
		}
		else if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenIncludeNewSecurityTokenServiceHeader))
		{
			try
			{
				flag = SPSecurityTokenServiceBehaviorV2.HasBehaviour((ChannelFactory)(object)channelFactory);
				if (flag)
				{
					ULS.SendTraceTag(25031362u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Medium, "The AuthZenSendDeveloperDashboardStateToSts is not enabled so we need to refresh the channel factory to return to the old behaviour.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25031363u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Monitorable, "Failed to check the channelFactory for header state. Defaulting to false. Exception: '{0}'.", ex);
				flag = false;
			}
		}
		return flag;
	}

	private static SecurityToken SecurityTokenForContext(Uri context, bool bearerToken, SecurityToken onBehalfOf, SecurityToken actAs, SecurityToken delegateTo, SPRequestSecurityTokenProperties properties = null)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected O, but got Unknown
		SecurityToken result = null;
		SPRequestSecurityToken sPRequestSecurityToken = new SPRequestSecurityToken(SPSecurityTokenServiceApplication.RequestTypeIssue);
		((WSTrustMessage)sPRequestSecurityToken).AppliesTo = new EndpointAddress(context);
		if (bearerToken)
		{
			ULS.SendTraceTag(24474772u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Requesting bearer token.");
			((WSTrustMessage)sPRequestSecurityToken).KeyType = "http://docs.oasis-open.org/ws-sx/ws-trust/200512/Bearer";
		}
		else
		{
			ULS.SendTraceTag(24474773u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Requesting non-bearer token.");
			((WSTrustMessage)sPRequestSecurityToken).KeyType = "http://docs.oasis-open.org/ws-sx/ws-trust/200512/PublicKey";
			RSA rsaUseKeyAlgorithm = GetRsaUseKeyAlgorithm();
			SecurityKeyIdentifier securityKeyIdentifier = new SecurityKeyIdentifier(new RsaKeyIdentifierClause(rsaUseKeyAlgorithm));
			RsaSecurityToken rsaSecurityToken = new RsaSecurityToken(rsaUseKeyAlgorithm);
			((WSTrustMessage)sPRequestSecurityToken).UseKey = new UseKey(securityKeyIdentifier, (SecurityToken)rsaSecurityToken);
		}
		if (onBehalfOf != null)
		{
			ULS.SendTraceTag(24474774u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Including on behalf of element.");
			((RequestSecurityToken)sPRequestSecurityToken).OnBehalfOf = new SecurityTokenElement(onBehalfOf);
		}
		if (actAs != null)
		{
			ULS.SendTraceTag(24474775u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Including act as element.");
			((RequestSecurityToken)sPRequestSecurityToken).ActAs = new SecurityTokenElement(actAs);
		}
		if (delegateTo != null)
		{
			ULS.SendTraceTag(24474776u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Including delegate to element.");
			((RequestSecurityToken)sPRequestSecurityToken).DelegateTo = new SecurityTokenElement(delegateTo);
		}
		RequestSecurityToken val = null;
		if (properties != null && (val = (RequestSecurityToken)(object)sPRequestSecurityToken) != null)
		{
			ULS.SendTraceTag(24749198u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Including SPRequestSecurityTokenProperties in token request.");
			properties.CopyTo(((OpenObject)val).Properties);
		}
		WSTrustChannel val2 = null;
		try
		{
			if ("http://docs.oasis-open.org/ws-sx/ws-trust/200512/PublicKey" == ((WSTrustMessage)sPRequestSecurityToken).KeyType)
			{
				ULS.SendTraceTag(24474781u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Using asymetic trust channel.");
				val2 = GetAsymmetricTrustChannel();
			}
			else
			{
				ULS.SendTraceTag(24474782u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Using symetic trust channel.");
				val2 = GetTrustChannel();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718841654u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.High, "SPSecurityContext: Get trust client failed with exception. Exception: '{0}'.", ex.ToString());
			ULSEvent.eventSharedServices_Claim_CantEstablishEndPointForContext.Send(ex.Message);
			throw;
		}
		try
		{
			result = val2.Issue((RequestSecurityToken)(object)sPRequestSecurityToken);
			val2.Close();
		}
		catch (ThreadAbortException)
		{
		}
		catch (TimeoutException ex3)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Security token service request timed out. CorrelationID : '{0}', Exception: '{1}'.", new object[2]
			{
				ULS.CorrelationGetVisibleID(),
				ex3.ToString()
			});
			ULS.SendMappedEventTag(6140577u, ULSEvent.eventAuthentication_SecurityTokenServiceTimedOut, text);
			throw;
		}
		catch (Exception ex4)
		{
			if (SPSecurityTokenServiceFailureUtilities.IsTokenIssuanceFailureExceptionInNameSpace(ex4, "http://schemas.microsoft.com/sharepoint/2014/06/signin/failure"))
			{
				string output = string.Format(CultureInfo.InvariantCulture, "SPSecurityContext: Request for security token failed with sign-in exception. Exception: '{0}'.", new object[1] { ex4.ToString() });
				ULS.SendTraceTag(21783010u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Medium, output);
			}
			else
			{
				string output2 = string.Format(CultureInfo.InvariantCulture, "SPSecurityContext: Request for security token failed with exception. Exception: '{0}'.", new object[1] { ex4.ToString() });
				ULS.SendTraceTag(21783040u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.High, output2);
				ULSEvent.eventSharedServices_Claim_CantIssueSecurityToken.Send(ex4.Message);
			}
			throw;
		}
		finally
		{
			if (val2.State != CommunicationState.Closed)
			{
				val2.Abort();
			}
		}
		return result;
	}

	internal static IClaimsIdentity GetClaimsIdentityFromContext()
	{
		IClaimsIdentity result = null;
		IPrincipal currentPrincipal = Thread.CurrentPrincipal;
		IClaimsPrincipal val = (IClaimsPrincipal)((currentPrincipal is IClaimsPrincipal) ? currentPrincipal : null);
		if (val == null)
		{
			IIdentity obj = ((Thread.CurrentPrincipal != null) ? Thread.CurrentPrincipal.Identity : null);
			IClaimsIdentity val2 = (IClaimsIdentity)((obj is IClaimsIdentity) ? obj : null);
			if (val2 != null)
			{
				result = val2;
			}
		}
		else if (0 >= val.Identities.Count)
		{
			ULS.SendTraceTag(1652109937u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "SPSecurityContext: Identity missing.");
		}
		else if (1 < val.Identities.Count)
		{
			ULS.SendTraceTag(1652109938u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "SPSecurityContext: Too many identities.");
			result = val.Identities[0];
		}
		else
		{
			result = val.Identities[0];
		}
		return result;
	}

	private static string FormatFormsUserNameSecurityTokenID(string membershipProviderName, string roleProviderName, SPFormsAuthenticationOption options)
	{
		bool flag = !string.IsNullOrEmpty(roleProviderName);
		if (string.IsNullOrEmpty(membershipProviderName))
		{
			ULS.SendTraceTag(24749199u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The membershipProviderName is null so throwing.");
			throw new ArgumentNullException("membershipProviderName");
		}
		if (membershipProviderName.Contains(":"))
		{
			ULS.SendTraceTag(24749200u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The membershipProviderName value is invalid so throwing.");
			throw new ArgumentException(null, membershipProviderName);
		}
		if (flag && roleProviderName.Contains(":"))
		{
			ULS.SendTraceTag(24749201u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The roleProviderName value is invalid so throwing.");
			throw new ArgumentException(null, "roleProviderName");
		}
		string text = null;
		string text2 = null;
		bool flag2 = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenUseOptionInFormsToken);
		if (!flag)
		{
			roleProviderName = "";
		}
		text2 = ((!flag2) ? options.HasFlag(SPFormsAuthenticationOption.PersistentSignInRequest).ToString() : Convert.ToString((int)options));
		return $"{membershipProviderName}:{roleProviderName}:{text2}";
	}

	internal static UserNameSecurityToken CreateFormsUserNameSecurityToken(string membershipProviderName, string roleProviderName, string username, string password, SPFormsAuthenticationOption options)
	{
		if (string.IsNullOrEmpty(membershipProviderName))
		{
			ULS.SendTraceTag(24749202u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The membershipProviderName is null or empty so throwing.");
			throw new ArgumentNullException("membershipProviderName");
		}
		if (string.IsNullOrEmpty(username))
		{
			ULS.SendTraceTag(24749203u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The username is null or empty so throwing.");
			throw new ArgumentNullException("username");
		}
		if (password == null)
		{
			ULS.SendTraceTag(24749204u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The password is null so throwing.");
			throw new ArgumentNullException("password");
		}
		return new UserNameSecurityToken(username, password, FormatFormsUserNameSecurityTokenID(membershipProviderName, roleProviderName, options));
	}

	private static RSA GetRsaUseKeyAlgorithm()
	{
		if (s_RsaUseKeyAlgorithm == null)
		{
			lock (s_RsaInitLock)
			{
				if (s_RsaUseKeyAlgorithm == null)
				{
					try
					{
						using (SecurityContext.RevertToSelf())
						{
							CspParameters cspParameters = new CspParameters();
							cspParameters.Flags = CspProviderFlags.UseMachineKeyStore | CspProviderFlags.NoPrompt;
							cspParameters.KeyContainerName = "CLR{" + Guid.NewGuid().ToString().ToUpperInvariant() + "}";
							s_RsaUseKeyAlgorithm = new RSACryptoServiceProvider(cspParameters);
						}
					}
					catch
					{
						throw;
					}
				}
			}
		}
		return s_RsaUseKeyAlgorithm;
	}

	internal static Uri GetSafeAppliesToFromHttpContext()
	{
		Uri uri = null;
		Uri webApplicationUriForHttpContext = SPClaimProviderManager.GetWebApplicationUriForHttpContext();
		if (null == webApplicationUriForHttpContext)
		{
			throw new InvalidOperationException();
		}
		Uri url = HttpContext.Current.Request.Url;
		Uri uri2 = new Uri(url.GetLeftPart(UriPartial.Authority));
		if (!webApplicationUriForHttpContext.Equals(uri2))
		{
			Uri relativeUri = uri2.MakeRelativeUri(url);
			return new Uri(webApplicationUriForHttpContext, relativeUri);
		}
		return url;
	}

	internal static SecurityToken SecurityTokenForOnBehalfOfContext(Uri context, SecurityToken onBehalfOf)
	{
		ULS.SendTraceTag(24474783u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making on behalf of call.");
		return SecurityTokenForContext(context, bearerToken: true, onBehalfOf, null, null);
	}

	internal static SecurityToken SecurityTokenForNativeApplicationAuthentication(Uri context, SecurityToken onBehalfOf, SPFormsAuthenticationOption cookieOptions, SPAuthenticationSessionAttributes? sessionAttributes, bool canStoreTokenReference = false)
	{
		if (null == context)
		{
			ULS.SendTraceTag(24749205u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The context is null so throwing.");
			throw new ArgumentNullException("context");
		}
		if (onBehalfOf == null)
		{
			ULS.SendTraceTag(24749206u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The onBehalfOf is null so throwing.");
			throw new ArgumentNullException("onBehalfOf");
		}
		ULS.SendTraceTag(24474784u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making on native application call.");
		SPRequestSecurityTokenProperties sPRequestSecurityTokenProperties = new SPRequestSecurityTokenProperties();
		sPRequestSecurityTokenProperties.CanStoreTokenReference = canStoreTokenReference;
		sPRequestSecurityTokenProperties.FormsAuthenticationOptions = (int)cookieOptions;
		sPRequestSecurityTokenProperties.IsOAuthRequest = true;
		if (sessionAttributes.HasValue)
		{
			sPRequestSecurityTokenProperties.SessionAttributes = (long)sessionAttributes.Value;
		}
		return SecurityTokenForContext(context, bearerToken: true, onBehalfOf, null, null, sPRequestSecurityTokenProperties);
	}

	internal static SecurityToken SecurityTokenForApplicationAuthentication(Uri context, SecurityToken onBehalfOf, bool canStoreTokenReference = false)
	{
		if (null == context)
		{
			ULS.SendTraceTag(24749207u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The context is null so throwing.");
			throw new ArgumentNullException("context");
		}
		if (onBehalfOf == null)
		{
			ULS.SendTraceTag(24749208u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The onBehalfOf is null so throwing.");
			throw new ArgumentNullException("onBehalfOf");
		}
		ULS.SendTraceTag(24474785u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making on application call.");
		SPRequestSecurityTokenProperties sPRequestSecurityTokenProperties = new SPRequestSecurityTokenProperties();
		sPRequestSecurityTokenProperties.CanStoreTokenReference = canStoreTokenReference;
		sPRequestSecurityTokenProperties.IsOAuthRequest = true;
		return SecurityTokenForContext(context, bearerToken: true, onBehalfOf, null, null, sPRequestSecurityTokenProperties);
	}

	internal static SecurityToken SecurityTokenForAnonymousGuestUser(Uri context, SecurityToken onBehalfOf, string sharingSessionId)
	{
		if (null == context)
		{
			ULS.SendTraceTag(24749209u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The context is null so throwing.");
			throw new ArgumentNullException("context");
		}
		if (onBehalfOf == null)
		{
			ULS.SendTraceTag(24749210u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The onBehalfOf is null so throwing.");
			throw new ArgumentNullException("onBehalfOf");
		}
		ULS.SendTraceTag(24474786u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making anymous guest user call.");
		SPRequestSecurityTokenProperties sPRequestSecurityTokenProperties = new SPRequestSecurityTokenProperties();
		sPRequestSecurityTokenProperties.IsOAuthRequest = true;
		sPRequestSecurityTokenProperties.CanStoreTokenReference = true;
		sPRequestSecurityTokenProperties.FormsAuthenticationOptions = 0;
		if (SPGlobal.IsSPO)
		{
			sPRequestSecurityTokenProperties.SessionAttributes = 258L;
			sPRequestSecurityTokenProperties.SharingSessionId = sharingSessionId;
		}
		return SecurityTokenForContext(context, bearerToken: true, onBehalfOf, null, null, sPRequestSecurityTokenProperties);
	}

	public static SecurityToken SecurityTokenForProofTokenAuthentication(SecurityToken identityToken, SecurityToken proofToken)
	{
		return SecurityTokenForProofTokenAuthentication(identityToken, proofToken, null);
	}

	internal static SecurityToken SecurityTokenForProofTokenAuthentication(SecurityToken identityToken, SecurityToken proofToken, SPAuthenticationSessionAttributes? sessionAttributes)
	{
		if (identityToken == null)
		{
			ULS.SendTraceTag(24749211u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The identityToken is null so throwing.");
			throw new ArgumentNullException("identityToken");
		}
		if (proofToken == null)
		{
			ULS.SendTraceTag(24749212u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The proofToken is null so throwing.");
			throw new ArgumentNullException("proofToken");
		}
		ULS.SendTraceTag(24474816u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making proof token call.");
		Uri contextUri = SPAlternateUrl.ContextUri;
		SPRequestSecurityTokenProperties sPRequestSecurityTokenProperties = new SPRequestSecurityTokenProperties();
		sPRequestSecurityTokenProperties.CanStoreTokenReference = true;
		sPRequestSecurityTokenProperties.IsOAuthRequest = true;
		if (sessionAttributes.HasValue)
		{
			sPRequestSecurityTokenProperties.SessionAttributes = (long)sessionAttributes.Value;
		}
		return SecurityTokenForContext(contextUri, bearerToken: true, new SPIdentityProofToken(identityToken, proofToken), null, null, sPRequestSecurityTokenProperties);
	}

	internal static SPApplicationContextAccessToken SecurityTokenForApplicationContext(SPIdentityContext userIdentityContext, string applicationId, Uri applicationRealm, SPApplicationContextAccessTokenType applicationTokenType, SPApplicationDelegationConsentType consentValue)
	{
		if (userIdentityContext == null)
		{
			ULS.SendTraceTag(24749213u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The userIdentityContext is null so throwing.");
			throw new ArgumentNullException("userIdentityContext");
		}
		if (applicationId == null)
		{
			ULS.SendTraceTag(24749214u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The applicationId is null so throwing.");
			throw new ArgumentNullException("applicationId");
		}
		if (string.IsNullOrWhiteSpace(applicationId))
		{
			ULS.SendTraceTag(24749215u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The applicationId is empty so throwing.");
			throw new ArgumentException(null, "applicationId");
		}
		if (null == applicationRealm)
		{
			ULS.SendTraceTag(24749216u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The applicationRealm is null so throwing.");
			throw new ArgumentNullException("applicationRealm");
		}
		if (null == SPServiceContext.Current)
		{
			ULS.SendTraceTag(24749217u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The SPServiceContext is null so throwing.");
			throw new InvalidOperationException("This api has to run in a service context");
		}
		if (!SPSecurityTokenServiceManager.LocalOrThrow.AllowOAuthOverHttp && !Uri.UriSchemeHttps.Equals(applicationRealm.Scheme, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(24749218u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The SPServiceContext is null so throwing.");
			throw new SPException(SPResource.GetString("RequestRequiresSSL", applicationRealm.ToString()));
		}
		SPOAuthPerformanceCounterSet.MarketplaceOutgoingTokensHitCount.Increment();
		SPOAuthPerformanceCounterSet.MarketplaceOutgoingTokensRPS.Increment();
		using SPMonitoredScope sPMonitoredScope = new SPMonitoredScope("SecurityTokenForApplicationContext()", SPMonitoredScopeThreshold.Local.MarketplaceOutgoingAllOverheadThreshold);
		string realm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(SPServiceContext.Current);
		if (consentValue == SPApplicationDelegationConsentType.User)
		{
			ULS.SendTraceTag(18743714u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SecurityTokenForApplicationContext: Overriding User delegation request to use Admin delegation.");
			consentValue = SPApplicationDelegationConsentType.Administrator;
		}
		OAuth2EndpointIdentity oAuth2EndpointIdentity = OAuth2EndpointIdentity.Create(realm, applicationId, applicationRealm);
		SPApplicationContext applicationContext = new SPApplicationContext(SPServiceContext.Current, userIdentityContext, oAuth2EndpointIdentity);
		SPApplicationContextAccessToken result = SPApplicationContextAccessToken.IssueApplicationContextAccessToken(SPServiceContext.Current, new SPApplicationContextAccessTokenCreationParameters(userIdentityContext, oAuth2EndpointIdentity, applicationContext, applicationTokenType, consentValue));
		if (sPMonitoredScope.m_ExecutionTime.ElapsedTime > TimeSpan.FromMilliseconds(SPMonitoredScopeThreshold.Local.MarketplaceOutgoingThreshold))
		{
			SPOAuthPerformanceCounterSet.MarketplaceOutgoingTokensExceedingHitCount.Increment();
		}
		SPOAuthPerformanceCounterSet.MarketplaceOutgoingTokensAverageLatency.Increment((long)sPMonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
		return result;
	}

	internal static SecurityToken SecurityTokenForServiceContext(Uri contextUri)
	{
		SecurityToken serviceToken;
		using (new SPMonitoredScope("GetServiceSecurityToken"))
		{
			SPSecurityTokenCache serviceSecurityTokenCache = ServiceSecurityTokenCache;
			string text = null;
			SecurityToken userToken = SecurityTokenFromContext();
			if (userToken != null)
			{
				text = userToken.Id;
				if (serviceSecurityTokenCache.TryGetValue(text, out serviceToken))
				{
					return serviceToken;
				}
				SecurityContext.RunAsProcess(delegate
				{
					ULS.SendTraceTag(24474817u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making service context call in act as mode.");
					serviceToken = SecurityTokenForContext(contextUri, bearerToken: false, null, userToken, null);
				});
			}
			else
			{
				WindowsIdentity current = WindowsIdentity.GetCurrent();
				if (current != null)
				{
					IClaimsIdentity claimsIdentityFromContext = GetClaimsIdentityFromContext();
					if (claimsIdentityFromContext != null && !((IIdentity)claimsIdentityFromContext).IsAuthenticated && !SPSecurity.ImpersonatingSelf && ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAnonymousUsesSid) && !string.Equals(current.Name, SPSecurityTokenServiceManager.AnonymousUserName, StringComparison.OrdinalIgnoreCase)) || (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAnonymousUsesSid) && !object.Equals(current.User, SPSecurityTokenServiceManager.AnonymousSecurityIdentifier))))
					{
						string text2 = (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAnonymousUsesSid) ? current.User.ToString() : current.Name);
						ULS.SendTraceTag(17085911u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The request has been determined to be anonymous but the WindowsIdentity does not match the anonymous user. Id:'{0}'.", text2);
						throw new InvalidOperationException(SPResource.GetString("SecurityTokenRequestCannotBeCompleted"));
					}
					if (s_IsEvalMode)
					{
						CacheHandleIfNeeded(current);
					}
					SecurityIdentifier user = current.User;
					if (null != user)
					{
						text = user.ToString();
						if (serviceSecurityTokenCache.TryGetValue(text, out serviceToken))
						{
							return serviceToken;
						}
					}
				}
				SecurityToken processSecurityTokenForServiceContext = GetProcessSecurityTokenForServiceContext();
				ULS.SendTraceTag(24474818u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making service context call in delegate to.");
				serviceToken = SecurityTokenForContext(contextUri, bearerToken: false, null, null, processSecurityTokenForServiceContext);
			}
			if (text != null)
			{
				serviceSecurityTokenCache.Add(text, serviceToken);
			}
		}
		return serviceToken;
	}

	internal static SecurityToken SecurityTokenForLegacyLoginContext(Uri context)
	{
		SPRequestSecurityTokenProperties properties = null;
		ULS.SendTraceTag(24474819u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making legacy sign-in with context call.");
		return SecurityTokenForContext(context, bearerToken: true, null, null, null, properties);
	}

	private static void CacheHandleIfNeeded(WindowsIdentity windowsIdentity)
	{
		if (!s_ContextCacheHandleInProgress)
		{
			s_ContextCacheHandleInProgress = true;
			SPWindowsTokenCacheServiceProxy.CacheHandleIfNeeded(windowsIdentity);
			Thread.MemoryBarrier();
			s_ContextCacheHandleInProgress = false;
		}
	}

	internal static SecurityToken SecurityTokenForLegacyLogin()
	{
		SecurityToken securityToken = null;
		HttpContext httpContext = null;
		WindowsIdentity current = WindowsIdentity.GetCurrent();
		string name = current.Name;
		if ((httpContext = HttpContext.Current) == null)
		{
			if (OperationContext.Current == null)
			{
				CacheHandleIfNeeded(current);
			}
		}
		else if (httpContext.Request != null && (httpContext.Items["WFE_CachedToken" + name] == null || (securityToken = httpContext.Items["WFE_CachedToken" + name] as SecurityToken) == null))
		{
			Uri safeAppliesToFromHttpContext = GetSafeAppliesToFromHttpContext();
			ULS.SendTraceTag(24474820u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making legacy sign-in without context call.");
			securityToken = SecurityTokenForContext(safeAppliesToFromHttpContext, bearerToken: true, null, null, null);
			if (securityToken != null)
			{
				httpContext.Items["WFE_CachedToken" + name] = securityToken;
			}
			CacheHandleIfNeeded(current);
		}
		return securityToken;
	}

	internal static SecurityToken SecurityToken()
	{
		SecurityToken securityToken = SecurityTokenFromContext();
		if (securityToken == null)
		{
			securityToken = SecurityTokenForLegacyLogin();
		}
		return securityToken;
	}

	internal static SecurityToken GetSecurityToken(GenericXmlSecurityToken token)
	{
		if (token == null)
		{
			ULS.SendTraceTag(24749219u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The token is null so throwing.");
			throw new ArgumentNullException("token");
		}
		SecurityToken securityToken = null;
		SecurityTokenHandlerCollection val = SecurityTokenHandlerCollection.CreateDefaultSecurityTokenHandlerCollection();
		using XmlNodeReader xmlNodeReader = new XmlNodeReader(token.TokenXml);
		return val.ReadToken((XmlReader)xmlNodeReader);
	}

	internal static SecurityToken GetProcessSecurityTokenForServiceContext()
	{
		if (!IsValidSecurityToken(s_ProcessToken))
		{
			using (new SPMonitoredScope("GetProcessSecurityTokenForServiceContext"))
			{
				lock (s_ProcessTokenSyncObject)
				{
					if (!IsValidSecurityToken(s_ProcessToken))
					{
						Uri contextUri = new Uri("urn:schemas-microsoft-com:sharepoint:service");
						SecurityContext.RunAsProcess(delegate
						{
							ULS.SendTraceTag(24474821u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making service context call for process.");
							s_ProcessToken = SecurityTokenForContext(contextUri, bearerToken: false, null, null, null);
						});
					}
					else
					{
						ULS.SendTraceTag(24749248u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Using cached token for process identity in service context call.");
					}
				}
			}
		}
		else
		{
			ULS.SendTraceTag(24749249u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Using cached token for process identity in service context call.");
		}
		return s_ProcessToken;
	}

	private static bool IsValidSecurityToken(SecurityToken token)
	{
		if (token == null)
		{
			return false;
		}
		SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
		long num = token.ValidTo.Ticks - DateTime.UtcNow.Ticks;
		if (num < localOrThrow.ServiceTokenCacheExpirationWindow.Ticks)
		{
			return false;
		}
		return true;
	}

	internal static IClaimsIdentity GetClaimsIdentityFromSecurityToken(SecurityToken securityToken)
	{
		IClaimsIdentity claimsIdentity = null;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			SecurityTokenHandlerCollection tokenHandlerCollection = null;
			SecurityTokenHandlerCollectionManager collectionManager = SecurityTokenHandlerCollectionManager.CreateDefaultSecurityTokenHandlerCollectionManager();
			SPSecurityTokenServiceManager.ConfigureTokenHandlerCollection(SPSecurityTokenServiceManager.Local, collectionManager, "", out tokenHandlerCollection);
			if (securityToken is GenericXmlSecurityToken genericXmlSecurityToken)
			{
				using XmlNodeReader xmlNodeReader = new XmlNodeReader(genericXmlSecurityToken.TokenXml);
				securityToken = tokenHandlerCollection.ReadToken((XmlReader)xmlNodeReader);
			}
			claimsIdentity = tokenHandlerCollection.ValidateToken(securityToken)[0];
		});
		return claimsIdentity;
	}

	public static WindowsIdentity GetWindowsIdentity()
	{
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (val == null || !((IIdentity)val).IsAuthenticated)
		{
			ULS.SendTraceTag(24749250u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The identity is null or unauthenticated so throwing.");
			throw new InvalidOperationException();
		}
		string text = null;
		string text2 = null;
		string value = null;
		string claimValueOne = null;
		string text3 = null;
		foreach (Claim claim in val.Claims)
		{
			if (SPClaimTypes.Equals(ClaimTypes.Upn, claim.ClaimType))
			{
				text = claim.Value;
			}
			else if (SPClaimTypes.Equals(SPClaimTypes.UserLogonName, claim.ClaimType))
			{
				text2 = claim.Value;
			}
			else if (SPClaimTypes.Equals(SPClaimTypes.UserIdentifier, claim.ClaimType))
			{
				value = claim.Value;
			}
			else if (SPClaimTypes.Equals(SPClaimTypes.IdentityProvider, claim.ClaimType))
			{
				claimValueOne = claim.Value;
			}
			else if (SPClaimTypes.Equals(SPClaimTypes.PrimarySid, claim.ClaimType))
			{
				text3 = claim.Value;
			}
		}
		if (!SPClaim.EqualClaimValues(claimValueOne, SPIdentityProviderTypes.Windows))
		{
			return null;
		}
		if (string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(value))
		{
			SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(value);
			text2 = sPClaim.Value;
		}
		try
		{
			if (SPServer.LocalServerRole == SPServerRole.SingleServer)
			{
				SPWindowsTokenCacheServiceProxy local = SPWindowsTokenCacheServiceProxy.Local;
				IntPtr userHandle = local.GetUserHandle(SPKernel32.GetCurrentProcessId());
				WindowsIdentity windowsIdentity = null;
				return (!(IntPtr.Zero == userHandle)) ? new WindowsIdentity(userHandle) : null;
			}
			if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				int num = text2.IndexOf('\\');
				if (num > 0)
				{
					text = text2.Substring(num + 1) + "@" + text2.Substring(0, num);
				}
			}
			WindowsIdentity windowsIdentity2 = null;
			if (ClaimsToWindowsTokenServiceEnabled)
			{
				windowsIdentity2 = S4UClient.UpnLogon(text);
				string value2 = windowsIdentity2.User.Value;
				if (!string.Equals(text3, value2, StringComparison.OrdinalIgnoreCase))
				{
					windowsIdentity2.Dispose();
					ULS.SendTraceTag(1731749687u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Medium, "SPSecurityContext: Windows identity obtained from UPN '{0}' contains SID '{1}' which does not match current user '{2}' SID '{3}' so we are rejecting the windowsidentity by throwing.", text, value2, text2 ?? string.Empty, text3 ?? string.Empty);
					throw new ArgumentOutOfRangeException("upn");
				}
			}
			return windowsIdentity2;
		}
		catch (Exception ex)
		{
			if (SPServer.LocalServerRole == SPServerRole.SingleServer)
			{
				ULS.SendTraceTag(1719040056u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Medium, "SPSecurityContext: Could not retrieve a valid windows identity for username '{0}' from the windows token cache service so throwing. Exception: '{1}'.", text2, ex);
			}
			else
			{
				if (ex is EndpointNotFoundException)
				{
					ClaimsToWindowsTokenServiceEnabled = false;
				}
				ULS.SendTraceTag(1652176748u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Medium, "SPSecurityContext: Could not retrieve a valid windows identity for username '{0}' with UPN '{1}'. UPN is required when Kerberos constrained delegation is used  so throwing. Exception: '{2}'.", text2, text, ex);
			}
			throw new InvalidOperationException(SPResource.GetString("CouldNotLoadWindowsIdentity"), ex);
		}
	}

	[Obsolete("Please SecurityTokenForFormsAuthentication(Uri context, String membershipProviderName, String roleProviderName, String username, String password, SPFormsAuthenticationOption options) instead.", false)]
	public static SecurityToken SecurityTokenForFormsAuthentication(Uri context, string membershipProviderName, string roleProviderName, string username, string password)
	{
		SecurityToken securityToken = null;
		SPFormsAuthenticationOption sPFormsAuthenticationOption = SPFormsAuthenticationOption.None;
		SPAuthenticationSessionAttributes? sessionAttributes = null;
		if (!SPSecurityTokenServiceManager.Local.UseSessionCookies)
		{
			if (!SPGlobal.IsSPO)
			{
				sPFormsAuthenticationOption |= SPFormsAuthenticationOption.PersistentSignInRequest;
			}
			else
			{
				sessionAttributes = SPAuthenticationSessionAttributes.IsPersistent;
			}
		}
		return SecurityTokenForFormsAuthentication(context, membershipProviderName, roleProviderName, username, password, sPFormsAuthenticationOption, null, sessionAttributes, null);
	}

	public static SecurityToken SecurityTokenForFormsAuthentication(Uri context, string membershipProviderName, string roleProviderName, string username, string password, SPFormsAuthenticationOption options)
	{
		return SecurityTokenForFormsAuthentication(context, membershipProviderName, roleProviderName, username, password, options, null);
	}

	internal static SecurityToken SecurityTokenForFormsAuthentication(Uri context, string membershipProviderName, string roleProviderName, string username, string password, SPFormsAuthenticationOption options, bool? shouldGenerateCookie)
	{
		return SecurityTokenForFormsAuthentication(context, membershipProviderName, roleProviderName, username, password, options, shouldGenerateCookie, null, null);
	}

	internal static SecurityToken SecurityTokenForFormsAuthentication(Uri context, string membershipProviderName, string roleProviderName, string username, string password, SPFormsAuthenticationOption options, bool? shouldGenerateCookie, SPAuthenticationSessionAttributes? sessionAttributes, SPAuthenticationSessionAttributes? sessionAttributesToUpdate, string sharingSessionId = null, long? lastAttestationTime = null, DateTime? nextCAPolicyCheckTime = null, DateTime? extendedCAPolicyCheckTime = null)
	{
		SecurityToken result = null;
		SecurityToken onBehalfOf = CreateFormsUserNameSecurityToken(membershipProviderName, roleProviderName, username, password, options);
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SecurityTokenForFormsAuthentication.TokenOrCookieBuildOrRebuild", TaggingUtilities.ReserveTag(18945024u), TaggingUtilities.ReserveTag(18945025u), TaggingUtilities.ReserveTag(18945026u)))
		{
			using (SecurityContext.RevertToSelf())
			{
				try
				{
					SPRequestSecurityTokenProperties sPRequestSecurityTokenProperties = new SPRequestSecurityTokenProperties(SPRequestSecurityTokenPropertiesConstants.FormsAuthenticationOptions, (int)options);
					ULS.SendTraceTag(24474822u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making forms auth call.");
					result = SecurityTokenForContext(context, bearerToken: true, onBehalfOf, null, null, sPRequestSecurityTokenProperties);
					if (sPReliabilityMonitor != null)
					{
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						dictionary.Add("ShouldGenerateCookie", sPRequestSecurityTokenProperties.ShouldGenerateCookie);
						dictionary.Add("FormsAuthenticationOptions", (int)options);
						sPReliabilityMonitor.Success(dictionary);
					}
				}
				catch (FaultException ex)
				{
					if (ex.Code == null || !("FailedToValidateUserNamePassword" == ex.Code.Name))
					{
						sPReliabilityMonitor?.UnexpectedFailure(ex);
						throw;
					}
					result = null;
					sPReliabilityMonitor?.ExpectedFailure(TaggingUtilities.ReserveTag(18945027u), ex);
				}
			}
		}
		return result;
	}

	public static SecurityToken SecurityTokenForContext(Uri context)
	{
		if (null == context)
		{
			ULS.SendTraceTag(24749251u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The context is null so throwing.");
			throw new ArgumentNullException("context");
		}
		ULS.SendTraceTag(24474823u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making generic service context call.");
		return SecurityTokenForContext(context, bearerToken: false, null, null, null);
	}
}
