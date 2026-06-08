using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SearchSQMTimerJobDefinition : SPJobDefinition
{
	private enum SearchSqmDataPoints
	{
		DATAID_SPS_SEARCHAPPUSERS = 9847,
		DATAID_SPS_SEARCHAPPQUERIESPERUSERAVG = 9839,
		DATAID_SPS_SEARCHAPPQUERIESPERUSERDEVIATION = 9840,
		DATAID_SPS_SEARCHAPPQUERYLENGTHAVG = 9841,
		DATAID_SPS_SEARCHAPPQUERYLENGTHDEVIATION = 9842,
		DATAID_SPS_SEARCHAPPSECONDSPERSESSIONAVG = 9843,
		DATAID_SPS_SEARCHAPPSECONDSPERSESSIONDEVIATION = 9844,
		DATAID_SPS_SEARCHAPPQUERYTOKENSPERDAYAVG = 9845,
		DATAID_SPS_SEARCHAPPQUERYTOKENSPERDAYDEVIATION = 9859,
		DATAID_SPS_SEARCHAPPQUERYTYPESPERDAYAVG = 9846,
		DATAID_SPS_SEARCHAPPQUERYTYPESPERDAYDEVIATION = 9860,
		DATAID_SPS_SEARCHAPPCLICKSPERQUERYAVG = 9837,
		DATAID_SPS_SEARCHAPPMCLICKSPERQUERYDEVIATION = 9838,
		DATAID_SPS_SEARCHAPPPEOPLEQUERIESPERDAY = 9848,
		DATAID_SPS_SEARCHAPPSHAREPOINTSOURCEQUERIESPERDAY = 9849,
		DATAID_SPS_SEARCHAPPWEBSERVICEQUERIESPERDAY = 9856,
		DATAID_SPS_SEARCHAPPALERTSQUERIESPERDAY = 9855,
		DATAID_SPS_SEARCHAPPRSSQUERIESPERDAY = 9857,
		DATAID_SPS_SEARCHAPPADVANCEDQUERIESPERDAY = 9861,
		DATAID_SPS_SEARCHAPPVERTICALQUERIESPERDAY = 9877,
		DATAID_SPS_SEARCHAPPALERTSCOUNT = 9854,
		DATAID_SPS_SEARCHAPPSITESEARCHQUERIESPERDAY = 9858
	}

	private class LinksDBSqmDataPoints
	{
		public Dictionary<string, int> userNameToNumQueries { get; set; }

		public int numQueryTokens { get; set; }

		public int numQueryTypes { get; set; }

		public int numSessions { get; set; }

		public double queryLengthAvg { get; set; }

		public double queryLengthSdv { get; set; }

		public double secondsPerQuerySessionAvg { get; set; }

		public double secondsPerQuerySessionSdv { get; set; }

		public double numberOfQueryTokensPerDayAvg { get; set; }

		public double numberOfQueryTokensPerDaySdv { get; set; }

		public double numberOfQueryTypesPerDayAvg { get; set; }

		public double numberOfQueryTypesPerDaySdv { get; set; }

		public double clicksPerQueryTokenAvg { get; set; }

		public double clicksPerQueryTokenSdv { get; set; }

		public int numPeopleSearchQueries { get; set; }

		public int numLocalSharePointQueries { get; set; }

		public int numWebServiceQueries { get; set; }

		public int numAlertsQueries { get; set; }

		public int numRSSQueries { get; set; }

		public int numAdvancedQueries { get; set; }

		public Dictionary<int, int> sourceIDToNumQueries { get; set; }

		public int SQM_SEARCHAPPNUMUSERS => userNameToNumQueries.Count;

		public int SQM_SEARCHAPPQUERIESPERUSERAVERAGE
		{
			get
			{
				int count = userNameToNumQueries.Count;
				double[] array = new double[count];
				int num = 0;
				foreach (int value in userNameToNumQueries.Values)
				{
					array[num] = value;
					num++;
				}
				CalcMeanAndStandardDeviation(array, out var Mean, out var _);
				return (int)Math.Round(Mean * 1000.0);
			}
		}

		public int SQM_SEARCHAPPQUERIESPERUSERDEVIATION
		{
			get
			{
				int count = userNameToNumQueries.Count;
				double[] array = new double[count];
				int num = 0;
				foreach (int value in userNameToNumQueries.Values)
				{
					array[num] = value;
					num++;
				}
				CalcMeanAndStandardDeviation(array, out var _, out var stdDev);
				return (int)Math.Round(stdDev * 1000.0);
			}
		}

		public int SQM_SEARCHAPPQUERYLENGTHAVERAGE => (int)Math.Round(queryLengthAvg * 1000.0);

		public int SQM_SEARCHAPPQUERYLENGTHDEVIATION => (int)Math.Round(queryLengthSdv * 1000.0);

		public int SQM_SEARCHAPPSECONDSPERQUERYSESSIONAVERAGE => (int)Math.Round(secondsPerQuerySessionAvg * 1000.0);

		public int SQM_SEARCHAPPSECONDSPERQUERYSESSIONDEVIATION => (int)Math.Round(secondsPerQuerySessionSdv * 1000.0);

		public int SQM_SEARCHAPPQUERYTOKENSPERDAYAVERAGE => (int)Math.Round(numberOfQueryTokensPerDayAvg * 1000.0);

		public int SQM_SEARCHAPPQUERYTOKENSPERDAYDEVIATION => (int)Math.Round(numberOfQueryTokensPerDaySdv * 1000.0);

		public int SQM_SEARCHAPPQUERYTYPESPERDAYAVERAGE => (int)Math.Round(numberOfQueryTypesPerDayAvg * 1000.0);

		public int SQM_SEARCHAPPQUERYTYPESPERDAYDEVIATION => (int)Math.Round(numberOfQueryTypesPerDaySdv * 1000.0);

		public int SQM_SEARCHAPPCLICKSPERQUERYTOKENAVERAGE => (int)Math.Round(clicksPerQueryTokenAvg * 1000.0);

		public int SQM_SEARCHAPPCLICKSPERQUERYTOKENDEVIATION => (int)Math.Round(clicksPerQueryTokenSdv * 1000.0);

		public int SQM_SEARCHAPPPEOPLEQUERIESPERDAY
		{
			get
			{
				double num = (double)numPeopleSearchQueries / 7.0;
				return (int)Math.Round(num * 1000.0);
			}
		}

		public int SQM_SEARCHAPPSHAREPOINTSOURCEQUERIESPERDAY
		{
			get
			{
				double num = (double)numLocalSharePointQueries / 7.0;
				return (int)Math.Round(num * 1000.0);
			}
		}

		public int SQM_SEARCHAPPWEBSERVICEQUERIESPERDAY
		{
			get
			{
				double num = (double)numWebServiceQueries / 7.0;
				return (int)Math.Round(num * 1000.0);
			}
		}

		public int SQM_SEARCHAPPALERTSQUERIESPERDAY
		{
			get
			{
				double num = (double)numAlertsQueries / 7.0;
				return (int)Math.Round(num * 1000.0);
			}
		}

		public int SQM_SEARCHAPPRSSQUERIESPERDAY
		{
			get
			{
				double num = (double)numRSSQueries / 7.0;
				return (int)Math.Round(num * 1000.0);
			}
		}

		public int SQM_SEARCHAPPADVANCEDQUERIESPERDAY
		{
			get
			{
				double num = (double)numAdvancedQueries / 7.0;
				return (int)Math.Round(num * 1000.0);
			}
		}

		public Dictionary<int, int> SQM_SEARCHAPPNUMQUERIESPERDAYPERSOURCE
		{
			get
			{
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				foreach (KeyValuePair<int, int> sourceIDToNumQuery in sourceIDToNumQueries)
				{
					int key = sourceIDToNumQuery.Key;
					double num = (double)sourceIDToNumQuery.Value / 7.0;
					int num2 = (int)Math.Round(num * 1000.0);
					if (!dictionary.ContainsKey(key))
					{
						dictionary.Add(key, num2);
					}
					else
					{
						dictionary[key] += num2;
					}
				}
				return dictionary;
			}
		}

		public LinksDBSqmDataPoints()
		{
			userNameToNumQueries = new Dictionary<string, int>();
			queryLengthAvg = 0.0;
			queryLengthSdv = 0.0;
			secondsPerQuerySessionAvg = 0.0;
			secondsPerQuerySessionSdv = 0.0;
			numberOfQueryTokensPerDayAvg = 0.0;
			numberOfQueryTokensPerDaySdv = 0.0;
			numberOfQueryTypesPerDayAvg = 0.0;
			numberOfQueryTypesPerDaySdv = 0.0;
			clicksPerQueryTokenAvg = 0.0;
			clicksPerQueryTokenSdv = 0.0;
			numPeopleSearchQueries = 0;
			numLocalSharePointQueries = 0;
			numWebServiceQueries = 0;
			numAlertsQueries = 0;
			numRSSQueries = 0;
			numAdvancedQueries = 0;
			sourceIDToNumQueries = new Dictionary<int, int>();
		}
	}

	private class LinksDBSqm
	{
		public LinksDBSqmDataPoints GetSqmInfo(LinksStore linksDB, List<Source> allSources, int sqmReportingPeriod)
		{
			LinksDBSqmDataPoints linksDBSqmDataPoints = new LinksDBSqmDataPoints();
			using SqlConnection sqlConnection = new SqlConnection(linksDB.DatabaseConnectionString);
			sqlConnection.Open();
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetSqmUsersInfo", sqlConnection))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("@Interval", SqlDbType.Int).Value = sqmReportingPeriod;
				sqlCommand.Parameters.Add("@UiQueriesClientType", SqlDbType.Int).Value = QueryLogClientType.UI;
				sqlCommand.Parameters.Add("@WebserviceQueriesClientType", SqlDbType.Int).Value = QueryLogClientType.WebService;
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				try
				{
					while (sqlDataReader.Read())
					{
						string key = (string)sqlDataReader["UserName"];
						int value = (int)sqlDataReader["NumQueries"];
						linksDBSqmDataPoints.userNameToNumQueries.Add(key, value);
					}
				}
				finally
				{
					sqlDataReader.Close();
				}
			}
			Guid guid = Guid.Parse("B09A7990-05EA-4AF9-81EF-EDFAB16C4E31");
			Guid guid2 = Guid.Parse("8413CD39-2156-4E00-B54D-11EFD9ABDB89");
			using (SqlCommand sqlCommand2 = new SqlCommand("dbo.proc_MSS_GetSqmQueryInfo", sqlConnection))
			{
				sqlCommand2.CommandType = CommandType.StoredProcedure;
				sqlCommand2.Parameters.Add("@Interval", SqlDbType.Int).Value = sqmReportingPeriod;
				sqlCommand2.Parameters.Add("@PeopleSourceId", SqlDbType.UniqueIdentifier).Value = guid;
				sqlCommand2.Parameters.Add("@SPSourceId", SqlDbType.UniqueIdentifier).Value = guid2;
				sqlCommand2.Parameters.Add("@UiQueriesClientType", SqlDbType.Int).Value = QueryLogClientType.UI;
				sqlCommand2.Parameters.Add("@WebserviceQueriesClientType", SqlDbType.Int).Value = QueryLogClientType.WebService;
				sqlCommand2.Parameters.Add("@AlertsQueriesClientType", SqlDbType.Int).Value = QueryLogClientType.Alerts;
				sqlCommand2.Parameters.Add("@RSSQueriesClientType", SqlDbType.Int).Value = QueryLogClientType.RSS;
				SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
				try
				{
					sqlDataReader2.Read();
					linksDBSqmDataPoints.queryLengthAvg = (double)sqlDataReader2["QueryLengthAvg"];
					linksDBSqmDataPoints.queryLengthSdv = (double)sqlDataReader2["QueryLengthSdv"];
					linksDBSqmDataPoints.secondsPerQuerySessionAvg = (double)sqlDataReader2["SecondsPerQuerySessionAvg"];
					linksDBSqmDataPoints.secondsPerQuerySessionSdv = (double)sqlDataReader2["SecondsPerQuerySessionSdv"];
					linksDBSqmDataPoints.numberOfQueryTypesPerDayAvg = (double)sqlDataReader2["QueriesTypesPerDayAvg"];
					linksDBSqmDataPoints.numberOfQueryTypesPerDaySdv = (double)sqlDataReader2["QueriesTypesPerDaySdv"];
					linksDBSqmDataPoints.numberOfQueryTokensPerDayAvg = (double)sqlDataReader2["QueriesTokensPerDayAvg"];
					linksDBSqmDataPoints.numberOfQueryTokensPerDaySdv = (double)sqlDataReader2["QueriesTokensPerDaySdv"];
					linksDBSqmDataPoints.clicksPerQueryTokenAvg = (double)sqlDataReader2["ClicksPerQueryTokenAvg"];
					linksDBSqmDataPoints.clicksPerQueryTokenSdv = (double)sqlDataReader2["ClicksPerQueryTokenSdv"];
					linksDBSqmDataPoints.numQueryTokens = (int)sqlDataReader2["NumQueryTokens"];
					linksDBSqmDataPoints.numQueryTypes = (int)sqlDataReader2["NumQueryTypes"];
					linksDBSqmDataPoints.numSessions = (int)sqlDataReader2["NumSessions"];
					linksDBSqmDataPoints.numPeopleSearchQueries = (int)sqlDataReader2["NumPeopleQueries"];
					linksDBSqmDataPoints.numLocalSharePointQueries = (int)sqlDataReader2["NumSPQueries"];
					linksDBSqmDataPoints.numWebServiceQueries = (int)sqlDataReader2["NumWebServiceQueries"];
					linksDBSqmDataPoints.numAlertsQueries = (int)sqlDataReader2["NumAlertsQueries"];
					linksDBSqmDataPoints.numRSSQueries = (int)sqlDataReader2["NumRSSQueries"];
					linksDBSqmDataPoints.numAdvancedQueries = (int)sqlDataReader2["NumAdvancedQueries"];
				}
				finally
				{
					sqlDataReader2.Close();
				}
			}
			foreach (Source allSource in allSources)
			{
				linksDBSqmDataPoints.sourceIDToNumQueries.Add(allSource.Id.GetHashCode(), 0);
			}
			using SqlCommand sqlCommand3 = new SqlCommand("dbo.proc_MSS_GetSqmSourcesInfo", sqlConnection);
			sqlCommand3.CommandType = CommandType.StoredProcedure;
			sqlCommand3.Parameters.Add("@Interval", SqlDbType.Int).Value = sqmReportingPeriod;
			sqlCommand3.Parameters.Add("@UiQueriesClientType", SqlDbType.Int).Value = QueryLogClientType.UI;
			sqlCommand3.Parameters.Add("@WebserviceQueriesClientType", SqlDbType.Int).Value = QueryLogClientType.WebService;
			SqlDataReader sqlDataReader3 = sqlCommand3.ExecuteReader();
			try
			{
				while (sqlDataReader3.Read())
				{
					int hashCode = ((Guid)sqlDataReader3["SourceId"]/*cast due to .constrained prefix*/).GetHashCode();
					int num = (int)sqlDataReader3["NumQueries"];
					if (linksDBSqmDataPoints.sourceIDToNumQueries.ContainsKey(hashCode))
					{
						linksDBSqmDataPoints.sourceIDToNumQueries[hashCode] += num;
					}
					else
					{
						linksDBSqmDataPoints.sourceIDToNumQueries.Add(hashCode, num);
					}
				}
				return linksDBSqmDataPoints;
			}
			finally
			{
				sqlDataReader3.Close();
			}
		}
	}

	private class AdminDBSqm
	{
		public List<Source> GetSources(SearchServiceApplication searchApp)
		{
			FederationManager federationManager = new FederationManager(searchApp);
			SearchObjectFilter filter = new SearchObjectFilter(SearchObjectLevel.Ssa);
			List<Source> list = new List<Source>();
			foreach (Source item in federationManager.ListSources(filter, includeInactive: false))
			{
				list.Add(item);
			}
			return list;
		}
	}

	private const int _jobPeriodicityInDays = 7;

	private const string _weeklyScheduleString = "weekly at sat 03:19:00";

	private const int _toIntMultiplier = 1000;

	private const int _maxNumElementsInStream = 9;

	private static readonly string SearchSQMTimerJobName = StringResourceManager.GetInvariantCultureString(LocStringId.SearchSQMTimerJob_Title);

	public override string DisplayName => StringResourceManager.GetString(LocStringId.SearchSQMTimerJob_Title);

	public override string Description => StringResourceManager.GetString(LocStringId.SearchSQMTimerJob_Description);

	public SearchSQMTimerJobDefinition()
	{
	}

	public SearchSQMTimerJobDefinition(SPService service)
		: base(SearchSQMTimerJobName, service, (SPServer)null, (SPJobLockType)2)
	{
		((SPJobDefinition)this).Schedule = SPSchedule.FromString("weekly at sat 03:19:00");
	}

	public override void Provision()
	{
		if (((SPJobDefinition)this).IsDisabled)
		{
			((SPJobDefinition)this).IsDisabled = false;
			((SPPersistedObject)this).Update();
		}
	}

	public override void Unprovision()
	{
		if (!((SPJobDefinition)this).IsDisabled)
		{
			((SPJobDefinition)this).IsDisabled = true;
			((SPPersistedObject)this).Update();
		}
	}

	public override void Execute(Guid targetInstanceId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((SPPersistedObject)((SPJobDefinition)this).Service).Status != 0 || (int)((SPPersistedObject)this).Status != 0)
		{
			ULS.SendTraceTag(1394628u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "not executing job {0} because the service status ({1}) or job status ({2}) is not Online", ((SPPersistedObject)this).Name, ((SPPersistedObject)((SPJobDefinition)this).Service).Status, ((SPPersistedObject)this).Status);
			return;
		}
		try
		{
			if (!SQMJobToBeRun())
			{
				return;
			}
			ULS.SendTraceTag(1394629u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "executing job {0}", ((SPPersistedObject)this).Name);
			List<LinksDBSqmDataPoints> list = new List<LinksDBSqmDataPoints>();
			List<Source> list2 = new List<Source>();
			HashSet<int> hashSet = new HashSet<int>();
			foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
			{
				SearchServiceApplication searchServiceApplication = item as SearchServiceApplication;
				if (!SearchAppAvailable(searchServiceApplication))
				{
					ULS.SendTraceTag(2461777u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchApp {0} not available, skipping {1}", ((SPPersistedObject)searchServiceApplication).Name, ((SPPersistedObject)this).Name);
					continue;
				}
				AdminDBSqm adminDBSqm = new AdminDBSqm();
				List<Source> sources = adminDBSqm.GetSources(searchServiceApplication);
				LinksDBSqmDataPoints linksDBSqmDataPoints = new LinksDBSqmDataPoints();
				CollectLinksDbSqmPoints(searchServiceApplication, linksDBSqmDataPoints, sources);
				foreach (Source item2 in sources)
				{
					int hashCode = item2.Id.GetHashCode();
					if (!hashSet.Contains(hashCode))
					{
						list2.Add(item2);
						hashSet.Add(hashCode);
					}
				}
				list.Add(linksDBSqmDataPoints);
			}
			LinksDBSqmDataPoints sqmDataAtFarmLevel = GetSqmDataAtFarmLevel(list);
			ReportLinksDbSqmPoints(sqmDataAtFarmLevel, list2);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1394630u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "[SearchSQMTimerJobDefinition '{0}']. Exception {1}", ((SPPersistedObject)this).Name, ex.ToString());
		}
	}

	private bool SearchAppAvailable(SearchServiceApplication searchApp)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)(object)searchApp != (SPPersistedObject)null && (int)((SPPersistedObject)searchApp).Status == 0 && searchApp.IsPaused() == 0)
		{
			return true;
		}
		return false;
	}

	private bool SQMJobToBeRun()
	{
		if (!SQM.IsSqmEnabled())
		{
			ULS.SendTraceTag(1394631u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "not executing job {0} because SQM is NOT enabled", ((SPPersistedObject)this).Name);
			return false;
		}
		bool result = false;
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
		{
			SearchServiceApplication searchApp = item as SearchServiceApplication;
			if (SearchAppAvailable(searchApp))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private void AggregateLinksDBData(LinksDBSqmDataPoints dpsFromOneLocation, LinksDBSqmDataPoints linksDBSqmAggregates)
	{
		foreach (KeyValuePair<string, int> userNameToNumQuery in dpsFromOneLocation.userNameToNumQueries)
		{
			string key = userNameToNumQuery.Key;
			int value = userNameToNumQuery.Value;
			if (!linksDBSqmAggregates.userNameToNumQueries.ContainsKey(key))
			{
				linksDBSqmAggregates.userNameToNumQueries.Add(key, value);
			}
			else
			{
				linksDBSqmAggregates.userNameToNumQueries[key] += value;
			}
		}
		ScaleMeansAndDevs(linksDBSqmAggregates.queryLengthAvg, linksDBSqmAggregates.queryLengthSdv, linksDBSqmAggregates.numQueryTokens, dpsFromOneLocation.queryLengthAvg, dpsFromOneLocation.queryLengthSdv, dpsFromOneLocation.numQueryTokens, out var newMean, out var newSdv);
		linksDBSqmAggregates.queryLengthAvg = newMean;
		linksDBSqmAggregates.queryLengthSdv = newSdv;
		ScaleMeansAndDevs(linksDBSqmAggregates.secondsPerQuerySessionAvg, linksDBSqmAggregates.secondsPerQuerySessionSdv, linksDBSqmAggregates.numSessions, dpsFromOneLocation.secondsPerQuerySessionAvg, dpsFromOneLocation.secondsPerQuerySessionSdv, dpsFromOneLocation.numSessions, out newMean, out newSdv);
		linksDBSqmAggregates.secondsPerQuerySessionAvg = newMean;
		linksDBSqmAggregates.secondsPerQuerySessionSdv = newSdv;
		linksDBSqmAggregates.numberOfQueryTypesPerDayAvg += dpsFromOneLocation.numberOfQueryTypesPerDayAvg;
		linksDBSqmAggregates.numberOfQueryTokensPerDayAvg += dpsFromOneLocation.numberOfQueryTokensPerDayAvg;
		double num = linksDBSqmAggregates.numberOfQueryTypesPerDaySdv * linksDBSqmAggregates.numberOfQueryTypesPerDaySdv;
		double num2 = dpsFromOneLocation.numberOfQueryTypesPerDaySdv * dpsFromOneLocation.numberOfQueryTypesPerDaySdv;
		linksDBSqmAggregates.numberOfQueryTypesPerDaySdv = Math.Sqrt(num + num2);
		num = linksDBSqmAggregates.numberOfQueryTokensPerDaySdv * linksDBSqmAggregates.numberOfQueryTokensPerDaySdv;
		num2 = dpsFromOneLocation.numberOfQueryTokensPerDaySdv * dpsFromOneLocation.numberOfQueryTokensPerDaySdv;
		linksDBSqmAggregates.numberOfQueryTokensPerDaySdv = Math.Sqrt(num + num2);
		ScaleMeansAndDevs(linksDBSqmAggregates.clicksPerQueryTokenAvg, linksDBSqmAggregates.clicksPerQueryTokenSdv, linksDBSqmAggregates.numQueryTokens, dpsFromOneLocation.clicksPerQueryTokenAvg, dpsFromOneLocation.clicksPerQueryTokenSdv, dpsFromOneLocation.numQueryTokens, out newMean, out newSdv);
		linksDBSqmAggregates.clicksPerQueryTokenAvg = newMean;
		linksDBSqmAggregates.clicksPerQueryTokenSdv = newSdv;
		linksDBSqmAggregates.numQueryTokens += dpsFromOneLocation.numQueryTokens;
		linksDBSqmAggregates.numQueryTypes += dpsFromOneLocation.numQueryTypes;
		linksDBSqmAggregates.numSessions += dpsFromOneLocation.numSessions;
		linksDBSqmAggregates.numPeopleSearchQueries += dpsFromOneLocation.numPeopleSearchQueries;
		linksDBSqmAggregates.numLocalSharePointQueries += dpsFromOneLocation.numLocalSharePointQueries;
		linksDBSqmAggregates.numWebServiceQueries += dpsFromOneLocation.numWebServiceQueries;
		linksDBSqmAggregates.numAlertsQueries += dpsFromOneLocation.numAlertsQueries;
		linksDBSqmAggregates.numRSSQueries += dpsFromOneLocation.numRSSQueries;
		linksDBSqmAggregates.numAdvancedQueries += dpsFromOneLocation.numAdvancedQueries;
		foreach (KeyValuePair<int, int> sourceIDToNumQuery in dpsFromOneLocation.sourceIDToNumQueries)
		{
			int key2 = sourceIDToNumQuery.Key;
			int value2 = sourceIDToNumQuery.Value;
			if (!linksDBSqmAggregates.sourceIDToNumQueries.ContainsKey(key2))
			{
				linksDBSqmAggregates.sourceIDToNumQueries.Add(key2, value2);
			}
			else
			{
				linksDBSqmAggregates.sourceIDToNumQueries[key2] += value2;
			}
		}
	}

	private void ScaleMeansAndDevs(double prevMean, double prevSDv, int prevNumElem, double currMean, double currSDv, int currNumElem, out double newMean, out double newSdv)
	{
		double num = prevMean * (double)prevNumElem;
		double num2 = currMean * (double)currNumElem;
		double num3 = num + num2;
		double num4 = prevSDv * prevSDv * (double)(prevNumElem - 1) + num * prevMean;
		double num5 = currSDv * currSDv * (double)(currNumElem - 1) + num2 * currMean;
		int num6 = prevNumElem + currNumElem;
		if (num6 > 0)
		{
			newMean = num3 / (double)num6;
			if (num6 > 1)
			{
				double num7 = (num4 + num5 + (double)num6 * newMean * newMean - 2.0 * newMean * num3) / (double)(num6 - 1);
				newSdv = ((num7 > 0.0) ? Math.Sqrt(num7) : 0.0);
			}
			else
			{
				newSdv = 0.0;
			}
		}
		else
		{
			newMean = 0.0;
			newSdv = 0.0;
		}
	}

	private uint[] GetNumQueriesPerVertical(Dictionary<int, int> sourceIDToNumQueries, List<Source> allSources)
	{
		int num = 0;
		foreach (Source allSource in allSources)
		{
			num += ((!allSource.BuiltIn) ? 1 : 0);
		}
		HashSet<int> hashSet = new HashSet<int>();
		hashSet.Add(Guid.Parse("B09A7990-05EA-4AF9-81EF-EDFAB16C4E31").GetHashCode());
		hashSet.Add(Guid.Parse("8413CD39-2156-4E00-B54D-11EFD9ABDB89").GetHashCode());
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<int, int> sourceIDToNumQuery in sourceIDToNumQueries)
		{
			if (!hashSet.Contains(sourceIDToNumQuery.Key))
			{
				list.Add((uint)sourceIDToNumQuery.Value);
			}
		}
		int count = list.Count;
		int num2 = Math.Min(count, 8);
		uint[] array = list.ToArray();
		Array.Sort(array);
		uint[] array2 = new uint[num2 + 1];
		array2[0] = (uint)num;
		for (int i = 0; i < num2; i++)
		{
			array2[i + 1] = array[i];
		}
		return array2;
	}

	private LinksDBSqmDataPoints GetSqmDataAtFarmLevel(List<LinksDBSqmDataPoints> ssaLevelLinksDBSqm)
	{
		int count = ssaLevelLinksDBSqm.Count;
		if (count == 1)
		{
			return ssaLevelLinksDBSqm[0];
		}
		LinksDBSqmDataPoints linksDBSqmDataPoints = new LinksDBSqmDataPoints();
		foreach (LinksDBSqmDataPoints item in ssaLevelLinksDBSqm)
		{
			AggregateLinksDBData(item, linksDBSqmDataPoints);
		}
		return linksDBSqmDataPoints;
	}

	private void CollectLinksDbSqmPoints(SearchServiceApplication searchApp, LinksDBSqmDataPoints linksDBSqmSSALevelAggregates, List<Source> allSources)
	{
		foreach (LinksStore item in (IEnumerable<LinksStore>)searchApp.LinksStores)
		{
			LinksDBSqm linksDBSqm = new LinksDBSqm();
			LinksDBSqmDataPoints sqmInfo = linksDBSqm.GetSqmInfo(item, allSources, 7);
			AggregateLinksDBData(sqmInfo, linksDBSqmSSALevelAggregates);
		}
	}

	private void ReportLinksDbSqmPoints(LinksDBSqmDataPoints linksDBSqmSSALevelAggregates, List<Source> allSources)
	{
		SQM.SetDpValue(SQMDP.DATAID_SPS_SEARCHAPPUSERS, (uint)linksDBSqmSSALevelAggregates.SQM_SEARCHAPPNUMUSERS);
		ULS.SendTraceTag(1394632u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search SQM: (01) NumUsers - {0}.", linksDBSqmSSALevelAggregates.SQM_SEARCHAPPNUMUSERS);
		SQM.SetDpValue(SQMDP.DATAID_SPS_SEARCHAPPQUERIESPERUSERAVG, (uint)linksDBSqmSSALevelAggregates.SQM_SEARCHAPPQUERIESPERUSERAVERAGE);
		ULS.SendTraceTag(1394633u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search SQM: (02) SearchAppNumQueriesPerUserAvg - {0}.", linksDBSqmSSALevelAggregates.SQM_SEARCHAPPQUERIESPERUSERAVERAGE);
		SQM.SetDpValue(SQMDP.DATAID_SPS_SEARCHAPPQUERIESPERUSERDEVIATION, (uint)linksDBSqmSSALevelAggregates.SQM_SEARCHAPPQUERIESPERUSERDEVIATION);
		ULS.SendTraceTag(1394634u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search SQM: (03) SearchAppNumQueriesPerUserSDv - {0}.", linksDBSqmSSALevelAggregates.SQM_SEARCHAPPQUERIESPERUSERDEVIATION);
		SQM.SetDpValue(SQMDP.DATAID_SPS_SEARCHAPPQUERYLENGTHAVG, (uint)linksDBSqmSSALevelAggregates.SQM_SEARCHAPPQUERYLENGTHAVERAGE);
		ULS.SendTraceTag(1394635u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search SQM: (04) SearchAppQueryLenInCharsAvg - {0}.", linksDBSqmSSALevelAggregates.SQM_SEARCHAPPQUERYLENGTHAVERAGE);
		SQM.SetDpValue(SQMDP.DATAID_SPS_SEARCHAPPQUERYLENGTHDEVIATION, (uint)linksDBSqmSSALevelAggregates.SQM_SEARCHAPPQUERYLENGTHDEVIATION);
		ULS.SendTraceTag(1394636u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search SQM: (05) SearchAppQueryLenInCharsSDv - {0}.", linksDBSqmSSALevelAggregates.SQM_SEARCHAPPQUERYLENGTHDEVIATION);
		SQM.SetDpValue(SQMDP.DATAID_SPS_SEARCHAPPSECONDSPERSESSIONAVG, (uint)linksDBSqmSSALevelAggregates.SQM_SEARCHAPPSECONDSPERQUERYSESSIONAVERAGE);
		ULS.SendTraceTag(1394637u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search SQM: (06) SearchAppSessionSizeInSecondsAvg - {0}.", linksDBSqmSSALevelAggregates.SQM_SEARCHAPPSECONDSPERQUERYSESSIONAVERAGE);
		SQM.SetDpValue(SQMDP.DATAID_SPS_SEARCHAPPSECONDSPERSESSIONDEVIATION, (uint)linksDBSqmSSALevelAggregates.SQM_SEARCHAPPSECONDSPERQUERYSESSIONDEVIATION);
		ULS.SendTraceTag(1394638u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search SQM: (07) SearchAppSessionSizeInSecondsSDv - {0}.", linksDBSqmSSALevelAggregates.SQM_SEARCHAPPSECONDSPERQUERYSESSIONDEVIATION);
		SQM.SetDpValue(SQMDP.DATAID_SPS_SEARCHAPPQUERYTOKENSPERDAYAVG, (uint)linksDBSqmSSALevelAggregates.SQM_SEARCHAPPQUERYTOKENSPERDAYAVERAGE);
		ULS.SendTraceTag(1394639u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search SQM: (08) SearchAppQueryTokensPerDayAvg - {0}.", linksDBSqmSSALevelAggregates.SQM_SEARCHAPPQUERYTOKENSPERDAYAVERAGE);
		SQM.SetDpValue(SQMDP.DATAID_SPS_SEARCHAPPQUERYTOKENSPERDAYDEVIATION, (uint)linksDBSqmSSALevelAggregates.SQM_SEARCHAPPQUERYTOKENSPERDAYDEVIATION);
		ULS.SendTraceTag(1394640u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search SQM: (09) SearchAppQueryTokensPerDaySDv - {0}.", linksDBSqmSSALevelAggregates.SQM_SEARCHAPPQUERYTOKENSPERDAYDEVIATION);
		SQM.SetDpValue(SQMDP.DATAID_SPS_SEARCHAPPQUERYTYPESPERDAYAVG, (uint)linksDBSqmSSALevelAggregates.SQM_SEARCHAPPQUERYTYPESPERDAYAVERAGE);
		ULS.SendTraceTag(1394641u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search SQM: (10) SearchAppQueryTypesPerDayAvg - {0}.", linksDBSqmSSALevelAggregates.SQM_SEARCHAPPQUERYTYPESPERDAYAVERAGE);
		SQM.SetDpValue(SQMDP.DATAID_SPS_SEARCHAPPQUERYTYPESPERDAYDEVIATION, (uint)linksDBSqmSSALevelAggregates.SQM_SEARCHAPPQUERYTYPESPERDAYDEVIATION);
		ULS.SendTraceTag(1394642u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search SQM: (11) SearchAppQueryTypesPerDaySdv - {0}.", linksDBSqmSSALevelAggregates.SQM_SEARCHAPPQUERYTYPESPERDAYDEVIATION);
		SQM.SetDpValue(SQMDP.DATAID_SPS_SEARCHAPPCLICKSPERQUERYAVG, (uint)linksDBSqmSSALevelAggregates.SQM_SEARCHAPPCLICKSPERQUERYTOKENAVERAGE);
		ULS.SendTraceTag(1394643u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search SQM: (12) SearchAppNumClicksPerQueryAvg - {0}.", linksDBSqmSSALevelAggregates.SQM_SEARCHAPPCLICKSPERQUERYTOKENAVERAGE);
		SQM.SetDpValue(SQMDP.DATAID_SPS_SEARCHAPPMCLICKSPERQUERYDEVIATION, (uint)linksDBSqmSSALevelAggregates.SQM_SEARCHAPPCLICKSPERQUERYTOKENDEVIATION);
		ULS.SendTraceTag(1394644u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search SQM: (13) SearchAppNumClicksPerQuerySDv - {0}.", linksDBSqmSSALevelAggregates.SQM_SEARCHAPPCLICKSPERQUERYTOKENDEVIATION);
		SQM.SetDpValue(SQMDP.DATAID_SPS_SEARCHAPPPEOPLEQUERIESPERDAY, (uint)linksDBSqmSSALevelAggregates.SQM_SEARCHAPPPEOPLEQUERIESPERDAY);
		ULS.SendTraceTag(1394645u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search SQM: (14) SearchAppPeopleSourceQueriesPerDay - {0}.", linksDBSqmSSALevelAggregates.SQM_SEARCHAPPPEOPLEQUERIESPERDAY);
		SQM.SetDpValue(SQMDP.DATAID_SPS_SEARCHAPPSHAREPOINTSOURCEQUERIESPERDAY, (uint)linksDBSqmSSALevelAggregates.SQM_SEARCHAPPSHAREPOINTSOURCEQUERIESPERDAY);
		ULS.SendTraceTag(1394646u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search SQM: (15) SearchAppSharePointSourceQueriesPerDay - {0}.", linksDBSqmSSALevelAggregates.SQM_SEARCHAPPSHAREPOINTSOURCEQUERIESPERDAY);
		SQM.SetDpValue(SQMDP.DATAID_SPS_SEARCHAPPWEBSERVICEQUERIESPERDAY, (uint)linksDBSqmSSALevelAggregates.SQM_SEARCHAPPWEBSERVICEQUERIESPERDAY);
		ULS.SendTraceTag(1394647u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search SQM: (16) SearchAppWebServiceQueriesPerDay - {0}.", linksDBSqmSSALevelAggregates.SQM_SEARCHAPPWEBSERVICEQUERIESPERDAY);
		SQM.SetDpValue(SQMDP.DATAID_SPS_SEARCHAPPALERTSQUERIESPERDAY, (uint)linksDBSqmSSALevelAggregates.SQM_SEARCHAPPALERTSQUERIESPERDAY);
		ULS.SendTraceTag(1394648u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search SQM: (17) SearchAppAlertsQueriesPerDay - {0}.", linksDBSqmSSALevelAggregates.SQM_SEARCHAPPALERTSQUERIESPERDAY);
		SQM.SetDpValue(SQMDP.DATAID_SPS_SEARCHAPPRSSQUERIESPERDAY, (uint)linksDBSqmSSALevelAggregates.SQM_SEARCHAPPRSSQUERIESPERDAY);
		ULS.SendTraceTag(1394649u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search SQM: (18) SearchAppRSSQueriesPerDay - {0}.", linksDBSqmSSALevelAggregates.SQM_SEARCHAPPRSSQUERIESPERDAY);
		SQM.SetDpValue(SQMDP.DATAID_SPS_SEARCHAPPADVANCEDQUERIESPERDAY, (uint)linksDBSqmSSALevelAggregates.SQM_SEARCHAPPADVANCEDQUERIESPERDAY);
		ULS.SendTraceTag(1680326u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search SQM: (19) SearchAppAdvancedQueriesPerDay - {0}.", linksDBSqmSSALevelAggregates.SQM_SEARCHAPPADVANCEDQUERIESPERDAY);
		uint[] values = GetNumQueriesPerVertical(linksDBSqmSSALevelAggregates.sourceIDToNumQueries, allSources);
		SQM.SetStreamParameters(SQMDP.DATAID_SPS_SEARCHAPPVERTICALQUERIESPERDAY, 0u, preAllocMax: false, (ushort)values.Length, SQM.StreamType.Static);
		SQM.AddToStream(SQMDP.DATAID_SPS_SEARCHAPPVERTICALQUERIESPERDAY, ref values);
		ULS.SendTraceTag(1394650u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search SQM: (20) SearchAppNumCustomSources - {0}.", values[0]);
		for (int i = 1; i < values.Length; i++)
		{
			ULS.SendTraceTag(1394651u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search SQM: (20) SearchAppNumQueriesPerDaySource_{0} - {1}.", i, values[i]);
		}
	}

	private static void CalcMeanAndStandardDeviation(double[] valArray, out double Mean, out double stdDev)
	{
		Mean = 0.0;
		stdDev = 0.0;
		int num = valArray.Length;
		if (num == 0)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			Mean += valArray[i];
		}
		Mean /= num;
		if (num != 1)
		{
			double num2 = 0.0;
			for (int j = 0; j < num; j++)
			{
				double num3 = valArray[j] - Mean;
				num2 += num3 * num3;
			}
			stdDev = Math.Sqrt(num2 / (double)(num - 1));
		}
	}

	internal static void EnsureJobExistence(SearchService service)
	{
		SearchSQMTimerJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)service).JobDefinitions).GetValue<SearchSQMTimerJobDefinition>(SearchSQMTimerJobName);
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			value = new SearchSQMTimerJobDefinition((SPService)(object)service);
			((SPPersistedObject)value).Update();
		}
	}
}
