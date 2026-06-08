using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics.Eventing
{
	// Token: 0x020019A3 RID: 6563
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class RealTimeETWTraceSource
	{
		// Token: 0x06010970 RID: 67952 RVA: 0x0065E678 File Offset: 0x0065C878
		public RealTimeETWTraceSource(string sessionName)
		{
			this.primaryLogFile = default(TraceEventNativeMethods.EVENT_TRACE_LOGFILEW);
			this.primaryLogFile.BufferCallback = new TraceEventNativeMethods.EventTraceBufferCallback(this.TraceEventBufferCallback);
			this.primaryLogFile.LogFileMode = 268435456U;
			this.primaryLogFile.EventCallback = new TraceEventNativeMethods.EventTraceEventCallback(this.RawDispatch);
			this.primaryLogFile.LoggerName = sessionName;
			this.primaryLogFile.LogFileMode = this.primaryLogFile.LogFileMode | 256U;
			if (this.handles == null)
			{
				this.handles = new ulong[1];
			}
			this.handles[0] = TraceEventNativeMethods.OpenTrace(ref this.primaryLogFile);
			if (18446744073709551615UL == this.handles[0])
			{
				Marshal.ThrowExceptionForHR(TraceEventNativeMethods.GetHRForLastWin32Error());
			}
		}

		// Token: 0x06010971 RID: 67953 RVA: 0x0065E741 File Offset: 0x0065C941
		private bool TraceEventBufferCallback(IntPtr rawLogFile)
		{
			return true;
		}

		// Token: 0x06010972 RID: 67954 RVA: 0x0065E744 File Offset: 0x0065C944
		private unsafe void RawDispatch(TraceEventNativeMethods.EVENT_RECORD* rawData)
		{
			if (rawData == null)
			{
				return;
			}
			TraceEvent traceEvent = this.Lookup(rawData);
			if (traceEvent != null)
			{
				traceEvent.Dispatch();
			}
		}

		// Token: 0x06010973 RID: 67955 RVA: 0x0065E768 File Offset: 0x0065C968
		private TraceEvent[] FindTemplates(Guid providerId)
		{
			if (providerId == SharePointDiagnosticsProviderTraceEventParser.ProviderGuid)
			{
				return this.SharePointDiagnosticsEvents;
			}
			return null;
		}

		// Token: 0x06010974 RID: 67956 RVA: 0x0065E780 File Offset: 0x0065C980
		internal unsafe TraceEvent Lookup(TraceEventNativeMethods.EVENT_RECORD* eventRecord)
		{
			TraceEvent traceEvent = null;
			ushort id = eventRecord->EventHeader.Id;
			int num = (int)(id - 1);
			if ((eventRecord->EventHeader.Flags & 256) == 0)
			{
				TraceEvent[] array = this.FindTemplates(eventRecord->EventHeader.ProviderId);
				if (array != null && num < array.Length)
				{
					traceEvent = array[(int)(id - 1)];
					if (traceEvent.eventID == (TraceEventID)id)
					{
						traceEvent.eventRecord = eventRecord;
						traceEvent.userData = eventRecord->UserData;
					}
				}
			}
			return traceEvent;
		}

		// Token: 0x06010975 RID: 67957 RVA: 0x0065E7F0 File Offset: 0x0065C9F0
		public void RegisterEventTemplate(TraceEvent traceEvent)
		{
			TraceEvent[] array = this.FindTemplates(traceEvent.providerGuid);
			if (array == null)
			{
				throw new InvalidOperationException(SPResource.GetString("CannotFindTemplate", new object[0]));
			}
			if (array.Length > (int)(traceEvent.eventID - (TraceEventID)1))
			{
				array[(int)(traceEvent.eventID - (TraceEventID)1)] = traceEvent;
			}
		}

		// Token: 0x06010976 RID: 67958 RVA: 0x0065E83C File Offset: 0x0065CA3C
		public void UnRegisterEventTemplate(TraceEvent traceEvent)
		{
			TraceEvent[] array = this.FindTemplates(traceEvent.providerGuid);
			if (array == null)
			{
				throw new InvalidOperationException(SPResource.GetString("CannotFindTemplate", new object[0]));
			}
			if (array.Length > (int)(traceEvent.eventID - (TraceEventID)1))
			{
				array[(int)(traceEvent.eventID - (TraceEventID)1)] = null;
			}
		}

		// Token: 0x06010977 RID: 67959 RVA: 0x0065E888 File Offset: 0x0065CA88
		public bool Process()
		{
			int num = TraceEventNativeMethods.ProcessTrace(this.handles, (uint)this.handles.Length, (IntPtr)0, (IntPtr)0);
			Marshal.ThrowExceptionForHR(TraceEventNativeMethods.GetHRFromWin32(num));
			return true;
		}

		// Token: 0x0400A973 RID: 43379
		private TraceEventNativeMethods.EVENT_TRACE_LOGFILEW primaryLogFile;

		// Token: 0x0400A974 RID: 43380
		private ulong[] handles;

		// Token: 0x0400A975 RID: 43381
		private TraceEvent[] SharePointDiagnosticsEvents = new TraceEvent[3];
	}
}
