using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200006A RID: 106
	internal class EventPipelineUsage : SPSimpleUsageEvent
	{
		// Token: 0x060003C7 RID: 967 RVA: 0x00078D10 File Offset: 0x00076F10
		public EventPipelineUsage(string pUsageReceiverName, int pNumberOfEntriesReceived, int pNumberOfEntriesFilteredOut, int pNumberOfEntriesToSend, int pNumberOfAnonEntries, string pExceptionType, long pTotalMilliseconds, int pMaxEntryLatencySeconds)
		{
			this.UsageReceiverName = pUsageReceiverName;
			this.NumberOfEntriesReceived = pNumberOfEntriesReceived;
			this.NumberOfEntriesFilteredOut = pNumberOfEntriesFilteredOut;
			this.NumberOfEntriesToSend = pNumberOfEntriesToSend;
			this.NumberOfAnonEntries = pNumberOfAnonEntries;
			this.ExceptionType = pExceptionType;
			this.TotalMilliseconds = pTotalMilliseconds;
			this.MaxEntryLatencySeconds = pMaxEntryLatencySeconds;
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00078D60 File Offset: 0x00076F60
		internal EventPipelineUsage()
		{
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x00078D68 File Offset: 0x00076F68
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "UsageReceiverName", this.UsageReceiverName },
					{ "NumberOfEntriesReceived", this.NumberOfEntriesReceived },
					{ "NumberOfEntriesFilteredOut", this.NumberOfEntriesFilteredOut },
					{ "NumberOfEntriesToSend", this.NumberOfEntriesToSend },
					{ "NumberOfAnonEntries", this.NumberOfAnonEntries },
					{ "ExceptionType", this.ExceptionType },
					{ "TotalMilliseconds", this.TotalMilliseconds },
					{ "MaxEntryLatencySeconds", this.MaxEntryLatencySeconds }
				};
			}
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00078E22 File Offset: 0x00077022
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("EventPipelineUsage", this.PropertyDictionary);
		}

		// Token: 0x060003CB RID: 971 RVA: 0x00078E34 File Offset: 0x00077034
		public static void WriteLog(string pUsageReceiverName, int pNumberOfEntriesReceived, int pNumberOfEntriesFilteredOut, int pNumberOfEntriesToSend, int pNumberOfAnonEntries, string pExceptionType, long pTotalMilliseconds, int pMaxEntryLatencySeconds)
		{
			SPSimpleUsageEventLog.WriteLog("EventPipelineUsage", new Dictionary<string, object>
			{
				{ "UsageReceiverName", pUsageReceiverName },
				{ "NumberOfEntriesReceived", pNumberOfEntriesReceived },
				{ "NumberOfEntriesFilteredOut", pNumberOfEntriesFilteredOut },
				{ "NumberOfEntriesToSend", pNumberOfEntriesToSend },
				{ "NumberOfAnonEntries", pNumberOfAnonEntries },
				{ "ExceptionType", pExceptionType },
				{ "TotalMilliseconds", pTotalMilliseconds },
				{ "MaxEntryLatencySeconds", pMaxEntryLatencySeconds }
			});
		}

		// Token: 0x04000205 RID: 517
		internal string UsageReceiverName;

		// Token: 0x04000206 RID: 518
		internal int NumberOfEntriesReceived;

		// Token: 0x04000207 RID: 519
		internal int NumberOfEntriesFilteredOut;

		// Token: 0x04000208 RID: 520
		internal int NumberOfEntriesToSend;

		// Token: 0x04000209 RID: 521
		internal int NumberOfAnonEntries;

		// Token: 0x0400020A RID: 522
		internal string ExceptionType;

		// Token: 0x0400020B RID: 523
		internal long TotalMilliseconds;

		// Token: 0x0400020C RID: 524
		internal int MaxEntryLatencySeconds;
	}
}
