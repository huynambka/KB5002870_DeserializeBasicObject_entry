using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033CF RID: 13263
	internal class ItemsDataPointSchema : BaseDataPointSchema
	{
		// Token: 0x0601F046 RID: 127046 RVA: 0x00AAD5C5 File Offset: 0x00AAB7C5
		public ItemsDataPointSchema()
		{
			BaseDataPointSchema.Schema = BaseDataPointSchema.BuildDataPointSchema(ItemsDataPointSchema.ItemsDataPointFields);
		}

		// Token: 0x0401995F RID: 104799
		private static List<ApiDataPoint> ItemsDataPointFields = new List<ApiDataPoint>
		{
			ApiDataPoint.ReqQryStrDepth,
			ApiDataPoint.ReqQryStrWeb3sPaging,
			ApiDataPoint.ResourceID
		};
	}
}
