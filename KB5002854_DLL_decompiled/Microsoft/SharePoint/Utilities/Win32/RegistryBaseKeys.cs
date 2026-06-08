using System;

namespace Microsoft.SharePoint.Utilities.Win32;

internal static class RegistryBaseKeys
{
	public static UIntPtr HKEY_CURRENT_USER = new UIntPtr(2147483649u);

	public static UIntPtr HKEY_LOCAL_MACHINE = new UIntPtr(2147483650u);
}
