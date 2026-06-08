using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B47 RID: 2887
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPIisWebServiceAuthorizationManager : IdentityModelServiceAuthorizationManager
	{
		// Token: 0x06007B81 RID: 31617 RVA: 0x0038BD13 File Offset: 0x00389F13
		internal SPIisWebServiceAuthorizationManager(SPServiceAuthenticationMode authenticationMode)
		{
			if (authenticationMode != SPServiceAuthenticationMode.Claims)
			{
				throw new ArgumentOutOfRangeException("authenticationMode");
			}
			this.m_AuthenticationMode = authenticationMode;
		}

		// Token: 0x06007B82 RID: 31618 RVA: 0x0038BD30 File Offset: 0x00389F30
		private bool CheckApplication(out SPIisWebServiceApplicationAcl acl, out string logString)
		{
			SPIisWebServiceApplication spiisWebServiceApplication = SPIisWebServiceApplication.Current;
			logString = "SPIisWebServiceApplication";
			acl = null;
			bool flag;
			if (null == spiisWebServiceApplication)
			{
				flag = false;
				ULS.SendTraceTag(1431262U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPIisWebServiceAuthorizationManager: Missing SPIisWebServiceApplication.");
			}
			else
			{
				logString = string.Format(CultureInfo.InvariantCulture, "SPIisWebServiceApplication with name '{0}' and type '{1}'", new object[]
				{
					spiisWebServiceApplication.Name ?? string.Empty,
					spiisWebServiceApplication.GetType().FullName
				});
				SPIisWebServiceApplicationAcl internalAcl;
				acl = (internalAcl = spiisWebServiceApplication.InternalAcl);
				if (internalAcl == null)
				{
					flag = false;
					ULS.SendTraceTag(1431263U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPIisWebServiceAuthorizationManager: {0} is missing it's ACL.", new object[] { logString });
				}
				else
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06007B83 RID: 31619 RVA: 0x0038BDE8 File Offset: 0x00389FE8
		private bool CheckServiceSecurityContext(string applicationLogString, out IClaimsIdentity serviceSecurityContextIdentity)
		{
			if (applicationLogString == null)
			{
				throw new ArgumentNullException("applicationLogString");
			}
			bool flag = false;
			serviceSecurityContextIdentity = null;
			ServiceSecurityContext serviceSecurityContext;
			if ((serviceSecurityContext = ServiceSecurityContext.Current) == null)
			{
				ULS.SendTraceTag(1431264U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPIisWebServiceAuthorizationManager: Missing ServiceSecurityContext in call to {0}.", new object[] { applicationLogString });
			}
			else if (serviceSecurityContext.PrimaryIdentity == null)
			{
				ULS.SendTraceTag(1431265U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPIisWebServiceAuthorizationManager: {0} received request with ServiceSecurityContext whose primary identity is null.", new object[] { applicationLogString });
			}
			else
			{
				IClaimsIdentity claimsIdentity;
				serviceSecurityContextIdentity = (claimsIdentity = serviceSecurityContext.PrimaryIdentity as IClaimsIdentity);
				if (claimsIdentity == null)
				{
					ULS.SendTraceTag(1431266U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPIisWebServiceAuthorizationManager: {0} received request with ServiceSecurityContext whose primary identity is not a claims identity but a '{1}' identity.", new object[]
					{
						applicationLogString,
						serviceSecurityContext.PrimaryIdentity.GetType().FullName
					});
				}
				else
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06007B84 RID: 31620 RVA: 0x0038BEB8 File Offset: 0x0038A0B8
		private HashSet<string> GetActorEncodedClaims(IClaimsIdentity serviceSecurityContextIdentity, out IClaimsIdentity actorIdentity)
		{
			if (serviceSecurityContextIdentity == null)
			{
				throw new ArgumentNullException("serviceSecurityContextIdentity");
			}
			HashSet<string> hashSet = null;
			actorIdentity = serviceSecurityContextIdentity;
			IClaimsIdentity actor;
			while ((actor = actorIdentity.Actor) != null)
			{
				actorIdentity = actor;
			}
			if (actorIdentity == null)
			{
				ULS.SendTraceTag(2187717U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIisWebServiceAuthorizationManager: Actor identity is missing.");
				actorIdentity = null;
			}
			else if (actorIdentity.Claims == null)
			{
				ULS.SendTraceTag(1431296U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIisWebServiceAuthorizationManager: Actor identity has no claims.");
				actorIdentity = null;
			}
			else if (actorIdentity.Claims.Count == 0)
			{
				ULS.SendTraceTag(1431297U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIisWebServiceAuthorizationManager: Actor identity has zero claims.");
				actorIdentity = null;
			}
			else
			{
				ULS.SendTraceTag(1431267U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIisWebServiceAuthorizationManager: Using identity '{0}' as the actor identity.", new object[] { actorIdentity.Name ?? string.Empty });
				hashSet = new HashSet<string>();
				foreach (Claim claim in actorIdentity.Claims)
				{
					if (SPClaimEncodingManager.IsClaimEncodable(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer))
					{
						string text = SPClaimEncodingManager.EncodeClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
						ULS.SendTraceTag(1431298U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "SPIisWebServiceAuthorizationManager: Actor identity '{0}' has claim '{1}'.", new object[]
						{
							actorIdentity.Name ?? string.Empty,
							text
						});
						hashSet.Add(text);
					}
					else
					{
						ULS.SendTraceTag(1431299U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "SPIisWebServiceAuthorizationManager: Actor identity '{0}' has un-encodable claim with type '{1}', value '{2}', value type '{3}', issuer '{4}' and original issuer '{5}'.", new object[] { actorIdentity.Name, claim.ClaimType, claim.Value, claim.ValueType, claim.Issuer, claim.OriginalIssuer });
					}
				}
				if (hashSet.Count == 0)
				{
					ULS.SendTraceTag(1431300U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Actor identity '{0}' no encodable claims.", new object[] { actorIdentity.Name ?? string.Empty });
					hashSet = null;
					actorIdentity = null;
				}
			}
			return hashSet;
		}

		// Token: 0x06007B85 RID: 31621 RVA: 0x0038C104 File Offset: 0x0038A304
		private bool PerformAclCheckAgainstClaimSet(SPIisWebServiceApplicationAcl acl, HashSet<string> claimSet, string identityName)
		{
			if (acl == null)
			{
				throw new ArgumentNullException("acl");
			}
			if (claimSet == null)
			{
				throw new ArgumentNullException("claimSet");
			}
			bool flag = false;
			foreach (SPAce<SPIisWebServiceApplicationRights> space in acl)
			{
				ULS.SendTraceTag(1431301U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "SPIisWebServiceAuthorizationManager: Checking actor identity '{0}' for claim '{1}'.", new object[] { identityName, space.PrincipalName });
				if (claimSet.Contains(space.PrincipalName))
				{
					flag = (space.GrantRightsMask & SPIisWebServiceApplicationRights.Read) > SPIisWebServiceApplicationRights.None;
					if (flag)
					{
						ULS.SendTraceTag(1431302U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "SPIisWebServiceAuthorizationManager: Actor identity '{0}' has claim '{1}' with at least read rights.", new object[] { identityName, space.PrincipalName });
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x06007B86 RID: 31622 RVA: 0x0038C1F4 File Offset: 0x0038A3F4
		protected override bool CheckAccessCore(OperationContext operationContext)
		{
			bool flag = false;
			bool flag2;
			using (new SPMonitoredScope("SPIisWebServiceAuthorizationManager.CheckAccessCore"))
			{
				string text = "SPIisWebServiceApplication";
				try
				{
					SPIisWebServiceApplicationAcl spiisWebServiceApplicationAcl = null;
					IClaimsIdentity claimsIdentity = null;
					IClaimsIdentity claimsIdentity2 = null;
					if (this.CheckApplication(out spiisWebServiceApplicationAcl, out text) && this.CheckServiceSecurityContext(text, out claimsIdentity))
					{
						if (this.m_AuthenticationMode != SPServiceAuthenticationMode.Claims)
						{
							ULS.SendTraceTag(1431303U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPIisWebServiceAuthorizationManager: {0} is using authentication mode '{1}' which is not supported.", new object[] { text, this.m_AuthenticationMode });
							throw new NotSupportedException(SPResource.GetString("WebSvc_AuthenticationModeNotSupported", new object[0]));
						}
						HashSet<string> actorEncodedClaims;
						if ((actorEncodedClaims = this.GetActorEncodedClaims(claimsIdentity, out claimsIdentity2)) == null)
						{
							ULS.SendTraceTag(1431304U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPIisWebServiceAuthorizationManager: {0} received request with ServiceSecurityContext whose primary identity has no valid data to check against ACL.", new object[] { text });
						}
						else
						{
							flag = this.PerformAclCheckAgainstClaimSet(spiisWebServiceApplicationAcl, actorEncodedClaims, claimsIdentity2.Name ?? string.Empty);
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1431305U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPIisWebServiceAuthorizationManager: {0} call caused an exception. Exception: '{1}'", new object[] { text, ex });
					throw;
				}
				flag2 = flag;
			}
			return flag2;
		}

		// Token: 0x04004599 RID: 17817
		private SPServiceAuthenticationMode m_AuthenticationMode;
	}
}
