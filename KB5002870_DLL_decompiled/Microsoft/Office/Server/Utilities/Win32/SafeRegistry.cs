namespace Microsoft.Office.Server.Utilities.Win32;

internal sealed class SafeRegistry
{
	internal static readonly SafeRegistryKey ClassesRoot = SafeRegistryKey.Open(SafeRegistryHive.ClassesRoot);

	internal static readonly SafeRegistryKey CurrentUser = SafeRegistryKey.Open(SafeRegistryHive.CurrentUser);

	internal static readonly SafeRegistryKey LocalMachine = SafeRegistryKey.Open(SafeRegistryHive.LocalMachine);

	internal static readonly SafeRegistryKey Users = SafeRegistryKey.Open(SafeRegistryHive.Users);

	internal static readonly SafeRegistryKey CurrentConfig = SafeRegistryKey.Open(SafeRegistryHive.CurrentConfig);

	internal static readonly SafeRegistryKey DynData = SafeRegistryKey.Open(SafeRegistryHive.DynData);

	private SafeRegistry()
	{
	}
}
