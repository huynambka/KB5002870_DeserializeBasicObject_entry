using System.Collections.Generic;
using Microsoft.Office.Server.Search.Analytics.AzureClient;

namespace Microsoft.Office.Server.Search.Analytics;

public class Watermark
{
	public const string DocumentsReadFromKey = "DocumentsReadFrom";

	public const string DocumentsReadToKey = "DocumentsReadTo";

	public const string DocumentsIntervalKey = "DocumentsInterval";

	public const string DocumentsLatestCacheKey = "DocumentsLatestCache";

	public const string PeopleReadFromKey = "PeopleReadFrom";

	public const string PeopleReadToKey = "PeopleReadTo";

	public const string PeopleIntervalKey = "PeopleInterval";

	public const string PeopleLatestCacheKey = "PeopleLatestCache";

	public string DocumentsReadFrom;

	public string DocumentsReadTo;

	public string DocumentsInterval;

	public string DocumentsLatest;

	public string PeopleReadFrom;

	public string PeopleReadTo;

	public string PeopleInterval;

	public string PeopleLatest;

	internal void UpdateConfig(Dictionary<string, string> analysisConfig)
	{
		UpdateDocumentsConfig(analysisConfig);
		UpdatePeopleConfig(analysisConfig);
	}

	internal void SetDocumentsInterval(ChangelogInterval interval)
	{
		DocumentsReadFrom = interval.ReadFrom;
		DocumentsReadTo = interval.ReadTo;
		DocumentsInterval = interval.Intervals;
	}

	internal void SetPeopleInterval(ChangelogInterval interval)
	{
		PeopleReadFrom = interval.ReadFrom;
		PeopleReadTo = interval.ReadTo;
		PeopleInterval = interval.Intervals;
	}

	private void UpdateDocumentsConfig(Dictionary<string, string> analysisConfig)
	{
		analysisConfig["DocumentsReadFrom"] = DocumentsReadFrom;
		analysisConfig["DocumentsReadTo"] = DocumentsReadTo;
		analysisConfig["DocumentsInterval"] = DocumentsInterval;
		analysisConfig["DocumentsLatestCache"] = DocumentsLatest;
	}

	private void UpdatePeopleConfig(Dictionary<string, string> analysisConfig)
	{
		analysisConfig["PeopleReadFrom"] = PeopleReadFrom;
		analysisConfig["PeopleReadTo"] = PeopleReadTo;
		analysisConfig["PeopleInterval"] = PeopleInterval;
		analysisConfig["PeopleLatestCache"] = PeopleLatest;
	}
}
