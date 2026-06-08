using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Flighting.Runtime;

internal static class AdditionalContextKey
{
	public const string CompanyId = "CompanyId";

	private static Dictionary<string, string> KeyToVariantMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { { "CompanyId", "tenant" } };

	public static string GetVariantName(string keyName)
	{
		if (KeyToVariantMap.ContainsKey(keyName))
		{
			return KeyToVariantMap[keyName];
		}
		return keyName;
	}
}
