using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000065 RID: 101
	internal class ModifiedSignalsToSignalStore : SPSimpleUsageEvent
	{
		// Token: 0x060003AE RID: 942 RVA: 0x00078766 File Offset: 0x00076966
		public ModifiedSignalsToSignalStore(int pNumberOfEntriesFilteredOut, int pNumberOfSignalsSucceeded, int pNumberOfSignalsFailed)
		{
			this.NumberOfEntriesFilteredOut = pNumberOfEntriesFilteredOut;
			this.NumberOfSignalsSucceeded = pNumberOfSignalsSucceeded;
			this.NumberOfSignalsFailed = pNumberOfSignalsFailed;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00078783 File Offset: 0x00076983
		internal ModifiedSignalsToSignalStore()
		{
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x0007878C File Offset: 0x0007698C
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "NumberOfEntriesFilteredOut", this.NumberOfEntriesFilteredOut },
					{ "NumberOfSignalsSucceeded", this.NumberOfSignalsSucceeded },
					{ "NumberOfSignalsFailed", this.NumberOfSignalsFailed }
				};
			}
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x000787E2 File Offset: 0x000769E2
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ModifiedSignalsToSignalStore", this.PropertyDictionary);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x000787F4 File Offset: 0x000769F4
		public static void WriteLog(int pNumberOfEntriesFilteredOut, int pNumberOfSignalsSucceeded, int pNumberOfSignalsFailed)
		{
			SPSimpleUsageEventLog.WriteLog("ModifiedSignalsToSignalStore", new Dictionary<string, object>
			{
				{ "NumberOfEntriesFilteredOut", pNumberOfEntriesFilteredOut },
				{ "NumberOfSignalsSucceeded", pNumberOfSignalsSucceeded },
				{ "NumberOfSignalsFailed", pNumberOfSignalsFailed }
			});
		}

		// Token: 0x040001ED RID: 493
		internal int NumberOfEntriesFilteredOut;

		// Token: 0x040001EE RID: 494
		internal int NumberOfSignalsSucceeded;

		// Token: 0x040001EF RID: 495
		internal int NumberOfSignalsFailed;
	}
}
