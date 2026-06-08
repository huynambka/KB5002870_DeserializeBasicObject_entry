using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020000A2 RID: 162
	internal class ExperimentDownloadLog : SPSimpleUsageEvent
	{
		// Token: 0x060004DF RID: 1247 RVA: 0x00080C2B File Offset: 0x0007EE2B
		public ExperimentDownloadLog(string pExperimentName, bool pSuccess, bool pCumulative)
		{
			this.ExperimentName = pExperimentName;
			this.Success = pSuccess;
			this.Cumulative = pCumulative;
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00080C48 File Offset: 0x0007EE48
		internal ExperimentDownloadLog()
		{
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x00080C50 File Offset: 0x0007EE50
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "ExperimentName", this.ExperimentName },
					{ "Success", this.Success },
					{ "Cumulative", this.Cumulative }
				};
			}
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00080CA1 File Offset: 0x0007EEA1
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ExperimentDownloadLog", this.PropertyDictionary);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00080CB4 File Offset: 0x0007EEB4
		public static void WriteLog(string pExperimentName, bool pSuccess, bool pCumulative)
		{
			SPSimpleUsageEventLog.WriteLog("ExperimentDownloadLog", new Dictionary<string, object>
			{
				{ "ExperimentName", pExperimentName },
				{ "Success", pSuccess },
				{ "Cumulative", pCumulative }
			});
		}

		// Token: 0x04000474 RID: 1140
		internal string ExperimentName;

		// Token: 0x04000475 RID: 1141
		internal bool Success;

		// Token: 0x04000476 RID: 1142
		internal bool Cumulative;
	}
}
