using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class ResourceAuthorizationDataSetExtensions
{
	public static bool MsxFlagSet(this ResourceAuthorizationDataSet.ResourcesRow row)
	{
		if (!row.IsRES_EXCHANGE_SYNCNull())
		{
			return row.RES_EXCHANGE_SYNC;
		}
		return false;
	}
}
