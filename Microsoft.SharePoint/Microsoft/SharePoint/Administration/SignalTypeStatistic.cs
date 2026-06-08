using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000058 RID: 88
	internal class SignalTypeStatistic : SPSimpleUsageEvent
	{
		// Token: 0x0600036D RID: 877 RVA: 0x000775D8 File Offset: 0x000757D8
		public SignalTypeStatistic(string pType, int pNumberOfSignals)
		{
			this.Type = pType;
			this.NumberOfSignals = pNumberOfSignals;
		}

		// Token: 0x0600036E RID: 878 RVA: 0x000775EE File Offset: 0x000757EE
		internal SignalTypeStatistic()
		{
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600036F RID: 879 RVA: 0x000775F8 File Offset: 0x000757F8
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "Type", this.Type },
					{ "NumberOfSignals", this.NumberOfSignals }
				};
			}
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00077633 File Offset: 0x00075833
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SignalTypeStatistic", this.PropertyDictionary);
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00077648 File Offset: 0x00075848
		public static void WriteLog(string pType, int pNumberOfSignals)
		{
			SPSimpleUsageEventLog.WriteLog("SignalTypeStatistic", new Dictionary<string, object>
			{
				{ "Type", pType },
				{ "NumberOfSignals", pNumberOfSignals }
			});
		}

		// Token: 0x0400019D RID: 413
		internal string Type;

		// Token: 0x0400019E RID: 414
		internal int NumberOfSignals;
	}
}
