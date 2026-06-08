using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

public abstract class SPIdentityReliabilityMonitorBase : IDisposable
{
	protected string m_DiagnosticsCategory;

	protected ExpFeatureId? m_MonitorFlight;

	internal SPReliabilityMonitor m_SPReliabilityMonitor;

	protected string m_ScenarioName;

	protected uint m_StartTag;

	protected uint m_SuccessTag;

	protected uint m_UnexpectedFailureTag;

	protected uint m_SuccessWithoutMonitorTag;

	protected uint m_ExpectedFailureWithoutMonitorTag;

	protected uint m_UnexpectedFailureWithoutMonitorTag;

	protected SPIdentityReliabilityMonitorBase()
	{
		m_DiagnosticsCategory = null;
		m_MonitorFlight = null;
		m_SPReliabilityMonitor = null;
	}

	protected internal SPIdentityReliabilityMonitorBase(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, uint successWithoutMonitorTag, uint unexpectedFailureWithoutMonitorTag, uint expectedFailureWithoutMonitorTag, string diagnosticsCategory, ExpFeatureId monitorFlight)
	{
		m_ScenarioName = (string.IsNullOrEmpty(scenarioName) ? "Unknown" : scenarioName);
		m_StartTag = startTag;
		m_SuccessTag = successTag;
		m_UnexpectedFailureTag = unexpectedFailureTag;
		if (string.IsNullOrEmpty(diagnosticsCategory))
		{
			m_DiagnosticsCategory = "Identity";
		}
		else
		{
			m_DiagnosticsCategory = diagnosticsCategory;
		}
		m_MonitorFlight = monitorFlight;
		m_SPReliabilityMonitor = null;
		m_SuccessWithoutMonitorTag = successWithoutMonitorTag;
		m_ExpectedFailureWithoutMonitorTag = expectedFailureWithoutMonitorTag;
		m_UnexpectedFailureWithoutMonitorTag = unexpectedFailureWithoutMonitorTag;
	}

	public virtual void Success(Dictionary<string, object> messages = null)
	{
		if ((!m_MonitorFlight.HasValue || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(m_MonitorFlight.Value)) && m_SPReliabilityMonitor != null)
		{
			((SPReliabilityMonitorBase)m_SPReliabilityMonitor).Success(messages);
		}
		Dispose();
	}

	public virtual void UnexpectedFailure(Exception exception, Dictionary<string, object> properties = null)
	{
		if ((!m_MonitorFlight.HasValue || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(m_MonitorFlight.Value)) && m_SPReliabilityMonitor != null)
		{
			((SPReliabilityMonitorBase)m_SPReliabilityMonitor).UnexpectedFailure(exception, properties);
		}
		Dispose();
	}

	public virtual void ExpectedFailure(uint tag, string message)
	{
		if ((!m_MonitorFlight.HasValue || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(m_MonitorFlight.Value)) && m_SPReliabilityMonitor != null)
		{
			((SPReliabilityMonitorBase)m_SPReliabilityMonitor).ExpectedFailure(tag, message, (Dictionary<string, object>)null);
		}
		Dispose();
	}

	public void Dispose()
	{
		if (m_SPReliabilityMonitor != null)
		{
			((SPReliabilityMonitorBase)m_SPReliabilityMonitor).Dispose();
			m_SPReliabilityMonitor = null;
			GC.SuppressFinalize(this);
		}
	}
}
