using System.Threading;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.DistributedCaching;

internal sealed class ThreadProcParamsBulkGet
{
	internal string key { get; set; }

	internal string Augmentedkey { get; set; }

	internal ManualResetEvent Event { get; set; }

	internal string Usage { get; set; }

	internal SPDiagnosticsState DiagnosticsState { get; set; }

	internal ThreadProcParamsBulkGet()
	{
	}
}
