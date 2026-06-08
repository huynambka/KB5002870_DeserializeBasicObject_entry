using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

[Obsolete("This class is unused - TODO: Remove")]
public sealed class DictionaryHealthAnalyzer
{
	private readonly StringBuilder report = new StringBuilder(400);

	private readonly string flowName;

	internal DictionaryHealthAnalyzer(string flowName)
	{
		this.flowName = flowName;
	}

	internal string GetLastSuccessfulDeployment(Guid ssa)
	{
		DataTable dictionaryMonitoringLastRunData = GetDictionaryMonitoringLastRunData(ssa, DictionaryDeploymentEventAggregator.DeploymentStatus.Succeeded, flowName);
		if (dictionaryMonitoringLastRunData.Rows.Count == 0)
		{
			ULS.SendTraceTag(2101769u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "LHS- DictionaryHealthAnalyzer-GetLastSuccessfulDeployment: No health monitoring data was available for the last successful deployment. Flow:{0}, SSA:{1}", new object[2] { flowName, ssa }));
			return string.Empty;
		}
		return CreateLastDeploymentReport(dictionaryMonitoringLastRunData.Rows[0], "Last successful deployment:");
	}

	internal string GetLastFailedDeployment(Guid ssa)
	{
		DataTable dictionaryMonitoringLastRunData = GetDictionaryMonitoringLastRunData(ssa, DictionaryDeploymentEventAggregator.DeploymentStatus.Failed, flowName);
		if (dictionaryMonitoringLastRunData.Rows.Count == 0)
		{
			ULS.SendTraceTag(2101770u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "LHS- DictionaryHealthAnalyzer-GetLastFailedDeployment: No health monitoring data was available for the last failed deployment. Flow:{0}, SSA:{1}", new object[2] { flowName, ssa }));
			return string.Empty;
		}
		return CreateLastDeploymentReport(dictionaryMonitoringLastRunData.Rows[0], "Last failed deployment");
	}

	internal string GetHealthReport(Guid ssa, int pastDays)
	{
		if (pastDays <= 0)
		{
			pastDays = 1;
		}
		string reportHeader = ((pastDays != 1) ? ("Dictionary Depoyment Health Report for the past " + pastDays + " days") : "Dictionary Depoyment Health Report for the past 24 hours");
		DataTable dictionaryMonitoringPerFlowData = GetDictionaryMonitoringPerFlowData(ssa, flowName, DateTime.UtcNow.AddDays(-pastDays), DateTime.UtcNow);
		int num = 0;
		int num2 = 0;
		double num3 = 0.0;
		double num4 = 0.0;
		if (dictionaryMonitoringPerFlowData.Rows.Count == 0)
		{
			ULS.SendTraceTag(2101771u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, string.Format(CultureInfo.InvariantCulture, "LHS- DictionaryHealthAnalyzer-GetHealthReport: No health monitoring data was available since: {0}, Flow: {1}, SSA: {2}.", new object[3]
			{
				DateTime.UtcNow.AddDays(-pastDays),
				flowName,
				ssa
			}));
			return string.Empty;
		}
		foreach (DataRow row in dictionaryMonitoringPerFlowData.Rows)
		{
			if ((short)row["Status"] == 1)
			{
				num++;
				long num5 = (long)row["Size"];
				num3 += (double)num5;
				if (num4 < (double)num5)
				{
					num4 = num5;
				}
			}
			else if ((short)row["Status"] == -1)
			{
				num2++;
			}
		}
		return CreateHealthReport(reportHeader, num, num2, num3 / (double)num, num4, ssa);
	}

	private static DataTable GetDictionaryMonitoringPerFlowData(Guid ssaId, string flowName, DateTime startDate, DateTime endDate)
	{
		List<SqlParameter> list = new List<SqlParameter>();
		SqlParameter sqlParameter = new SqlParameter("@applicationId", SqlDbType.UniqueIdentifier);
		sqlParameter.Value = ssaId;
		list.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@flowName", SqlDbType.NVarChar, 128);
		sqlParameter2.Value = flowName;
		list.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@startDate", SqlDbType.DateTime);
		sqlParameter3.Value = startDate;
		list.Add(sqlParameter3);
		SqlParameter sqlParameter4 = new SqlParameter("@endDate", SqlDbType.DateTime);
		sqlParameter4.Value = endDate;
		list.Add(sqlParameter4);
		TraceDiagnosticsProvider loggingProvider = new TraceDiagnosticsProvider();
		return DataAccess.ExecuteReportSproc((ILoggingProvider)(object)loggingProvider, "Search_GetDictionaryMonitoringPerFlowData", list);
	}

	private static DataTable GetDictionaryMonitoringLastRunData(Guid ssaId, DictionaryDeploymentEventAggregator.DeploymentStatus status, string flowName)
	{
		List<SqlParameter> list = new List<SqlParameter>();
		SqlParameter sqlParameter = new SqlParameter("@applicationId", SqlDbType.UniqueIdentifier);
		sqlParameter.Value = ssaId;
		list.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@dictionaryType", SqlDbType.NVarChar, 128);
		sqlParameter2.Value = flowName;
		list.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@deploymentStatus", SqlDbType.SmallInt);
		sqlParameter3.Value = status;
		list.Add(sqlParameter3);
		TraceDiagnosticsProvider loggingProvider = new TraceDiagnosticsProvider();
		return DataAccess.ExecuteReportSproc((ILoggingProvider)(object)loggingProvider, "Search_GetDictionaryMonitoringLastRunData", list);
	}

	private string CreateLastDeploymentReport(DataRow record, string reportHeader)
	{
		report.Clear();
		if (!string.IsNullOrWhiteSpace(reportHeader))
		{
			report.AppendLine(reportHeader);
			report.Append('-', 50);
			report.AppendLine();
		}
		report.AppendFormat(CultureInfo.InvariantCulture, "{0, -40}: {1}{2}", new object[3]
		{
			"SSA Id",
			record["ApplicationId"],
			Environment.NewLine
		});
		report.AppendFormat(CultureInfo.InvariantCulture, "{0, -40}: {1}{2}", new object[3]
		{
			"Correlation Id",
			record["CorrelationId"],
			Environment.NewLine
		});
		report.AppendFormat(CultureInfo.InvariantCulture, "{0, -40}: {1}{2}", new object[3]
		{
			"Node name",
			record["NodeName"],
			Environment.NewLine
		});
		report.AppendFormat(CultureInfo.InvariantCulture, "{0, -40}: {1}{2}", new object[3]
		{
			"Flow name",
			record["FlowName"],
			Environment.NewLine
		});
		report.AppendFormat(CultureInfo.InvariantCulture, "{0, -40}: {1}{2}", new object[3]
		{
			"Deployment time",
			record["LogTime"],
			Environment.NewLine
		});
		report.AppendFormat(CultureInfo.InvariantCulture, "{0, -40}: {1}{2}", new object[3]
		{
			"Dictionary name",
			record["DictionaryName"],
			Environment.NewLine
		});
		report.AppendFormat(CultureInfo.InvariantCulture, "{0, -40}: {1}{2}", new object[3]
		{
			"Dictionary version",
			record["Version"],
			Environment.NewLine
		});
		report.AppendFormat(CultureInfo.InvariantCulture, "{0, -40}: {1}{2}", new object[3]
		{
			"Number of dictionary entries",
			record["Entries"],
			Environment.NewLine
		});
		report.AppendFormat(CultureInfo.InvariantCulture, "{0, -40}: {1}{2}", new object[3]
		{
			"Number of tenants",
			record["Tenants"],
			Environment.NewLine
		});
		report.AppendFormat(CultureInfo.InvariantCulture, "{0, -40}: {1:0.000}{2}", new object[3]
		{
			"Size of compiled dictionary (MB)",
			(double)(long)record["Size"] / 1048576.0,
			Environment.NewLine
		});
		report.AppendFormat(CultureInfo.InvariantCulture, "{0, -40}: {1:0.000}{2}", new object[3]
		{
			"Dictionary compilation duration (Sec)",
			(double)(long)record["CompilationDuration"] / 1000.0,
			Environment.NewLine
		});
		report.AppendFormat(CultureInfo.InvariantCulture, "{0, -40}: {1:0.000}{2}", new object[3]
		{
			"Overall deployment duration (Sec)",
			(double)(long)record["OverallDuration"] / 1000.0,
			Environment.NewLine
		});
		report.AppendFormat(CultureInfo.InvariantCulture, "{0, -40}: {1}{2}", new object[3]
		{
			"Deployment status",
			Enum.GetName(typeof(DictionaryDeploymentEventAggregator.DeploymentStatus), record["Status"]),
			Environment.NewLine
		});
		if ((short)record["Status"] == -1)
		{
			report.AppendFormat(CultureInfo.InvariantCulture, "{0, -40}: {1}{2}", new object[3]
			{
				"Failure",
				record["Message"],
				Environment.NewLine
			});
		}
		ULS.SendTraceTag(2101772u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "LHS- Generated dictionary deployment health monitoring report: {0}", new object[1] { report }));
		return report.ToString();
	}

	private string CreateHealthReport(string reportHeader, int successfulDeployments, int failedDeployments, double averageDictionarySize, double maximumDictionarySize, Guid ssaId)
	{
		report.Clear();
		if (!string.IsNullOrWhiteSpace(reportHeader))
		{
			report.AppendLine(reportHeader);
			report.Append('-', 50);
			report.AppendLine();
		}
		report.AppendFormat(CultureInfo.InvariantCulture, "{0, -40}: {1}{2}", new object[3]
		{
			"SSA Id",
			ssaId,
			Environment.NewLine
		});
		report.AppendFormat(CultureInfo.InvariantCulture, "{0, -40}: {1}{2}", new object[3]
		{
			"Flow name",
			flowName,
			Environment.NewLine
		});
		report.AppendFormat(CultureInfo.InvariantCulture, "{0, -40}: {1}{2}", new object[3]
		{
			"Number of successful deployments",
			successfulDeployments,
			Environment.NewLine
		});
		report.AppendFormat(CultureInfo.InvariantCulture, "{0, -40}: {1}{2}", new object[3]
		{
			"Number of failed deployments",
			failedDeployments,
			Environment.NewLine
		});
		report.AppendFormat(CultureInfo.InvariantCulture, "{0, -40}: {1:0.000}{2}", new object[3]
		{
			"Average size of dictionaries (MB)",
			averageDictionarySize / 1048576.0,
			Environment.NewLine
		});
		report.AppendFormat(CultureInfo.InvariantCulture, "{0, -40}: {1:0.000}{2}", new object[3]
		{
			"Max size of dictionaries (MB)",
			maximumDictionarySize / 1048576.0,
			Environment.NewLine
		});
		ULS.SendTraceTag(2101773u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "LHS- Generated dictionary deployment health monitoring report: {0}", new object[1] { report }));
		return report.ToString();
	}
}
