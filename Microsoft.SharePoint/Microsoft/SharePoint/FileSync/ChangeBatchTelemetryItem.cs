using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033D8 RID: 13272
	internal class ChangeBatchTelemetryItem
	{
		// Token: 0x0601F07B RID: 127099 RVA: 0x00AAF8EE File Offset: 0x00AADAEE
		public ChangeBatchTelemetryItem()
		{
			this.DataPoint = new Dictionary<ApiDataPoint, string>();
		}

		// Token: 0x0401999B RID: 104859
		public Dictionary<ApiDataPoint, string> DataPoint;
	}
}
