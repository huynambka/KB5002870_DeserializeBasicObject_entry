using System;
using System.Collections.Generic;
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

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D84 RID: 7556
	internal static class SPAppDeploymentUtility
	{
		// Token: 0x06012A79 RID: 76409 RVA: 0x007250C4 File Offset: 0x007232C4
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
			targetApplication.FriendlyName = string.Format(CultureInfo.InvariantCulture, "Credentials for App instance '{0}'", new object[] { appInstanceId });
			targetApplication.Type = TargetApplicationType.RestrictedGroup;
			targetApplication.ContactEmail = "admin@admin.com";
			List<ITargetApplicationField> list = new List<ITargetApplicationField>(2);
			SecureStoreHelper.TargetApplicationField targetApplicationField = new SecureStoreHelper.TargetApplicationField();
			targetApplicationField.Name = "DBO UserName";
			targetApplicationField.CredentialType = SecureStoreCredentialType.UserName;
			targetApplicationField.IsMasked = false;
			SecureStoreHelper.TargetApplicationField targetApplicationField2 = new SecureStoreHelper.TargetApplicationField();
			targetApplicationField2.Name = "DBO Password";
			targetApplicationField2.CredentialType = SecureStoreCredentialType.Password;
			targetApplicationField2.IsMasked = true;
			list.Add(targetApplicationField);
			list.Add(targetApplicationField2);
			if (loginCredential != null)
			{
				SecureStoreHelper.TargetApplicationField targetApplicationField3 = new SecureStoreHelper.TargetApplicationField();
				targetApplicationField3.Name = "Login UserName";
				targetApplicationField3.CredentialType = SecureStoreCredentialType.Generic;
				targetApplicationField3.IsMasked = false;
				SecureStoreHelper.TargetApplicationField targetApplicationField4 = new SecureStoreHelper.TargetApplicationField();
				targetApplicationField4.Name = "Login Password";
				targetApplicationField4.CredentialType = SecureStoreCredentialType.Generic;
				targetApplicationField4.IsMasked = true;
				list.Add(targetApplicationField3);
				list.Add(targetApplicationField4);
			}
			List<SPClaim> list2 = new List<SPClaim>();
			List<SPClaim> list3 = new List<SPClaim>(1);
			SPClaim currentUserClaim = SPAppDeploymentUtility.GetCurrentUserClaim();
			list3.Add(currentUserClaim);
			if (!string.IsNullOrEmpty(groupAccount))
			{
				SPClaim spclaim = SPClaimProviderManager.Local.ConvertIdentifierToClaim(groupAccount, SPIdentifierTypes.WindowsSamAccountName);
				if (!currentUserClaim.Equals(spclaim))
				{
					list3.Add(spclaim);
				}
			}
			bool flag;
			secureStoreHelper.EnsureTargetApplication(targetApplication, list, list2, list3, true, out flag);
			List<ISecureStoreCredential> list4 = new List<ISecureStoreCredential>(1);
			using (SecureStoreHelper.SecureStoreCredential secureStoreCredential = new SecureStoreHelper.SecureStoreCredential())
			{
				using (SecureStoreHelper.SecureStoreCredential secureStoreCredential2 = new SecureStoreHelper.SecureStoreCredential())
				{
					using (SecureStoreHelper.SecureStoreCredential secureStoreCredential3 = new SecureStoreHelper.SecureStoreCredential())
					{
						using (SecureStoreHelper.SecureStoreCredential secureStoreCredential4 = new SecureStoreHelper.SecureStoreCredential())
						{
							secureStoreCredential.Credential = SPSecureString.FromString(dboCredential.UserName);
							secureStoreCredential.CredentialType = SecureStoreCredentialType.UserName;
							secureStoreCredential2.Credential = dboCredential.SecurePassword;
							secureStoreCredential2.CredentialType = SecureStoreCredentialType.Password;
							list4.Add(secureStoreCredential);
							list4.Add(secureStoreCredential2);
							if (loginCredential != null)
							{
								secureStoreCredential3.Credential = SPSecureString.FromString(loginCredential.UserName);
								secureStoreCredential3.CredentialType = SecureStoreCredentialType.Generic;
								secureStoreCredential4.Credential = loginCredential.SecurePassword;
								secureStoreCredential4.CredentialType = SecureStoreCredentialType.Generic;
								list4.Add(secureStoreCredential3);
								list4.Add(secureStoreCredential4);
							}
							secureStoreHelper.SetGroupCredentials(targetApplicationId, list4);
						}
					}
				}
			}
		}

		// Token: 0x06012A7A RID: 76410 RVA: 0x00725370 File Offset: 0x00723570
		internal static void GetConnectionStringPartsFromSecureStore(string targetApplicationId, SPSite site, out string userName, out SecureString password)
		{
			userName = null;
			password = null;
			SecureStoreHelper secureStoreHelper = new SecureStoreHelper(site);
			using (SecureStoreCredentialCollection restrictedCredentials = secureStoreHelper.GetRestrictedCredentials(targetApplicationId))
			{
				if (restrictedCredentials != null)
				{
					foreach (ISecureStoreCredential secureStoreCredential in restrictedCredentials)
					{
						if (secureStoreCredential != null)
						{
							switch (secureStoreCredential.CredentialType)
							{
							case SecureStoreCredentialType.UserName:
								userName = SPSecureString.ToString(secureStoreCredential.Credential);
								break;
							case SecureStoreCredentialType.Password:
								password = secureStoreCredential.Credential.Copy();
								break;
							case SecureStoreCredentialType.Generic:
								ULS.SendTraceTag(2146321U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppDeploymentUtility: GetConnectionStringPartsFromSecureStore: found generic credential.");
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x06012A7B RID: 76411 RVA: 0x00725440 File Offset: 0x00723640
		internal static void DeleteSecureStoreTargetApplication(string sssTargetAppId, SPServiceContext context)
		{
			SecureStoreHelper secureStoreHelper = new SecureStoreHelper(context);
			secureStoreHelper.DeleteTargetApplication(sssTargetAppId);
		}

		// Token: 0x06012A7C RID: 76412 RVA: 0x0072545C File Offset: 0x0072365C
		internal static SPClaim GetCurrentUserClaim()
		{
			SPClaim spclaim = null;
			IClaimsIdentity claimsIdentity = Thread.CurrentPrincipal.Identity as IClaimsIdentity;
			if (claimsIdentity != null)
			{
				spclaim = SPClaimProviderManager.Local.DecodeClaim(SPClaimProviderManager.Local.GetUserIdentifierEncodedClaim(claimsIdentity));
			}
			else if (!string.IsNullOrEmpty(Thread.CurrentPrincipal.Identity.Name))
			{
				spclaim = SPClaimProviderManager.Local.ConvertIdentifierToClaim(Thread.CurrentPrincipal.Identity.Name, SPIdentifierTypes.WindowsSamAccountName);
			}
			else if (!string.IsNullOrEmpty(WindowsIdentity.GetCurrent().Name))
			{
				spclaim = SPClaimProviderManager.Local.ConvertIdentifierToClaim(WindowsIdentity.GetCurrent().Name, SPIdentifierTypes.WindowsSamAccountName);
			}
			return spclaim;
		}

		// Token: 0x06012A7D RID: 76413 RVA: 0x007254F4 File Offset: 0x007236F4
		internal static bool ArePreviewFeaturesEnabled(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			bool flag2;
			using (new SPMonitoredScope("SPAppDeploymentUtility: ArePreviewFeaturesEnabled"))
			{
				bool flag;
				if (site.SiteSubscription == null)
				{
					ULS.SendTraceTag(2429329U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppDeploymentUtility: ArePreviewFeaturesEnabled: site.SiteSubscription is null, returning true.");
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(2429330U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppDeploymentUtility: ArePreviewFeaturesEnabled: site.SiteSubscription is not null, checking tenant admin.");
					flag = SPTenantAdmin.CheckTenantPreviewFeaturesEnabled(site.SiteSubscription);
				}
				ULS.SendTraceTag(2429331U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppDeploymentUtility: ArePreviewFeaturesEnabled: enabled={0}.", new object[] { flag.ToString() });
				flag2 = flag;
			}
			return flag2;
		}

		// Token: 0x06012A7E RID: 76414 RVA: 0x007255A8 File Offset: 0x007237A8
		internal static bool IsDatabaseProviderEnabled(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			bool flag = DatabaseProviderSettings.IsEnabled(site.SiteSubscription);
			ULS.SendTraceTag(4485155U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppDeploymentUtility: IsDatabaseProviderEnabled: enabled={0}.", new object[] { flag.ToString() });
			return flag;
		}
	}
}
