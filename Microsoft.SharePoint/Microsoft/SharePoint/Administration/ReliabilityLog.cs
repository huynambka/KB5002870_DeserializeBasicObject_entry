using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000056 RID: 86
	internal class ReliabilityLog : SPSimpleUsageEvent
	{
		// Token: 0x06000363 RID: 867 RVA: 0x00077350 File Offset: 0x00075550
		public ReliabilityLog(string pTag, int pLevel, string pMessage, string pMisc, string pUserAgent, DateTime pClientTime)
		{
			this.Tag = pTag;
			this.Level = pLevel;
			this.Message = pMessage;
			this.Misc = pMisc;
			this.UserAgent = pUserAgent;
			this.ClientTime = pClientTime;
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00077385 File Offset: 0x00075585
		internal ReliabilityLog()
		{
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000365 RID: 869 RVA: 0x00077390 File Offset: 0x00075590
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "Tag", this.Tag },
					{ "Level", this.Level },
					{ "Message", this.Message },
					{ "Misc", this.Misc },
					{ "UserAgent", this.UserAgent },
					{ "ClientTime", this.ClientTime }
				};
			}
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00077414 File Offset: 0x00075614
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ReliabilityLog", this.PropertyDictionary);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00077428 File Offset: 0x00075628
		public static void WriteLog(string pTag, int pLevel, string pMessage, string pMisc, string pUserAgent, DateTime pClientTime)
		{
			SPSimpleUsageEventLog.WriteLog("ReliabilityLog", new Dictionary<string, object>
			{
				{ "Tag", pTag },
				{ "Level", pLevel },
				{ "Message", pMessage },
				{ "Misc", pMisc },
				{ "UserAgent", pUserAgent },
				{ "ClientTime", pClientTime }
			});
		}

		// Token: 0x04000192 RID: 402
		internal string Tag;

		// Token: 0x04000193 RID: 403
		internal int Level;

		// Token: 0x04000194 RID: 404
		internal string Message;

		// Token: 0x04000195 RID: 405
		internal string Misc;

		// Token: 0x04000196 RID: 406
		internal string UserAgent;

		// Token: 0x04000197 RID: 407
		internal DateTime ClientTime;
	}
}
