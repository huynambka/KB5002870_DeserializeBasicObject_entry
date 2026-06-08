using System.Collections.ObjectModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.PerformancePoint.Scorecards.Indicators;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

public static class SQMRecorder
{
	private enum DatasourceAuthType
	{
		SecureStoreTargetApp,
		UnattendedServiceAccount,
		PerUser
	}

	public static bool CheckForSQM()
	{
		try
		{
			using (new RevertToSelfHelper(revert: true))
			{
				if (SQM.IsSqmEnabled())
				{
					return true;
				}
				return false;
			}
		}
		catch
		{
			throw;
		}
	}

	public static void RecordSQMDataSourceData(DataSource dataSource, DataSource oldDatasource, SqmEvent sqmEvent)
	{
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Expected I4, but got Unknown
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		if (dataSource == null)
		{
			return;
		}
		try
		{
			switch (dataSource.SourceName)
			{
			case "ADOMD.NET":
				switch (sqmEvent)
				{
				case SqmEvent.Created:
					RecordSQM(SQMDP.DATAID_PPS_DATASOURCE_ADOMD);
					if (dataSource.IsGemini)
					{
						RecordSQM(SQMDP.DATAID_PPS_DATASOURCE_GEMINI);
					}
					else
					{
						RecordSQM(SQMDP.DATAID_PPS_DATASOURCE_ASCUBE);
					}
					break;
				case SqmEvent.Deleted:
					RecordSQM(SQMDP.DATAID_PPS_DATASOURCE_ADOMD_DELETE);
					if (dataSource.IsGemini)
					{
						RecordSQM(SQMDP.DATAID_PPS_DATASOURCE_GEMINI_DELETE);
					}
					else
					{
						RecordSQM(SQMDP.DATAID_PPS_DATASOURCE_ASCUBE_DELETE);
					}
					break;
				case SqmEvent.Updated:
					if (oldDatasource != null && dataSource.IsGemini != oldDatasource.IsGemini)
					{
						if (dataSource.IsGemini)
						{
							RecordSQM(SQMDP.DATAID_PPS_DATASOURCE_GEMINI);
							RecordSQM(SQMDP.DATAID_PPS_DATASOURCE_ASCUBE_DELETE);
						}
						else
						{
							RecordSQM(SQMDP.DATAID_PPS_DATASOURCE_GEMINI_DELETE);
							RecordSQM(SQMDP.DATAID_PPS_DATASOURCE_ASCUBE);
						}
					}
					break;
				}
				break;
			case "ExcelServicesWorkbook":
				switch (sqmEvent)
				{
				case SqmEvent.Created:
					RecordSQM(SQMDP.DATAID_PPS_DATASOURCE_EXCELSERVICESWORKBOOK);
					break;
				case SqmEvent.Deleted:
					RecordSQM(SQMDP.DATAID_PPS_DATASOURCE_EXCELSERVICESWORKBOOK_DELETE);
					break;
				}
				break;
			case "ExcelWorkbook":
				switch (sqmEvent)
				{
				case SqmEvent.Created:
					RecordSQM(SQMDP.DATAID_PPS_DATASOURCE_EXCELWORKBOOK);
					break;
				case SqmEvent.Deleted:
					RecordSQM(SQMDP.DATAID_PPS_DATASOURCE_EXCELWORKBOOK_DELETE);
					break;
				}
				break;
			case "SpListDataSource":
				switch (sqmEvent)
				{
				case SqmEvent.Created:
					RecordSQM(SQMDP.DATAID_PPS_DATASOURCE_SHAREPOINTLIST);
					break;
				case SqmEvent.Deleted:
					RecordSQM(SQMDP.DATAID_PPS_DATASOURCE_SHAREPOINTLIST_DELETE);
					break;
				}
				break;
			case "SqlTabularDataSource":
				switch (sqmEvent)
				{
				case SqmEvent.Created:
					RecordSQM(SQMDP.DATAID_PPS_DATASOURCE_SQLTABULAR);
					break;
				case SqmEvent.Deleted:
					RecordSQM(SQMDP.DATAID_PPS_DATASOURCE_SQLTABULAR_DELETE);
					break;
				}
				break;
			}
			if (sqmEvent != SqmEvent.Created && sqmEvent != SqmEvent.Updated)
			{
				return;
			}
			if (oldDatasource == null || dataSource.ConnectionContext != oldDatasource.ConnectionContext)
			{
				ConnectionContext connectionContext = dataSource.ConnectionContext;
				switch ((int)connectionContext)
				{
				case 2:
					RecordSqmStreamValue(SQMDP.DATAID_PPS_DATASOURCE_AUTHENTICATION_TYPE, 0u);
					break;
				case 1:
					RecordSqmStreamValue(SQMDP.DATAID_PPS_DATASOURCE_AUTHENTICATION_TYPE, 1u);
					break;
				case 0:
					RecordSqmStreamValue(SQMDP.DATAID_PPS_DATASOURCE_AUTHENTICATION_TYPE, 2u);
					break;
				}
			}
			if ((oldDatasource == null || dataSource.PassUserNameAsAdomdCustomData != oldDatasource.PassUserNameAsAdomdCustomData) && dataSource.PassUserNameAsAdomdCustomData)
			{
				RecordSQM(SQMDP.DATAID_PPS_DATASOURCE_ASCUSTOMDATA);
			}
		}
		catch
		{
		}
	}

	public static void RecordSQMIndicatorData(Indicator indicator, SqmEvent sqmEvent)
	{
		try
		{
			if (indicator == null)
			{
				return;
			}
			if (indicator.IsBuiltIn)
			{
				switch (sqmEvent)
				{
				case SqmEvent.Created:
					RecordSQM(SQMDP.DATAID_PPS_INDICATOR_ISBUILTIN);
					break;
				case SqmEvent.Deleted:
					RecordSQM(SQMDP.DATAID_PPS_INDICATOR_ISBUILTIN_DELETE);
					break;
				}
			}
			else
			{
				switch (sqmEvent)
				{
				case SqmEvent.Created:
					RecordSQM(SQMDP.DATAID_PPS_INDICATOR_ISNOTBUILTIN);
					break;
				case SqmEvent.Deleted:
					RecordSQM(SQMDP.DATAID_PPS_INDICATOR_ISNOTBUILTIN_DELETE);
					break;
				}
			}
		}
		catch
		{
		}
	}

	public static void RecordSQMKpiData(Kpi kpi, SqmEvent sqmEvent)
	{
		try
		{
			if (kpi == null || ((Collection<Target>)(object)kpi.Targets).Count <= 0)
			{
				return;
			}
			if (((Collection<Target>)(object)kpi.Targets)[0].IsRollupScore)
			{
				switch (sqmEvent)
				{
				case SqmEvent.Created:
					RecordSQM(SQMDP.DATAID_PPS_KPI_OBJECTIVE);
					break;
				case SqmEvent.Deleted:
					RecordSQM(SQMDP.DATAID_PPS_KPI_OBJECTIVE_DELETE);
					break;
				}
			}
			else
			{
				switch (sqmEvent)
				{
				case SqmEvent.Created:
					RecordSQM(SQMDP.DATAID_PPS_KPI_BLANKKPI);
					break;
				case SqmEvent.Deleted:
					RecordSQM(SQMDP.DATAID_PPS_KPI_BLANKKPI_DELETE);
					break;
				}
			}
		}
		catch
		{
		}
	}

	public static void RecordSQMFilterData(SqmEvent sqmEvent)
	{
		RecordSQMFilterData(null, sqmEvent, null);
	}

	public static void RecordSQMFilterData(Filter filter, SqmEvent sqmEvent)
	{
		RecordSQMFilterData(filter, sqmEvent, null);
	}

	public static void RecordSQMFilterData(Filter filter, SqmEvent sqmEvent, uint[] sqmValues)
	{
		try
		{
			switch (sqmEvent)
			{
			case SqmEvent.Viewed:
				RecordSQM(SQMDP.DATAID_PPS_FILTER_VIEWS);
				break;
			case SqmEvent.ReportSize:
				RecordSQMStream(SQMDP.DATAID_PPS_FILTER_FILTERSIZE, sqmValues);
				break;
			case SqmEvent.Created:
				if (filter != null)
				{
					switch (filter.SubTypeId)
					{
					case "MemberSelection":
						RecordSQM(SQMDP.DATAID_PPS_FILTER_MEMBERSELECTION);
						break;
					case "MDXQuery":
						RecordSQM(SQMDP.DATAID_PPS_FILTER_MDXQUERY);
						break;
					case "FixedValues":
						RecordSQM(SQMDP.DATAID_PPS_FILTER_FIXEDVALUES);
						break;
					case "NamedSets":
						RecordSQM(SQMDP.DATAID_PPS_FILTER_NAMEDSETS);
						break;
					case "TimeIntelligence":
						RecordSQM(SQMDP.DATAID_PPS_FILTER_TIMEINTELLIGENCE);
						break;
					case "TimeIntelligencePostFormula":
						RecordSQM(SQMDP.DATAID_PPS_FILTER_TIMEINTELLIGENCEPOSTFORMULA);
						break;
					}
				}
				break;
			case SqmEvent.Deleted:
				if (filter != null)
				{
					switch (filter.SubTypeId)
					{
					case "MemberSelection":
						RecordSQM(SQMDP.DATAID_PPS_FILTER_MEMBERSELECTION_DELETE);
						break;
					case "MDXQuery":
						RecordSQM(SQMDP.DATAID_PPS_FILTER_MDXQUERY_DELETE);
						break;
					case "FixedValues":
						RecordSQM(SQMDP.DATAID_PPS_FILTER_FIXEDVALUES_DELETE);
						break;
					case "NamedSets":
						RecordSQM(SQMDP.DATAID_PPS_FILTER_NAMEDSETS_DELETE);
						break;
					case "TimeIntelligence":
						RecordSQM(SQMDP.DATAID_PPS_FILTER_TIMEINTELLIGENCE_DELETE);
						break;
					case "TimeIntelligencePostFormula":
						RecordSQM(SQMDP.DATAID_PPS_FILTER_TIMEINTELLIGENCEPOSTFORMULA_DELETE);
						break;
					}
				}
				break;
			}
		}
		catch
		{
		}
	}

	public static void RecordSQMScorecardData(SqmEvent sqmEvent)
	{
		RecordSQMScorecardData(sqmEvent, null);
	}

	public static void RecordSQMScorecardData(SqmEvent sqmEvent, uint[] sqmValues)
	{
		try
		{
			switch (sqmEvent)
			{
			case SqmEvent.Viewed:
				RecordSQM(SQMDP.DATAID_PPS_SCORECARD_VIEWS);
				break;
			case SqmEvent.Created:
				RecordSQM(SQMDP.DATAID_PPS_SCORECARD_ANYTYPE);
				break;
			case SqmEvent.Deleted:
				RecordSQM(SQMDP.DATAID_PPS_SCORECARD_ANYTYPE_DELETE);
				break;
			case SqmEvent.ReportComposition:
				RecordSQMStream(SQMDP.DATAID_PPS_SCORECARD_COMPLEXITY_UPDATE, sqmValues);
				break;
			case SqmEvent.ReportSize:
				RecordSQMStream(SQMDP.DATAID_PPS_SCORECARD_SIZE, sqmValues);
				break;
			}
		}
		catch
		{
		}
	}

	public static void RecordSQMReportViewData(SqmEvent sqmEvent)
	{
		RecordSQMReportViewData(null, sqmEvent);
	}

	public static void RecordSQMReportViewData(ReportView reportView, SqmEvent sqmEvent)
	{
		try
		{
			switch (sqmEvent)
			{
			case SqmEvent.Viewed:
				RecordSQM(SQMDP.DATAID_PPS_REPORT_VIEWS);
				break;
			case SqmEvent.Created:
				if (reportView != null)
				{
					switch (reportView.SubTypeId)
					{
					case "StrategyMap":
						RecordSQM(SQMDP.DATAID_PPS_REPORT_STRATEGYMAP);
						break;
					case "Url":
						RecordSQM(SQMDP.DATAID_PPS_REPORT_URL);
						break;
					case "SqlReport":
						RecordSQM(SQMDP.DATAID_PPS_REPORT_SQL);
						break;
					case "AnalyticChart":
						RecordSQM(SQMDP.DATAID_PPS_REPORT_ANALYTICCHART);
						break;
					case "OLAPGrid":
						RecordSQM(SQMDP.DATAID_PPS_REPORT_OLAPGRID);
						break;
					case "PasPage":
						RecordSQM(SQMDP.DATAID_PPS_REPORT_PASPAGE);
						break;
					case "ExcelServices":
						RecordSQM(SQMDP.DATAID_PPS_REPORT_EXCELSERVICES);
						break;
					case "KpiDetails":
						RecordSQM(SQMDP.DATAID_PPS_REPORT_KPIDETAILS);
						break;
					}
				}
				break;
			case SqmEvent.Deleted:
				if (reportView != null)
				{
					switch (reportView.SubTypeId)
					{
					case "StrategyMap":
						RecordSQM(SQMDP.DATAID_PPS_REPORT_STRATEGYMAP_DELETE);
						break;
					case "Url":
						RecordSQM(SQMDP.DATAID_PPS_REPORT_URL_DELETE);
						break;
					case "SqlReport":
						RecordSQM(SQMDP.DATAID_PPS_REPORT_SQL_DELETE);
						break;
					case "AnalyticChart":
						RecordSQM(SQMDP.DATAID_PPS_REPORT_ANALYTICCHART_DELETE);
						break;
					case "OLAPGrid":
						RecordSQM(SQMDP.DATAID_PPS_REPORT_OLAPGRID_DELETE);
						break;
					case "PasPage":
						RecordSQM(SQMDP.DATAID_PPS_REPORT_PASPAGE_DELETE);
						break;
					case "ExcelServices":
						RecordSQM(SQMDP.DATAID_PPS_REPORT_EXCELSERVICES_DELETE);
						break;
					case "KpiDetails":
						RecordSQM(SQMDP.DATAID_PPS_REPORT_KPIDETAILS_DELETE);
						break;
					}
				}
				break;
			}
		}
		catch
		{
		}
	}

	public static void RecordSQMDashboardData(Dashboard dashboard, SqmEvent sqmEvent)
	{
		RecordSQMDashboardData(dashboard, sqmEvent, null);
	}

	public static void RecordSQMDashboardData(SqmEvent sqmEvent, uint[] sqmValues)
	{
		RecordSQMDashboardData(null, sqmEvent, sqmValues);
	}

	public static void RecordSQMDashboardData(SqmEvent sqmEvent)
	{
		RecordSQMDashboardData(null, sqmEvent, null);
	}

	public static void RecordSQMDashboardData(Dashboard dashboard, SqmEvent sqmEvent, uint[] sqmValues)
	{
		try
		{
			switch (sqmEvent)
			{
			case SqmEvent.Viewed:
				RecordSQM(SQMDP.DATAID_PPS_DASHBOARD_VIEWS);
				break;
			case SqmEvent.Created:
				if (dashboard != null)
				{
					switch (dashboard.TemplateType)
					{
					case "Header2Columns":
						RecordSQM(SQMDP.DATAID_PPS_DASHBOARD_HEADER2COLUMNS);
						break;
					case "1Zone":
						RecordSQM(SQMDP.DATAID_PPS_DASHBOARD_1ZONE);
						break;
					case "2Columns":
						RecordSQM(SQMDP.DATAID_PPS_DASHBOARD_2COLUMNS);
						break;
					case "3Columns":
						RecordSQM(SQMDP.DATAID_PPS_DASHBOARD_3COLUMNS);
						break;
					case "2Rows":
						RecordSQM(SQMDP.DATAID_PPS_DASHBOARD_2ROWS);
						break;
					case "3Rows":
						RecordSQM(SQMDP.DATAID_PPS_DASHBOARD_3ROWS);
						break;
					case "ColumnSplitColumn":
						RecordSQM(SQMDP.DATAID_PPS_DASHBOARD_COLUMNSPLITCOLUMN);
						break;
					}
				}
				break;
			case SqmEvent.Deleted:
				if (dashboard != null)
				{
					switch (dashboard.TemplateType)
					{
					case "Header2Columns":
						RecordSQM(SQMDP.DATAID_PPS_DASHBOARD_HEADER2COLUMNS_DELETE);
						break;
					case "1Zone":
						RecordSQM(SQMDP.DATAID_PPS_DASHBOARD_1ZONE_DELETE);
						break;
					case "2Columns":
						RecordSQM(SQMDP.DATAID_PPS_DASHBOARD_2COLUMNS_DELETE);
						break;
					case "3Columns":
						RecordSQM(SQMDP.DATAID_PPS_DASHBOARD_3COLUMNS_DELETE);
						break;
					case "2Rows":
						RecordSQM(SQMDP.DATAID_PPS_DASHBOARD_2ROWS_DELETE);
						break;
					case "3Rows":
						RecordSQM(SQMDP.DATAID_PPS_DASHBOARD_3ROWS_DELETE);
						break;
					case "ColumnSplitColumn":
						RecordSQM(SQMDP.DATAID_PPS_DASHBOARD_COLUMNSPLITCOLUMN_DELETE);
						break;
					}
				}
				break;
			case SqmEvent.ReportComposition:
				RecordSQMStream(SQMDP.DATAID_PPS_DASHBOARD_COMPLEXITY, sqmValues);
				break;
			case SqmEvent.ReportSize:
				break;
			}
		}
		catch
		{
		}
	}

	public static void RecordUnattendedServiceAccountType(UnattendedServiceAccountType accountType)
	{
		RecordSqmStreamValue(SQMDP.DATAID_PPS_TYPEOFUSA, (uint)accountType);
	}

	public static void RecordExportOperationType(MigrationInterfaceType interfaceType)
	{
		RecordSqmStreamValue(SQMDP.DATAID_PPS_EXPORTEXECUTIONCHANNEL, (uint)interfaceType);
	}

	public static void RecordImportOperationType(MigrationInterfaceType interfaceType)
	{
		RecordSqmStreamValue(SQMDP.DATAID_PPS_IMPORTEXECUTIONCHANNEL, (uint)interfaceType);
	}

	public static void RecordExportOperationDetails(uint itemCount, bool hasPpsContent)
	{
		if (hasPpsContent)
		{
			RecordSQM(SQMDP.DATAID_PPS_EXPORTPPSEXECUTIONCOUNT);
		}
		else
		{
			RecordSQM(SQMDP.DATAID_PPS_EXPORTSPEXECUTIONCOUNT);
		}
		RecordSqmStreamValue(SQMDP.DATAID_PPS_COUNTOFEXPORTITEMS, itemCount);
	}

	public static void RecordImportOperationDetails(uint itemCount)
	{
		RecordSqmStreamValue(SQMDP.DATAID_PPS_COUNTOFIMPORTITEMS, itemCount);
	}

	public static void RecordImportDatasourceRemap(uint remapCount)
	{
		if (remapCount != 0)
		{
			RecordSqmStreamValue(SQMDP.DATAID_PPS_COUNTOFDATASOURCEMAP, remapCount);
		}
	}

	private static void RecordSqmStreamValue(SQMDP dataPoint, uint value)
	{
		try
		{
			SQM.AddTo1WideStream(dataPoint, value);
		}
		catch
		{
		}
	}

	private static void RecordSQM(SQMDP datapoint)
	{
		try
		{
			SQM.DpIncrementOne(datapoint);
		}
		catch
		{
		}
	}

	private static void RecordSQMStream(SQMDP datapoint, uint[] sqmValues)
	{
		SQM.AddToStream(datapoint, ref sqmValues);
	}
}
