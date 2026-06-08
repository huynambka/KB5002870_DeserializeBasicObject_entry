using System;
using System.Globalization;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.WebService;

public class BrowserUlsLogRecord : IWireDeserializable
{
	private const int BrowserULSTraceLevelShiftFactor = 1000;

	public Log.Level Level;

	public uint LogType;

	public long TimestampBase;

	public uint Tag { get; set; }

	public int TimeDelta { get; set; }

	public string Message { get; set; }

	public LogCategory Category { get; set; }

	public string UnrecognizedCategory { get; set; }

	public uint Metadata { get; set; }

	public override string ToString()
	{
		string arg = ConvertMillisecondsToTimestamp(checked(TimestampBase + TimeDelta));
		string arg2 = (string.IsNullOrEmpty(UnrecognizedCategory) ? "" : (" | " + UnrecognizedCategory.Replace('[', '(').Replace(']', ')')));
		return $"[{arg}{arg2}] {Message}";
	}

	public static string ConvertMillisecondsToTimestamp(long milliseconds)
	{
		DateTime dateTime = DateUtil.FromJavaScriptUTCTime(milliseconds);
		return string.Format("{0}.{1:000}Z", dateTime.ToString("s"), dateTime.Millisecond);
	}

	public void Deserialize(WireDeserializer deserializer)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		foreach (string key in deserializer.GetKeys())
		{
			switch (key)
			{
			case "G":
				Tag = deserializer.GetUInt();
				break;
			case "T":
				TimeDelta = deserializer.GetInt();
				break;
			case "M":
				Message = deserializer.GetString();
				break;
			case "C":
			{
				string text = deserializer.GetString();
				if (!TryParseCategory(text, out var category))
				{
					UnrecognizedCategory = text;
				}
				Category = category;
				break;
			}
			case "D":
				Metadata = deserializer.GetUInt();
				break;
			default:
				throw new InvalidSerializationException(string.Format(CultureInfo.InvariantCulture, "Invalid key '{0}' for BrowserUlsLogRecord", new object[1] { key }));
			}
		}
		LogType = Metadata / 1000;
		Level = GetLevel(checked(Metadata - LogType * 1000));
	}

	internal static Log.Level GetLevel(uint serializedLevel)
	{
		return (BrowserUlsTraceLevel)checked((int)serializedLevel) switch
		{
			BrowserUlsTraceLevel.Error => Log.Level.Error, 
			BrowserUlsTraceLevel.Warning => Log.Level.Warning, 
			BrowserUlsTraceLevel.Info => Log.Level.Info, 
			BrowserUlsTraceLevel.Verbose => Log.Level.Verbose, 
			BrowserUlsTraceLevel.Spam => Log.Level.Spam, 
			_ => throw new InvalidSerializationException("Invalid trace level for BrowserULSLogRecord"), 
		};
	}

	internal static bool TryParseCategory(string serializedCategory, out LogCategory category)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected I4, but got Unknown
		if (int.TryParse(serializedCategory, out var result) && BrowserUlsCategory.IsValidBrowserCategory(result))
		{
			category = (LogCategory)(int)BrowserUlsCategory.MapToLogCategory(result);
			return true;
		}
		category = (LogCategory)370;
		return false;
	}
}
