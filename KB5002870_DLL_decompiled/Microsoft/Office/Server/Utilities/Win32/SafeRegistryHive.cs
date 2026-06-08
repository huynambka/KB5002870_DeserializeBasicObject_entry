namespace Microsoft.Office.Server.Utilities.Win32;

internal enum SafeRegistryHive
{
	ClassesRoot = int.MinValue,
	CurrentUser = -2147483647,
	LocalMachine = -2147483646,
	Users = -2147483645,
	CurrentConfig = -2147483643,
	DynData = -2147483642
}
