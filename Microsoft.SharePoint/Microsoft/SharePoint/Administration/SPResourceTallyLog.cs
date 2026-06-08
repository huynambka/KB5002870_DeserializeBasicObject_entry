using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000073 RID: 115
	internal class SPResourceTallyLog : SPSimpleUsageEvent
	{
		// Token: 0x060003F4 RID: 1012 RVA: 0x00079EE0 File Offset: 0x000780E0
		public SPResourceTallyLog(string pResourceTallyType, string pIdentity, string pResourceKind, int pLogLimitMilliseconds, int pThresholdMilliseconds, int pLocalTallyValue, int pNonLocalTallyValue, int pFarmTallyValue, string pTallyEvent)
		{
			this.ResourceTallyType = pResourceTallyType;
			this.Identity = pIdentity;
			this.ResourceKind = pResourceKind;
			this.LogLimitMilliseconds = pLogLimitMilliseconds;
			this.ThresholdMilliseconds = pThresholdMilliseconds;
			this.LocalTallyValue = pLocalTallyValue;
			this.NonLocalTallyValue = pNonLocalTallyValue;
			this.FarmTallyValue = pFarmTallyValue;
			this.TallyEvent = pTallyEvent;
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00079F38 File Offset: 0x00078138
		internal SPResourceTallyLog()
		{
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x00079F40 File Offset: 0x00078140
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "ResourceTallyType", this.ResourceTallyType },
					{ "Identity", this.Identity },
					{ "ResourceKind", this.ResourceKind },
					{ "LogLimitMilliseconds", this.LogLimitMilliseconds },
					{ "ThresholdMilliseconds", this.ThresholdMilliseconds },
					{ "LocalTallyValue", this.LocalTallyValue },
					{ "NonLocalTallyValue", this.NonLocalTallyValue },
					{ "FarmTallyValue", this.FarmTallyValue },
					{ "TallyEvent", this.TallyEvent }
				};
			}
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0007A006 File Offset: 0x00078206
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SPResourceTallyLog", this.PropertyDictionary);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0007A018 File Offset: 0x00078218
		public static void WriteLog(string pResourceTallyType, string pIdentity, string pResourceKind, int pLogLimitMilliseconds, int pThresholdMilliseconds, int pLocalTallyValue, int pNonLocalTallyValue, int pFarmTallyValue, string pTallyEvent)
		{
			SPSimpleUsageEventLog.WriteLog("SPResourceTallyLog", new Dictionary<string, object>
			{
				{ "ResourceTallyType", pResourceTallyType },
				{ "Identity", pIdentity },
				{ "ResourceKind", pResourceKind },
				{ "LogLimitMilliseconds", pLogLimitMilliseconds },
				{ "ThresholdMilliseconds", pThresholdMilliseconds },
				{ "LocalTallyValue", pLocalTallyValue },
				{ "NonLocalTallyValue", pNonLocalTallyValue },
				{ "FarmTallyValue", pFarmTallyValue },
				{ "TallyEvent", pTallyEvent }
			});
		}

		// Token: 0x04000257 RID: 599
		internal string ResourceTallyType;

		// Token: 0x04000258 RID: 600
		internal string Identity;

		// Token: 0x04000259 RID: 601
		internal string ResourceKind;

		// Token: 0x0400025A RID: 602
		internal int LogLimitMilliseconds;

		// Token: 0x0400025B RID: 603
		internal int ThresholdMilliseconds;

		// Token: 0x0400025C RID: 604
		internal int LocalTallyValue;

		// Token: 0x0400025D RID: 605
		internal int NonLocalTallyValue;

		// Token: 0x0400025E RID: 606
		internal int FarmTallyValue;

		// Token: 0x0400025F RID: 607
		internal string TallyEvent;
	}
}
