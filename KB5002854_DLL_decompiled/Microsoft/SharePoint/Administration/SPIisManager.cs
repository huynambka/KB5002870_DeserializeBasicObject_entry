using System;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal static class SPIisManager
{
	private static bool ProvisionLocally => SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin();

	public static void ProvisionApplicationPool(string name, IdentityType identityType, SPIisApplicationPoolSettings settings)
	{
		ProvisionApplicationPool(name, identityType switch
		{
			IdentityType.NetworkService => new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), 
			IdentityType.LocalService => new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null), 
			IdentityType.LocalSystem => new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), 
			_ => throw new ArgumentOutOfRangeException("identityType"), 
		}, null, settings);
	}

	public static void ProvisionApplicationPool(string name, SecurityIdentifier sid, SPIisApplicationPoolSettings settings)
	{
		ProvisionApplicationPool(name, sid, null, settings);
	}

	public static void ProvisionApplicationPool(string name, SPManagedAccount managedAccount, SPIisApplicationPoolSettings settings)
	{
		managedAccount.ProvisionIisApplicationPool(name, settings);
	}

	public static void ProvisionApplicationPool(string name, SecurityIdentifier sid, SecureString password, SPIisApplicationPoolSettings settings)
	{
		string text = SPSecureString.ToString(password);
		if (ProvisionLocally)
		{
			SPIisProvisioningAssistant.ProvisionApplicationPool(name, sid, text, settings);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		administrationOperation.DoProvisionIisApplicationPool(name, (null == sid) ? null : sid.ToString(), text, SPIisApplicationPoolSettings.MarshalForAdminService(settings));
	}

	public static void UnprovisionApplicationPool(string name)
	{
		if (ProvisionLocally)
		{
			SPIisProvisioningAssistant.UnprovisionApplicationPool(name);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		administrationOperation.DoUnprovisionIisApplicationPool(name);
	}

	public static void ProvisionSite(string name, string physicalPath, string applicationPoolName, SPIisSiteSettings settings)
	{
		if (ProvisionLocally)
		{
			SPIisProvisioningAssistant.ProvisionSite(name, physicalPath, applicationPoolName, settings);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		administrationOperation.DoProvisionIisSite(name, physicalPath, applicationPoolName, SPIisSiteSettings.MarshalForAdminService(settings));
	}

	public static void UnprovisionSite(string name, bool removeApplicationPools)
	{
		if (ProvisionLocally)
		{
			SPIisProvisioningAssistant.UnprovisionSite(name, removeApplicationPools);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		administrationOperation.DoUnprovisionIisWebSite(name, removeApplicationPools);
	}

	public static void ProvisionApplication(string siteName, string path, string physicalPath, string applicationPoolName, SPIisApplicationSettings settings)
	{
		if (ProvisionLocally)
		{
			SPIisProvisioningAssistant.ProvisionApplication(siteName, path, physicalPath, applicationPoolName, settings);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		administrationOperation.DoProvisionIisApplication(siteName, path, physicalPath, applicationPoolName, SPIisApplicationSettings.MarshalForAdminService(settings));
	}

	public static void UnprovisionApplication(string siteName, string path, bool removeApplicationPool)
	{
		if (ProvisionLocally)
		{
			SPIisProvisioningAssistant.UnprovisionApplication(siteName, path, removeApplicationPool);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		administrationOperation.DoUnprovisionIisApplication(siteName, path, removeApplicationPool);
	}
}
