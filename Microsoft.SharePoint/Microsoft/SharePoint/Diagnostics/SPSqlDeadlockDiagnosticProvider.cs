using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019DB RID: 6619
	internal class SPSqlDeadlockDiagnosticProvider : SPSqlTraceDiagnosticProvider
	{
		// Token: 0x06010AE2 RID: 68322 RVA: 0x00665E07 File Offset: 0x00664007
		public SPSqlDeadlockDiagnosticProvider()
		{
		}

		// Token: 0x06010AE3 RID: 68323 RVA: 0x00665E0F File Offset: 0x0066400F
		public SPSqlDeadlockDiagnosticProvider(SPService service)
			: base(SPResource.GetString("SPSqlDeadlockDiagnosticProviderDescription", new object[0]), SPSqlDeadlockDiagnosticProvider.s_Name, "every 1 minutes", service)
		{
			base.Title = SPResource.GetString("SPSqlDeadlockDiagnosticProviderTitle", new object[0]);
		}

		// Token: 0x170052C4 RID: 21188
		// (get) Token: 0x06010AE4 RID: 68324 RVA: 0x00665E48 File Offset: 0x00664048
		protected override SqlTraceEvents[] Events
		{
			get
			{
				return SPSqlDeadlockDiagnosticProvider.s_Events;
			}
		}

		// Token: 0x170052C5 RID: 21189
		// (get) Token: 0x06010AE5 RID: 68325 RVA: 0x00665E4F File Offset: 0x0066404F
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPSqlDeadlockDiagnosticProviderTitle", new object[0]);
			}
		}

		// Token: 0x170052C6 RID: 21190
		// (get) Token: 0x06010AE6 RID: 68326 RVA: 0x00665E61 File Offset: 0x00664061
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPSqlDeadlockDiagnosticProviderDescription", new object[0]);
			}
		}

		// Token: 0x170052C7 RID: 21191
		// (get) Token: 0x06010AE7 RID: 68327 RVA: 0x00665E73 File Offset: 0x00664073
		public override string TableName
		{
			get
			{
				return "SQLDeadlocks";
			}
		}

		// Token: 0x170052C8 RID: 21192
		// (get) Token: 0x06010AE8 RID: 68328 RVA: 0x00665E7A File Offset: 0x0066407A
		protected override List<SqlTraceFilter> Filters
		{
			get
			{
				return SqlTraceFilter.None;
			}
		}

		// Token: 0x06010AE9 RID: 68329 RVA: 0x00665E84 File Offset: 0x00664084
		protected override void OnPreCreate()
		{
			SPFarm farm = base.Farm;
			if (farm != null && farm.InitializationSettings.IsEnabled)
			{
				SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
				bool value = initializationSettings.GetValue<bool>("Enablesqldeadlockprovider");
				if (value)
				{
					base.IsDisabled = false;
				}
			}
		}

		// Token: 0x0400AA92 RID: 43666
		internal static string s_Name = "job-diagnostics-sql-deadlock-provider";

		// Token: 0x0400AA93 RID: 43667
		private static SqlTraceEvents[] s_Events = new SqlTraceEvents[] { SqlTraceEvents.DeadlockGraphEvent };
	}
}
