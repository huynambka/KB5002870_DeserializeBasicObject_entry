using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync;

internal interface IDataPointSchema
{
	List<ApiDataPoint> GetSchema();
}
