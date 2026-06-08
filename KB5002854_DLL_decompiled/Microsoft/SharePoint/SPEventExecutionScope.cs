using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

public sealed class SPEventExecutionScope : IDisposable
{
	private bool m_disposed;

	private bool m_eventFiringEnabled;

	private bool m_eventExceptionTrackingEnabled;

	public static IDisposable CreateEventExecutionFiringScope(bool eventFiringEnabled)
	{
		return new SPEventExecutionScope(eventFiringEnabled, null);
	}

	internal static IDisposable CreateEventExecutionExceptionTrackingScope(bool eventExceptionTrackingEnabled)
	{
		return new SPEventExecutionScope(null, eventExceptionTrackingEnabled);
	}

	private SPEventExecutionScope(bool? eventFiringEnabled, bool? eventExceptionTrackingEnabled)
	{
		SaveSettings();
		if (eventFiringEnabled.HasValue)
		{
			SPEventManager.EventFiringDisabled = !eventFiringEnabled.Value;
		}
		if (eventExceptionTrackingEnabled.HasValue)
		{
			SPEventManager.EventExceptionTrackingEnabled = eventExceptionTrackingEnabled.Value;
		}
		m_disposed = false;
		ULS.SendTraceTag(2417376u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Created SPEventExecutionScope, eventFiringEnabled = [{0}], eventExceptionTrackingEnabled = [{1}]", eventFiringEnabled, eventExceptionTrackingEnabled);
	}

	public void Dispose()
	{
		if (!m_disposed)
		{
			RestoreSettings();
			m_disposed = true;
		}
	}

	private void SaveSettings()
	{
		m_eventFiringEnabled = !SPEventManager.EventFiringDisabled;
		m_eventExceptionTrackingEnabled = SPEventManager.EventExceptionTrackingEnabled;
	}

	private void RestoreSettings()
	{
		SPEventManager.EventFiringDisabled = !m_eventFiringEnabled;
		SPEventManager.EventExceptionTrackingEnabled = m_eventExceptionTrackingEnabled;
	}
}
