using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200006D RID: 109
	internal class RUMActionDelta : SPSimpleUsageEvent
	{
		// Token: 0x060003D6 RID: 982 RVA: 0x00079060 File Offset: 0x00077260
		public RUMActionDelta(int pVersion, int pAction, string pCorrelationId, string pLastSeenCorrelationId, string pUserAgent, long pBeginTime, int pFirstChance, int pNetworkDone, int pServerTime, int pEUPL)
		{
			this.Version = pVersion;
			this.Action = pAction;
			this.CorrelationId = pCorrelationId;
			this.LastSeenCorrelationId = pLastSeenCorrelationId;
			this.UserAgent = pUserAgent;
			this.BeginTime = pBeginTime;
			this.FirstChance = pFirstChance;
			this.NetworkDone = pNetworkDone;
			this.ServerTime = pServerTime;
			this.EUPL = pEUPL;
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x000790C0 File Offset: 0x000772C0
		internal RUMActionDelta()
		{
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x000790C8 File Offset: 0x000772C8
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "Version", this.Version },
					{ "Action", this.Action },
					{ "CorrelationId", this.CorrelationId },
					{ "LastSeenCorrelationId", this.LastSeenCorrelationId },
					{ "UserAgent", this.UserAgent },
					{ "BeginTime", this.BeginTime },
					{ "FirstChance", this.FirstChance },
					{ "NetworkDone", this.NetworkDone },
					{ "ServerTime", this.ServerTime },
					{ "EUPL", this.EUPL }
				};
			}
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x000791A9 File Offset: 0x000773A9
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("RUMActionDelta", this.PropertyDictionary);
		}

		// Token: 0x060003DA RID: 986 RVA: 0x000791BC File Offset: 0x000773BC
		public static void WriteLog(int pVersion, int pAction, string pCorrelationId, string pLastSeenCorrelationId, string pUserAgent, long pBeginTime, int pFirstChance, int pNetworkDone, int pServerTime, int pEUPL)
		{
			SPSimpleUsageEventLog.WriteLog("RUMActionDelta", new Dictionary<string, object>
			{
				{ "Version", pVersion },
				{ "Action", pAction },
				{ "CorrelationId", pCorrelationId },
				{ "LastSeenCorrelationId", pLastSeenCorrelationId },
				{ "UserAgent", pUserAgent },
				{ "BeginTime", pBeginTime },
				{ "FirstChance", pFirstChance },
				{ "NetworkDone", pNetworkDone },
				{ "ServerTime", pServerTime },
				{ "EUPL", pEUPL }
			});
		}

		// Token: 0x04000212 RID: 530
		internal int Version;

		// Token: 0x04000213 RID: 531
		internal int Action;

		// Token: 0x04000214 RID: 532
		internal string CorrelationId;

		// Token: 0x04000215 RID: 533
		internal string LastSeenCorrelationId;

		// Token: 0x04000216 RID: 534
		internal string UserAgent;

		// Token: 0x04000217 RID: 535
		internal long BeginTime;

		// Token: 0x04000218 RID: 536
		internal int FirstChance;

		// Token: 0x04000219 RID: 537
		internal int NetworkDone;

		// Token: 0x0400021A RID: 538
		internal int ServerTime;

		// Token: 0x0400021B RID: 539
		internal int EUPL;
	}
}
