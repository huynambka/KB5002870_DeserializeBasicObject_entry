using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public class IniTextSettingReader : ITextSettingReader
{
	private const LogCategory LogCategory = (LogCategory)389;

	private static readonly Regex DataLinePrefixRegex = new Regex("^(.*?)=\\((.*?)\\)");

	private static Dictionary<string, Type> _typeLookup;

	private readonly FileInfo _fileInfo;

	public DateTime EffectiveConfigurationTime
	{
		get
		{
			if (_fileInfo.Exists)
			{
				return _fileInfo.LastWriteTimeUtc;
			}
			return DateTime.MinValue;
		}
	}

	public IniTextSettingReader(string filename, bool mustExist)
	{
		_fileInfo = new FileInfo(filename);
		if (mustExist && !_fileInfo.Exists)
		{
			throw new FileNotFoundException(filename);
		}
	}

	public IEnumerable<TextSetting> ReadSettings()
	{
		if (!_fileInfo.Exists)
		{
			return Enumerable.Empty<TextSetting>();
		}
		for (int i = 0; i < 3; i = checked(i + 1))
		{
			try
			{
				using FileStream stream = new FileStream(_fileInfo.FullName, FileMode.Open, FileAccess.Read, FileShare.Read);
				using StreamReader reader = new StreamReader(stream);
				return ReadSettings(reader);
			}
			catch (IOException ex)
			{
				Log.TraceTag(4323523u, (LogCategory)389, Log.Level.Info, "Exception reading file {0}: {1}", _fileInfo.FullName, ex);
				if (i == 2)
				{
					Log.TraceTag(4323524u, (LogCategory)389, Log.Level.Warning, "Attempts to read {0} have failed {1} times, giving up", _fileInfo.FullName, 3);
					throw;
				}
			}
			Thread.Sleep(1000);
		}
		throw new InvalidOperationException("IniTextSettingReader.ReadSettings neither returned nor threw in the retry loop");
	}

	private static IEnumerable<TextSetting> ReadSettings(TextReader reader)
	{
		List<TextSetting> list = new List<TextSetting>();
		string text;
		while ((text = reader.ReadLine()) != null)
		{
			text = text.Trim();
			if ((text.Length > 0 && text[0] == ';') || string.IsNullOrEmpty(text))
			{
				continue;
			}
			Match match = DataLinePrefixRegex.Match(text);
			if (match != null && match != Match.Empty)
			{
				string value = match.Groups[1].Value;
				string value2 = match.Groups[2].Value;
				string text2 = text.Substring(match.Length);
				Type typeFromName = GetTypeFromName(value2);
				if (typeFromName == null)
				{
					Log.TraceTag(4323525u, (LogCategory)389, Log.Level.Warning, "Read setting [{0}] with unknown data type [{1}] and value [{2}]", value, value2, text2);
				}
				else
				{
					list.Add(new TextSetting(value, text2, typeFromName));
				}
			}
		}
		return list;
	}

	internal static Type GetTypeFromName(string settingType)
	{
		if (_typeLookup == null)
		{
			_typeLookup = new Type[16]
			{
				typeof(string),
				typeof(int),
				typeof(bool),
				typeof(uint),
				typeof(long),
				typeof(ulong),
				typeof(short),
				typeof(ushort),
				typeof(byte),
				typeof(sbyte),
				typeof(float),
				typeof(double),
				typeof(decimal),
				typeof(List<string>),
				typeof(Dictionary<string, string>),
				typeof(TimeSpan)
			}.ToDictionary((Type t) => t.ToString(), StringComparer.OrdinalIgnoreCase);
		}
		if (!_typeLookup.TryGetValue(settingType, out var value))
		{
			return null;
		}
		return value;
	}
}
