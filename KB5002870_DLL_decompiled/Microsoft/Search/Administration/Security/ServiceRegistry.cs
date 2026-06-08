using System;
using System.Reflection;
using System.Security.AccessControl;
using System.Security.Principal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.Win32;

namespace Microsoft.Search.Administration.Security;

internal sealed class ServiceRegistry : Registry
{
	private string m_COMApplicationIdGUID;

	private string COMApplicationIdGUID => m_COMApplicationIdGUID;

	internal ServiceRegistry(string stringUserProcessGroup, string stringAdminProcessGroup, string stringCOMApplicationIdGUID)
		: base(stringUserProcessGroup, stringAdminProcessGroup)
	{
		m_COMApplicationIdGUID = stringCOMApplicationIdGUID;
	}

	internal void EnsureACL(string username)
	{
		ULS.SendTraceTag(1684878959u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Ensuring COM application registry ACEs to allow auto propagation of access lists from the service to the Windows COM access/activate/launch permissions...");
		string text = "APPID\\{" + COMApplicationIdGUID + "}";
		ConfigureCommonACL(Microsoft.Win32.Registry.ClassesRoot, text, username);
		using RegistryKey registryKey = GetRegistryKey(Microsoft.Win32.Registry.ClassesRoot, text);
		if (registryKey != null)
		{
			ProvisionCOMPermissions(registryKey, "AccessPermission");
			ProvisionCOMPermissions(registryKey, "LaunchPermission");
		}
	}

	private void ProvisionCOMPermissions(RegistryKey searchCOMApplicationRootKey, string name)
	{
		byte[] array = null;
		RegistrySecurity registrySecurity = new RegistrySecurity();
		SecurityIdentifier user = WindowsIdentity.GetCurrent().User;
		registrySecurity.SetOwner(user);
		registrySecurity.SetGroup(user);
		object value = searchCOMApplicationRootKey.GetValue(name);
		if (value != null)
		{
			try
			{
				array = (byte[])value;
				registrySecurity.SetSecurityDescriptorBinaryForm(array, AccessControlSections.Access | AccessControlSections.Owner | AccessControlSections.Group);
			}
			catch (InvalidCastException)
			{
			}
		}
		ULS.SendTraceTag(1684878960u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Current COM '{0}' permissions are '{1}'.", name, registrySecurity.GetSecurityDescriptorSddlForm(AccessControlSections.All));
		bool flag = FixPermissions(registrySecurity, base.UserProcessGroup);
		bool flag2 = FixPermissions(registrySecurity, base.AdminProcessGroup);
		bool flag3 = false;
		IdentityReference userProcessGroup = base.UserProcessGroup;
		if (!WindowsIdentity.GetCurrent().Groups.Contains(userProcessGroup.Translate(typeof(SecurityIdentifier))))
		{
			userProcessGroup = base.AdminProcessGroup;
			if (!WindowsIdentity.GetCurrent().Groups.Contains(userProcessGroup.Translate(typeof(SecurityIdentifier))))
			{
				ULS.SendTraceTag(1684878961u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "This process's token ({0}) is not changed although psconfig it self added the current user to the WSS_ADMIN_WPG group, i.e. group memberships are cached on process startup. At this point in time, the process token believes that account '{1}' is not a member of WSS_ADMIN_WPG or WSS_WPG. Hence, we add the user explicitly to the COM permissions ACL.", Assembly.GetExecutingAssembly().GetName().Name, WindowsIdentity.GetCurrent().Name);
				flag3 = FixPermissions(registrySecurity, user);
			}
		}
		bool flag4 = false;
		flag4 = FixPermissions(registrySecurity, new NTAccount(((SPWindowsService)SPFarm.Local.TimerService).ProcessIdentity.Username));
		if (flag || flag2 || flag3 || flag4)
		{
			array = registrySecurity.GetSecurityDescriptorBinaryForm();
			ULS.SendTraceTag(1684878962u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Configure new COM '{0}' permissions to '{1}'.", name, registrySecurity.GetSecurityDescriptorSddlForm(AccessControlSections.All));
			searchCOMApplicationRootKey.SetValue(name, array, RegistryValueKind.Binary);
		}
	}

	private static bool FixPermissions(RegistrySecurity rs, IdentityReference account)
	{
		bool modified = false;
		rs.ModifyAccessRule(AccessControlModification.Reset, new RegistryAccessRule(account, RegistryRights.QueryValues | RegistryRights.SetValue | RegistryRights.EnumerateSubKeys, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow), out modified);
		return modified;
	}
}
