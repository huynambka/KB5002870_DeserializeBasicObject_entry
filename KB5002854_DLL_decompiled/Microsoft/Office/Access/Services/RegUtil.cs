using Microsoft.Win32;

namespace Microsoft.Office.Access.Services;

internal static class RegUtil
{
	public enum KeyName
	{
		EnableExternalData,
		GrantAdministrativeLocalDBAccess,
		SuppressRemoteJoinHint
	}

	public static T GetProductRegKey<T>(KeyName keyName, T defaultValue)
	{
		object value = Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Office Server\\16.0\\AccessServices", keyName.ToString(), defaultValue);
		if (value != null && value is T)
		{
			return (T)value;
		}
		return defaultValue;
	}

	public static bool GetProductRegKeyFlag(KeyName keyName)
	{
		return GetProductRegKeyFlag(keyName, defaultValue: false);
	}

	public static bool GetProductRegKeyFlag(KeyName keyName, bool defaultValue)
	{
		int productRegKey = GetProductRegKey(keyName, defaultValue ? 1 : 0);
		return productRegKey > 0;
	}

	public static bool TryGetProductRegKey<T>(KeyName keyName, out T value) where T : class
	{
		object productRegKey = GetProductRegKey<T>(keyName, null);
		value = productRegKey as T;
		if (value != null)
		{
			return true;
		}
		return false;
	}
}
