using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ULSTracer : ITracer
{
	private static readonly ULSTracer s_instance = new ULSTracer();

	public static ITracer Instance => s_instance;

	private ULSTracer()
	{
	}

	public void SendTraceTag(uint ulsID, ULSCat catID, ULSTraceLevel traceLevel, string formatStr, params object[] attributeValues)
	{
		ULS.SendTraceTag(ulsID, catID, traceLevel, formatStr, attributeValues);
	}
}
