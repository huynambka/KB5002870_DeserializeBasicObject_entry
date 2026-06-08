using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

internal class CrawlStoreRefactoringTaskImpl
{
	private int sourceCrawlDatabaseID;

	private int targetCrawlDatabaseID;

	private CrawlStoreRefactoringTask refactoringTask;

	private int hostID;

	public int SourceCrawlDatabaseID
	{
		get
		{
			return sourceCrawlDatabaseID;
		}
		set
		{
			if (value < 0)
			{
				ULS.SendTraceTag(1684813106u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CrawlStoreRefactoringTask::SourceCrawlDatabaseID : sourceCrawlDatabaseID<0 : {0}", value);
				throw new ArgumentOutOfRangeException("value", value, string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.InvalidArgumentsgErrorText), new object[1] { "value" }));
			}
			sourceCrawlDatabaseID = value;
		}
	}

	public int TargetCrawlDatabaseID
	{
		get
		{
			return targetCrawlDatabaseID;
		}
		set
		{
			if (value < 0)
			{
				ULS.SendTraceTag(1684813107u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CrawlStoreRefactoringTask::TargetCrawlDatabaseID : targetCrawlDatabaseID<0 : {0}", value);
				throw new ArgumentOutOfRangeException("value", value, string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.InvalidArgumentsgErrorText), new object[1] { "value" }));
			}
			targetCrawlDatabaseID = value;
		}
	}

	public string HostName
	{
		get
		{
			return refactoringTask.HostName;
		}
		set
		{
			refactoringTask.HostName = value;
		}
	}

	public int HostID
	{
		get
		{
			return hostID;
		}
		set
		{
			if (value < 0)
			{
				ULS.SendTraceTag(1684813108u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CrawlStoreRefactoringTask::HostID : hostID<0 : {0}", value);
				throw new ArgumentOutOfRangeException("value", value, string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.InvalidArgumentsgErrorText), new object[1] { "value" }));
			}
			hostID = value;
		}
	}

	public Guid SourceCrawlDatabaseGuid
	{
		get
		{
			return refactoringTask.SourceCrawlDatabaseGuid;
		}
		set
		{
			refactoringTask.SourceCrawlDatabaseGuid = value;
		}
	}

	public Guid TargetCrawlDatabaseGuid
	{
		get
		{
			return refactoringTask.TargetCrawlDatabaseGuid;
		}
		set
		{
			refactoringTask.TargetCrawlDatabaseGuid = value;
		}
	}

	public int Count
	{
		get
		{
			return refactoringTask.Count;
		}
		set
		{
			refactoringTask.Count = value;
		}
	}

	public int RowsCount
	{
		get
		{
			return refactoringTask.RowsCount;
		}
		set
		{
			refactoringTask.RowsCount = value;
		}
	}

	public CrawlStoreRefactoringTask RefactoringTask => refactoringTask;

	public CrawlStoreRefactoringTaskImpl()
	{
		refactoringTask = new CrawlStoreRefactoringTask();
	}
}
