using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Search.Extended.Administration.Common;
using Microsoft.SharePoint.Search.Extended.Administration.ResourceStorage;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("1AA62794-DCDA-420c-B00A-656C1B03E67A")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FSClickThroughExtractorJobDefinition : FSAbstractJobDefinitionBase
{
	private class TimerJobData : SPPersistedObject
	{
		public static int N_LAST_DAYS = 30;

		[Persisted]
		public DateTime LastMSSqlLogUrlDate;

		[Persisted]
		public DateTime LastMSSQLogQueryStringDate;

		[Persisted]
		public DateTime LastMSSqLogDate;

		[Persisted]
		public DateTime LastMSSqLogNonClickedDate;

		[Persisted]
		public int nLastDays = N_LAST_DAYS;

		public TimerJobData()
		{
		}

		public TimerJobData(SPService parent, Guid parentId)
			: base("FSClickThroughJobDefData" + parentId, (SPPersistedObject)(object)parent)
		{
		}

		public void ResetLastExtractionDates()
		{
			LastMSSqlLogUrlDate = default(DateTime);
			LastMSSQLogQueryStringDate = default(DateTime);
			LastMSSqLogDate = default(DateTime);
			LastMSSqLogNonClickedDate = default(DateTime);
			((SPPersistedObject)this).Update();
		}

		public void SetNumberOfDaysToExtract(int days)
		{
			nLastDays = days;
			((SPPersistedObject)this).Update();
		}
	}

	private const string CreationScheduleString = "daily at 01:00:00";

	[Persisted]
	private TimerJobData timerJobData;

	private static string RESOURCE_STORE_PATH = "GENERIC/CLICKTHROUGH/";

	private static string FILE_EXTENTION_URLS = ".urls.txt";

	private static string FILE_EXTENTION_QUERIES = ".queries.txt";

	private static string FILE_EXTENTION_CLICKS = ".clicks.txt";

	private static string FILE_EXTENTION_NON_CLICKS = ".nonclicks.txt";

	private static readonly string[] mssqLogFields = new string[4] { "queryId", "clickedurlId", "lcid", "clickedUrlRank" };

	private static readonly string[] mssqLogNonClickedFields = new string[4] { "queryId", "nonClickedurlId", "lcid", "rank" };

	private static readonly string[] MSSQLogQueryStringFields = new string[3] { "queryId", "time", "queryString" };

	private static readonly string[] MSSQLogUrlFields = new string[3] { "urlId", "time", "url" };

	public override string DisplayName
	{
		get
		{
			SearchServiceApplication application = ((SPPersistedObject)this).Farm.GetObject(base.SearchAppId) as SearchServiceApplication;
			return GetTitle(application);
		}
	}

	public FSClickThroughExtractorJobDefinition()
	{
	}

	public FSClickThroughExtractorJobDefinition(SearchServiceApplication searchApp)
		: base(GetName(searchApp), ((SPServiceApplication)searchApp).Service, ((SPPersistedObject)searchApp).Id, SPSchedule.FromString("daily at 01:00:00"))
	{
		timerJobData = new TimerJobData(((SPServiceApplication)searchApp).Service, ((SPPersistedObject)searchApp).Id);
	}

	public override void Update()
	{
		if ((SPPersistedObject)null != (SPPersistedObject)(object)timerJobData)
		{
			((SPPersistedObject)timerJobData).Update();
		}
		((SPJobDefinition)this).Update();
	}

	public override void Delete()
	{
		((SPJobDefinition)this).Delete();
		if ((SPPersistedObject)null != (SPPersistedObject)(object)timerJobData)
		{
			((SPPersistedObject)timerJobData).Delete();
		}
	}

	public void ResetLastExtractionDates()
	{
		timerJobData.ResetLastExtractionDates();
	}

	public void SetNumberOfDaysToExtract(int days)
	{
		timerJobData.SetNumberOfDaysToExtract(days);
	}

	public override void Execute(SPJobState jobState)
	{
		bool flag = false;
		Exception ex = null;
		try
		{
			SearchServiceApplication searchServiceApplication = ((SPPersistedObject)this).Farm.GetObject(base.SearchAppId) as SearchServiceApplication;
			if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null)
			{
				if (FSMasterJobDefinition.ISFastSearchServiceApplication(searchServiceApplication))
				{
					ULS.SendTraceTag(1684764727u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Do extract the click through logs {0}", ((SPPersistedObject)searchServiceApplication).Name);
					ExtractAndUploadClickThroughData(searchServiceApplication);
				}
			}
			else
			{
				flag = true;
			}
		}
		catch (Exception ex2)
		{
			if (ex == null)
			{
				ex = ex2;
			}
			ULS.SendTraceTag(1731293800u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "{0}-Extracting querylogs failed. Ex: {1}-{2}", new object[3]
			{
				"FSClickThroughExtractorJobDefinition::Execute",
				ex2.GetType(),
				ex2.StackTrace
			}));
		}
		finally
		{
			if (flag)
			{
				((SPPersistedObject)this).Delete();
			}
			else
			{
				((SPPersistedObject)timerJobData).Update();
			}
		}
		if (ex != null)
		{
			throw ex;
		}
	}

	private void ExtractAndUploadClickThroughData(SearchServiceApplication app)
	{
		Exception ex = null;
		SetStartAndEndDate(timerJobData.LastMSSqlLogUrlDate, out var startDate, out var endDate, timerJobData.nLastDays);
		if (NeedsExtract(timerJobData.LastMSSqlLogUrlDate, startDate, endDate))
		{
			string file = BuildTempFile(endDate, FILE_EXTENTION_URLS, ((SPPersistedObject)app).Id);
			try
			{
				bool flag;
				using (SqlDataReader reader = ExtractMSSQLogUrl(app, startDate))
				{
					flag = WriteDataIntoFile(reader, file, b: false, MSSQLogUrlFields);
				}
				UploadToResourceStore(file, app);
				if (!flag)
				{
					timerJobData.LastMSSqlLogUrlDate = endDate;
					DeleteTempFile(file);
				}
			}
			catch (Exception ex2)
			{
				if (ex == null)
				{
					ex = ex2;
				}
				ULS.SendTraceTag(1731293801u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "{0}-Could not create MSSQLogUrl extraction file for {0} for the Timeframe {1} to {2}. Ex: {3}-{4}", "FSClickThroughExtractorJobDefinition::ExtractAndUploadClickThroughData", startDate, endDate, ex2.GetType(), ex2.StackTrace));
			}
		}
		else
		{
			ULS.SendTraceTag(1684764976u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ExtractAndUploadClickThroughData. MSSQLogUrl are up to date until {0}. Not extracting", startDate.ToString());
		}
		((SPJobDefinition)this).UpdateProgress(25);
		SetStartAndEndDate(timerJobData.LastMSSQLogQueryStringDate, out startDate, out endDate, timerJobData.nLastDays);
		if (NeedsExtract(timerJobData.LastMSSQLogQueryStringDate, startDate, endDate))
		{
			string file2 = BuildTempFile(endDate, FILE_EXTENTION_QUERIES, ((SPPersistedObject)app).Id);
			try
			{
				bool flag2;
				using (SqlDataReader reader2 = ExtractMSSQLoQueryString(app, startDate))
				{
					flag2 = WriteDataIntoFile(reader2, file2, b: false, MSSQLogQueryStringFields);
				}
				UploadToResourceStore(file2, app);
				if (!flag2)
				{
					timerJobData.LastMSSQLogQueryStringDate = endDate;
					DeleteTempFile(file2);
				}
			}
			catch (Exception ex3)
			{
				if (ex == null)
				{
					ex = ex3;
				}
				ULS.SendTraceTag(1731293802u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "{0}-Could not create MSSQLogQueryString extraction file for {0} for the Timeframe {1} to {2}. Ex: {3}-{4}", "FSClickThroughExtractorJobDefinition::ExtractAndUploadClickThroughData", startDate, endDate, ex3.GetType(), ex3.StackTrace));
			}
		}
		else
		{
			ULS.SendTraceTag(1684764978u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ExtractAndUploadClickThroughData. MSSQLoQueryString are up to date until {0}. Not extracting!", startDate.ToString());
		}
		((SPJobDefinition)this).UpdateProgress(50);
		SetStartAndEndDate(timerJobData.LastMSSqLogDate, out startDate, out endDate, timerJobData.nLastDays);
		if (NeedsExtract(timerJobData.LastMSSqLogDate, startDate, endDate))
		{
			TimeSpan timeSpan = endDate.Subtract(startDate);
			DateTime dateTime = startDate;
			string text = null;
			try
			{
				for (int i = 0; i < timeSpan.Days; i++)
				{
					text = BuildTempFile(dateTime + new TimeSpan(1, 0, 0, 0), FILE_EXTENTION_CLICKS, ((SPPersistedObject)app).Id);
					bool flag3;
					using (SqlDataReader reader3 = ExtractMSSQLog(app, dateTime))
					{
						flag3 = WriteDataIntoFile(reader3, text, b: false, mssqLogFields);
					}
					if (flag3)
					{
						ULS.SendTraceTag(1717974375u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ExtractAndUploadClickThroughData. Could not create MSSqLog extraction file for {0} for the Day {1}. Skipping next days!", text, dateTime.ToString());
					}
					else
					{
						UploadToResourceStore(text, app);
						dateTime += new TimeSpan(1, 0, 0, 0);
						timerJobData.LastMSSqLogDate = dateTime;
						DeleteTempFile(text);
					}
				}
			}
			catch (Exception ex4)
			{
				if (ex == null)
				{
					ex = ex4;
				}
				ULS.SendTraceTag(1731293803u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "{0}-Could not create MSSqLog extraction file for {1} for the Day {2}. Skipping next days. Ex: {3}-{4}", "FSClickThroughExtractorJobDefinition::ExtractAndUploadClickThroughData", text, dateTime, ex4.GetType(), ex4.StackTrace));
			}
		}
		else
		{
			ULS.SendTraceTag(1684764980u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ExtractAndUploadClickThroughData. MSSQLog are up to date until {0}. Not extracting!", startDate.ToString());
		}
		((SPJobDefinition)this).UpdateProgress(75);
		SetStartAndEndDate(timerJobData.LastMSSqLogNonClickedDate, out startDate, out endDate, timerJobData.nLastDays);
		if (NeedsExtract(timerJobData.LastMSSqLogNonClickedDate, startDate, endDate))
		{
			TimeSpan timeSpan2 = endDate.Subtract(startDate);
			DateTime dateTime2 = startDate;
			string text2 = null;
			try
			{
				for (int j = 0; j < timeSpan2.Days; j++)
				{
					text2 = BuildTempFile(dateTime2 + new TimeSpan(1, 0, 0, 0), FILE_EXTENTION_NON_CLICKS, ((SPPersistedObject)app).Id);
					bool flag4;
					using (SqlDataReader reader4 = ExtractMSSQLogNonClicked(app, dateTime2))
					{
						flag4 = WriteDataIntoFile(reader4, text2, b: false, mssqLogNonClickedFields);
					}
					if (flag4)
					{
						ULS.SendTraceTag(1717974376u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ExtractAndUploadClickThroughData. Could not create MSSqLogNonClicked extraction file for {0} for the Day {1}. Skipping next days!", text2, dateTime2.ToString());
					}
					else
					{
						UploadToResourceStore(text2, app);
						dateTime2 += new TimeSpan(1, 0, 0, 0);
						timerJobData.LastMSSqLogNonClickedDate = dateTime2;
						DeleteTempFile(text2);
					}
				}
			}
			catch (Exception ex5)
			{
				if (ex == null)
				{
					ex = ex5;
				}
				ULS.SendTraceTag(1731293804u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "{0}-Could not create MSSqLog extraction file for {1} for the Day {2}. Skipping next days. Ex: {3}-{4}", "FSClickThroughExtractorJobDefinition::ExtractAndUploadClickThroughData", text2, dateTime2, ex5.GetType(), ex5.StackTrace));
			}
		}
		else
		{
			ULS.SendTraceTag(1684764982u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ExtractAndUploadClickThroughData. MSSQLog are up to date until {0}. Not extracting!", startDate.ToString());
		}
		ULS.SendTraceTag(1684764983u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ExtractAndUploadClickThroughData. Finished!", startDate.ToString());
		((SPJobDefinition)this).UpdateProgress(100);
		if (ex != null)
		{
			throw ex;
		}
	}

	internal static void DeleteTempFile(string file)
	{
		try
		{
			File.Delete(file);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731293805u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "FSClickThroughExtractorJobDefinition::DeleteTempFile-Deleting temp file {0} failed. Ex: {1}-{2}", new object[3]
			{
				"<PII file>",
				ex.GetType(),
				ex.StackTrace
			}));
		}
	}

	internal static void UploadToResourceStore(string file, SearchServiceApplication app)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		FileStream fileStream = new FileStream(file, FileMode.Open, FileAccess.Read);
		string text = RESOURCE_STORE_PATH + Path.GetFileName(file);
		ResourceStorageContext resourceStorageContext;
		try
		{
			if (app.FASTAdminProxy == null)
			{
				ULS.SendTraceTag(1731293815u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "FSClickThroughExtractorJobDefinition::UploadToResourceStore-FASTAdminProxy for SSA {0} is null. Quitting.", ((SPPersistedObject)app).Name);
				try
				{
					fileStream.Close();
					return;
				}
				catch
				{
					return;
				}
			}
			resourceStorageContext = app.FASTAdminProxy.ResourceStorageContext;
		}
		catch (Exception ex)
		{
			fileStream.Close();
			throw new AdminException("Could not get resource store reference!", ex, (string[])null);
		}
		if (resourceStorageContext == null)
		{
			fileStream.Close();
			throw new AdminException("Could not get resource store context reference!", new string[0]);
		}
		ResourceStore resourceStore;
		try
		{
			resourceStore = resourceStorageContext.ResourceStore;
		}
		catch (Exception ex2)
		{
			fileStream.Close();
			throw new AdminException("Could not get resource store reference!", ex2, (string[])null);
		}
		if (resourceStore != null)
		{
			resourceStore.Upload(text, (Stream)fileStream);
			fileStream.Close();
			return;
		}
		fileStream.Close();
		throw new AdminException("Could not get resource store reference!", new string[0]);
	}

	internal static string BuildTempFile(DateTime datetime, string fileExt, Guid searchAppId)
	{
		DateTime dateTime = datetime - new TimeSpan(1, 0, 0, 0, 0);
		string text = string.Concat(Path.GetTempPath(), searchAppId, Path.DirectorySeparatorChar);
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text + string.Format(CultureInfo.InvariantCulture, "{0:D2}", new object[1] { dateTime.Year }) + string.Format(CultureInfo.InvariantCulture, "{0:D2}", new object[1] { dateTime.Month }) + string.Format(CultureInfo.InvariantCulture, "{0:D2}", new object[1] { dateTime.Day }) + fileExt;
	}

	internal static bool WriteDataIntoFile(SqlDataReader reader, string file, bool b, string[] columnNames)
	{
		bool result = false;
		TextWriter textWriter = null;
		try
		{
			textWriter = new StreamWriter(file, b);
			while (reader.Read())
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string name in columnNames)
				{
					int ordinal = reader.GetOrdinal(name);
					stringBuilder.Append(string.Concat(reader.GetValue(ordinal), " "));
				}
				textWriter.WriteLine(stringBuilder.ToString());
			}
		}
		catch (Exception ex)
		{
			result = true;
			ULS.SendTraceTag(1684764985u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, " ExtractAndUploadClickThroughData. Exception creating or writing into file {0}. Exception: {1}", "<PII file>", ex.GetType());
		}
		finally
		{
			if (textWriter != null)
			{
				try
				{
					textWriter.Flush();
					textWriter.Close();
					textWriter.Dispose();
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1684765232u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ExtractAndUploadClickThroughData. FileStream for file {0} could not be closed: Exception: {1}", "<PII file>", ex2.GetType());
				}
			}
		}
		return result;
	}

	internal static bool NeedsExtract(DateTime lastExtracted, DateTime startDate, DateTime endDate)
	{
		ULS.SendTraceTag(1684765233u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ExtractAndUploadClickThroughData. NeedsExtract. LastExtracted: {0} startDate: {1} endDate {2}", lastExtracted.ToString(), startDate.ToString(), endDate.ToString());
		if (startDate.Equals(endDate) && lastExtracted.Equals(startDate))
		{
			ULS.SendTraceTag(1684765234u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ExtractAndUploadClickThroughData. Does NOT need extraction");
			return false;
		}
		ULS.SendTraceTag(1684765235u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ExtractAndUploadClickThroughData. Needs extraction");
		return true;
	}

	internal static void SetStartAndEndDate(DateTime lastExtracted, out DateTime startDate, out DateTime endDate, int maxDaysTimeSpan)
	{
		endDate = DateTime.Today;
		startDate = endDate;
		TimeSpan timeSpan = endDate.Subtract(lastExtracted);
		if (timeSpan.Days > maxDaysTimeSpan)
		{
			startDate -= new TimeSpan(maxDaysTimeSpan, 0, 0, 0);
		}
		else
		{
			startDate -= timeSpan;
		}
	}

	private static SqlDataReader ExtractMSSQLog(SearchServiceApplication searchApp, DateTime date)
	{
		DateTime dateTime = date + new TimeSpan(1, 0, 0, 0);
		string text = "select queryId, clickedurlId, lcid, clickedUrlRank from dbo.MSSQLog, dbo.MSSQLogClicks where clickedurlid is not Null and clickTime >= @startDate  and clickTime < @endDate and dbo.MSSQLog.queryGuid=dbo.MSSQLogClicks.queryGuid";
		ULS.SendTraceTag(1684765236u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ExtractAndUploadClickThroughData. ExecuteSQL: " + text);
		SqlSession sqlSession = searchApp.SearchAdminDatabase.SqlSession;
		using SqlCommand sqlCommand = new SqlCommand(text);
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@startDate", SqlDbType.DateTime);
		sqlParameter.Value = date;
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@endDate", SqlDbType.DateTime);
		sqlParameter2.Value = dateTime;
		sqlCommand.CommandTimeout = 86400;
		return sqlSession.ExecuteReader(sqlCommand);
	}

	private static SqlDataReader ExtractMSSQLogNonClicked(SearchServiceApplication searchApp, DateTime date)
	{
		DateTime dateTime = date + new TimeSpan(1, 0, 0, 0);
		string text = "select queryId, nonClickedurlId, lcid,  rank from dbo.MSSQLog, dbo.MSSQLogNonClicked, dbo.MSSQLogClicks  where clickedurlId is not NULL and clickTime >= @startDate  and clickTime < @endDate and dbo.MSSQLogClicks.clickId=dbo.MSSQLogNonClicked.clickId and dbo.MSSQLog.queryGuid=dbo.MSSQLogClicks.queryGuid";
		ULS.SendTraceTag(1684765237u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ExtractAndUploadClickThroughData. ExecuteSQL: " + text);
		SqlSession sqlSession = searchApp.SearchAdminDatabase.SqlSession;
		using SqlCommand sqlCommand = new SqlCommand(text);
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@startDate", SqlDbType.DateTime);
		sqlParameter.Value = date;
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@endDate", SqlDbType.DateTime);
		sqlParameter2.Value = dateTime;
		sqlCommand.CommandTimeout = 86400;
		return sqlSession.ExecuteReader(sqlCommand);
	}

	private static SqlDataReader ExtractMSSQLoQueryString(SearchServiceApplication searchApp, DateTime startDate)
	{
		string text = "select queryId, convert(varchar(10), lastReference, 102) as time, queryString from dbo.MSSQLogQueryString where lastReference > @startDate;";
		ULS.SendTraceTag(1684765238u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ExtractAndUploadClickThroughData. ExecuteSQL: " + text);
		SqlSession searchSettingsStoreSqlSession = searchApp.SearchSettingsStoreSqlSession;
		using SqlCommand sqlCommand = new SqlCommand(text);
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@startDate", SqlDbType.DateTime);
		sqlParameter.Value = startDate;
		sqlCommand.CommandTimeout = 86400;
		return searchSettingsStoreSqlSession.ExecuteReader(sqlCommand);
	}

	private static SqlDataReader ExtractMSSQLogUrl(SearchServiceApplication searchApp, DateTime startDate)
	{
		string text = "select urlId, convert(varchar(10), lastReference, 102) as time, url from dbo.MSSQLogURL where lastReference > @startDate";
		ULS.SendTraceTag(1684765239u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ExtractAndUploadClickThroughData. ExecuteSQL: " + text);
		SqlSession sqlSession = searchApp.SearchAdminDatabase.SqlSession;
		using SqlCommand sqlCommand = new SqlCommand(text);
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@startDate", SqlDbType.DateTime);
		sqlParameter.Value = startDate;
		sqlCommand.CommandTimeout = 86400;
		return sqlSession.ExecuteReader(sqlCommand);
	}

	internal static string GetName(SearchServiceApplication application)
	{
		return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetInvariantCultureString(LocStringId.SearchServiceInstance_FSCLickThroughExtractorJob_Name), new object[1] { ((SPPersistedObject)(object)application == (SPPersistedObject)null) ? "" : ((SPPersistedObject)application).Id.ToString() });
	}

	internal static string GetTitle(SearchServiceApplication application)
	{
		return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchServiceInstance_FSCLickThroughExtractorJob_Title), new object[1] { ((SPPersistedObject)(object)application == (SPPersistedObject)null) ? "" : ((SPPersistedObject)application).DisplayName });
	}

	public static void RegisterJob(SearchServiceApplication searchApp)
	{
		if ((SPPersistedObject)(object)searchApp != (SPPersistedObject)null)
		{
			FSClickThroughExtractorJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPServiceApplication)searchApp).Service.JobDefinitions).GetValue<FSClickThroughExtractorJobDefinition>(GetName(searchApp));
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				FSClickThroughExtractorJobDefinition fSClickThroughExtractorJobDefinition = new FSClickThroughExtractorJobDefinition(searchApp);
				((SPPersistedObject)fSClickThroughExtractorJobDefinition).Update();
				ULS.SendTraceTag(1684765240u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Added new FSClickThroughExtractorJobDefinition ({0}) to application '{1}'", ((SPJobDefinition)fSClickThroughExtractorJobDefinition).Title, ((SPPersistedObject)searchApp).Name);
			}
		}
	}
}
