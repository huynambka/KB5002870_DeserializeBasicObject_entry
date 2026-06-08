using System;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Metabase;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Obsolete("Obsoleted by the Microsoft.Web.Administration.ServerManager class.")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPMetabaseManager
{
	private static bool ProvisionLocally => SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin();

	[Obsolete("Obsoleted by the Microsoft.Web.Administration.Site class.")]
	public static void ProvisionIisWebSite(string serverComment, string[] serverBindings, string[] secureBindings, int authenticationMethods, string[] authenticationProviders, string path, int accessFlags, string applicationName, string applicationPoolId, string[] scriptMaps, string sslCertificateSubjectName)
	{
		if (ProvisionLocally)
		{
			SPProvisioningAssistant.ProvisionIisWebSite(serverComment, serverBindings, secureBindings, (AuthenticationMethods)authenticationMethods, authenticationProviders, path, (Microsoft.SharePoint.Metabase.AccessFlags)accessFlags, applicationName, applicationPoolId, scriptMaps, sslCertificateSubjectName);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		administrationOperation.DoProvisionIisWebSite(serverComment, serverBindings, secureBindings, authenticationMethods, authenticationProviders, path, accessFlags, applicationName, applicationPoolId, scriptMaps, sslCertificateSubjectName);
	}

	[Obsolete("Obsoleted by the Microsoft.Web.Administration.Site class.")]
	public static void UnprovisionIisWebSite(string serverComment, bool removeApplicationPools)
	{
		if (ProvisionLocally)
		{
			SPProvisioningAssistant.UnprovisionIisWebSite(serverComment, removeApplicationPools);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		administrationOperation.DoUnprovisionIisWebSite(serverComment, removeApplicationPools);
	}

	[Obsolete("Obsoleted by the Microsoft.Web.Administration.ApplicationPool class.")]
	public static void ProvisionIisApplicationPool(string name, int identityType, string userName, SecureString password, TimeSpan idleTimeout, TimeSpan periodicRestartTime)
	{
		if (ProvisionLocally)
		{
			SPProvisioningAssistant.ProvisionIisApplicationPool(name, (ApplicationPoolIdentityType)identityType, userName, password, idleTimeout, periodicRestartTime);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		string text = SPSecureString.ToString(password);
		administrationOperation.DoProvisionIisApplicationPool(name, identityType, userName, text, idleTimeout, periodicRestartTime);
	}

	[Obsolete("Obsoleted by the Microsoft.Web.Administration.Application class.")]
	public static void ProvisionIisVirtualDirectory(string serverComment, string virtualPath, string name, string path, int accessFlags, string applicationName, string applicationPoolId, string[] scriptMaps)
	{
		if (ProvisionLocally)
		{
			SPProvisioningAssistant.ProvisionIisVirtualDirectory(serverComment, virtualPath, name, path, (Microsoft.SharePoint.Metabase.AccessFlags)accessFlags, applicationName, applicationPoolId, scriptMaps);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		administrationOperation.DoProvisionIisVirtualDirectory(serverComment, virtualPath, name, path, accessFlags, applicationName, applicationPoolId, scriptMaps);
	}

	[Obsolete("Obsoleted by the Microsoft.Web.Administration.Application class.")]
	internal static void UnprovisionIisVirtualDirectory(string serverComment, string virtualPath, string name, bool removeApplicationPool)
	{
		if (ProvisionLocally)
		{
			SPProvisioningAssistant.UnprovisionIisVirtualDirectory(serverComment, virtualPath, name, removeApplicationPool);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		administrationOperation.DoUnprovisionIisVirtualDirectory(serverComment, virtualPath, name, removeApplicationPool);
	}

	[Obsolete("Obsoleted by the Microsoft.Web.Administration.Application class.")]
	public static void UnprovisionAllIisVirtualDirectories(string serverComment, string virtualPath, string[] exceptions, bool removeApplicationPools)
	{
		if (ProvisionLocally)
		{
			SPProvisioningAssistant.UnprovisionAllIisVirtualDirectories(serverComment, virtualPath, exceptions, removeApplicationPools);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		administrationOperation.DoUnprovisionAllIisVirtualDirectories(serverComment, virtualPath, exceptions, removeApplicationPools);
	}
}
