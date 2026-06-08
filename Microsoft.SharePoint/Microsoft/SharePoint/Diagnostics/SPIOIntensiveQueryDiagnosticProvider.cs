using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019DA RID: 6618
	internal class SPIOIntensiveQueryDiagnosticProvider : SPSqlTraceDiagnosticProvider
	{
		// Token: 0x170052BE RID: 21182
		// (get) Token: 0x06010AD7 RID: 68311 RVA: 0x00665C9F File Offset: 0x00663E9F
		// (set) Token: 0x06010AD8 RID: 68312 RVA: 0x00665CA7 File Offset: 0x00663EA7
		public long ReadThreshold
		{
			get
			{
				return this.m_ReadThreshold;
			}
			set
			{
				this.m_ReadThreshold = value;
			}
		}

		// Token: 0x170052BF RID: 21183
		// (get) Token: 0x06010AD9 RID: 68313 RVA: 0x00665CB0 File Offset: 0x00663EB0
		public static SPIOIntensiveQueryDiagnosticProvider Local
		{
			get
			{
				SPFarm local = SPFarm.Local;
				if (local == null)
				{
					return null;
				}
				return local.TimerService.GetChild<SPIOIntensiveQueryDiagnosticProvider>(SPIOIntensiveQueryDiagnosticProvider.s_Name);
			}
		}

		// Token: 0x170052C0 RID: 21184
		// (get) Token: 0x06010ADA RID: 68314 RVA: 0x00665CDE File Offset: 0x00663EDE
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPIOIntensiveQueryDiagnosticProviderTitle", new object[0]);
			}
		}

		// Token: 0x170052C1 RID: 21185
		// (get) Token: 0x06010ADB RID: 68315 RVA: 0x00665CF0 File Offset: 0x00663EF0
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPIOIntensiveQueryDiagnosticProviderDescription", new object[0]);
			}
		}

		// Token: 0x06010ADC RID: 68316 RVA: 0x00665D02 File Offset: 0x00663F02
		public SPIOIntensiveQueryDiagnosticProvider()
		{
		}

		// Token: 0x06010ADD RID: 68317 RVA: 0x00665D18 File Offset: 0x00663F18
		public SPIOIntensiveQueryDiagnosticProvider(SPService service)
			: base(SPResource.GetString("SPIOIntensiveQueryDiagnosticProviderDescription", new object[0]), SPIOIntensiveQueryDiagnosticProvider.s_Name, "every 1 minutes", service)
		{
			base.Title = SPResource.GetString("SPIOIntensiveQueryDiagnosticProviderTitle", new object[0]);
			base.MaxTotalSizeInBytes = 10000000000000L;
		}

		// Token: 0x170052C2 RID: 21186
		// (get) Token: 0x06010ADE RID: 68318 RVA: 0x00665D78 File Offset: 0x00663F78
		protected override List<SqlTraceFilter> Filters
		{
			get
			{
				List<SqlTraceFilter> filters = base.Filters;
				filters.Add(new SqlTraceFilter(SqlTraceColumns.Reads, ">", this.ReadThreshold));
				return filters;
			}
		}

		// Token: 0x170052C3 RID: 21187
		// (get) Token: 0x06010ADF RID: 68319 RVA: 0x00665DAA File Offset: 0x00663FAA
		public override string TableName
		{
			get
			{
				return "SQLIOIntensiveQueries";
			}
		}

		// Token: 0x06010AE0 RID: 68320 RVA: 0x00665DB4 File Offset: 0x00663FB4
		protected override void OnPreCreate()
		{
			SPFarm farm = base.Farm;
			if (farm != null && farm.InitializationSettings.IsEnabled)
			{
				SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
				bool value = initializationSettings.GetValue<bool>("Enableiointensiveprovider");
				if (value)
				{
					base.IsDisabled = false;
				}
			}
		}

		// Token: 0x0400AA90 RID: 43664
		[Persisted]
		private long m_ReadThreshold = 50000L;

		// Token: 0x0400AA91 RID: 43665
		internal static string s_Name = "job-diagnostics-io-intensive-query-provider";
	}
}
