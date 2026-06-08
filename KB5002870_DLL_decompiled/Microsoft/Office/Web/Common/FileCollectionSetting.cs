using System;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common;

public class FileCollectionSetting
{
	private static readonly Random RandomGenerator = new Random();

	public int ErrorId { get; set; }

	public int CollectingRatio { get; set; }

	public FileCollectionSetting(int errorId, int collectRatio)
	{
		ErrorId = errorId;
		CollectingRatio = collectRatio;
	}

	public static bool ShouldPrompt(int errorId)
	{
		return Find(errorId)?.ShouldPrompt() ?? false;
	}

	private static FileCollectionSetting Find(int errorId)
	{
		if (Config.TryGetValue<Dictionary<string, string>>("FileCollectionSettings", out var value))
		{
			foreach (KeyValuePair<string, string> item in value)
			{
				FileCollectionSetting fileCollectionSetting = TryParse(item);
				if (fileCollectionSetting != null && fileCollectionSetting.ErrorId == errorId)
				{
					return fileCollectionSetting;
				}
			}
		}
		else
		{
			Log.TraceTag(4842326u, (LogCategory)385, Log.Level.Info, "FileCollectionSettingsList.Find: Not file collection setting is defined.");
		}
		return null;
	}

	private static FileCollectionSetting TryParse(KeyValuePair<string, string> settingPair)
	{
		if (!int.TryParse(settingPair.Key, out var result))
		{
			return null;
		}
		if (!int.TryParse(settingPair.Value, out var result2))
		{
			return null;
		}
		Log.ShipAssertTag(4842327u, (LogCategory)385, result2 >= 0 && result2 <= 100, "FileCollectionSetting.Parse: Invalid collections ratio {0}. Valid value [0, 100].", result2);
		result2 = ((result2 >= 0) ? ((result2 > 100) ? 100 : result2) : 0);
		return new FileCollectionSetting(result, result2);
	}

	private bool ShouldPrompt()
	{
		return RandomGenerator.Next(0, 100) < CollectingRatio;
	}
}
