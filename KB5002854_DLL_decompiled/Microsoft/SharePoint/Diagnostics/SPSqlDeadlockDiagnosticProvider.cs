using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Diagnostics;

internal class SPSqlDeadlockDiagnosticProvider : SPSqlTraceDiagnosticProvider
{
	internal static string s_Name = "job-diagnostics-sql-deadlock-provider";

	private static SqlTraceEvents[] s_Events = new SqlTraceEvents[1] { SqlTraceEvents.DeadlockGraphEvent };

	protected override SqlTraceEvents[] Events => s_Events;

	public override string DisplayName => SPResource.GetString("SPSqlDeadlockDiagnosticProviderTitle");

	public override string Description => SPResource.GetString("SPSqlDeadlockDiagnosticProviderDescription");

	public override string TableName => "SQLDeadlocks";

	protected override List<SqlTraceFilter> Filters => SqlTraceFilter.None;

	public SPSqlDeadlockDiagnosticProvider()
	{
	}

	public SPSqlDeadlockDiagnosticProvider(SPService service)
		: base(SPResource.GetString("SPSqlDeadlockDiagnosticProviderDescription"), s_Name, "every 1 minutes", service)
	{
		base.Title = SPResource.GetString("SPSqlDeadlockDiagnosticProviderTitle");
	}

	protected override void OnPreCreate()
	{
		SPFarm farm = base.Farm;
		if (farm != null && farm.InitializationSettings.IsEnabled)
		{
			SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
			if (initializationSettings.GetValue<bool>("Enablesqldeadlockprovider"))
			{
				base.IsDisabled = false;
			}
		}
	}
}
