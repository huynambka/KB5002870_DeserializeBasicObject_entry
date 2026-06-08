using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

public class ReportDataSource : DataSourceControl
{
	internal class ReportDataSourceView : DataSourceView
	{
		public static string DefaultViewName = "ReportDataSourceView";

		private ReportDataSource owner;

		public override bool CanDelete => false;

		public override bool CanInsert => false;

		public override bool CanUpdate => false;

		public ReportDataSourceView(ReportDataSource owner)
			: base(owner, DefaultViewName)
		{
			this.owner = owner;
		}

		private void FormatNumbersInSummaryReport(DataTable table, List<string> AllColumns)
		{
			foreach (string AllColumn in AllColumns)
			{
				table.Columns.Add(new DataColumn(AllColumn + "String", typeof(string)));
			}
			long num = 0L;
			int num2 = 0;
			foreach (DataRow row in table.Rows)
			{
				foreach (string AllColumn2 in AllColumns)
				{
					if (row[AllColumn2] is int)
					{
						num2 = (int)row[AllColumn2];
						row[AllColumn2 + "String"] = string.Format(CultureInfo.CurrentCulture, "{0:N0}", new object[1] { num2 });
					}
					else if (row[AllColumn2] is long)
					{
						num = (long)row[AllColumn2];
						row[AllColumn2 + "String"] = string.Format(CultureInfo.CurrentCulture, "{0:N0}", new object[1] { num });
					}
				}
			}
		}

		protected override IEnumerable ExecuteSelect(DataSourceSelectArguments selectArgs)
		{
			DataTable data = owner.GetData();
			if (owner.Metric == Metric.CrawlLatencySummary || owner.Metric == Metric.CrawlRatePerTypeSummary || owner.Metric == Metric.CrawlRatePerContentSourceSummary)
			{
				List<string> list = new List<string>();
				if (owner.Metric == Metric.CrawlLatencySummary)
				{
					list.Add("AvgGathererTime");
					list.Add("AvgSQLTime");
					list.Add("AvgCTSTime");
					list.Add("AvgRepositoryTime");
				}
				else if (owner.Metric == Metric.CrawlRatePerTypeSummary)
				{
					list.Add("CrawlRate");
					list.Add("ItemsTotal");
					list.Add("AddedModifiedTotal");
					list.Add("NotModifiedTotal");
					list.Add("SecurityOnlyTotal");
					list.Add("DeletedTotal");
					list.Add("RetryTotal");
					list.Add("ErrorTotal");
				}
				else
				{
					list.Add("CrawlRate");
				}
				FormatNumbersInSummaryReport(data, list);
			}
			DataView dataView = new DataView(data);
			IEnumerable enumerable = dataView;
			if (enumerable == null)
			{
				throw new InvalidOperationException("No data loaded from data source.");
			}
			return enumerable;
		}

		protected override int ExecuteDelete(IDictionary keys, IDictionary values)
		{
			throw new NotSupportedException();
		}

		protected override int ExecuteInsert(IDictionary values)
		{
			throw new NotSupportedException();
		}

		protected override int ExecuteUpdate(IDictionary keys, IDictionary values, IDictionary oldValues)
		{
			throw new NotSupportedException();
		}
	}

	private ReportDataSourceView view;

	internal DataTable ReportData { get; private set; }

	public Metric Metric { get; set; }

	public Guid ApplicationId { get; set; }

	public DateTime StartDate { get; set; }

	public DateTime EndDate { get; set; }

	public IEnumerable<ContentSourceDescr> ContentSources { get; set; }

	public string MachineName { get; set; }

	public Guid DatabaseId { get; set; }

	public int CrawlType { get; set; }

	protected Dictionary<string, SqlParameter> SprocParameters { get; set; }

	public ReportDataSource()
	{
		ReportData = null;
	}

	protected override DataSourceView GetView(string viewName)
	{
		if (view == null)
		{
			view = new ReportDataSourceView(this);
		}
		return view;
	}

	protected override ICollection GetViewNames()
	{
		ArrayList arrayList = new ArrayList(1);
		arrayList.Add(ReportDataSourceView.DefaultViewName);
		return arrayList;
	}

	protected virtual string GetSprocName()
	{
		return Metric switch
		{
			Metric.CrawlProcessingPerActivity => "Search_GetCrawlProcessingPerActivity", 
			Metric.CrawlProcessingPerComponent => "Search_GetCrawlProcessingPerComponent", 
			Metric.CrawlLatency => "Search_GetCrawlLatency", 
			Metric.HighPriorityTransactions => "Search_GetHighPriorityTransactions", 
			Metric.CrawlQueue => "Search_GetCrawlQueue", 
			Metric.CrawlRatePerContentSource => "Search_GetCrawlRatePerContentSource", 
			Metric.CrawlRatePerContentSourceSummary => "Search_GetCrawlRatePerContentSourceSummary", 
			Metric.CrawlRatePerType => "Search_GetCrawlRatePerType", 
			Metric.CrawlLoad => "Search_GetCrawlLoad", 
			Metric.CPUUsage => "Search_GetCPUUsage", 
			Metric.MemoryUsage => "Search_GetMemoryUsage", 
			Metric.CPUMemoryCombinedUsage => "Search_GetCPUMemoryCombinedUsage", 
			Metric.CrawlRatePerTypeSummary => "Search_GetCrawlRatePerTypeSummary", 
			Metric.CrawlLatencySummary => "Search_GetCrawlLatencySummary", 
			Metric.CrawlFreshness => "Search_GetCrawlFreshness", 
			Metric.CrawlFreshnessSummary => "Search_GetCrawlFreshnessSummary", 
			Metric.Unspecified => null, 
			_ => throw new InvalidOperationException("Unrecognized Metric"), 
		};
	}

	protected virtual ICollection<SqlParameter> GetSqlParameters()
	{
		List<SqlParameter> list = new List<SqlParameter>();
		if (Metric != Metric.CrawlLoad && Metric != Metric.CPUUsage && Metric != Metric.MemoryUsage && Metric != Metric.CPUMemoryCombinedUsage)
		{
			SqlParameter sqlParameter = new SqlParameter("@applicationId", SqlDbType.UniqueIdentifier);
			sqlParameter.Value = ApplicationId;
			list.Add(sqlParameter);
		}
		SqlParameter sqlParameter2 = new SqlParameter("@startDate", SqlDbType.DateTime);
		sqlParameter2.Value = StartDate;
		list.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@endDate", SqlDbType.DateTime);
		sqlParameter3.Value = EndDate;
		list.Add(sqlParameter3);
		if (Metric == Metric.CrawlRatePerContentSource || Metric == Metric.CrawlRatePerContentSourceSummary || Metric == Metric.CrawlRatePerType || Metric == Metric.CrawlRatePerTypeSummary || Metric == Metric.CrawlLatency || Metric == Metric.CrawlLatencySummary || Metric == Metric.CrawlLoad || Metric == Metric.CPUUsage || Metric == Metric.MemoryUsage || Metric == Metric.CPUMemoryCombinedUsage || Metric == Metric.DocumentProcessingActivity || Metric == Metric.HighPriorityTransactions)
		{
			SqlParameter sqlParameter4 = new SqlParameter("@machineName", SqlDbType.NVarChar);
			sqlParameter4.Value = MachineName;
			list.Add(sqlParameter4);
		}
		if (Metric == Metric.CrawlRatePerContentSource || Metric == Metric.CrawlRatePerContentSourceSummary || Metric == Metric.CrawlRatePerType || Metric == Metric.CrawlRatePerTypeSummary || Metric == Metric.CrawlLatency || Metric == Metric.CrawlLatencySummary || Metric == Metric.CrawlFreshness || Metric == Metric.CrawlFreshnessSummary || Metric == Metric.DocumentProcessingActivity || Metric == Metric.HighPriorityTransactions)
		{
			SqlParameter sqlParameter5 = new SqlParameter("@contentSources", SqlDbType.NVarChar);
			sqlParameter5.Value = GetContentSourceMappingXml();
			list.Add(sqlParameter5);
		}
		if (Metric == Metric.CrawlQueue)
		{
			SqlParameter sqlParameter6 = new SqlParameter("@dbComponent", SqlDbType.UniqueIdentifier);
			sqlParameter6.Value = DatabaseId;
			list.Add(sqlParameter6);
		}
		if (Metric == Metric.CrawlFreshness || Metric == Metric.CrawlFreshnessSummary)
		{
			SqlParameter sqlParameter7 = new SqlParameter("@crawlType", SqlDbType.Int);
			sqlParameter7.Value = CrawlType;
			list.Add(sqlParameter7);
		}
		return list;
	}

	private string GetContentSourceMappingXml()
	{
		StringWriter stringWriter = new StringWriter();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		xmlTextWriter.WriteStartElement("ContentSources");
		foreach (ContentSourceDescr contentSource in ContentSources)
		{
			xmlTextWriter.WriteStartElement("ContentSource");
			xmlTextWriter.WriteAttributeString("id", contentSource.ContentSourceId.ToString(CultureInfo.InvariantCulture));
			xmlTextWriter.WriteAttributeString("appid", contentSource.SearchServiceApplicationId.ToString());
			xmlTextWriter.WriteAttributeString("name", contentSource.ContentSourceName);
			xmlTextWriter.WriteAttributeString("appname", contentSource.SearchServiceApplicationName);
			xmlTextWriter.WriteAttributeString("appnameguid", contentSource.SearchServiceApplicationNameGuid);
			xmlTextWriter.WriteEndElement();
		}
		xmlTextWriter.WriteEndElement();
		return stringWriter.ToString();
	}

	internal DataTable GetData()
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		new List<SqlParameter>();
		string sprocName = GetSprocName();
		if (string.IsNullOrEmpty(sprocName))
		{
			return new DataTable();
		}
		ReportData = DataAccess.ExecuteReportSproc((ILoggingProvider)(object)new TraceDiagnosticsProvider(), sprocName, GetSqlParameters());
		stopwatch.Stop();
		ULS.SendTraceTag(906382u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "HealthReport sproc {0} took {1} ms. {2} rows returned", sprocName, stopwatch.ElapsedMilliseconds, ReportData.Rows.Count);
		return ReportData;
	}
}
