using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface ITracer
{
	void SendTraceTag(uint ulsID, ULSCat catID, ULSTraceLevel traceLevel, string formatStr, params object[] attributeValues);
}
