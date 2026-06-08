using System;
using System.ComponentModel;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities;

internal class SPReliabilityMonitorProxy : IDisposable
{
	private SPReliabilityMonitor m_reliabilitymonitor;

	internal SPReliabilityMonitorProxy(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag)
	{
		m_reliabilitymonitor = new SPReliabilityMonitor(scenarioName, startTag, successTag, unexpectedFailureTag, SPLogType.Diagnostic);
	}

	internal void Success()
	{
		m_reliabilitymonitor.Success();
	}

	internal void ExpectedFailure(uint tag, [Localizable(false)] string message)
	{
		m_reliabilitymonitor.ExpectedFailure(tag, message);
	}

	internal void UnexpectedFailure(uint tag, Exception ex)
	{
		m_reliabilitymonitor.UnexpectedFailure(tag, ex);
	}

	internal void UnexpectedFailure(Exception ex)
	{
		m_reliabilitymonitor.UnexpectedFailure(ex);
	}

	public void Dispose()
	{
		m_reliabilitymonitor.Dispose();
	}
}
