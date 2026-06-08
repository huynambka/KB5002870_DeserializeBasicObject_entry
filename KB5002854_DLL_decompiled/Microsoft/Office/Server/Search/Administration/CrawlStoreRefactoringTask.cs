using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class CrawlStoreRefactoringTask
{
	private string hostName;

	private Guid sourceCrawlDatabaseGuid;

	private Guid targetCrawlDatabaseGuid;

	private int numOfDocs;

	private int numOfRows;

	public string HostName
	{
		get
		{
			return hostName;
		}
		set
		{
			if (value == null)
			{
				ULS.SendTraceTag(1684812919u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CrawlStoreRefactoringTask::HostName value is null");
				throw new ArgumentOutOfRangeException("value", value, string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.InvalidArgumentsgErrorText), new object[1] { "value" }));
			}
			if (value.Length == 0)
			{
				ULS.SendTraceTag(1684812920u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CrawlStoreRefactoringTask::HostName value is empty string");
				throw new ArgumentOutOfRangeException("value", value, string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.InvalidArgumentsgErrorText), new object[1] { "value" }));
			}
			if (value.Length > 250)
			{
				ULS.SendTraceTag(1684812921u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CrawlStoreRefactoringTask::HostName value is too long : {0}", value);
				throw new ArgumentOutOfRangeException("value", value, string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.InvalidArgumentsgErrorText), new object[1] { "value" }));
			}
			hostName = value;
		}
	}

	public Guid SourceCrawlDatabaseGuid
	{
		get
		{
			return sourceCrawlDatabaseGuid;
		}
		set
		{
			if (value == Guid.Empty)
			{
				ULS.SendTraceTag(1684812922u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CrawlStoreRefactoringTask::SourceCrawlStoreGuid : guid is null or empty");
				throw new ArgumentOutOfRangeException("value", value, string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.InvalidArgumentsgErrorText), new object[1] { "value" }));
			}
			sourceCrawlDatabaseGuid = value;
		}
	}

	public Guid TargetCrawlDatabaseGuid
	{
		get
		{
			return targetCrawlDatabaseGuid;
		}
		set
		{
			if (value == Guid.Empty)
			{
				ULS.SendTraceTag(1684813104u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CrawlStoreRefactoringTask::SourceCrawlStoreGuid : guid is null or empty");
				throw new ArgumentOutOfRangeException("value", value, string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.InvalidArgumentsgErrorText), new object[1] { "value" }));
			}
			targetCrawlDatabaseGuid = value;
		}
	}

	public int Count
	{
		get
		{
			return numOfDocs;
		}
		set
		{
			if (value < 0)
			{
				ULS.SendTraceTag(1684813105u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CrawlStoreRefactoringTask::Count value < 0 : value = {0}", value);
				throw new ArgumentOutOfRangeException("value", value, string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.InvalidArgumentsgErrorText), new object[1] { "value" }));
			}
			numOfDocs = value;
		}
	}

	public int RowsCount
	{
		get
		{
			return numOfRows;
		}
		set
		{
			if (value < 0)
			{
				ULS.SendTraceTag(1718837815u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CrawlStoreRefactoringTask::RowsCount value < 0 : value = {0}", value);
				throw new ArgumentOutOfRangeException("value", value, string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.InvalidArgumentsgErrorText), new object[1] { "value" }));
			}
			numOfRows = value;
		}
	}
}
