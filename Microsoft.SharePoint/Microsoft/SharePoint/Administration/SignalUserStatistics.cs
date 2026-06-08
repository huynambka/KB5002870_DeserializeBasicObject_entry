using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000057 RID: 87
	internal class SignalUserStatistics : SPSimpleUsageEvent
	{
		// Token: 0x06000368 RID: 872 RVA: 0x0007749A File Offset: 0x0007569A
		public SignalUserStatistics(int pNumberOfUsers, int pNumberOfSignals, int pMaxSignalsPerUser, int pMinSignalsPerUser, double pAvgSignalsPerUser)
		{
			this.NumberOfUsers = pNumberOfUsers;
			this.NumberOfSignals = pNumberOfSignals;
			this.MaxSignalsPerUser = pMaxSignalsPerUser;
			this.MinSignalsPerUser = pMinSignalsPerUser;
			this.AvgSignalsPerUser = pAvgSignalsPerUser;
		}

		// Token: 0x06000369 RID: 873 RVA: 0x000774C7 File Offset: 0x000756C7
		internal SignalUserStatistics()
		{
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600036A RID: 874 RVA: 0x000774D0 File Offset: 0x000756D0
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "NumberOfUsers", this.NumberOfUsers },
					{ "NumberOfSignals", this.NumberOfSignals },
					{ "MaxSignalsPerUser", this.MaxSignalsPerUser },
					{ "MinSignalsPerUser", this.MinSignalsPerUser },
					{ "AvgSignalsPerUser", this.AvgSignalsPerUser }
				};
			}
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00077552 File Offset: 0x00075752
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SignalUserStatistics", this.PropertyDictionary);
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00077564 File Offset: 0x00075764
		public static void WriteLog(int pNumberOfUsers, int pNumberOfSignals, int pMaxSignalsPerUser, int pMinSignalsPerUser, double pAvgSignalsPerUser)
		{
			SPSimpleUsageEventLog.WriteLog("SignalUserStatistics", new Dictionary<string, object>
			{
				{ "NumberOfUsers", pNumberOfUsers },
				{ "NumberOfSignals", pNumberOfSignals },
				{ "MaxSignalsPerUser", pMaxSignalsPerUser },
				{ "MinSignalsPerUser", pMinSignalsPerUser },
				{ "AvgSignalsPerUser", pAvgSignalsPerUser }
			});
		}

		// Token: 0x04000198 RID: 408
		internal int NumberOfUsers;

		// Token: 0x04000199 RID: 409
		internal int NumberOfSignals;

		// Token: 0x0400019A RID: 410
		internal int MaxSignalsPerUser;

		// Token: 0x0400019B RID: 411
		internal int MinSignalsPerUser;

		// Token: 0x0400019C RID: 412
		internal double AvgSignalsPerUser;
	}
}
