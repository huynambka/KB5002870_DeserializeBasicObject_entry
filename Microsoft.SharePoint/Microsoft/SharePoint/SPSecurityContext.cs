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

namespace Microsoft.SharePoint
{
	// Token: 0x0200163D RID: 5693
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public static class SPSecurityContext
	{
		// Token: 0x170046BE RID: 18110
		// (get) Token: 0x0600E7BB RID: 59323 RVA: 0x005AD820 File Offset: 0x005ABA20
		// (set) Token: 0x0600E7BC RID: 59324 RVA: 0x005AD840 File Offset: 0x005ABA40
		private static bool ClaimsToWindowsTokenServiceEnabled
		{
			get
			{
				bool flag = true;
				if (SPSecurityContext.s_ClaimsToWindowsTokenServiceSatusChecked)
				{
					flag = SPSecurityContext.s_ClaimsToWindowsTokenServiceEnabled;
				}
				return flag;
			}
			set
			{
				bool flag = SPSecurityContext.s_ClaimsToWindowsTokenServiceSatusChecked;
				bool flag2 = SPSecurityContext.s_ClaimsToWindowsTokenServiceEnabled;
				SPSecurityContext.s_ClaimsToWindowsTokenServiceSatusChecked = true;
				SPSecurityContext.s_ClaimsToWindowsTokenServiceEnabled = value;
				if (!value && (!flag || flag2))
				{
					ULS.SendTraceTag(1591139U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Claims to Windows Service is not started. Do not start unless truly needed.");
				}
			}
		}

		// Token: 0x0600E7BD RID: 59325 RVA: 0x005AD884 File Offset: 0x005ABA84
		private static SecurityToken SecurityTokenFromContext()
		{
			SecurityToken securityToken = null;
			if (SPSecurity.ImpersonatingSelf)
			{
				return null;
			}
			IClaimsIdentity claimsIdentityFromContext = SPSecurityContext.GetClaimsIdentityFromContext();
			if (claimsIdentityFromContext != null)
			{
				securityToken = claimsIdentityFromContext.BootstrapToken;
			}
			return securityToken;
		}

		// Token: 0x0600E7BE RID: 59326 RVA: 0x005AD8B0 File Offset: 0x005ABAB0
		private static Microsoft.IdentityModel.Protocols.WSTrust.WSTrustChannel GetTrustChannel()
		{
			if (SPSecurityContext.ShouldRefreshChannelFactory(SPSecurityContext.s_StsChannelFactory))
			{
				lock (SPSecurityContext.s_StsChannelFactoryLockObject)
				{
					if (SPSecurityContext.ShouldRefreshChannelFactory(SPSecurityContext.s_StsChannelFactory))
					{
						Microsoft.IdentityModel.Protocols.WSTrust.WSTrustChannelFactory wstrustChannelFactory = new Microsoft.IdentityModel.Protocols.WSTrust.WSTrustChannelFactory(SPSecurityTokenServiceApplication.Binding, SPSecurityTokenServiceApplication.EndpointAddress);
						wstrustChannelFactory.TrustVersion = TrustVersion.WSTrust13;
						wstrustChannelFactory.SecurityTokenHandlerCollectionManager[""].AddOrReplace(new JsonWebSecurityTokenHandler());
						ULS.SendTraceTag(832277U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "SPSecurityContext: Added JsonWebSecurityTokenHandler to trust channel factory");
						wstrustChannelFactory.SecurityTokenHandlerCollectionManager[""].AddOrReplace(new SPIdentityProofTokenHandler());
						ULS.SendTraceTag(3536854U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "SPSecurityContext: Added SPIdentityAndProofTokenHandler to trust channel factory");
						wstrustChannelFactory.WSTrustRequestSerializer = new SPTrust13RequestSerializer();
						ULS.SendTraceTag(832278U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "SPSecurityContext: Replaced WSTrustRequestSerializer with SPTrust13RequestSerializer");
						if (SPSecurityTokenServiceBehavior.AttacheBhaviour())
						{
							SPSecurityTokenServiceBehavior.Attach(wstrustChannelFactory);
							ULS.SendTraceTag(1050079U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Medium, "SPSecurityContext: The SecurityTokenServiceBehavior is attached to the TrustChannel.");
						}
						if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenIncludeNewSecurityTokenServiceHeader))
						{
							SPSecurityTokenServiceBehaviorV2.Attach(wstrustChannelFactory);
							ULS.SendTraceTag(25031360U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Medium, "SPSecurityContext: The SPSecurityTokenServiceBehaviorV2 is attached to the TrustChannel.");
						}
						SPSecurityContext.s_StsChannelFactory = wstrustChannelFactory;
					}
				}
			}
			return SPSecurityContext.s_StsChannelFactory.CreateChannel() as Microsoft.IdentityModel.Protocols.WSTrust.WSTrustChannel;
		}

		// Token: 0x0600E7BF RID: 59327 RVA: 0x005ADA14 File Offset: 0x005ABC14
		private static Microsoft.IdentityModel.Protocols.WSTrust.WSTrustChannel GetAsymmetricTrustChannel()
		{
			if (SPSecurityContext.ShouldRefreshChannelFactory(SPSecurityContext.s_StsAsymmetricChannelFactory))
			{
				lock (SPSecurityContext.s_StsAsymmetricChannelFactoryLockObject)
				{
					if (SPSecurityContext.ShouldRefreshChannelFactory(SPSecurityContext.s_StsAsymmetricChannelFactory))
					{
						Microsoft.IdentityModel.Protocols.WSTrust.WSTrustChannelFactory wstrustChannelFactory = new Microsoft.IdentityModel.Protocols.WSTrust.WSTrustChannelFactory(SPSecurityTokenServiceApplication.ActAsBinding, SPSecurityTokenServiceApplication.ActAsEndpointAddress);
						RSA rsaUseKeyAlgorithm = SPSecurityContext.GetRsaUseKeyAlgorithm();
						RsaSecurityToken rsaSecurityToken = new RsaSecurityToken(rsaUseKeyAlgorithm);
						SPRsaFederatedClientCredentials sprsaFederatedClientCredentials = new SPRsaFederatedClientCredentials(rsaSecurityToken);
						wstrustChannelFactory.Endpoint.Behaviors.Remove(typeof(ClientCredentials));
						wstrustChannelFactory.Endpoint.Behaviors.Add(sprsaFederatedClientCredentials);
						if (sprsaFederatedClientCredentials.ClientCertificate != null && sprsaFederatedClientCredentials.ClientCertificate.Certificate != null)
						{
							wstrustChannelFactory.SecurityTokenResolver = SecurityTokenResolver.CreateDefaultSecurityTokenResolver(new List<SecurityToken>
							{
								new X509SecurityToken(sprsaFederatedClientCredentials.ClientCertificate.Certificate)
							}.AsReadOnly(), false);
						}
						wstrustChannelFactory.WSTrustRequestSerializer = new SPTrust13RequestSerializer();
						ULS.SendTraceTag(18944994U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "SPSecurityContext: Replaced WSTrustRequestSerializer with SPTrust13RequestSerializer");
						if (SPSecurityTokenServiceBehavior.AttacheBhaviour())
						{
							SPSecurityTokenServiceBehavior.Attach(wstrustChannelFactory);
							ULS.SendTraceTag(1050080U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Medium, "SPSecurityContext: The SecurityTokenServiceBehavior is attached to the AsymmetricTrustChannel.");
						}
						if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenIncludeNewSecurityTokenServiceHeader))
						{
							SPSecurityTokenServiceBehaviorV2.Attach(wstrustChannelFactory);
							ULS.SendTraceTag(25031361U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Medium, "SPSecurityContext: The SPSecurityTokenServiceBehaviorV2 is attached to the AsymmetricTrustChannel.");
						}
						SPSecurityContext.s_StsAsymmetricChannelFactory = wstrustChannelFactory;
					}
				}
			}
			return SPSecurityContext.s_StsAsymmetricChannelFactory.CreateChannel() as Microsoft.IdentityModel.Protocols.WSTrust.WSTrustChannel;
		}

		// Token: 0x0600E7C0 RID: 59328 RVA: 0x005ADB9C File Offset: 0x005ABD9C
		private static bool ShouldRefreshChannelFactory(Microsoft.IdentityModel.Protocols.WSTrust.WSTrustChannelFactory channelFactory)
		{
			bool flag = false;
			if (channelFactory == null)
			{
				flag = true;
			}
			else if (CommunicationState.Closed == channelFactory.State || CommunicationState.Faulted == channelFactory.State)
			{
				flag = true;
			}
			else if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenIncludeNewSecurityTokenServiceHeader))
			{
				try
				{
					flag = SPSecurityTokenServiceBehaviorV2.HasBehaviour(channelFactory);
					if (flag)
					{
						ULS.SendTraceTag(25031362U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Medium, "The AuthZenSendDeveloperDashboardStateToSts is not enabled so we need to refresh the channel factory to return to the old behaviour.");
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(25031363U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Monitorable, "Failed to check the channelFactory for header state. Defaulting to false. Exception: '{0}'.", new object[] { ex });
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x0600E7C1 RID: 59329 RVA: 0x005ADC30 File Offset: 0x005ABE30
		private static SecurityToken SecurityTokenForContext(Uri context, bool bearerToken, SecurityToken onBehalfOf, SecurityToken actAs, SecurityToken delegateTo, SPRequestSecurityTokenProperties properties = null)
		{
			SecurityToken securityToken = null;
			SPRequestSecurityToken sprequestSecurityToken = new SPRequestSecurityToken(SPSecurityTokenServiceApplication.RequestTypeIssue);
			sprequestSecurityToken.AppliesTo = new EndpointAddress(context, new AddressHeader[0]);
			if (bearerToken)
			{
				ULS.SendTraceTag(24474772U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Requesting bearer token.");
				sprequestSecurityToken.KeyType = "http://docs.oasis-open.org/ws-sx/ws-trust/200512/Bearer";
			}
			else
			{
				ULS.SendTraceTag(24474773U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Requesting non-bearer token.");
				sprequestSecurityToken.KeyType = "http://docs.oasis-open.org/ws-sx/ws-trust/200512/PublicKey";
				RSA rsaUseKeyAlgorithm = SPSecurityContext.GetRsaUseKeyAlgorithm();
				SecurityKeyIdentifier securityKeyIdentifier = new SecurityKeyIdentifier(new SecurityKeyIdentifierClause[]
				{
					new RsaKeyIdentifierClause(rsaUseKeyAlgorithm)
				});
				RsaSecurityToken rsaSecurityToken = new RsaSecurityToken(rsaUseKeyAlgorithm);
				sprequestSecurityToken.UseKey = new UseKey(securityKeyIdentifier, rsaSecurityToken);
			}
			if (onBehalfOf != null)
			{
				ULS.SendTraceTag(24474774U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Including on behalf of element.");
				sprequestSecurityToken.OnBehalfOf = new Microsoft.IdentityModel.Tokens.SecurityTokenElement(onBehalfOf);
			}
			if (actAs != null)
			{
				ULS.SendTraceTag(24474775U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Including act as element.");
				sprequestSecurityToken.ActAs = new Microsoft.IdentityModel.Tokens.SecurityTokenElement(actAs);
			}
			if (delegateTo != null)
			{
				ULS.SendTraceTag(24474776U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Including delegate to element.");
				sprequestSecurityToken.DelegateTo = new Microsoft.IdentityModel.Tokens.SecurityTokenElement(delegateTo);
			}
			RequestSecurityToken requestSecurityToken;
			if (properties != null && (requestSecurityToken = sprequestSecurityToken) != null)
			{
				ULS.SendTraceTag(24749198U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Including SPRequestSecurityTokenProperties in token request.");
				properties.CopyTo(requestSecurityToken.Properties);
			}
			Microsoft.IdentityModel.Protocols.WSTrust.WSTrustChannel wstrustChannel = null;
			try
			{
				if ("http://docs.oasis-open.org/ws-sx/ws-trust/200512/PublicKey" == sprequestSecurityToken.KeyType)
				{
					ULS.SendTraceTag(24474781U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Using asymetic trust channel.");
					wstrustChannel = SPSecurityContext.GetAsymmetricTrustChannel();
				}
				else
				{
					ULS.SendTraceTag(24474782U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Using symetic trust channel.");
					wstrustChannel = SPSecurityContext.GetTrustChannel();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1718841654U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.High, "SPSecurityContext: Get trust client failed with exception. Exception: '{0}'.", new object[] { ex.ToString() });
				ULSEvent.eventSharedServices_Claim_CantEstablishEndPointForContext.Send(ex.Message);
				throw;
			}
			try
			{
				securityToken = wstrustChannel.Issue(sprequestSecurityToken);
				wstrustChannel.Close();
			}
			catch (ThreadAbortException)
			{
			}
			catch (TimeoutException ex2)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Security token service request timed out. CorrelationID : '{0}', Exception: '{1}'.", new object[]
				{
					ULS.CorrelationGetVisibleID(),
					ex2.ToString()
				});
				ULS.SendMappedEventTag(6140577U, ULSEvent.eventAuthentication_SecurityTokenServiceTimedOut, new object[] { text });
				throw;
			}
			catch (Exception ex3)
			{
				if (SPSecurityTokenServiceFailureUtilities.IsTokenIssuanceFailureExceptionInNameSpace(ex3, "http://schemas.microsoft.com/sharepoint/2014/06/signin/failure"))
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "SPSecurityContext: Request for security token failed with sign-in exception. Exception: '{0}'.", new object[] { ex3.ToString() });
					ULS.SendTraceTag(21783010U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Medium, text2);
				}
				else
				{
					string text3 = string.Format(CultureInfo.InvariantCulture, "SPSecurityContext: Request for security token failed with exception. Exception: '{0}'.", new object[] { ex3.ToString() });
					ULS.SendTraceTag(21783040U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.High, text3);
					ULSEvent.eventSharedServices_Claim_CantIssueSecurityToken.Send(ex3.Message);
				}
				throw;
			}
			finally
			{
				if (wstrustChannel.State != CommunicationState.Closed)
				{
					wstrustChannel.Abort();
				}
			}
			return securityToken;
		}

		// Token: 0x0600E7C2 RID: 59330 RVA: 0x005ADFA8 File Offset: 0x005AC1A8
		internal static IClaimsIdentity GetClaimsIdentityFromContext()
		{
			IClaimsIdentity claimsIdentity = null;
			IClaimsPrincipal claimsPrincipal = Thread.CurrentPrincipal as IClaimsPrincipal;
			if (claimsPrincipal == null)
			{
				IClaimsIdentity claimsIdentity2 = ((Thread.CurrentPrincipal != null) ? Thread.CurrentPrincipal.Identity : null) as IClaimsIdentity;
				if (claimsIdentity2 != null)
				{
					claimsIdentity = claimsIdentity2;
				}
			}
			else if (0 >= claimsPrincipal.Identities.Count)
			{
				ULS.SendTraceTag(1652109937U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "SPSecurityContext: Identity missing.");
			}
			else if (1 < claimsPrincipal.Identities.Count)
			{
				ULS.SendTraceTag(1652109938U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "SPSecurityContext: Too many identities.");
				claimsIdentity = claimsPrincipal.Identities[0];
			}
			else
			{
				claimsIdentity = claimsPrincipal.Identities[0];
			}
			return claimsIdentity;
		}

		// Token: 0x0600E7C3 RID: 59331 RVA: 0x005AE050 File Offset: 0x005AC250
		private static string FormatFormsUserNameSecurityTokenID(string membershipProviderName, string roleProviderName, SPFormsAuthenticationOption options)
		{
			bool flag = !string.IsNullOrEmpty(roleProviderName);
			if (string.IsNullOrEmpty(membershipProviderName))
			{
				ULS.SendTraceTag(24749199U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The membershipProviderName is null so throwing.");
				throw new ArgumentNullException("membershipProviderName");
			}
			if (membershipProviderName.Contains(":"))
			{
				ULS.SendTraceTag(24749200U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The membershipProviderName value is invalid so throwing.");
				throw new ArgumentException(null, membershipProviderName);
			}
			if (flag && roleProviderName.Contains(":"))
			{
				ULS.SendTraceTag(24749201U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The roleProviderName value is invalid so throwing.");
				throw new ArgumentException(null, "roleProviderName");
			}
			bool flag2 = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenUseOptionInFormsToken);
			if (!flag)
			{
				roleProviderName = "";
			}
			string text;
			if (flag2)
			{
				text = Convert.ToString((int)options);
			}
			else
			{
				text = options.HasFlag(SPFormsAuthenticationOption.PersistentSignInRequest).ToString();
			}
			return string.Format("{0}:{1}:{2}", membershipProviderName, roleProviderName, text);
		}

		// Token: 0x0600E7C4 RID: 59332 RVA: 0x005AE13C File Offset: 0x005AC33C
		internal static UserNameSecurityToken CreateFormsUserNameSecurityToken(string membershipProviderName, string roleProviderName, string username, string password, SPFormsAuthenticationOption options)
		{
			if (string.IsNullOrEmpty(membershipProviderName))
			{
				ULS.SendTraceTag(24749202U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The membershipProviderName is null or empty so throwing.");
				throw new ArgumentNullException("membershipProviderName");
			}
			if (string.IsNullOrEmpty(username))
			{
				ULS.SendTraceTag(24749203U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The username is null or empty so throwing.");
				throw new ArgumentNullException("username");
			}
			if (password == null)
			{
				ULS.SendTraceTag(24749204U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The password is null so throwing.");
				throw new ArgumentNullException("password");
			}
			return new UserNameSecurityToken(username, password, SPSecurityContext.FormatFormsUserNameSecurityTokenID(membershipProviderName, roleProviderName, options));
		}

		// Token: 0x0600E7C5 RID: 59333 RVA: 0x005AE1D4 File Offset: 0x005AC3D4
		private static RSA GetRsaUseKeyAlgorithm()
		{
			if (SPSecurityContext.s_RsaUseKeyAlgorithm == null)
			{
				lock (SPSecurityContext.s_RsaInitLock)
				{
					if (SPSecurityContext.s_RsaUseKeyAlgorithm == null)
					{
						try
						{
							using (SecurityContext.RevertToSelf())
							{
								SPSecurityContext.s_RsaUseKeyAlgorithm = new RSACryptoServiceProvider(new CspParameters
								{
									Flags = (CspProviderFlags.UseMachineKeyStore | CspProviderFlags.NoPrompt),
									KeyContainerName = "CLR{" + Guid.NewGuid().ToString().ToUpperInvariant() + "}"
								});
							}
						}
						catch
						{
							throw;
						}
					}
				}
			}
			return SPSecurityContext.s_RsaUseKeyAlgorithm;
		}

		// Token: 0x0600E7C6 RID: 59334 RVA: 0x005AE29C File Offset: 0x005AC49C
		internal static Uri GetSafeAppliesToFromHttpContext()
		{
			Uri webApplicationUriForHttpContext = SPClaimProviderManager.GetWebApplicationUriForHttpContext();
			if (null == webApplicationUriForHttpContext)
			{
				throw new InvalidOperationException();
			}
			Uri url = HttpContext.Current.Request.Url;
			Uri uri = new Uri(url.GetLeftPart(UriPartial.Authority));
			Uri uri3;
			if (!webApplicationUriForHttpContext.Equals(uri))
			{
				Uri uri2 = uri.MakeRelativeUri(url);
				uri3 = new Uri(webApplicationUriForHttpContext, uri2);
			}
			else
			{
				uri3 = url;
			}
			return uri3;
		}

		// Token: 0x0600E7C7 RID: 59335 RVA: 0x005AE2FD File Offset: 0x005AC4FD
		internal static SecurityToken SecurityTokenForOnBehalfOfContext(Uri context, SecurityToken onBehalfOf)
		{
			ULS.SendTraceTag(24474783U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making on behalf of call.");
			return SPSecurityContext.SecurityTokenForContext(context, true, onBehalfOf, null, null, null);
		}

		// Token: 0x0600E7C8 RID: 59336 RVA: 0x005AE320 File Offset: 0x005AC520
		internal static SecurityToken SecurityTokenForNativeApplicationAuthentication(Uri context, SecurityToken onBehalfOf, SPFormsAuthenticationOption cookieOptions, SPAuthenticationSessionAttributes? sessionAttributes, bool canStoreTokenReference = false)
		{
			if (null == context)
			{
				ULS.SendTraceTag(24749205U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The context is null so throwing.");
				throw new ArgumentNullException("context");
			}
			if (onBehalfOf == null)
			{
				ULS.SendTraceTag(24749206U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The onBehalfOf is null so throwing.");
				throw new ArgumentNullException("onBehalfOf");
			}
			ULS.SendTraceTag(24474784U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making on native application call.");
			SPRequestSecurityTokenProperties sprequestSecurityTokenProperties = new SPRequestSecurityTokenProperties();
			sprequestSecurityTokenProperties.CanStoreTokenReference = new bool?(canStoreTokenReference);
			sprequestSecurityTokenProperties.FormsAuthenticationOptions = new int?((int)cookieOptions);
			sprequestSecurityTokenProperties.IsOAuthRequest = new bool?(true);
			if (sessionAttributes != null)
			{
				sprequestSecurityTokenProperties.SessionAttributes = new long?((long)sessionAttributes.Value);
			}
			return SPSecurityContext.SecurityTokenForContext(context, true, onBehalfOf, null, null, sprequestSecurityTokenProperties);
		}

		// Token: 0x0600E7C9 RID: 59337 RVA: 0x005AE3E4 File Offset: 0x005AC5E4
		internal static SecurityToken SecurityTokenForApplicationAuthentication(Uri context, SecurityToken onBehalfOf, bool canStoreTokenReference = false)
		{
			if (null == context)
			{
				ULS.SendTraceTag(24749207U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The context is null so throwing.");
				throw new ArgumentNullException("context");
			}
			if (onBehalfOf == null)
			{
				ULS.SendTraceTag(24749208U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The onBehalfOf is null so throwing.");
				throw new ArgumentNullException("onBehalfOf");
			}
			ULS.SendTraceTag(24474785U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making on application call.");
			return SPSecurityContext.SecurityTokenForContext(context, true, onBehalfOf, null, null, new SPRequestSecurityTokenProperties
			{
				CanStoreTokenReference = new bool?(canStoreTokenReference),
				IsOAuthRequest = new bool?(true)
			});
		}

		// Token: 0x0600E7CA RID: 59338 RVA: 0x005AE480 File Offset: 0x005AC680
		internal static SecurityToken SecurityTokenForAnonymousGuestUser(Uri context, SecurityToken onBehalfOf, string sharingSessionId)
		{
			if (null == context)
			{
				ULS.SendTraceTag(24749209U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The context is null so throwing.");
				throw new ArgumentNullException("context");
			}
			if (onBehalfOf == null)
			{
				ULS.SendTraceTag(24749210U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The onBehalfOf is null so throwing.");
				throw new ArgumentNullException("onBehalfOf");
			}
			ULS.SendTraceTag(24474786U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making anymous guest user call.");
			SPRequestSecurityTokenProperties sprequestSecurityTokenProperties = new SPRequestSecurityTokenProperties();
			sprequestSecurityTokenProperties.IsOAuthRequest = new bool?(true);
			sprequestSecurityTokenProperties.CanStoreTokenReference = new bool?(true);
			sprequestSecurityTokenProperties.FormsAuthenticationOptions = new int?(0);
			if (SPGlobal.IsSPO)
			{
				sprequestSecurityTokenProperties.SessionAttributes = new long?(258L);
				sprequestSecurityTokenProperties.SharingSessionId = sharingSessionId;
			}
			return SPSecurityContext.SecurityTokenForContext(context, true, onBehalfOf, null, null, sprequestSecurityTokenProperties);
		}

		// Token: 0x0600E7CB RID: 59339 RVA: 0x005AE548 File Offset: 0x005AC748
		public static SecurityToken SecurityTokenForProofTokenAuthentication(SecurityToken identityToken, SecurityToken proofToken)
		{
			return SPSecurityContext.SecurityTokenForProofTokenAuthentication(identityToken, proofToken, null);
		}

		// Token: 0x0600E7CC RID: 59340 RVA: 0x005AE568 File Offset: 0x005AC768
		internal static SecurityToken SecurityTokenForProofTokenAuthentication(SecurityToken identityToken, SecurityToken proofToken, SPAuthenticationSessionAttributes? sessionAttributes)
		{
			if (identityToken == null)
			{
				ULS.SendTraceTag(24749211U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The identityToken is null so throwing.");
				throw new ArgumentNullException("identityToken");
			}
			if (proofToken == null)
			{
				ULS.SendTraceTag(24749212U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The proofToken is null so throwing.");
				throw new ArgumentNullException("proofToken");
			}
			ULS.SendTraceTag(24474816U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making proof token call.");
			Uri contextUri = SPAlternateUrl.ContextUri;
			SPRequestSecurityTokenProperties sprequestSecurityTokenProperties = new SPRequestSecurityTokenProperties();
			sprequestSecurityTokenProperties.CanStoreTokenReference = new bool?(true);
			sprequestSecurityTokenProperties.IsOAuthRequest = new bool?(true);
			if (sessionAttributes != null)
			{
				sprequestSecurityTokenProperties.SessionAttributes = new long?((long)sessionAttributes.Value);
			}
			return SPSecurityContext.SecurityTokenForContext(contextUri, true, new SPIdentityProofToken(identityToken, proofToken), null, null, sprequestSecurityTokenProperties);
		}

		// Token: 0x0600E7CD RID: 59341 RVA: 0x005AE624 File Offset: 0x005AC824
		internal static SPApplicationContextAccessToken SecurityTokenForApplicationContext(SPIdentityContext userIdentityContext, string applicationId, Uri applicationRealm, SPApplicationContextAccessTokenType applicationTokenType, SPApplicationDelegationConsentType consentValue)
		{
			if (userIdentityContext == null)
			{
				ULS.SendTraceTag(24749213U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The userIdentityContext is null so throwing.");
				throw new ArgumentNullException("userIdentityContext");
			}
			if (applicationId == null)
			{
				ULS.SendTraceTag(24749214U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The applicationId is null so throwing.");
				throw new ArgumentNullException("applicationId");
			}
			if (string.IsNullOrWhiteSpace(applicationId))
			{
				ULS.SendTraceTag(24749215U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The applicationId is empty so throwing.");
				throw new ArgumentException(null, "applicationId");
			}
			if (null == applicationRealm)
			{
				ULS.SendTraceTag(24749216U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The applicationRealm is null so throwing.");
				throw new ArgumentNullException("applicationRealm");
			}
			if (null == SPServiceContext.Current)
			{
				ULS.SendTraceTag(24749217U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The SPServiceContext is null so throwing.");
				throw new InvalidOperationException("This api has to run in a service context");
			}
			if (!SPSecurityTokenServiceManager.LocalOrThrow.AllowOAuthOverHttp && !Uri.UriSchemeHttps.Equals(applicationRealm.Scheme, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(24749218U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The SPServiceContext is null so throwing.");
				throw new SPException(SPResource.GetString("RequestRequiresSSL", new object[] { applicationRealm.ToString() }));
			}
			SPOAuthPerformanceCounterSet.MarketplaceOutgoingTokensHitCount.Increment();
			SPOAuthPerformanceCounterSet.MarketplaceOutgoingTokensRPS.Increment();
			SPApplicationContextAccessToken spapplicationContextAccessToken2;
			using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope("SecurityTokenForApplicationContext()", SPMonitoredScopeThreshold.Local.MarketplaceOutgoingAllOverheadThreshold, new ISPScopedPerformanceMonitor[0]))
			{
				string text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(SPServiceContext.Current);
				if (consentValue == SPApplicationDelegationConsentType.User)
				{
					ULS.SendTraceTag(18743714U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SecurityTokenForApplicationContext: Overriding User delegation request to use Admin delegation.");
					consentValue = SPApplicationDelegationConsentType.Administrator;
				}
				OAuth2EndpointIdentity oauth2EndpointIdentity = OAuth2EndpointIdentity.Create(text, applicationId, applicationRealm);
				SPApplicationContext spapplicationContext = new SPApplicationContext(SPServiceContext.Current, userIdentityContext, oauth2EndpointIdentity);
				SPApplicationContextAccessToken spapplicationContextAccessToken = SPApplicationContextAccessToken.IssueApplicationContextAccessToken(SPServiceContext.Current, new SPApplicationContextAccessTokenCreationParameters(userIdentityContext, oauth2EndpointIdentity, spapplicationContext, applicationTokenType, consentValue));
				if (spmonitoredScope.m_ExecutionTime.ElapsedTime > TimeSpan.FromMilliseconds(SPMonitoredScopeThreshold.Local.MarketplaceOutgoingThreshold))
				{
					SPOAuthPerformanceCounterSet.MarketplaceOutgoingTokensExceedingHitCount.Increment();
				}
				SPOAuthPerformanceCounterSet.MarketplaceOutgoingTokensAverageLatency.Increment((long)spmonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
				spapplicationContextAccessToken2 = spapplicationContextAccessToken;
			}
			return spapplicationContextAccessToken2;
		}

		// Token: 0x170046BF RID: 18111
		// (get) Token: 0x0600E7CE RID: 59342 RVA: 0x005AE848 File Offset: 0x005ACA48
		private static SPSecurityTokenCache ServiceSecurityTokenCache
		{
			get
			{
				if (SPSecurityContext.s_ServiceSecurityTokenCache == null)
				{
					lock (SPSecurityContext.s_ServiceSecurityTokenCacheLockObject)
					{
						if (SPSecurityContext.s_ServiceSecurityTokenCache == null)
						{
							SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
							SPSecurityTokenCache spsecurityTokenCache = new SPSecurityTokenCache("Service", localOrThrow.MaxServiceTokenCacheItems, localOrThrow.MaxServiceTokenOptimisticCacheItems, localOrThrow.ServiceTokenCacheExpirationWindow, SPSecurityTokenCacheOptions.EnableHttpContextCache);
							Thread.MemoryBarrier();
							SPSecurityContext.s_ServiceSecurityTokenCache = spsecurityTokenCache;
						}
					}
				}
				return SPSecurityContext.s_ServiceSecurityTokenCache;
			}
		}

		// Token: 0x0600E7CF RID: 59343 RVA: 0x005AE914 File Offset: 0x005ACB14
		internal static SecurityToken SecurityTokenForServiceContext(Uri contextUri)
		{
			SecurityToken serviceToken;
			using (new SPMonitoredScope("GetServiceSecurityToken"))
			{
				SPSecurityTokenCache serviceSecurityTokenCache = SPSecurityContext.ServiceSecurityTokenCache;
				string text = null;
				SecurityToken userToken = SPSecurityContext.SecurityTokenFromContext();
				if (userToken != null)
				{
					text = userToken.Id;
					if (serviceSecurityTokenCache.TryGetValue(text, out serviceToken))
					{
						return serviceToken;
					}
					SecurityContext.RunAsProcess(delegate
					{
						ULS.SendTraceTag(24474817U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making service context call in act as mode.");
						serviceToken = SPSecurityContext.SecurityTokenForContext(contextUri, false, null, userToken, null, null);
					});
				}
				else
				{
					WindowsIdentity current = WindowsIdentity.GetCurrent();
					if (current != null)
					{
						IClaimsIdentity claimsIdentityFromContext = SPSecurityContext.GetClaimsIdentityFromContext();
						if (claimsIdentityFromContext != null && !claimsIdentityFromContext.IsAuthenticated && !SPSecurity.ImpersonatingSelf && ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAnonymousUsesSid) && !string.Equals(current.Name, SPSecurityTokenServiceManager.AnonymousUserName, StringComparison.OrdinalIgnoreCase)) || (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAnonymousUsesSid) && !object.Equals(current.User, SPSecurityTokenServiceManager.AnonymousSecurityIdentifier))))
						{
							string text2 = (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAnonymousUsesSid) ? current.User.ToString() : current.Name);
							ULS.SendTraceTag(17085911U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The request has been determined to be anonymous but the WindowsIdentity does not match the anonymous user. Id:'{0}'.", new object[] { text2 });
							throw new InvalidOperationException(SPResource.GetString("SecurityTokenRequestCannotBeCompleted", new object[0]));
						}
						if (SPSecurityContext.s_IsEvalMode)
						{
							SPSecurityContext.CacheHandleIfNeeded(current);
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
					SecurityToken processSecurityTokenForServiceContext = SPSecurityContext.GetProcessSecurityTokenForServiceContext();
					ULS.SendTraceTag(24474818U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making service context call in delegate to.");
					serviceToken = SPSecurityContext.SecurityTokenForContext(contextUri, false, null, null, processSecurityTokenForServiceContext, null);
				}
				if (text != null)
				{
					serviceSecurityTokenCache.Add(text, serviceToken);
				}
			}
			return serviceToken;
		}

		// Token: 0x0600E7D0 RID: 59344 RVA: 0x005AEB3C File Offset: 0x005ACD3C
		internal static SecurityToken SecurityTokenForLegacyLoginContext(Uri context)
		{
			SPRequestSecurityTokenProperties sprequestSecurityTokenProperties = null;
			ULS.SendTraceTag(24474819U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making legacy sign-in with context call.");
			return SPSecurityContext.SecurityTokenForContext(context, true, null, null, null, sprequestSecurityTokenProperties);
		}

		// Token: 0x0600E7D1 RID: 59345 RVA: 0x005AEB6C File Offset: 0x005ACD6C
		private static void CacheHandleIfNeeded(WindowsIdentity windowsIdentity)
		{
			if (!SPSecurityContext.s_ContextCacheHandleInProgress)
			{
				SPSecurityContext.s_ContextCacheHandleInProgress = true;
				SPWindowsTokenCacheServiceProxy.CacheHandleIfNeeded(windowsIdentity);
				Thread.MemoryBarrier();
				SPSecurityContext.s_ContextCacheHandleInProgress = false;
			}
		}

		// Token: 0x0600E7D2 RID: 59346 RVA: 0x005AEB8C File Offset: 0x005ACD8C
		internal static SecurityToken SecurityTokenForLegacyLogin()
		{
			SecurityToken securityToken = null;
			WindowsIdentity current = WindowsIdentity.GetCurrent();
			string name = current.Name;
			HttpContext httpContext;
			if ((httpContext = HttpContext.Current) == null)
			{
				if (OperationContext.Current == null)
				{
					SPSecurityContext.CacheHandleIfNeeded(current);
				}
			}
			else if (httpContext.Request != null && (httpContext.Items["WFE_CachedToken" + name] == null || (securityToken = httpContext.Items["WFE_CachedToken" + name] as SecurityToken) == null))
			{
				Uri safeAppliesToFromHttpContext = SPSecurityContext.GetSafeAppliesToFromHttpContext();
				ULS.SendTraceTag(24474820U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making legacy sign-in without context call.");
				securityToken = SPSecurityContext.SecurityTokenForContext(safeAppliesToFromHttpContext, true, null, null, null, null);
				if (securityToken != null)
				{
					httpContext.Items["WFE_CachedToken" + name] = securityToken;
				}
				SPSecurityContext.CacheHandleIfNeeded(current);
			}
			return securityToken;
		}

		// Token: 0x0600E7D3 RID: 59347 RVA: 0x005AEC58 File Offset: 0x005ACE58
		internal static SecurityToken SecurityToken()
		{
			SecurityToken securityToken = SPSecurityContext.SecurityTokenFromContext();
			if (securityToken == null)
			{
				securityToken = SPSecurityContext.SecurityTokenForLegacyLogin();
			}
			return securityToken;
		}

		// Token: 0x0600E7D4 RID: 59348 RVA: 0x005AEC78 File Offset: 0x005ACE78
		internal static SecurityToken GetSecurityToken(GenericXmlSecurityToken token)
		{
			if (token == null)
			{
				ULS.SendTraceTag(24749219U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The token is null so throwing.");
				throw new ArgumentNullException("token");
			}
			SecurityToken securityToken = null;
			Microsoft.IdentityModel.Tokens.SecurityTokenHandlerCollection securityTokenHandlerCollection = Microsoft.IdentityModel.Tokens.SecurityTokenHandlerCollection.CreateDefaultSecurityTokenHandlerCollection();
			using (XmlNodeReader xmlNodeReader = new XmlNodeReader(token.TokenXml))
			{
				securityToken = securityTokenHandlerCollection.ReadToken(xmlNodeReader);
			}
			return securityToken;
		}

		// Token: 0x0600E7D5 RID: 59349 RVA: 0x005AED1C File Offset: 0x005ACF1C
		internal static SecurityToken GetProcessSecurityTokenForServiceContext()
		{
			if (!SPSecurityContext.IsValidSecurityToken(SPSecurityContext.s_ProcessToken))
			{
				using (new SPMonitoredScope("GetProcessSecurityTokenForServiceContext"))
				{
					lock (SPSecurityContext.s_ProcessTokenSyncObject)
					{
						if (!SPSecurityContext.IsValidSecurityToken(SPSecurityContext.s_ProcessToken))
						{
							Uri contextUri = new Uri("urn:schemas-microsoft-com:sharepoint:service");
							SecurityContext.RunAsProcess(delegate
							{
								ULS.SendTraceTag(24474821U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making service context call for process.");
								SPSecurityContext.s_ProcessToken = SPSecurityContext.SecurityTokenForContext(contextUri, false, null, null, null, null);
							});
						}
						else
						{
							ULS.SendTraceTag(24749248U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Using cached token for process identity in service context call.");
						}
					}
					goto IL_00A0;
				}
			}
			ULS.SendTraceTag(24749249U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Using cached token for process identity in service context call.");
			IL_00A0:
			return SPSecurityContext.s_ProcessToken;
		}

		// Token: 0x0600E7D6 RID: 59350 RVA: 0x005AEDEC File Offset: 0x005ACFEC
		private static bool IsValidSecurityToken(SecurityToken token)
		{
			if (token == null)
			{
				return false;
			}
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			long num = token.ValidTo.Ticks - DateTime.UtcNow.Ticks;
			return num >= localOrThrow.ServiceTokenCacheExpirationWindow.Ticks;
		}

		// Token: 0x0600E7D7 RID: 59351 RVA: 0x005AEEC4 File Offset: 0x005AD0C4
		internal static IClaimsIdentity GetClaimsIdentityFromSecurityToken(SecurityToken securityToken)
		{
			IClaimsIdentity claimsIdentity = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				Microsoft.IdentityModel.Tokens.SecurityTokenHandlerCollection securityTokenHandlerCollection = null;
				Microsoft.IdentityModel.Tokens.SecurityTokenHandlerCollectionManager securityTokenHandlerCollectionManager = Microsoft.IdentityModel.Tokens.SecurityTokenHandlerCollectionManager.CreateDefaultSecurityTokenHandlerCollectionManager();
				SPSecurityTokenServiceManager.ConfigureTokenHandlerCollection(SPSecurityTokenServiceManager.Local, securityTokenHandlerCollectionManager, "", out securityTokenHandlerCollection);
				GenericXmlSecurityToken genericXmlSecurityToken = securityToken as GenericXmlSecurityToken;
				if (genericXmlSecurityToken != null)
				{
					using (XmlNodeReader xmlNodeReader = new XmlNodeReader(genericXmlSecurityToken.TokenXml))
					{
						securityToken = securityTokenHandlerCollection.ReadToken(xmlNodeReader);
					}
				}
				claimsIdentity = securityTokenHandlerCollection.ValidateToken(securityToken)[0];
			});
			return claimsIdentity;
		}

		// Token: 0x170046C0 RID: 18112
		// (get) Token: 0x0600E7D8 RID: 59352 RVA: 0x005AEEFC File Offset: 0x005AD0FC
		public static bool IsWindowsIdentityAvailable
		{
			get
			{
				bool flag = false;
				IClaimsIdentity claimsIdentity = Thread.CurrentPrincipal.Identity as IClaimsIdentity;
				if (claimsIdentity == null || !claimsIdentity.IsAuthenticated)
				{
					return false;
				}
				foreach (Microsoft.IdentityModel.Claims.Claim claim in claimsIdentity.Claims)
				{
					if (SPClaimTypes.Equals(SPClaimTypes.IdentityProvider, claim.ClaimType))
					{
						flag = SPClaim.EqualClaimValues(claim.Value, SPIdentityProviderTypes.Windows);
						break;
					}
				}
				return flag;
			}
		}

		// Token: 0x0600E7D9 RID: 59353 RVA: 0x005AEF88 File Offset: 0x005AD188
		public static WindowsIdentity GetWindowsIdentity()
		{
			IClaimsIdentity claimsIdentity = Thread.CurrentPrincipal.Identity as IClaimsIdentity;
			if (claimsIdentity == null || !claimsIdentity.IsAuthenticated)
			{
				ULS.SendTraceTag(24749250U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The identity is null or unauthenticated so throwing.");
				throw new InvalidOperationException();
			}
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			string text5 = null;
			foreach (Microsoft.IdentityModel.Claims.Claim claim in claimsIdentity.Claims)
			{
				if (SPClaimTypes.Equals(global::System.IdentityModel.Claims.ClaimTypes.Upn, claim.ClaimType))
				{
					text = claim.Value;
				}
				else if (SPClaimTypes.Equals(SPClaimTypes.UserLogonName, claim.ClaimType))
				{
					text2 = claim.Value;
				}
				else if (SPClaimTypes.Equals(SPClaimTypes.UserIdentifier, claim.ClaimType))
				{
					text3 = claim.Value;
				}
				else if (SPClaimTypes.Equals(SPClaimTypes.IdentityProvider, claim.ClaimType))
				{
					text4 = claim.Value;
				}
				else if (SPClaimTypes.Equals(SPClaimTypes.PrimarySid, claim.ClaimType))
				{
					text5 = claim.Value;
				}
			}
			if (!SPClaim.EqualClaimValues(text4, SPIdentityProviderTypes.Windows))
			{
				return null;
			}
			if (string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3))
			{
				SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(text3);
				text2 = spclaim.Value;
			}
			WindowsIdentity windowsIdentity2;
			try
			{
				if (SPServer.LocalServerRole == SPServerRole.SingleServer)
				{
					SPWindowsTokenCacheServiceProxy local = SPWindowsTokenCacheServiceProxy.Local;
					IntPtr userHandle = local.GetUserHandle(SPKernel32.GetCurrentProcessId());
					WindowsIdentity windowsIdentity;
					if (IntPtr.Zero == userHandle)
					{
						windowsIdentity = null;
					}
					else
					{
						windowsIdentity = new WindowsIdentity(userHandle);
					}
					windowsIdentity2 = windowsIdentity;
				}
				else
				{
					if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
					{
						int num = text2.IndexOf('\\');
						if (num > 0)
						{
							text = text2.Substring(num + 1) + "@" + text2.Substring(0, num);
						}
					}
					WindowsIdentity windowsIdentity3 = null;
					if (SPSecurityContext.ClaimsToWindowsTokenServiceEnabled)
					{
						windowsIdentity3 = S4UClient.UpnLogon(text);
						string value = windowsIdentity3.User.Value;
						if (!string.Equals(text5, value, StringComparison.OrdinalIgnoreCase))
						{
							windowsIdentity3.Dispose();
							ULS.SendTraceTag(1731749687U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Medium, "SPSecurityContext: Windows identity obtained from UPN '{0}' contains SID '{1}' which does not match current user '{2}' SID '{3}' so we are rejecting the windowsidentity by throwing.", new object[]
							{
								text,
								value,
								text2 ?? string.Empty,
								text5 ?? string.Empty
							});
							throw new ArgumentOutOfRangeException("upn");
						}
					}
					windowsIdentity2 = windowsIdentity3;
				}
			}
			catch (Exception ex)
			{
				if (SPServer.LocalServerRole == SPServerRole.SingleServer)
				{
					ULS.SendTraceTag(1719040056U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Medium, "SPSecurityContext: Could not retrieve a valid windows identity for username '{0}' from the windows token cache service so throwing. Exception: '{1}'.", new object[] { text2, ex });
				}
				else
				{
					if (ex is EndpointNotFoundException)
					{
						SPSecurityContext.ClaimsToWindowsTokenServiceEnabled = false;
					}
					ULS.SendTraceTag(1652176748U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Medium, "SPSecurityContext: Could not retrieve a valid windows identity for username '{0}' with UPN '{1}'. UPN is required when Kerberos constrained delegation is used  so throwing. Exception: '{2}'.", new object[] { text2, text, ex });
				}
				throw new InvalidOperationException(SPResource.GetString("CouldNotLoadWindowsIdentity", new object[0]), ex);
			}
			return windowsIdentity2;
		}

		// Token: 0x0600E7DA RID: 59354 RVA: 0x005AF2A4 File Offset: 0x005AD4A4
		[Obsolete("Please SecurityTokenForFormsAuthentication(Uri context, String membershipProviderName, String roleProviderName, String username, String password, SPFormsAuthenticationOption options) instead.", false)]
		public static SecurityToken SecurityTokenForFormsAuthentication(Uri context, string membershipProviderName, string roleProviderName, string username, string password)
		{
			SPFormsAuthenticationOption spformsAuthenticationOption = SPFormsAuthenticationOption.None;
			SPAuthenticationSessionAttributes? spauthenticationSessionAttributes = null;
			if (!SPSecurityTokenServiceManager.Local.UseSessionCookies)
			{
				if (!SPGlobal.IsSPO)
				{
					spformsAuthenticationOption |= SPFormsAuthenticationOption.PersistentSignInRequest;
				}
				else
				{
					spauthenticationSessionAttributes = new SPAuthenticationSessionAttributes?(SPAuthenticationSessionAttributes.IsPersistent);
				}
			}
			return SPSecurityContext.SecurityTokenForFormsAuthentication(context, membershipProviderName, roleProviderName, username, password, spformsAuthenticationOption, null, spauthenticationSessionAttributes, null, null, null, null, null);
		}

		// Token: 0x0600E7DB RID: 59355 RVA: 0x005AF320 File Offset: 0x005AD520
		public static SecurityToken SecurityTokenForFormsAuthentication(Uri context, string membershipProviderName, string roleProviderName, string username, string password, SPFormsAuthenticationOption options)
		{
			return SPSecurityContext.SecurityTokenForFormsAuthentication(context, membershipProviderName, roleProviderName, username, password, options, null);
		}

		// Token: 0x0600E7DC RID: 59356 RVA: 0x005AF344 File Offset: 0x005AD544
		internal static SecurityToken SecurityTokenForFormsAuthentication(Uri context, string membershipProviderName, string roleProviderName, string username, string password, SPFormsAuthenticationOption options, bool? shouldGenerateCookie)
		{
			return SPSecurityContext.SecurityTokenForFormsAuthentication(context, membershipProviderName, roleProviderName, username, password, options, shouldGenerateCookie, null, null, null, null, null, null);
		}

		// Token: 0x0600E7DD RID: 59357 RVA: 0x005AF390 File Offset: 0x005AD590
		internal static SecurityToken SecurityTokenForFormsAuthentication(Uri context, string membershipProviderName, string roleProviderName, string username, string password, SPFormsAuthenticationOption options, bool? shouldGenerateCookie, SPAuthenticationSessionAttributes? sessionAttributes, SPAuthenticationSessionAttributes? sessionAttributesToUpdate, string sharingSessionId = null, long? lastAttestationTime = null, DateTime? nextCAPolicyCheckTime = null, DateTime? extendedCAPolicyCheckTime = null)
		{
			SecurityToken securityToken = null;
			SecurityToken securityToken2 = SPSecurityContext.CreateFormsUserNameSecurityToken(membershipProviderName, roleProviderName, username, password, options);
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SecurityTokenForFormsAuthentication.TokenOrCookieBuildOrRebuild", TaggingUtilities.ReserveTag(18945024U), TaggingUtilities.ReserveTag(18945025U), TaggingUtilities.ReserveTag(18945026U), SPLogType.Engagement, null))
			{
				using (SecurityContext.RevertToSelf())
				{
					try
					{
						SPRequestSecurityTokenProperties sprequestSecurityTokenProperties = new SPRequestSecurityTokenProperties(SPRequestSecurityTokenPropertiesConstants.FormsAuthenticationOptions, (int)options);
						ULS.SendTraceTag(24474822U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making forms auth call.");
						securityToken = SPSecurityContext.SecurityTokenForContext(context, true, securityToken2, null, null, sprequestSecurityTokenProperties);
						if (spreliabilityMonitor != null)
						{
							spreliabilityMonitor.Success(new Dictionary<string, object>
							{
								{ "ShouldGenerateCookie", sprequestSecurityTokenProperties.ShouldGenerateCookie },
								{
									"FormsAuthenticationOptions",
									(int)options
								}
							});
						}
					}
					catch (FaultException ex)
					{
						if (ex.Code == null || !("FailedToValidateUserNamePassword" == ex.Code.Name))
						{
							if (spreliabilityMonitor != null)
							{
								spreliabilityMonitor.UnexpectedFailure(ex, null);
							}
							throw;
						}
						securityToken = null;
						if (spreliabilityMonitor != null)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18945027U), ex, null);
						}
					}
				}
			}
			return securityToken;
		}

		// Token: 0x0600E7DE RID: 59358 RVA: 0x005AF4DC File Offset: 0x005AD6DC
		public static SecurityToken SecurityTokenForContext(Uri context)
		{
			if (null == context)
			{
				ULS.SendTraceTag(24749251U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The context is null so throwing.");
				throw new ArgumentNullException("context");
			}
			ULS.SendTraceTag(24474823U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Making generic service context call.");
			return SPSecurityContext.SecurityTokenForContext(context, false, null, null, null, null);
		}

		// Token: 0x040091C1 RID: 37313
		private const string CachedTokenKey = "WFE_CachedToken";

		// Token: 0x040091C2 RID: 37314
		private const string IsWindowsTokenCachedKey = "WFE_WindowsTokenCachedKey";

		// Token: 0x040091C3 RID: 37315
		private static Guid GenevaLogForSTSSwitch = new Guid("A278B0D3-0DAF-4086-8D5C-6AEE1242F962");

		// Token: 0x040091C4 RID: 37316
		private static readonly bool s_IsEvalMode = SPServer.LocalServerRole == SPServerRole.SingleServer;

		// Token: 0x040091C5 RID: 37317
		private static RSA s_RsaUseKeyAlgorithm;

		// Token: 0x040091C6 RID: 37318
		private static object s_RsaInitLock = new object();

		// Token: 0x040091C7 RID: 37319
		private static Microsoft.IdentityModel.Protocols.WSTrust.WSTrustChannelFactory s_StsChannelFactory;

		// Token: 0x040091C8 RID: 37320
		private static readonly object s_StsChannelFactoryLockObject = new object();

		// Token: 0x040091C9 RID: 37321
		private static Microsoft.IdentityModel.Protocols.WSTrust.WSTrustChannelFactory s_StsAsymmetricChannelFactory;

		// Token: 0x040091CA RID: 37322
		private static readonly object s_StsAsymmetricChannelFactoryLockObject = new object();

		// Token: 0x040091CB RID: 37323
		private static SecurityToken s_ProcessToken;

		// Token: 0x040091CC RID: 37324
		private static object s_ProcessTokenSyncObject = new object();

		// Token: 0x040091CD RID: 37325
		private static SPSecurityTokenCache s_ServiceSecurityTokenCache;

		// Token: 0x040091CE RID: 37326
		private static readonly object s_ServiceSecurityTokenCacheLockObject = new object();

		// Token: 0x040091CF RID: 37327
		private static bool s_ClaimsToWindowsTokenServiceEnabled;

		// Token: 0x040091D0 RID: 37328
		private static bool s_ClaimsToWindowsTokenServiceSatusChecked;

		// Token: 0x040091D1 RID: 37329
		[ThreadStatic]
		private static bool s_ContextCacheHandleInProgress;
	}
}
