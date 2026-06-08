using System;
using System.Globalization;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Win32;

namespace Microsoft.Search.Administration.Security;

internal abstract class Registry : Resources
{
	internal Registry(string stringUserProcessGroup, string stringAdminProcessGroup)
		: base(stringUserProcessGroup, stringAdminProcessGroup)
	{
	}

	protected Registry()
	{
	}

	protected RegistryKey GetRegistryKey(RegistryKey parentKey, string subKeyName)
	{
		RegistryKey registryKey = parentKey.OpenSubKey(subKeyName, RegistryKeyPermissionCheck.ReadWriteSubTree);
		if (registryKey == null)
		{
			registryKey = parentKey.CreateSubKey(subKeyName, RegistryKeyPermissionCheck.ReadWriteSubTree);
		}
		return registryKey;
	}

	protected void ConfigureCommonACL(RegistryKey baseKey, string keyPath, string username)
	{
		if (string.IsNullOrEmpty(username))
		{
			throw new ArgumentNullException("username");
		}
		using RegistryKey registryKey = GetRegistryKey(baseKey, keyPath);
		if (registryKey != null)
		{
			ConfigureCommonACL(registryKey);
		}
	}

	internal static bool ProvisionRole(bool checkOnly, bool enabled, Role role, string globalRoot)
	{
		bool flag = ProvisionRole(checkOnly, enabled && (role == Role.Index || role == Role.IndexQuery), globalRoot, "Index");
		bool result = ProvisionRole(checkOnly, enabled && (role == Role.Query || role == Role.IndexQuery), globalRoot, "Query");
		if (!flag)
		{
			return result;
		}
		return true;
	}

	private static bool ProvisionRole(bool checkOnly, bool enabled, string globalRoot, string instanceKey)
	{
		using RegistryKey registryKey = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(globalRoot, RegistryKeyPermissionCheck.ReadWriteSubTree);
		if (registryKey == null)
		{
			ULS.SendTraceTag(1684878956u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "The Search Global registry root doesn't exist at '{0}'.", globalRoot);
			return false;
		}
		bool flag = true;
		int num = (enabled ? 1 : 0);
		int num2 = -1;
		try
		{
			if (registryKey.GetValueKind(instanceKey) == RegistryValueKind.DWord)
			{
				object value = registryKey.GetValue(instanceKey, 0, RegistryValueOptions.DoNotExpandEnvironmentNames);
				if (value is int)
				{
					num2 = (int)value;
					if (num == num2)
					{
						flag = false;
					}
					if (!checkOnly && num2 != 0 && num2 != 1)
					{
						registryKey.DeleteValue(instanceKey, throwOnMissingValue: false);
					}
				}
			}
			else if (!checkOnly)
			{
				registryKey.DeleteValue(instanceKey, throwOnMissingValue: false);
			}
		}
		catch (IOException)
		{
		}
		if (flag && !checkOnly)
		{
			ULS.SendTraceTag(1684878957u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Changing the role in the registry from '{0}' to '{1}'.", (num2 == -1) ? "none" : num2.ToString(CultureInfo.InvariantCulture), num.ToString(CultureInfo.InvariantCulture));
			registryKey.SetValue(instanceKey, num);
		}
		return flag;
	}

	private static RegistryAccessRule GetAccessRule(IdentityReference identityReference)
	{
		return new RegistryAccessRule(identityReference, RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow);
	}

	private void ConfigureCommonACL(RegistryKey key)
	{
		bool modified = false;
		RegistrySecurity accessControl = key.GetAccessControl(AccessControlSections.Access);
		RegistryAccessRule accessRule = GetAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null));
		accessControl.ModifyAccessRule(AccessControlModification.Reset, accessRule, out modified);
		accessRule = GetAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null));
		accessControl.ModifyAccessRule(AccessControlModification.Reset, accessRule, out modified);
		accessRule = GetAccessRule(base.AdminProcessGroup);
		accessControl.ModifyAccessRule(AccessControlModification.Reset, accessRule, out modified);
		accessRule = GetAccessRule(base.UserProcessGroup);
		accessControl.ModifyAccessRule(AccessControlModification.Reset, accessRule, out modified);
		key.SetAccessControl(accessControl);
	}

	protected static void EnsureValue(RegistryKey key, string name, string value)
	{
		if (!string.Equals((string)key.GetValue(name), value, StringComparison.OrdinalIgnoreCase))
		{
			key.SetValue(name, value);
		}
	}
}
