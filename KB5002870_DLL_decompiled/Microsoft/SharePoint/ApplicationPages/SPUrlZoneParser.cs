using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.ApplicationPages;

internal class SPUrlZoneParser
{
	public static string ToString(SPUrlZone zone)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return SPAlternateUrl.GetZoneName(zone);
	}
}
