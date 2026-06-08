using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Net;
using System.Security;
using System.Security.Principal;
using System.Threading;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging;

internal static class SPAppDeploymentUtility
{
	internal static void WriteConnectionStringPartsToSecureStore(string targetApplicationId, Guid appInstanceId, SPSite site, NetworkCredential dboCredential, NetworkCredential loginCredential, string groupAccount)
	{
		if (string.IsNullOrEmpty(targetApplicationId))
		{
			throw new ArgumentNullException("targetApplicationId");
		}
		if (dboCredential == null)
		{
			throw new ArgumentNullException("dboCredential");
		}
		SecureStoreHelper secureStoreHelper = new SecureStoreHelper(site);
		SecureStoreHelper.TargetApplication targetApplication = new SecureStoreHelper.TargetApplication();
		targetApplication.Name = targetApplicationId;
		targetApplication.FriendlyName = string.Format(CultureInfo.InvariantCulture, "Credentials for App instance '{0}'", new object[1] { appInstanceId });
		targetApplication.Type = (TargetApplicationType)5;
		targetApplication.ContactEmail = "admin@admin.com";
		List<ITargetApplicationField> list = new List<ITargetApplicationField>(2);
		SecureStoreHelper.TargetApplicationField targetApplicationField = new SecureStoreHelper.TargetApplicationField();
		targetApplicationField.Name = "DBO UserName";
		targetApplicationField.CredentialType = (SecureStoreCredentialType)0;
		targetApplicationField.IsMasked = false;
		SecureStoreHelper.TargetApplicationField targetApplicationField2 = new SecureStoreHelper.TargetApplicationField();
		targetApplicationField2.Name = "DBO Password";
		targetApplicationField2.CredentialType = (SecureStoreCredentialType)1;
		targetApplicationField2.IsMasked = true;
		list.Add((ITargetApplicationField)(object)targetApplicationField);
		list.Add((ITargetApplicationField)(object)targetApplicationField2);
		if (loginCredential != null)
		{
			SecureStoreHelper.TargetApplicationField targetApplicationField3 = new SecureStoreHelper.TargetApplicationField();
			targetApplicationField3.Name = "Login UserName";
			targetApplicationField3.CredentialType = (SecureStoreCredentialType)4;
			targetApplicationField3.IsMasked = false;
			SecureStoreHelper.TargetApplicationField targetApplicationField4 = new SecureStoreHelper.TargetApplicationField();
			targetApplicationField4.Name = "Login Password";
			targetApplicationField4.CredentialType = (SecureStoreCredentialType)4;
			targetApplicationField4.IsMasked = true;
			list.Add((ITargetApplicationField)(object)targetApplicationField3);
			list.Add((ITargetApplicationField)(object)targetApplicationField4);
		}
		List<SPClaim> adminClaims = new List<SPClaim>();
		List<SPClaim> list2 = new List<SPClaim>(1);
		SPClaim currentUserClaim = GetCurrentUserClaim();
		list2.Add(currentUserClaim);
		if (!string.IsNullOrEmpty(groupAccount))
		{
			SPClaim sPClaim = SPClaimProviderManager.Local.ConvertIdentifierToClaim(groupAccount, SPIdentifierTypes.WindowsSamAccountName);
			if (!currentUserClaim.Equals(sPClaim))
			{
				list2.Add(sPClaim);
			}
		}
		secureStoreHelper.EnsureTargetApplication((ITargetApplicationDefinition)(object)targetApplication, list, adminClaims, list2, addSystemClaim: true, out var _);
		List<ISecureStoreCredential> list3 = new List<ISecureStoreCredential>(1);
		using SecureStoreHelper.SecureStoreCredential secureStoreCredential = new SecureStoreHelper.SecureStoreCredential();
		using SecureStoreHelper.SecureStoreCredential secureStoreCredential2 = new SecureStoreHelper.SecureStoreCredential();
		using SecureStoreHelper.SecureStoreCredential secureStoreCredential3 = new SecureStoreHelper.SecureStoreCredential();
		using SecureStoreHelper.SecureStoreCredential secureStoreCredential4 = new SecureStoreHelper.SecureStoreCredential();
		secureStoreCredential.Credential = SPSecureString.FromString(dboCredential.UserName);
		secureStoreCredential.CredentialType = (SecureStoreCredentialType)0;
		secureStoreCredential2.Credential = dboCredential.SecurePassword;
		secureStoreCredential2.CredentialType = (SecureStoreCredentialType)1;
		list3.Add((ISecureStoreCredential)(object)secureStoreCredential);
		list3.Add((ISecureStoreCredential)(object)secureStoreCredential2);
		if (loginCredential != null)
		{
			secureStoreCredential3.Credential = SPSecureString.FromString(loginCredential.UserName);
			secureStoreCredential3.CredentialType = (SecureStoreCredentialType)4;
			secureStoreCredential4.Credential = loginCredential.SecurePassword;
			secureStoreCredential4.CredentialType = (SecureStoreCredentialType)4;
			list3.Add((ISecureStoreCredential)(object)secureStoreCredential3);
			list3.Add((ISecureStoreCredential)(object)secureStoreCredential4);
		}
		secureStoreHelper.SetGroupCredentials(targetApplicationId, list3);
	}

	internal static void GetConnectionStringPartsFromSecureStore(string targetApplicationId, SPSite site, out string userName, out SecureString password)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected I4, but got Unknown
		userName = null;
		password = null;
		SecureStoreHelper secureStoreHelper = new SecureStoreHelper(site);
		SecureStoreCredentialCollection restrictedCredentials = secureStoreHelper.GetRestrictedCredentials(targetApplicationId);
		try
		{
			if (restrictedCredentials == null)
			{
				return;
			}
			foreach (ISecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)restrictedCredentials)
			{
				if (item != null)
				{
					SecureStoreCredentialType credentialType = item.CredentialType;
					switch ((int)credentialType)
					{
					case 0:
						userName = SPSecureString.ToString(item.Credential);
						break;
					case 1:
						password = item.Credential.Copy();
						break;
					case 4:
						ULS.SendTraceTag(2146321u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppDeploymentUtility: GetConnectionStringPartsFromSecureStore: found generic credential.");
						break;
					}
				}
			}
		}
		finally
		{
			((IDisposable)restrictedCredentials)?.Dispose();
		}
	}

	internal static void DeleteSecureStoreTargetApplication(string sssTargetAppId, SPServiceContext context)
	{
		SecureStoreHelper secureStoreHelper = new SecureStoreHelper(context);
		secureStoreHelper.DeleteTargetApplication(sssTargetAppId);
	}

	internal static SPClaim GetCurrentUserClaim()
	{
		SPClaim result = null;
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (val != null)
		{
			result = SPClaimProviderManager.Local.DecodeClaim(SPClaimProviderManager.Local.GetUserIdentifierEncodedClaim((IIdentity)val));
		}
		else if (!string.IsNullOrEmpty(Thread.CurrentPrincipal.Identity.Name))
		{
			result = SPClaimProviderManager.Local.ConvertIdentifierToClaim(Thread.CurrentPrincipal.Identity.Name, SPIdentifierTypes.WindowsSamAccountName);
		}
		else if (!string.IsNullOrEmpty(WindowsIdentity.GetCurrent().Name))
		{
			result = SPClaimProviderManager.Local.ConvertIdentifierToClaim(WindowsIdentity.GetCurrent().Name, SPIdentifierTypes.WindowsSamAccountName);
		}
		return result;
	}

	internal static bool ArePreviewFeaturesEnabled(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		using (new SPMonitoredScope("SPAppDeploymentUtility: ArePreviewFeaturesEnabled"))
		{
			bool result;
			if (site.SiteSubscription == null)
			{
				ULS.SendTraceTag(2429329u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppDeploymentUtility: ArePreviewFeaturesEnabled: site.SiteSubscription is null, returning true.");
				result = true;
			}
			else
			{
				ULS.SendTraceTag(2429330u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppDeploymentUtility: ArePreviewFeaturesEnabled: site.SiteSubscription is not null, checking tenant admin.");
				result = SPTenantAdmin.CheckTenantPreviewFeaturesEnabled(site.SiteSubscription);
			}
			ULS.SendTraceTag(2429331u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppDeploymentUtility: ArePreviewFeaturesEnabled: enabled={0}.", result.ToString());
			return result;
		}
	}

	internal static bool IsDatabaseProviderEnabled(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		bool result = DatabaseProviderSettings.IsEnabled(site.SiteSubscription);
		ULS.SendTraceTag(4485155u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppDeploymentUtility: IsDatabaseProviderEnabled: enabled={0}.", result.ToString());
		return result;
	}
}
