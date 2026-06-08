using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Microsoft.Office.Server.Search.Monitoring;

public class IndexEngineQueryLatencyReportDataSource : QueryReportDataSource
{
	public DataTable MachineNamesTable { get; set; }

	internal override string ReportingComponentName => "IndexEngine";

	protected override string GetSprocName()
	{
		if (AreAllAggregatedFiltersAvailable())
		{
			return "Search_GetIndexEngineQueryLatencyAggregated";
		}
		return "Search_GetIndexEngineQueryLatencyVerbose";
	}

	protected override ICollection<SqlParameter> GetSqlParameters()
	{
		ICollection<SqlParameter> sqlParameters = base.GetSqlParameters();
		SqlParameter sqlParameter = new SqlParameter("@machineNames", MachineNamesTable);
		sqlParameter.SqlDbType = SqlDbType.Structured;
		sqlParameter.TypeName = "MachineNameTableType";
		sqlParameters.Add(sqlParameter);
		return sqlParameters;
	}
}
