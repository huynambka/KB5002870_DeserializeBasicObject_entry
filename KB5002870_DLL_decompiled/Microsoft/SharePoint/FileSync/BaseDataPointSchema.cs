using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint.FileSync;

internal abstract class BaseDataPointSchema : IDataPointSchema
{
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

	protected static List<ApiDataPoint> Schema;

	protected static List<ApiDataPoint> BuildDataPointSchema(List<ApiDataPoint> CustomDataPointsSchemaFields)
	{
		IEnumerable<ApiDataPoint> source = CommonDataPointHeaderFields.Concat(CustomDataPointsSchemaFields);
		return source.ToList();
	}

	public List<ApiDataPoint> GetSchema()
	{
		return Schema;
	}
}
