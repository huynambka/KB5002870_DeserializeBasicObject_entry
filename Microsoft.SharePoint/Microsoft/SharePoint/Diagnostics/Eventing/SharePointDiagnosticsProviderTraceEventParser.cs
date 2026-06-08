using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics.Eventing
{
	// Token: 0x020019BA RID: 6586
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SharePointDiagnosticsProviderTraceEventParser
	{
		// Token: 0x060109B9 RID: 68025 RVA: 0x0065EDB3 File Offset: 0x0065CFB3
		public SharePointDiagnosticsProviderTraceEventParser(RealTimeETWTraceSource source)
		{
			this.source = source;
		}

		// Token: 0x14000044 RID: 68
		// (add) Token: 0x060109BA RID: 68026 RVA: 0x0065EDC4 File Offset: 0x0065CFC4
		// (remove) Token: 0x060109BB RID: 68027 RVA: 0x0065EE04 File Offset: 0x0065D004
		public event Action<SPMonitorScopeStartTraceData> SPMonitoredScopeStart
		{
			add
			{
				this.source.RegisterEventTemplate(new SPMonitorScopeStartTraceData(value, 1, 1, "HttpRequest", default(Guid), 0, "Info", SharePointDiagnosticsProviderTraceEventParser.ProviderGuid, SharePointDiagnosticsProviderTraceEventParser.ProviderName));
			}
			remove
			{
				this.source.UnRegisterEventTemplate(new SPMonitorScopeStartTraceData(value, 1, 1, "HttpRequest", default(Guid), 0, "Info", SharePointDiagnosticsProviderTraceEventParser.ProviderGuid, SharePointDiagnosticsProviderTraceEventParser.ProviderName));
			}
		}

		// Token: 0x14000045 RID: 69
		// (add) Token: 0x060109BC RID: 68028 RVA: 0x0065EE44 File Offset: 0x0065D044
		// (remove) Token: 0x060109BD RID: 68029 RVA: 0x0065EE84 File Offset: 0x0065D084
		public event Action<SPMonitoredScopeStopTraceData> SPMonitoredScopeStop
		{
			add
			{
				this.source.RegisterEventTemplate(new SPMonitoredScopeStopTraceData(value, 2, 1, "HttpRequest", default(Guid), 0, "Info", SharePointDiagnosticsProviderTraceEventParser.ProviderGuid, SharePointDiagnosticsProviderTraceEventParser.ProviderName));
			}
			remove
			{
				this.source.UnRegisterEventTemplate(new SPMonitoredScopeStopTraceData(value, 2, 1, "HttpRequest", default(Guid), 0, "Info", SharePointDiagnosticsProviderTraceEventParser.ProviderGuid, SharePointDiagnosticsProviderTraceEventParser.ProviderName));
			}
		}

		// Token: 0x14000046 RID: 70
		// (add) Token: 0x060109BE RID: 68030 RVA: 0x0065EEC4 File Offset: 0x0065D0C4
		// (remove) Token: 0x060109BF RID: 68031 RVA: 0x0065EF04 File Offset: 0x0065D104
		public event Action<SPDiagnosticsDataTraceData> SPDiagnosticsDataEvent
		{
			add
			{
				this.source.RegisterEventTemplate(new SPDiagnosticsDataTraceData(value, 3, 1, "HttpRequest", default(Guid), 0, "Info", SharePointDiagnosticsProviderTraceEventParser.ProviderGuid, SharePointDiagnosticsProviderTraceEventParser.ProviderName));
			}
			remove
			{
				this.source.UnRegisterEventTemplate(new SPDiagnosticsDataTraceData(value, 3, 1, "HttpRequest", default(Guid), 0, "Info", SharePointDiagnosticsProviderTraceEventParser.ProviderGuid, SharePointDiagnosticsProviderTraceEventParser.ProviderName));
			}
		}

		// Token: 0x0400AA37 RID: 43575
		public const TraceEventID SPMonitoredScopeStartEventID = (TraceEventID)1;

		// Token: 0x0400AA38 RID: 43576
		public const TraceEventID SPMonitoredScopeStopEventID = (TraceEventID)2;

		// Token: 0x0400AA39 RID: 43577
		public const TraceEventID SPDiagnosticsDataEventEventID = (TraceEventID)3;

		// Token: 0x0400AA3A RID: 43578
		public static string ProviderName = "SharePointDiagnosticsProvider";

		// Token: 0x0400AA3B RID: 43579
		public static Guid ProviderGuid = new Guid(132834317, -20588, 18649, 140, 138, 9, 218, 51, 111, 133, 91);

		// Token: 0x0400AA3C RID: 43580
		private RealTimeETWTraceSource source;

		// Token: 0x020019BB RID: 6587
		public enum Keywords : long
		{
			// Token: 0x0400AA3E RID: 43582
			RealTimeDebug = 1L
		}
	}
}
