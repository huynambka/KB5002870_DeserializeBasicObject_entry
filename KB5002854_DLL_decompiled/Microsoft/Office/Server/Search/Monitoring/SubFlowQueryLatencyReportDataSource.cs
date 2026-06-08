using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Query;

namespace Microsoft.Office.Server.Search.Monitoring;

public class SubFlowQueryLatencyReportDataSource : QueryReportDataSource
{
	internal override string ReportingComponentName => "SubFlow";

	protected override string GetSprocName()
	{
		if (AreAllAggregatedFiltersAvailable())
		{
			return "Search_GetSubFlowLatencyAggregated";
		}
		return "Search_GetSubFlowLatencyAggregated";
	}

	protected override ICollection<SqlParameter> GetSqlParameters()
	{
		ICollection<SqlParameter> sqlParameters = base.GetSqlParameters();
		string value = "";
		switch (base.Metric)
		{
		case Metric.DefaultSharePointFlowQueryLatency:
			value = "Microsoft.ProductivitySearchFlow";
			break;
		case Metric.LocalSharePointFlowQueryLatency:
			value = SearchProvider.LocalSharePointProviderFlow;
			break;
		case Metric.PeopleSearchFlowQueryLatency:
			value = SearchProvider.LocalPeopleProviderFlow;
			break;
		default:
			ULS.SendTraceTag(1120210u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Unrecognized subflow metric: {0}", base.Metric);
			break;
		}
		SqlParameter sqlParameter = new SqlParameter("@parentFlow", value);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlParameters.Add(sqlParameter);
		return sqlParameters;
	}
}
