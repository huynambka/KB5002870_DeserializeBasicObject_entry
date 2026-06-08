using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync;

internal class ChangeBatchTelemetryItem
{
	public Dictionary<ApiDataPoint, string> DataPoint;

	public ChangeBatchTelemetryItem()
	{
		DataPoint = new Dictionary<ApiDataPoint, string>();
	}
}
