using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Microsoft.Office.Server.Search.Monitoring;

public class FederationQueryLatencyReportDataSource : QueryReportDataSource
{
	public DataTable FlowNamesTable { get; set; }

	internal override string ReportingComponentName => "Flow";

	protected override string GetSprocName()
	{
		if (AreAllAggregatedFiltersAvailable())
		{
			return "Search_GetFederationQueryLatencyAggregated";
		}
		return "Search_GetFederationQueryLatencyVerbose";
	}

	protected override ICollection<SqlParameter> GetSqlParameters()
	{
		ICollection<SqlParameter> sqlParameters = base.GetSqlParameters();
		SqlParameter sqlParameter = new SqlParameter("@flowNames", FlowNamesTable);
		sqlParameter.SqlDbType = SqlDbType.Structured;
		sqlParameter.TypeName = "FlowNameTableType";
		sqlParameters.Add(sqlParameter);
		return sqlParameters;
	}
}
