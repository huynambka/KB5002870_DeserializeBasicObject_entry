using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal static class SharingMonitoringHelper
{
	internal static void LogMonitoringFailure(SPReliabilityMonitor monitor, Exception ex)
	{
		if (ex is SPException ex2)
		{
			if (-2130575252 == ex2.ErrorCode)
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(7094469u), "Expected failure: Canary Timeout - The security validation for this page has timed out.");
			}
			else
			{
				monitor.UnexpectedFailure(ex);
			}
		}
		else
		{
			monitor.UnexpectedFailure(ex);
		}
	}
}
