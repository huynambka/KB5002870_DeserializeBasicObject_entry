using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.DistributedCaching;

internal sealed class ThreadProcParamsBulkGetByAnyTag
{
	internal IEnumerable<string> Tags { get; set; }

	internal string Region { get; set; }

	internal string Identifier { get; set; }

	internal string AugmentedRegion { get; set; }

	internal ManualResetEvent Event { get; set; }

	internal string Usage { get; set; }

	internal int NumberOfObjectsRequestedPerTag { get; set; }

	internal SPDiagnosticsState DiagnosticsState { get; set; }

	internal ThreadProcParamsBulkGetByAnyTag()
	{
	}
}
