using Microsoft.Office.Server.Internal.Resources;

namespace Microsoft.Office.Server.Administration;

internal static class PowershellStringResourceManagerWrapper
{
	public static string GetResourceString(string stringId)
	{
		return StringResourceManager.GetString(stringId);
	}
}
