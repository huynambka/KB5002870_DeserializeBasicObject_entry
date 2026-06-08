using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033CC RID: 13260
	internal class DefaultDataPointSchema : BaseDataPointSchema
	{
		// Token: 0x0601F040 RID: 127040 RVA: 0x00AAD4E2 File Offset: 0x00AAB6E2
		public DefaultDataPointSchema()
		{
			BaseDataPointSchema.Schema = BaseDataPointSchema.BuildDataPointSchema(DefaultDataPointSchema.DefaultDataPointFields);
		}

		// Token: 0x0401995C RID: 104796
		private static List<ApiDataPoint> DefaultDataPointFields = new List<ApiDataPoint>();
	}
}
