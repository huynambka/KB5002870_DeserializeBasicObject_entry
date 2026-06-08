using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Diagnostics;

internal class SPIOIntensiveQueryDiagnosticProvider : SPSqlTraceDiagnosticProvider
{
	[Persisted]
	private long m_ReadThreshold = 50000L;

	internal static string s_Name = "job-diagnostics-io-intensive-query-provider";

	public long ReadThreshold
	{
		get
		{
			return m_ReadThreshold;
		}
		set
		{
			m_ReadThreshold = value;
		}
	}

	public static SPIOIntensiveQueryDiagnosticProvider Local
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				return null;
			}
			return local.TimerService.GetChild<SPIOIntensiveQueryDiagnosticProvider>(s_Name);
		}
	}

	public override string DisplayName => SPResource.GetString("SPIOIntensiveQueryDiagnosticProviderTitle");

	public override string Description => SPResource.GetString("SPIOIntensiveQueryDiagnosticProviderDescription");

	protected override List<SqlTraceFilter> Filters
	{
		get
		{
			List<SqlTraceFilter> filters = base.Filters;
			filters.Add(new SqlTraceFilter(SqlTraceColumns.Reads, ">", ReadThreshold));
			return filters;
		}
	}

	public override string TableName => "SQLIOIntensiveQueries";

	public SPIOIntensiveQueryDiagnosticProvider()
	{
	}

	public SPIOIntensiveQueryDiagnosticProvider(SPService service)
		: base(SPResource.GetString("SPIOIntensiveQueryDiagnosticProviderDescription"), s_Name, "every 1 minutes", service)
	{
		base.Title = SPResource.GetString("SPIOIntensiveQueryDiagnosticProviderTitle");
		base.MaxTotalSizeInBytes = 10000000000000L;
	}

	protected override void OnPreCreate()
	{
		SPFarm farm = base.Farm;
		if (farm != null && farm.InitializationSettings.IsEnabled)
		{
			SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
			if (initializationSettings.GetValue<bool>("Enableiointensiveprovider"))
			{
				base.IsDisabled = false;
			}
		}
	}
}
