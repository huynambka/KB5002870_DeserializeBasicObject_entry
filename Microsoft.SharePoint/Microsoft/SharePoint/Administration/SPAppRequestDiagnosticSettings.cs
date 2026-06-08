using System;
using System.Globalization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000741 RID: 1857
	public sealed class SPAppRequestDiagnosticSettings : SPPersistedObject
	{
		// Token: 0x06004874 RID: 18548 RVA: 0x00238DC6 File Offset: 0x00236FC6
		public SPAppRequestDiagnosticSettings()
		{
		}

		// Token: 0x06004875 RID: 18549 RVA: 0x00238DE0 File Offset: 0x00236FE0
		private SPAppRequestDiagnosticSettings(SPPersistedObject parent)
			: base("SPAppRequestDiagnosticSettings", parent)
		{
		}

		// Token: 0x170013D2 RID: 5074
		// (get) Token: 0x06004876 RID: 18550 RVA: 0x00238E00 File Offset: 0x00237000
		// (set) Token: 0x06004877 RID: 18551 RVA: 0x00238E08 File Offset: 0x00237008
		public bool ExcludeAnonymousFailuresInTraceCache
		{
			get
			{
				return this.m_ExcludeAnonymousFailuresInTraceCache;
			}
			set
			{
				this.m_ExcludeAnonymousFailuresInTraceCache = value;
			}
		}

		// Token: 0x170013D3 RID: 5075
		// (get) Token: 0x06004878 RID: 18552 RVA: 0x00238E11 File Offset: 0x00237011
		// (set) Token: 0x06004879 RID: 18553 RVA: 0x00238E19 File Offset: 0x00237019
		public int TraceCacheSampleNumber
		{
			get
			{
				return this.m_traceCacheSampleNumber;
			}
			set
			{
				this.m_traceCacheSampleNumber = value;
			}
		}

		// Token: 0x170013D4 RID: 5076
		// (get) Token: 0x0600487A RID: 18554 RVA: 0x00238E24 File Offset: 0x00237024
		public static SPAppRequestDiagnosticSettings Local
		{
			get
			{
				SPFarm local = SPFarm.Local;
				if (local == null)
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "NoFarmObject", new object[0]));
				}
				SPAppRequestDiagnosticSettings spappRequestDiagnosticSettings = (SPAppRequestDiagnosticSettings)local.GetObject("SPAppRequestDiagnosticSettings", SPWebService.ContentService.Id, typeof(SPAppRequestDiagnosticSettings));
				if (spappRequestDiagnosticSettings == null)
				{
					spappRequestDiagnosticSettings = new SPAppRequestDiagnosticSettings(SPWebService.ContentService);
				}
				return spappRequestDiagnosticSettings;
			}
		}

		// Token: 0x04002D53 RID: 11603
		private const string objectName = "SPAppRequestDiagnosticSettings";

		// Token: 0x04002D54 RID: 11604
		[Persisted]
		private bool m_ExcludeAnonymousFailuresInTraceCache = true;

		// Token: 0x04002D55 RID: 11605
		[Persisted]
		private int m_traceCacheSampleNumber = 1000;
	}
}
