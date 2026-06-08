using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics.Eventing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class RealTimeETWTraceSource
{
	private TraceEventNativeMethods.EVENT_TRACE_LOGFILEW primaryLogFile;

	private ulong[] handles;

	private TraceEvent[] SharePointDiagnosticsEvents = new TraceEvent[3];

	public unsafe RealTimeETWTraceSource(string sessionName)
	{
		primaryLogFile = default(TraceEventNativeMethods.EVENT_TRACE_LOGFILEW);
		primaryLogFile.BufferCallback = TraceEventBufferCallback;
		primaryLogFile.LogFileMode = 268435456u;
		primaryLogFile.EventCallback = RawDispatch;
		primaryLogFile.LoggerName = sessionName;
		primaryLogFile.LogFileMode |= 256u;
		if (handles == null)
		{
			handles = new ulong[1];
		}
		handles[0] = TraceEventNativeMethods.OpenTrace(ref primaryLogFile);
		if (ulong.MaxValue == handles[0])
		{
			Marshal.ThrowExceptionForHR(TraceEventNativeMethods.GetHRForLastWin32Error());
		}
	}

	private bool TraceEventBufferCallback(IntPtr rawLogFile)
	{
		return true;
	}

	private unsafe void RawDispatch(TraceEventNativeMethods.EVENT_RECORD* rawData)
	{
		if (rawData != null)
		{
			Lookup(rawData)?.Dispatch();
		}
	}

	private TraceEvent[] FindTemplates(Guid providerId)
	{
		if (providerId == SharePointDiagnosticsProviderTraceEventParser.ProviderGuid)
		{
			return SharePointDiagnosticsEvents;
		}
		return null;
	}

	internal unsafe TraceEvent Lookup(TraceEventNativeMethods.EVENT_RECORD* eventRecord)
	{
		TraceEvent traceEvent = null;
		ushort id = eventRecord->EventHeader.Id;
		int num = id - 1;
		if ((eventRecord->EventHeader.Flags & 0x100) == 0)
		{
			TraceEvent[] array = FindTemplates(eventRecord->EventHeader.ProviderId);
			if (array != null && num < array.Length)
			{
				traceEvent = array[id - 1];
				if ((uint)traceEvent.eventID == id)
				{
					traceEvent.eventRecord = eventRecord;
					traceEvent.userData = eventRecord->UserData;
				}
			}
		}
		return traceEvent;
	}

	public void RegisterEventTemplate(TraceEvent traceEvent)
	{
		TraceEvent[] array = FindTemplates(traceEvent.providerGuid);
		if (array == null)
		{
			throw new InvalidOperationException(SPResource.GetString("CannotFindTemplate"));
		}
		if (array.Length > (int)(traceEvent.eventID - 1))
		{
			array[(uint)(traceEvent.eventID - 1)] = traceEvent;
		}
	}

	public void UnRegisterEventTemplate(TraceEvent traceEvent)
	{
		TraceEvent[] array = FindTemplates(traceEvent.providerGuid);
		if (array == null)
		{
			throw new InvalidOperationException(SPResource.GetString("CannotFindTemplate"));
		}
		if (array.Length > (int)(traceEvent.eventID - 1))
		{
			array[(uint)(traceEvent.eventID - 1)] = null;
		}
	}

	public bool Process()
	{
		int dwErr = TraceEventNativeMethods.ProcessTrace(handles, (uint)handles.Length, (IntPtr)0, (IntPtr)0);
		Marshal.ThrowExceptionForHR(TraceEventNativeMethods.GetHRFromWin32(dwErr));
		return true;
	}
}
