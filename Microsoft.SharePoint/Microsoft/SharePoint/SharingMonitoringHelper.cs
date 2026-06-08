using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E6A RID: 7786
	internal static class SharingMonitoringHelper
	{
		// Token: 0x06013392 RID: 78738 RVA: 0x007603D4 File Offset: 0x0075E5D4
		internal static void LogMonitoringFailure(SPReliabilityMonitor monitor, Exception ex)
		{
			SPException ex2 = ex as SPException;
			if (ex2 == null)
			{
				monitor.UnexpectedFailure(ex, null);
				return;
			}
			if (-2130575252 == ex2.ErrorCode)
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(7094469U), "Expected failure: Canary Timeout - The security validation for this page has timed out.", null);
				return;
			}
			monitor.UnexpectedFailure(ex, null);
		}
	}
}
