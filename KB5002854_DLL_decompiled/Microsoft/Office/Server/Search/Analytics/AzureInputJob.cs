using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Ceres.AnalysisEngine.Shared.Services;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Analytics.AzureClient;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("69A2A226-A3E3-4982-9C4A-10052E17EA55")]
public sealed class AzureInputJob : AnalyticsJobBase
{
	public const string AnalysisName = "AzureInput";

	private const string DocumentsByIdCacheName = "documentsByIdCache";

	private const string PeopleByIdCacheName = "peopleByIdCache";

	private const string StaleUpload = "StaleUpload";

	private const string CacheUploadInterval = "CacheUploadInterval";

	private const string ReadTimestampDefault = "2017-01-01-0000";

	private const int JobVersion = 2;

	private readonly TimeSpan defaultCacheUploadInterval = TimeSpan.FromDays(1.0);

	[Persisted]
	private string lastReadFromForDocuments = "2017-01-01-0000";

	[Persisted]
	private string lastReadToForDocuments = "2017-01-01-0000";

	[Persisted]
	private string currentReadToForDocuments = "2017-01-01-0000";

	[Persisted]
	private string lastReadFromForPeople = "2017-01-01-0000";

	[Persisted]
	private string lastReadToForPeople = "2017-01-01-0000";

	[Persisted]
	private string currentReadToForPeople = "2017-01-01-0000";

	[Persisted]
	private DateTime lastAzureUpload = DateTime.MinValue;

	[Persisted]
	private bool isAzureUploadStale = true;

	[Persisted]
	private string readFromOverride = string.Empty;

	protected override TimeSpan DefaultSchedulingInterval => TimeSpan.FromHours(4.0);

	protected override TimeSpan DefaultSchedulingStartTime => TimeSpan.FromHours(1.0);

	protected override int CurrentStateVersion => 2;

	internal string LastReadFromForDocuments
	{
		get
		{
			return lastReadFromForDocuments;
		}
		set
		{
			SetValue(ref lastReadFromForDocuments, value);
		}
	}

	internal string LastReadToForDocuments
	{
		get
		{
			return lastReadToForDocuments;
		}
		set
		{
			SetValue(ref lastReadToForDocuments, value);
		}
	}

	internal string CurrentReadToForDocuments
	{
		get
		{
			return currentReadToForDocuments;
		}
		set
		{
			SetValue(ref currentReadToForDocuments, value);
		}
	}

	internal string LastReadFromForPeople
	{
		get
		{
			return lastReadFromForPeople;
		}
		set
		{
			SetValue(ref lastReadFromForPeople, value);
		}
	}

	internal string LastReadToForPeople
	{
		get
		{
			return lastReadToForPeople;
		}
		set
		{
			SetValue(ref lastReadToForPeople, value);
		}
	}

	internal string CurrentReadToForPeople
	{
		get
		{
			return currentReadToForPeople;
		}
		set
		{
			SetValue(ref currentReadToForPeople, value);
		}
	}

	internal DateTime LastAzureUpload
	{
		get
		{
			return lastAzureUpload;
		}
		set
		{
			SetValue(ref lastAzureUpload, value);
		}
	}

	internal bool IsAzureUploadStale
	{
		get
		{
			return isAzureUploadStale;
		}
		set
		{
			SetValue(ref isAzureUploadStale, value);
		}
	}

	public string ReadFromOverride
	{
		get
		{
			return readFromOverride;
		}
		set
		{
			SetValue(ref readFromOverride, value);
			SaveStateIfChanged();
		}
	}

	internal override string AnalysisTypeName => "Microsoft.Ceres.SearchAnalytics.Analytics.AzureInput.AzureInput, Microsoft.Ceres.SearchAnalytics.Analytics, Version={0}, Culture=neutral, PublicKeyToken={1}";

	public void ResetTimestamps()
	{
		ULS.SendTraceTag(23962951u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "Resetting timestamps");
		LastReadFromForDocuments = "2017-01-01-0000";
		LastReadToForDocuments = "2017-01-01-0000";
		CurrentReadToForDocuments = "2017-01-01-0000";
		LastReadFromForPeople = "2017-01-01-0000";
		LastReadToForPeople = "2017-01-01-0000";
		CurrentReadToForPeople = "2017-01-01-0000";
		SaveStateIfChanged();
	}

	public AzureInputJob()
	{
	}

	public AzureInputJob(Guid ssaId, SPPersistedObject parent)
		: base(ssaId, "AzureInput", parent)
	{
	}

	private string FormatTime(DateTime dt)
	{
		return dt.ToString("yyyy-MM-dd-HHmm", CultureInfo.InvariantCulture);
	}

	internal static string TakeMostRecent(string timestamp1, string timestamp2)
	{
		if (string.Compare(timestamp1, timestamp2, CultureInfo.InvariantCulture, CompareOptions.Ordinal) >= 0)
		{
			return timestamp1;
		}
		return timestamp2;
	}

	internal static string TakeMostRecentReadToTimeStamp(string stateLatestReadTo, string timerjobLastReadTo, bool cacheClear)
	{
		if (cacheClear)
		{
			if (!string.IsNullOrWhiteSpace(stateLatestReadTo))
			{
				return stateLatestReadTo;
			}
			return "2017-01-01-0000";
		}
		return TakeMostRecent(stateLatestReadTo, timerjobLastReadTo);
	}

	private string TentativeReadFrom(string stateLatestReadTo, string timerjobLastReadTo, bool cacheClear, ChangelogType changelogType)
	{
		string text = TakeMostRecentReadToTimeStamp(stateLatestReadTo, timerjobLastReadTo, cacheClear);
		ULS.SendTraceTag(36504353u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Tentative ReadFrom={1} for changelog type {2} (State={3}, Timerjob={4}, CacheClear={5})", new object[6] { base.UlsPrefix, text, changelogType, stateLatestReadTo, timerjobLastReadTo, cacheClear });
		return text;
	}

	internal override void PreStartTasks()
	{
		base.PreStartTasks();
		SearchServiceApplication searchServiceApplication = AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
		AzureConfiguration options = AzureConfiguration.CreateFromSsaProperties(searchServiceApplication);
		ChangelogClient changelogClient = new ChangelogClient(options);
		StateFileClient api = new StateFileClient(options);
		string tentativeReadTo = FormatTime(DateTime.UtcNow);
		AnalysisInfo analysis = base.AnalysisEngineAgent.GetAnalysis(((SPPersistedObject)this).Name);
		Dictionary<string, string> analysisConfiguration = base.AnalysisEngineAgent.GetAnalysisConfiguration("AzureInput");
		changelogClient.GetChunkingConfig(analysisConfiguration);
		Watermark watermark = new Watermark();
		watermark.DocumentsLatest = GetLatestCacheVersion(api, "documentsByIdCache");
		watermark.PeopleLatest = GetLatestCacheVersion(api, "peopleByIdCache");
		string tentativeReadFrom = TentativeReadFrom(StateFile.ParseLatest(watermark.DocumentsLatest), LastReadToForDocuments, analysis.CacheClear, ChangelogType.Documents);
		string tentativeReadFrom2 = TentativeReadFrom(StateFile.ParseLatest(watermark.PeopleLatest), LastReadToForPeople, analysis.CacheClear, ChangelogType.People);
		if (!string.IsNullOrWhiteSpace(ReadFromOverride))
		{
			ULS.SendTraceTag(23962952u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "Overriding ReadFrom. Override={0}", new object[1] { ReadFromOverride });
			tentativeReadFrom = ReadFromOverride;
			tentativeReadFrom2 = ReadFromOverride;
		}
		watermark.SetDocumentsInterval(GetSafeReadInterval(changelogClient, tentativeReadFrom, tentativeReadTo, ChangelogType.Documents));
		watermark.SetPeopleInterval(GetSafeReadInterval(changelogClient, tentativeReadFrom2, tentativeReadTo, ChangelogType.People));
		watermark.UpdateConfig(analysisConfiguration);
		TimeSpan uploadInterval = (analysisConfiguration.ContainsKey("CacheUploadInterval") ? TimeSpan.FromDays(int.Parse(analysisConfiguration["CacheUploadInterval"])) : defaultCacheUploadInterval);
		if (NeedNewAzureUpload(uploadInterval))
		{
			ULS.SendTraceTag(23962953u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Azure version of statefiles is stale. Will upload new version (last upload {1})", new object[2] { base.UlsPrefix, LastAzureUpload });
			IsAzureUploadStale = true;
			analysisConfiguration["StaleUpload"] = bool.TrueString;
		}
		else
		{
			ULS.SendTraceTag(23962954u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Azure version of statefiles is valid (last upload {1})", new object[2] { base.UlsPrefix, LastAzureUpload });
			analysisConfiguration["StaleUpload"] = bool.FalseString;
		}
		base.AnalysisEngineAgent.SetAnalysisConfiguration("AzureInput", analysisConfiguration);
		CurrentReadToForDocuments = watermark.DocumentsReadTo;
		CurrentReadToForPeople = watermark.PeopleReadTo;
	}

	private bool NeedNewAzureUpload(TimeSpan uploadInterval)
	{
		return DateTime.UtcNow > LastAzureUpload.Add(uploadInterval);
	}

	private ChangelogInterval GetSafeReadInterval(ChangelogClient api, string tentativeReadFrom, string tentativeReadTo, ChangelogType changelogType)
	{
		ChangelogInterval changelogInterval = null;
		try
		{
			ULS.SendTraceTag(23962955u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Getting safe read interval for {1}: ReadFrom={2}, ReadTo={3}", new object[4]
			{
				base.UlsPrefix,
				changelogType.ToString("G"),
				tentativeReadFrom,
				tentativeReadTo
			});
			changelogInterval = api.GetSafeReadInterval(tentativeReadFrom, tentativeReadTo, changelogType);
			ULS.SendTraceTag(23962956u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Got safe read interval for {1}: {2}", new object[3]
			{
				base.UlsPrefix,
				changelogType.ToString("G"),
				changelogInterval
			});
			return changelogInterval;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23962957u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)15, "{0} Failed to get safe read interval from Azure for {1}: {2}", new object[3]
			{
				base.UlsPrefix,
				changelogType.ToString("G"),
				ex
			});
			throw;
		}
	}

	private string GetLatestCacheVersion(StateFileClient api, string cache)
	{
		try
		{
			ULS.SendTraceTag(23962958u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Getting latest cache version for cache: {1}", new object[2] { base.UlsPrefix, cache });
			string text = api.LatestCache("AzureInput", cache);
			ULS.SendTraceTag(23962959u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Found latest cache version for cache {1}: {2}", new object[3] { base.UlsPrefix, cache, text });
			return text;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23962960u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)15, "{0} Unable to get latest cache version from Azure for cache {1}. Error: {2}", new object[3] { base.UlsPrefix, cache, ex });
			throw;
		}
	}

	internal override void OnAnalysisCompleted()
	{
		base.OnAnalysisCompleted();
		if (CurrentReadToForDocuments != "NoData")
		{
			LastReadFromForDocuments = LastReadToForDocuments;
			LastReadToForDocuments = CurrentReadToForDocuments;
			ULS.SendTraceTag(23962961u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Analysis completed. Saving read interval for documents. From={1}, To={2}", new object[3] { base.UlsPrefix, LastReadFromForDocuments, LastReadToForDocuments });
		}
		else
		{
			ULS.SendTraceTag(23962962u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Analysis completed. No new changelog data for documents, keeping previous read interval. From={1}, To={2}", new object[3] { base.UlsPrefix, LastReadFromForDocuments, LastReadToForDocuments });
		}
		if (CurrentReadToForPeople != "NoData")
		{
			LastReadFromForPeople = LastReadToForPeople;
			LastReadToForPeople = CurrentReadToForPeople;
			ULS.SendTraceTag(23962963u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Analysis completed. Saving read interval for people. From={1}, To={2}", new object[3] { base.UlsPrefix, LastReadFromForPeople, LastReadToForPeople });
		}
		else
		{
			ULS.SendTraceTag(23962964u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Analysis completed. No new changelog data for people, keeping previous read intervalFrom={1}, To={2}", new object[3] { base.UlsPrefix, LastReadFromForPeople, LastReadToForPeople });
		}
		if (IsAzureUploadStale)
		{
			DateTime dateTime = LastAzureUpload;
			LastAzureUpload = DateTime.UtcNow;
			IsAzureUploadStale = false;
			ULS.SendTraceTag(23962965u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Analysis completed. New version of Azure statefiles uploaded. New timestamp {1} (was {2})", new object[3] { base.UlsPrefix, LastAzureUpload, dateTime });
		}
	}

	public override void ClearAnalysis()
	{
		ULS.SendTraceTag(23962966u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} ClearAnalysis: Resetting Azure read timestamps", new object[1] { base.UlsPrefix });
		LastReadFromForDocuments = "2017-01-01-0000";
		LastReadToForDocuments = "2017-01-01-0000";
		CurrentReadToForDocuments = "2017-01-01-0000";
		LastReadFromForPeople = "2017-01-01-0000";
		LastReadToForPeople = "2017-01-01-0000";
		CurrentReadToForPeople = "2017-01-01-0000";
		SaveStateIfChanged();
		base.ClearAnalysis();
	}
}
