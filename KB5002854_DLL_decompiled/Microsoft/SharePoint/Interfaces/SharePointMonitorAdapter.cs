using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Interfaces;

internal class SharePointMonitorAdapter : ISharePointMonitor, IDisposable
{
	private SPReliabilityMonitor monitor;

	internal SharePointMonitorAdapter(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag)
	{
		monitor = new SPReliabilityMonitor(scenarioName, startTag, successTag, unexpectedFailureTag);
	}

	public void Dispose()
	{
		monitor.Dispose();
	}

	public void ExpectedFailure(uint tag, string message, Dictionary<string, object> properties = null)
	{
		monitor.ExpectedFailure(tag, message, properties);
	}

	public void ExpectedFailure(uint tag, Exception ex, Dictionary<string, object> properties = null)
	{
		monitor.ExpectedFailure(tag, ex, properties);
	}

	public void Success(Dictionary<string, object> properties = null)
	{
		monitor.Success(properties);
	}

	public void UnexpectedFailure(Exception ex, Dictionary<string, object> properties = null)
	{
		monitor.UnexpectedFailure(ex, properties);
	}

	public void WriteUsageTag(uint tag, string devCommentIgnored, Dictionary<string, object> props)
	{
		SPReliabilityMonitorBase.WriteUsageTag(tag, devCommentIgnored, null, default(Guid), props);
	}
}
