using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033CB RID: 13259
	internal abstract class BaseDataPointSchema : IDataPointSchema
	{
		// Token: 0x0601F03C RID: 127036 RVA: 0x00AAD438 File Offset: 0x00AAB638
		protected static List<ApiDataPoint> BuildDataPointSchema(List<ApiDataPoint> CustomDataPointsSchemaFields)
		{
			IEnumerable<ApiDataPoint> enumerable = BaseDataPointSchema.CommonDataPointHeaderFields.Concat<ApiDataPoint>(CustomDataPointsSchemaFields);
			return enumerable.ToList<ApiDataPoint>();
		}

		// Token: 0x0601F03D RID: 127037 RVA: 0x00AAD457 File Offset: 0x00AAB657
		public List<ApiDataPoint> GetSchema()
		{
			return BaseDataPointSchema.Schema;
		}

		// Token: 0x0401995A RID: 104794
		private static List<ApiDataPoint> CommonDataPointHeaderFields = new List<ApiDataPoint>
		{
			ApiDataPoint.HttpMethod,
			ApiDataPoint.EndpointType,
			ApiDataPoint.RequestType,
			ApiDataPoint.Result,
			ApiDataPoint.Path,
			ApiDataPoint.ScopeID,
			ApiDataPoint.UserName,
			ApiDataPoint.TargetLib,
			ApiDataPoint.ResponseCode,
			ApiDataPoint.Exception,
			ApiDataPoint.ExceptionSyncError,
			ApiDataPoint.ReqHdrTransactionID,
			ApiDataPoint.RspHrdClientErrorCode
		};

		// Token: 0x0401995B RID: 104795
		protected static List<ApiDataPoint> Schema;
	}
}
