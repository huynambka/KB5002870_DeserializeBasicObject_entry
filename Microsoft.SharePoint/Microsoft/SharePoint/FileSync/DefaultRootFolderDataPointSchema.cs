using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033CD RID: 13261
	internal class DefaultRootFolderDataPointSchema : BaseDataPointSchema
	{
		// Token: 0x0601F042 RID: 127042 RVA: 0x00AAD505 File Offset: 0x00AAB705
		public DefaultRootFolderDataPointSchema()
		{
			BaseDataPointSchema.Schema = BaseDataPointSchema.BuildDataPointSchema(DefaultRootFolderDataPointSchema.DefaultRootFolderDataPointFields);
		}

		// Token: 0x0401995D RID: 104797
		private static List<ApiDataPoint> DefaultRootFolderDataPointFields = new List<ApiDataPoint>
		{
			ApiDataPoint.ReqQryStrDepth,
			ApiDataPoint.ReqQryStrMaxItemCount,
			ApiDataPoint.ReqQryStrWeb3sPaging
		};
	}
}
