using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Microsoft.Office.Server.Search.Monitoring;

public abstract class QueryReportDataSource : ReportDataSource
{
	private DataTable[] _filterTables = new DataTable[Enum.GetValues(typeof(QueryAggregatorFilterType)).Length];

	private QueryHealthMonitoringSettingsWrapper _settings;

	internal QueryHealthMonitoringSettingsWrapper Settings
	{
		get
		{
			return _settings;
		}
		set
		{
			_settings = value;
		}
	}

	internal abstract string ReportingComponentName { get; }

	protected override string GetSprocName()
	{
		return base.GetSprocName();
	}

	protected override ICollection<SqlParameter> GetSqlParameters()
	{
		ICollection<SqlParameter> sqlParameters = base.GetSqlParameters();
		SqlParameter sqlParameter = new SqlParameter("@applicationTypes", GetFilterTable(QueryAggregatorFilterType.ApplicationType));
		sqlParameter.SqlDbType = SqlDbType.Structured;
		sqlParameter.TypeName = "ApplicationTypeTableType";
		sqlParameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@resultPageUrls", GetFilterTable(QueryAggregatorFilterType.ResultPageUrl));
		sqlParameter2.SqlDbType = SqlDbType.Structured;
		sqlParameter2.TypeName = "ResultPageUrlTableType";
		sqlParameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@imsFlows", GetFilterTable(QueryAggregatorFilterType.ImsFlow));
		sqlParameter3.SqlDbType = SqlDbType.Structured;
		sqlParameter3.TypeName = "ImsFlowTableType";
		sqlParameters.Add(sqlParameter3);
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add("TenantId", typeof(string));
		SqlParameter sqlParameter4 = new SqlParameter("@tenantIds", dataTable);
		sqlParameter4.SqlDbType = SqlDbType.Structured;
		sqlParameter4.TypeName = "TenantIdTableType";
		sqlParameters.Add(sqlParameter4);
		return sqlParameters;
	}

	internal void SetFilterTable(QueryAggregatorFilterType eType, DataTable dataTable)
	{
		_filterTables[(int)eType] = dataTable;
	}

	internal DataTable GetFilterTable(QueryAggregatorFilterType eType)
	{
		return _filterTables[(int)eType];
	}

	internal bool CanUseAggregatedValues(QueryAggregatorFilterType eType)
	{
		if (_settings != null)
		{
			return _settings.AggregateOn(eType);
		}
		return false;
	}

	internal virtual bool AreAllAggregatedFiltersAvailable()
	{
		for (int i = 0; i < QueryHealthMonitoringSettings.NumFilters(); i++)
		{
			DataTable filterTable = GetFilterTable((QueryAggregatorFilterType)i);
			if (filterTable != null && filterTable.Rows.Count > 0 && !CanUseAggregatedValues((QueryAggregatorFilterType)i))
			{
				return false;
			}
		}
		return true;
	}

	internal virtual bool AreAllAggregatedTagsAvailable()
	{
		for (int i = 0; i < QueryHealthMonitoringSettings.NumFilters(); i++)
		{
			if (!CanUseAggregatedValues((QueryAggregatorFilterType)i))
			{
				return false;
			}
		}
		return true;
	}
}
