using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Vroom.Extensions;

internal static class SPWebExtensions
{
	public static bool IsPersonalSite(this SPWeb spWeb)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)spWeb, "spWeb");
		return spWeb.WebTemplateId == 21;
	}
}
