using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Analytics;

internal class PurgeArdbTimestamps
{
	private const string StartDump = "StartDump";

	private const string EndDump = "EndDump";

	private const string StartBackoff = "StartBackoff";

	private const int StartBackoffInDaysDefault = 30;

	private const string Default = "01/01/2015";

	internal static bool NotSetOrClear(Dictionary<string, string> analysisConfig)
	{
		if (!analysisConfig.ContainsKey("StartDump") || !analysisConfig.ContainsKey("EndDump") || (analysisConfig.ContainsKey("EndDump") && analysisConfig["EndDump"] == "01/01/2015"))
		{
			return true;
		}
		return false;
	}

	internal static string SetInitial(DateTime utcNow, Dictionary<string, string> analysisConfig)
	{
		int num = 30;
		if (NotSetOrClear(analysisConfig))
		{
			analysisConfig["StartDump"] = "01/01/2015";
			if (analysisConfig.ContainsKey("StartBackoff"))
			{
				num = int.Parse(analysisConfig["StartBackoff"]);
			}
			analysisConfig["EndDump"] = (utcNow - TimeSpan.FromDays(num)).ToString(CultureInfo.InvariantCulture.DateTimeFormat);
		}
		return string.Format(CultureInfo.InvariantCulture, "StartDump={0}, EndDump={1}, BackoffDays={2}", new object[3]
		{
			analysisConfig["StartDump"],
			analysisConfig["EndDump"],
			num
		});
	}

	internal static void Clear(Dictionary<string, string> analysisConfig)
	{
		if (analysisConfig.ContainsKey("StartDump"))
		{
			analysisConfig["StartDump"] = "01/01/2015";
			analysisConfig["EndDump"] = "01/01/2015";
		}
	}
}
