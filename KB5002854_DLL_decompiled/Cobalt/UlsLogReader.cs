using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Text.RegularExpressions;
using Cobalt.Base.IO;

namespace Cobalt;

public static class UlsLogReader
{
	private static readonly Dictionary<string, ComponentId> TagToValue;

	private static readonly Regex OutputRegex;

	private static readonly Regex KeyValuePairsRegex;

	public static bool IsUlsFile(Bytes data)
	{
		if (!TextUtils.IsText(data, 4096, out var encoding))
		{
			return false;
		}
		return IsUlsFile(new StreamReader(new StreamFromBytes(data), encoding));
	}

	public static bool IsUlsFile(string data)
	{
		return IsUlsFile(new StringReader(data));
	}

	public static bool IsUlsFile(TextReader reader)
	{
		string text = reader.ReadLine();
		if (text == null)
		{
			return false;
		}
		string[] array = text.Split(new char[1] { '\t' }, StringSplitOptions.None);
		if (array.Length < 8)
		{
			return false;
		}
		return true;
	}

	public static IEnumerable<LogRecord> GetLogEntries(Bytes data)
	{
		StreamReader streamReader = new StreamReader(new StreamFromBytes(data));
		return GetLogEntries(streamReader.ReadToEnd());
	}

	public static IEnumerable<LogRecord> GetLogEntries(string text)
	{
		using StringReader reader = new StringReader(text);
		while (true)
		{
			string text2;
			string line = (text2 = reader.ReadLine());
			if (text2 == null)
			{
				break;
			}
			string[] columns = line.Split(new char[1] { '\t' }, StringSplitOptions.None);
			if (columns.Length < 7)
			{
				continue;
			}
			string category = columns[4];
			string levelString = columns[6];
			string outputString = columns[7];
			if (!category.Equals("Cobalt", StringComparison.InvariantCulture))
			{
				continue;
			}
			Log.Level level = levelString switch
			{
				"Monitorable" => Log.Level.Warning, 
				"Verbose" => Log.Level.Verbose, 
				"VerboseEx" => Log.Level.VerboseEx, 
				_ => Log.Level.Max, 
			};
			Match match = OutputRegex.Match(outputString);
			if (!match.Success)
			{
				continue;
			}
			match.Groups[1].ToString();
			string scopeChar = match.Groups[2].ToString();
			string tagString = match.Groups[3].ToString();
			string keyValuePairs = match.Groups[4].ToString();
			string message = match.Groups[5].ToString();
			if (!TagToValue.TryGetValue(tagString, out var tag))
			{
				tag = ComponentId.Unknown;
			}
			Dictionary<string, string> keyValues = new Dictionary<string, string>();
			foreach (Match item in KeyValuePairsRegex.Matches(keyValuePairs))
			{
				string key = item.Groups[1].ToString();
				string value = item.Groups[2].ToString();
				keyValues[key] = value;
			}
			LogParams logParams = new LogParams(tag, level);
			if (scopeChar == ">")
			{
				yield return new LogScopeBeginRecord
				{
					LogParams = logParams,
					Label = message
				};
			}
			else if (scopeChar == "<")
			{
				Builder<string, PropertyValue> propertiesBuilder = ImmutableDictionary.CreateBuilder<string, PropertyValue>();
				if (keyValues.TryGetValue("msec", out var msecDurationString) && ulong.TryParse(msecDurationString, out var result))
				{
					propertiesBuilder.Add("msec", (PropertyValue)new UInt64PropertyValue(result));
				}
				yield return new LogScopeEndRecord
				{
					LogParams = logParams,
					Properties = propertiesBuilder.ToImmutable()
				};
			}
			else
			{
				yield return new LogMessageRecord
				{
					LogParams = logParams,
					Message = message
				};
			}
		}
	}

	static UlsLogReader()
	{
		OutputRegex = new Regex("^\\|(\\s*)([<>])?(?:\\[(?:(\\w+):?)??(\\s*[a-z0-9]+\\s*=\\s*\"?[a-z0-9]+\"?)*\\])*(.*)$");
		KeyValuePairsRegex = new Regex("(?<!\\S)([a-z0-9]+)=(\"?[a-z0-9]+\"?)(?!\\S)");
		string[] names = Enum.GetNames(typeof(ComponentId));
		Array values = Enum.GetValues(typeof(ComponentId));
		TagToValue = new Dictionary<string, ComponentId>(names.Length);
		for (int i = 0; i < names.Length; i = checked(i + 1))
		{
			TagToValue.Add(names[i], (ComponentId)values.GetValue(i));
		}
	}
}
