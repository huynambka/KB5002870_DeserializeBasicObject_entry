using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000066 RID: 102
	internal class FarmLevelStatistic : SPSimpleUsageEvent
	{
		// Token: 0x060003B3 RID: 947 RVA: 0x00078845 File Offset: 0x00076A45
		public FarmLevelStatistic(string pAnalysisRun, string pStatisticName, string pSignalType, int pValue)
		{
			this.AnalysisRun = pAnalysisRun;
			this.StatisticName = pStatisticName;
			this.SignalType = pSignalType;
			this.Value = pValue;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0007886A File Offset: 0x00076A6A
		internal FarmLevelStatistic()
		{
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x00078874 File Offset: 0x00076A74
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "AnalysisRun", this.AnalysisRun },
					{ "StatisticName", this.StatisticName },
					{ "SignalType", this.SignalType },
					{ "Value", this.Value }
				};
			}
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x000788D1 File Offset: 0x00076AD1
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("FarmLevelStatistic", this.PropertyDictionary);
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x000788E4 File Offset: 0x00076AE4
		public static void WriteLog(string pAnalysisRun, string pStatisticName, string pSignalType, int pValue)
		{
			SPSimpleUsageEventLog.WriteLog("FarmLevelStatistic", new Dictionary<string, object>
			{
				{ "AnalysisRun", pAnalysisRun },
				{ "StatisticName", pStatisticName },
				{ "SignalType", pSignalType },
				{ "Value", pValue }
			});
		}

		// Token: 0x040001F0 RID: 496
		internal string AnalysisRun;

		// Token: 0x040001F1 RID: 497
		internal string StatisticName;

		// Token: 0x040001F2 RID: 498
		internal string SignalType;

		// Token: 0x040001F3 RID: 499
		internal int Value;
	}
}
