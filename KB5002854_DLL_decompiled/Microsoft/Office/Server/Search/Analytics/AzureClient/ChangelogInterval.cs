using System;
using System.Globalization;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Office.Server.Search.Analytics.AzureClient;

public class ChangelogInterval
{
	public const string NoData = "NoData";

	public string ReadFrom;

	public string ReadTo;

	public string Intervals = string.Empty;

	private static string FormatTime(DateTime dt)
	{
		return dt.ToString("yyyy-MM-dd-HHmm", CultureInfo.InvariantCulture);
	}

	private static string Convert(string time)
	{
		try
		{
			DateTime dt = DateTime.Parse(time, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal).ToUniversalTime();
			return FormatTime(dt);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25261913u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)15, "Convert failed: Timestamp string:{0}, Error:{1}", new object[2] { time, ex });
			throw;
		}
	}

	public ChangelogInterval()
	{
		ReadFrom = (ReadTo = "NoData");
	}

	public ChangelogInterval(string from, string to)
	{
		ReadFrom = Convert(from);
		ReadTo = Convert(to);
	}

	public ChangelogInterval(string from, string to, string intervalsAsJson)
	{
		ReadFrom = Convert(from);
		ReadTo = Convert(to);
		Intervals = (string.IsNullOrWhiteSpace(intervalsAsJson) ? string.Empty : intervalsAsJson.Trim('"'));
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "FROM={0}, TO={1}, INTERVALS={2}", new object[3] { ReadFrom, ReadTo, Intervals });
	}
}
