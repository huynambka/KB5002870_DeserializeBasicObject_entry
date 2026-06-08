using System.Diagnostics;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPCriticalTraceData
{
	public uint TagID { get; set; }

	public string Category { get; set; }

	public ULSTraceLevel Level { get; set; }

	public string Message { get; set; }

	public StackTrace StackTrace { get; set; }
}
