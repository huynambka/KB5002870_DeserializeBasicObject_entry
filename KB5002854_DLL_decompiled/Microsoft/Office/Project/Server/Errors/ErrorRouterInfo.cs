using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Errors;

internal class ErrorRouterInfo
{
	public bool SendEvent { get; set; }

	public bool SendTrace { get; set; }

	public ULSTraceLevel ULSTraceLevel { get; set; }
}
