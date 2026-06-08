using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200007C RID: 124
	internal class NTEventLogEntry : SPSimpleUsageEvent
	{
		// Token: 0x06000421 RID: 1057 RVA: 0x0007BAE8 File Offset: 0x00079CE8
		public NTEventLogEntry(DateTime pEventLogTimestamp, string pMachineName, bool pLogType, int pSeverity, string pSource, long pEvent, string pCategory, string pDescription)
		{
			this.EventLogTimestamp = pEventLogTimestamp;
			this.MachineName = pMachineName;
			this.LogType = pLogType;
			this.Severity = pSeverity;
			this.Source = pSource;
			this.Event = pEvent;
			this.Category = pCategory;
			this.Description = pDescription;
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0007BB38 File Offset: 0x00079D38
		internal NTEventLogEntry()
		{
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x0007BB40 File Offset: 0x00079D40
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "EventLogTimestamp", this.EventLogTimestamp },
					{ "MachineName", this.MachineName },
					{ "LogType", this.LogType },
					{ "Severity", this.Severity },
					{ "Source", this.Source },
					{ "Event", this.Event },
					{ "Category", this.Category },
					{ "Description", this.Description }
				};
			}
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0007BBF0 File Offset: 0x00079DF0
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("NTEventLogEntry", this.PropertyDictionary);
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0007BC04 File Offset: 0x00079E04
		public static void WriteLog(DateTime pEventLogTimestamp, string pMachineName, bool pLogType, int pSeverity, string pSource, long pEvent, string pCategory, string pDescription)
		{
			SPSimpleUsageEventLog.WriteLog("NTEventLogEntry", new Dictionary<string, object>
			{
				{ "EventLogTimestamp", pEventLogTimestamp },
				{ "MachineName", pMachineName },
				{ "LogType", pLogType },
				{ "Severity", pSeverity },
				{ "Source", pSource },
				{ "Event", pEvent },
				{ "Category", pCategory },
				{ "Description", pDescription }
			});
		}

		// Token: 0x040002E6 RID: 742
		internal DateTime EventLogTimestamp;

		// Token: 0x040002E7 RID: 743
		internal string MachineName;

		// Token: 0x040002E8 RID: 744
		internal bool LogType;

		// Token: 0x040002E9 RID: 745
		internal int Severity;

		// Token: 0x040002EA RID: 746
		internal string Source;

		// Token: 0x040002EB RID: 747
		internal long Event;

		// Token: 0x040002EC RID: 748
		internal string Category;

		// Token: 0x040002ED RID: 749
		internal string Description;
	}
}
