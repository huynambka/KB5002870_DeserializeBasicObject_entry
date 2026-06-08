using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPIisWebServiceAuthorizationManager : IdentityModelServiceAuthorizationManager
{
	private SPServiceAuthenticationMode m_AuthenticationMode;

	internal SPIisWebServiceAuthorizationManager(SPServiceAuthenticationMode authenticationMode)
	{
		if (authenticationMode != SPServiceAuthenticationMode.Claims)
		{
			throw new ArgumentOutOfRangeException("authenticationMode");
		}
		m_AuthenticationMode = authenticationMode;
	}

	private bool CheckApplication(out SPIisWebServiceApplicationAcl acl, out string logString)
	{
		bool flag = false;
		SPIisWebServiceApplication current = SPIisWebServiceApplication.Current;
		logString = "SPIisWebServiceApplication";
		acl = null;
		if (null == current)
		{
			flag = false;
			ULS.SendTraceTag(1431262u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPIisWebServiceAuthorizationManager: Missing SPIisWebServiceApplication.");
		}
		else
		{
			logString = string.Format(CultureInfo.InvariantCulture, "SPIisWebServiceApplication with name '{0}' and type '{1}'", new object[2]
			{
				current.Name ?? string.Empty,
				current.GetType().FullName
			});
			if ((acl = current.InternalAcl) == null)
			{
				flag = false;
				ULS.SendTraceTag(1431263u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPIisWebServiceAuthorizationManager: {0} is missing it's ACL.", logString);
			}
			else
			{
				flag = true;
			}
		}
		return flag;
	}

	private bool CheckServiceSecurityContext(string applicationLogString, out IClaimsIdentity serviceSecurityContextIdentity)
	{
		if (applicationLogString == null)
		{
			throw new ArgumentNullException("applicationLogString");
		}
		bool result = false;
		ServiceSecurityContext serviceSecurityContext = null;
		serviceSecurityContextIdentity = null;
		if ((serviceSecurityContext = ServiceSecurityContext.Current) == null)
		{
			ULS.SendTraceTag(1431264u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPIisWebServiceAuthorizationManager: Missing ServiceSecurityContext in call to {0}.", applicationLogString);
		}
		else if (serviceSecurityContext.PrimaryIdentity == null)
		{
			ULS.SendTraceTag(1431265u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPIisWebServiceAuthorizationManager: {0} received request with ServiceSecurityContext whose primary identity is null.", applicationLogString);
		}
		else
		{
			IIdentity primaryIdentity = serviceSecurityContext.PrimaryIdentity;
			if ((serviceSecurityContextIdentity = (IClaimsIdentity)((primaryIdentity is IClaimsIdentity) ? primaryIdentity : null)) == null)
			{
				ULS.SendTraceTag(1431266u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPIisWebServiceAuthorizationManager: {0} received request with ServiceSecurityContext whose primary identity is not a claims identity but a '{1}' identity.", applicationLogString, serviceSecurityContext.PrimaryIdentity.GetType().FullName);
			}
			else
			{
				result = true;
			}
		}
		return result;
	}

	private HashSet<string> GetActorEncodedClaims(IClaimsIdentity serviceSecurityContextIdentity, out IClaimsIdentity actorIdentity)
	{
		if (serviceSecurityContextIdentity == null)
		{
			throw new ArgumentNullException("serviceSecurityContextIdentity");
		}
		HashSet<string> hashSet = null;
		actorIdentity = serviceSecurityContextIdentity;
		IClaimsIdentity val = null;
		while ((val = actorIdentity.Actor) != null)
		{
			actorIdentity = val;
		}
		if (actorIdentity == null)
		{
			ULS.SendTraceTag(2187717u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIisWebServiceAuthorizationManager: Actor identity is missing.");
			actorIdentity = null;
		}
		else if (actorIdentity.Claims == null)
		{
			ULS.SendTraceTag(1431296u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIisWebServiceAuthorizationManager: Actor identity has no claims.");
			actorIdentity = null;
		}
		else if (actorIdentity.Claims.Count == 0)
		{
			ULS.SendTraceTag(1431297u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIisWebServiceAuthorizationManager: Actor identity has zero claims.");
			actorIdentity = null;
		}
		else
		{
			ULS.SendTraceTag(1431267u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIisWebServiceAuthorizationManager: Using identity '{0}' as the actor identity.", ((IIdentity)actorIdentity).Name ?? string.Empty);
			hashSet = new HashSet<string>();
			foreach (Claim claim in actorIdentity.Claims)
			{
				if (SPClaimEncodingManager.IsClaimEncodable(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer))
				{
					string text = SPClaimEncodingManager.EncodeClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
					ULS.SendTraceTag(1431298u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "SPIisWebServiceAuthorizationManager: Actor identity '{0}' has claim '{1}'.", ((IIdentity)actorIdentity).Name ?? string.Empty, text);
					hashSet.Add(text);
				}
				else
				{
					ULS.SendTraceTag(1431299u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "SPIisWebServiceAuthorizationManager: Actor identity '{0}' has un-encodable claim with type '{1}', value '{2}', value type '{3}', issuer '{4}' and original issuer '{5}'.", ((IIdentity)actorIdentity).Name, claim.ClaimType, claim.Value, claim.ValueType, claim.Issuer, claim.OriginalIssuer);
				}
			}
			if (hashSet.Count == 0)
			{
				ULS.SendTraceTag(1431300u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Actor identity '{0}' no encodable claims.", ((IIdentity)actorIdentity).Name ?? string.Empty);
				hashSet = null;
				actorIdentity = null;
			}
		}
		return hashSet;
	}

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
		foreach (SPAce<SPIisWebServiceApplicationRights> item in acl)
		{
			ULS.SendTraceTag(1431301u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "SPIisWebServiceAuthorizationManager: Checking actor identity '{0}' for claim '{1}'.", identityName, item.PrincipalName);
			if (claimSet.Contains(item.PrincipalName))
			{
				flag = (item.GrantRightsMask & SPIisWebServiceApplicationRights.Read) != 0;
				if (flag)
				{
					ULS.SendTraceTag(1431302u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "SPIisWebServiceAuthorizationManager: Actor identity '{0}' has claim '{1}' with at least read rights.", identityName, item.PrincipalName);
					break;
				}
			}
		}
		return flag;
	}

	protected override bool CheckAccessCore(OperationContext operationContext)
	{
		bool result = false;
		using (new SPMonitoredScope("SPIisWebServiceAuthorizationManager.CheckAccessCore"))
		{
			string logString = "SPIisWebServiceApplication";
			try
			{
				SPIisWebServiceApplicationAcl acl = null;
				IClaimsIdentity serviceSecurityContextIdentity = null;
				IClaimsIdentity actorIdentity = null;
				HashSet<string> hashSet = null;
				if (CheckApplication(out acl, out logString) && CheckServiceSecurityContext(logString, out serviceSecurityContextIdentity))
				{
					if (m_AuthenticationMode != SPServiceAuthenticationMode.Claims)
					{
						ULS.SendTraceTag(1431303u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPIisWebServiceAuthorizationManager: {0} is using authentication mode '{1}' which is not supported.", logString, m_AuthenticationMode);
						throw new NotSupportedException(SPResource.GetString("WebSvc_AuthenticationModeNotSupported"));
					}
					if ((hashSet = GetActorEncodedClaims(serviceSecurityContextIdentity, out actorIdentity)) == null)
					{
						ULS.SendTraceTag(1431304u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPIisWebServiceAuthorizationManager: {0} received request with ServiceSecurityContext whose primary identity has no valid data to check against ACL.", logString);
					}
					else
					{
						result = PerformAclCheckAgainstClaimSet(acl, hashSet, ((IIdentity)actorIdentity).Name ?? string.Empty);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1431305u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPIisWebServiceAuthorizationManager: {0} call caused an exception. Exception: '{1}'", logString, ex);
				throw;
			}
			return result;
		}
	}
}
