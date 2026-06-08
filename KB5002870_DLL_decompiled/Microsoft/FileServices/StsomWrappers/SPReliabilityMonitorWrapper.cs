using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPReliabilityMonitorWrapper : ISPReliabilityMonitorWrapper, IDisposable
{
	private readonly SPReliabilityMonitor m_spReliabilityMonitor;

	public SPReliabilityMonitorWrapper(SPReliabilityMonitor spReliabilityMonitor)
	{
		if (spReliabilityMonitor == null)
		{
			throw new ArgumentNullException("spReliabilityMonitor");
		}
		m_spReliabilityMonitor = spReliabilityMonitor;
	}

	public void Dispose()
	{
		((SPReliabilityMonitorBase)m_spReliabilityMonitor).Dispose();
	}

	public void ExpectedFailure(uint tag, Exception ex, Dictionary<string, object> properties = null)
	{
		((SPReliabilityMonitorBase)m_spReliabilityMonitor).ExpectedFailure(tag, ex, properties);
	}

	public void Success()
	{
		((SPReliabilityMonitorBase)m_spReliabilityMonitor).Success((Dictionary<string, object>)null);
	}

	public void UnexpectedFailure(Exception ex, Dictionary<string, object> properties = null)
	{
		((SPReliabilityMonitorBase)m_spReliabilityMonitor).UnexpectedFailure(ex, properties);
	}

	public void UnexpectedFailure(string message, Dictionary<string, object> properties = null)
	{
		((SPReliabilityMonitorBase)m_spReliabilityMonitor).UnexpectedFailure(message, properties);
	}

	public void UnexpectedFailure(uint tag, string message, Dictionary<string, object> properties = null)
	{
		((SPReliabilityMonitorBase)m_spReliabilityMonitor).UnexpectedFailure(tag, message, properties);
	}

	public void UnexpectedFailure(uint tag, Exception ex, Dictionary<string, object> properties = null)
	{
		((SPReliabilityMonitorBase)m_spReliabilityMonitor).UnexpectedFailure(tag, ex, properties);
	}
}
