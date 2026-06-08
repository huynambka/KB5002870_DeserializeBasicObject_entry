using System;

namespace Microsoft.SharePoint;

internal static class SPRequestSecurityTokenPropertiesConstants
{
	private static string[] s_PropertiesNames = new string[11]
	{
		"CanStoreTokenReference", "IsOAuthRequest", "FormsAuthenticationOptions", "ShouldGenerateCookie", "SessionAttributes", "SessionAttributesToUpdate", "SharingSessionId", "LastAttestationTime", "TokenBindingId", "NextCAPolicyCheckTime",
		"ExtendedCAPolicyCheckTime"
	};

	internal static string[] PropertiesNames => s_PropertiesNames;

	public static string CanStoreTokenReference => PropertiesNames[0];

	public static string IsOAuthRequest => PropertiesNames[1];

	public static string FormsAuthenticationOptions => PropertiesNames[2];

	public static string ShouldGenerateCookie => PropertiesNames[3];

	public static string SessionAttributes => PropertiesNames[4];

	public static string SessionAttributesToUpdate => PropertiesNames[5];

	public static string SharingSessionId => PropertiesNames[6];

	public static string LastAttestationTime => PropertiesNames[7];

	public static string TokenBindingId => PropertiesNames[8];

	public static string NextCAPolicyCheckTime => PropertiesNames[9];

	public static string ExtendedCAPolicyCheckTime => PropertiesNames[10];

	public static bool IsValidPropertyName(string propertyName)
	{
		if (propertyName == null)
		{
			throw new ArgumentNullException("propertyName");
		}
		if (string.IsNullOrWhiteSpace("propertyName"))
		{
			throw new ArgumentException(null, "propertyName");
		}
		return -1 != Array.IndexOf(PropertiesNames, propertyName);
	}
}
