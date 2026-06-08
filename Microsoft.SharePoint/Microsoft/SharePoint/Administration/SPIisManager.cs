using System;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000773 RID: 1907
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	internal static class SPIisManager
	{
		// Token: 0x06004A5D RID: 19037 RVA: 0x00245360 File Offset: 0x00243560
		public static void ProvisionApplicationPool(string name, IdentityType identityType, SPIisApplicationPoolSettings settings)
		{
			SecurityIdentifier securityIdentifier;
			switch (identityType)
			{
			case IdentityType.LocalSystem:
				securityIdentifier = new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);
				break;
			case IdentityType.LocalService:
				securityIdentifier = new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null);
				break;
			case IdentityType.NetworkService:
				securityIdentifier = new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null);
				break;
			default:
				throw new ArgumentOutOfRangeException("identityType");
			}
			SPIisManager.ProvisionApplicationPool(name, securityIdentifier, null, settings);
		}

		// Token: 0x06004A5E RID: 19038 RVA: 0x002453B8 File Offset: 0x002435B8
		public static void ProvisionApplicationPool(string name, SecurityIdentifier sid, SPIisApplicationPoolSettings settings)
		{
			SPIisManager.ProvisionApplicationPool(name, sid, null, settings);
		}

		// Token: 0x06004A5F RID: 19039 RVA: 0x002453C3 File Offset: 0x002435C3
		public static void ProvisionApplicationPool(string name, SPManagedAccount managedAccount, SPIisApplicationPoolSettings settings)
		{
			managedAccount.ProvisionIisApplicationPool(name, settings);
		}

		// Token: 0x06004A60 RID: 19040 RVA: 0x002453D0 File Offset: 0x002435D0
		public static void ProvisionApplicationPool(string name, SecurityIdentifier sid, SecureString password, SPIisApplicationPoolSettings settings)
		{
			string text = SPSecureString.ToString(password);
			if (SPIisManager.ProvisionLocally)
			{
				SPIisProvisioningAssistant.ProvisionApplicationPool(name, sid, text, settings);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoProvisionIisApplicationPool(name, (null == sid) ? null : sid.ToString(), text, SPIisApplicationPoolSettings.MarshalForAdminService(settings));
		}

		// Token: 0x06004A61 RID: 19041 RVA: 0x0024541C File Offset: 0x0024361C
		public static void UnprovisionApplicationPool(string name)
		{
			if (SPIisManager.ProvisionLocally)
			{
				SPIisProvisioningAssistant.UnprovisionApplicationPool(name);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoUnprovisionIisApplicationPool(name);
		}

		// Token: 0x06004A62 RID: 19042 RVA: 0x00245444 File Offset: 0x00243644
		public static void ProvisionSite(string name, string physicalPath, string applicationPoolName, SPIisSiteSettings settings)
		{
			if (SPIisManager.ProvisionLocally)
			{
				SPIisProvisioningAssistant.ProvisionSite(name, physicalPath, applicationPoolName, settings);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoProvisionIisSite(name, physicalPath, applicationPoolName, SPIisSiteSettings.MarshalForAdminService(settings));
		}

		// Token: 0x06004A63 RID: 19043 RVA: 0x00245478 File Offset: 0x00243678
		public static void UnprovisionSite(string name, bool removeApplicationPools)
		{
			if (SPIisManager.ProvisionLocally)
			{
				SPIisProvisioningAssistant.UnprovisionSite(name, removeApplicationPools);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoUnprovisionIisWebSite(name, removeApplicationPools);
		}

		// Token: 0x06004A64 RID: 19044 RVA: 0x002454A4 File Offset: 0x002436A4
		public static void ProvisionApplication(string siteName, string path, string physicalPath, string applicationPoolName, SPIisApplicationSettings settings)
		{
			if (SPIisManager.ProvisionLocally)
			{
				SPIisProvisioningAssistant.ProvisionApplication(siteName, path, physicalPath, applicationPoolName, settings);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoProvisionIisApplication(siteName, path, physicalPath, applicationPoolName, SPIisApplicationSettings.MarshalForAdminService(settings));
		}

		// Token: 0x06004A65 RID: 19045 RVA: 0x002454DC File Offset: 0x002436DC
		public static void UnprovisionApplication(string siteName, string path, bool removeApplicationPool)
		{
			if (SPIisManager.ProvisionLocally)
			{
				SPIisProvisioningAssistant.UnprovisionApplication(siteName, path, removeApplicationPool);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoUnprovisionIisApplication(siteName, path, removeApplicationPool);
		}

		// Token: 0x17001455 RID: 5205
		// (get) Token: 0x06004A66 RID: 19046 RVA: 0x00245508 File Offset: 0x00243708
		private static bool ProvisionLocally
		{
			get
			{
				return SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin();
			}
		}
	}
}
