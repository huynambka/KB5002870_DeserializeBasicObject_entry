using System;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Metabase;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000940 RID: 2368
	[Obsolete("Obsoleted by the Microsoft.Web.Administration.ServerManager class.")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SPMetabaseManager
	{
		// Token: 0x0600626F RID: 25199 RVA: 0x002E5048 File Offset: 0x002E3248
		[Obsolete("Obsoleted by the Microsoft.Web.Administration.Site class.")]
		public static void ProvisionIisWebSite(string serverComment, string[] serverBindings, string[] secureBindings, int authenticationMethods, string[] authenticationProviders, string path, int accessFlags, string applicationName, string applicationPoolId, string[] scriptMaps, string sslCertificateSubjectName)
		{
			if (SPMetabaseManager.ProvisionLocally)
			{
				SPProvisioningAssistant.ProvisionIisWebSite(serverComment, serverBindings, secureBindings, (AuthenticationMethods)authenticationMethods, authenticationProviders, path, (Microsoft.SharePoint.Metabase.AccessFlags)accessFlags, applicationName, applicationPoolId, scriptMaps, sslCertificateSubjectName);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoProvisionIisWebSite(serverComment, serverBindings, secureBindings, authenticationMethods, authenticationProviders, path, accessFlags, applicationName, applicationPoolId, scriptMaps, sslCertificateSubjectName);
		}

		// Token: 0x06006270 RID: 25200 RVA: 0x002E5094 File Offset: 0x002E3294
		[Obsolete("Obsoleted by the Microsoft.Web.Administration.Site class.")]
		public static void UnprovisionIisWebSite(string serverComment, bool removeApplicationPools)
		{
			if (SPMetabaseManager.ProvisionLocally)
			{
				SPProvisioningAssistant.UnprovisionIisWebSite(serverComment, removeApplicationPools);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoUnprovisionIisWebSite(serverComment, removeApplicationPools);
		}

		// Token: 0x06006271 RID: 25201 RVA: 0x002E50C0 File Offset: 0x002E32C0
		[Obsolete("Obsoleted by the Microsoft.Web.Administration.ApplicationPool class.")]
		public static void ProvisionIisApplicationPool(string name, int identityType, string userName, SecureString password, TimeSpan idleTimeout, TimeSpan periodicRestartTime)
		{
			if (SPMetabaseManager.ProvisionLocally)
			{
				SPProvisioningAssistant.ProvisionIisApplicationPool(name, (ApplicationPoolIdentityType)identityType, userName, password, idleTimeout, periodicRestartTime);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			string text = SPSecureString.ToString(password);
			administrationOperation.DoProvisionIisApplicationPool(name, identityType, userName, text, idleTimeout, periodicRestartTime);
		}

		// Token: 0x06006272 RID: 25202 RVA: 0x002E5100 File Offset: 0x002E3300
		[Obsolete("Obsoleted by the Microsoft.Web.Administration.Application class.")]
		public static void ProvisionIisVirtualDirectory(string serverComment, string virtualPath, string name, string path, int accessFlags, string applicationName, string applicationPoolId, string[] scriptMaps)
		{
			if (SPMetabaseManager.ProvisionLocally)
			{
				SPProvisioningAssistant.ProvisionIisVirtualDirectory(serverComment, virtualPath, name, path, (Microsoft.SharePoint.Metabase.AccessFlags)accessFlags, applicationName, applicationPoolId, scriptMaps);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoProvisionIisVirtualDirectory(serverComment, virtualPath, name, path, accessFlags, applicationName, applicationPoolId, scriptMaps);
		}

		// Token: 0x06006273 RID: 25203 RVA: 0x002E5140 File Offset: 0x002E3340
		[Obsolete("Obsoleted by the Microsoft.Web.Administration.Application class.")]
		internal static void UnprovisionIisVirtualDirectory(string serverComment, string virtualPath, string name, bool removeApplicationPool)
		{
			if (SPMetabaseManager.ProvisionLocally)
			{
				SPProvisioningAssistant.UnprovisionIisVirtualDirectory(serverComment, virtualPath, name, removeApplicationPool);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoUnprovisionIisVirtualDirectory(serverComment, virtualPath, name, removeApplicationPool);
		}

		// Token: 0x06006274 RID: 25204 RVA: 0x002E5170 File Offset: 0x002E3370
		[Obsolete("Obsoleted by the Microsoft.Web.Administration.Application class.")]
		public static void UnprovisionAllIisVirtualDirectories(string serverComment, string virtualPath, string[] exceptions, bool removeApplicationPools)
		{
			if (SPMetabaseManager.ProvisionLocally)
			{
				SPProvisioningAssistant.UnprovisionAllIisVirtualDirectories(serverComment, virtualPath, exceptions, removeApplicationPools);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoUnprovisionAllIisVirtualDirectories(serverComment, virtualPath, exceptions, removeApplicationPools);
		}

		// Token: 0x17001BD4 RID: 7124
		// (get) Token: 0x06006275 RID: 25205 RVA: 0x002E519E File Offset: 0x002E339E
		private static bool ProvisionLocally
		{
			get
			{
				return SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin();
			}
		}
	}
}
