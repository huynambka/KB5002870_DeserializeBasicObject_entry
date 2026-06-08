using System;
using System.Diagnostics;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Win32;

namespace Microsoft.Search.Administration.Security;

internal class ComponentRegistry : ComponentsRegistry
{
	private string componentName;

	internal string ComponentName => componentName;

	protected new string KeyName => componentName;

	protected override string KeyPath => base.KeyPath + "\\" + KeyName;

	internal ComponentRegistry(string componentName)
	{
		this.componentName = componentName;
	}

	internal override bool Provision()
	{
		EnsureExists();
		return true;
	}

	internal override void Unprovision()
	{
		ULS.SendTraceTag(1684878698u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "removing registry values for component {0} (called from {1})", ComponentName, new StackTrace().ToString());
		EnsureDoesNotExist();
	}

	internal void SetRole(int role)
	{
		SetValue("Role", role, RegistryValueKind.DWord);
	}

	internal void SetID(int id)
	{
		SetValue("ID", id, RegistryValueKind.DWord);
	}

	internal void SetLocalStoragePath(string path)
	{
		SetValue("LocalStoragePath", path, RegistryValueKind.String);
	}

	internal void SetMaster(int master)
	{
		SetValue("Master", master, RegistryValueKind.DWord);
	}

	internal void SetPartition(string guidString)
	{
		SetValue("Partition", guidString, RegistryValueKind.String);
	}

	internal void SetComponentID(int id)
	{
		SetValue("ComponentID", id, RegistryValueKind.DWord);
	}

	internal void SetComponentRole(int role)
	{
		SetValue("ComponentRole", role, RegistryValueKind.DWord);
	}

	internal void SetApplicationPath(string path)
	{
		SetValue("ApplicationPath", path, RegistryValueKind.String);
	}

	internal void SetValue(string name, object value, RegistryValueKind type)
	{
		EnsureExists();
		using RegistryKey registryKey = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(KeyPath, RegistryKeyPermissionCheck.ReadWriteSubTree);
		if (registryKey == null)
		{
			throw new IndexOutOfRangeException(KeyPath);
		}
		registryKey.SetValue(name, value, type);
	}

	internal object GetValue(string name)
	{
		EnsureExists();
		using RegistryKey registryKey = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(KeyPath, RegistryKeyPermissionCheck.ReadWriteSubTree);
		if (registryKey == null)
		{
			throw new IndexOutOfRangeException(KeyPath);
		}
		return registryKey.GetValue(name);
	}
}
