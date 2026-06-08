using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Diagnostics;

internal class ULSLogFileProcessor
{
	public struct Configuration
	{
		public string File;

		public string Directory;

		public string[] ContextKey;

		public bool AssembleMessages;

		public FilterDefinition Filter;

		public bool ForwardScan;
	}

	private struct CachedFileTime
	{
		public DateTime Start;

		public DateTime End;

		public DateTime LastWriteTimeUtc;
	}

	public enum TraceLevel
	{
		Unassigned = 0,
		Critical = 1,
		Exception = 4,
		Error = 4,
		Assert = 6,
		Warning = 8,
		Unexpected = 10,
		Monitorable = 15,
		Information = 18,
		Info = 18,
		High = 20,
		Medium = 50,
		Debug = 50,
		Verbose = 100,
		VerboseEx = 200
	}

	protected class FileTimeComparer : IComparer<FileInfo>
	{
		public int Compare(FileInfo f1, FileInfo f2)
		{
			DateTime lastWriteTime;
			try
			{
				lastWriteTime = f1.LastWriteTime;
			}
			catch (IOException)
			{
				return -1;
			}
			DateTime lastWriteTime2;
			try
			{
				lastWriteTime2 = f2.LastWriteTime;
			}
			catch (IOException)
			{
				return 1;
			}
			if (lastWriteTime != lastWriteTime2)
			{
				if (!(lastWriteTime < lastWriteTime2))
				{
					return 1;
				}
				return -1;
			}
			return string.Compare(f1.Name, f2.Name, StringComparison.OrdinalIgnoreCase);
		}
	}

	public class TraceReader : StreamReader
	{
		public const int MAX_ASSEMBLE_GAP = 100;

		public readonly string Header;

		public readonly long FileStartPosition;

		public readonly bool AssembleMessages;

		protected byte[] buffer;

		protected long bufstart;

		protected int bufsize;

		protected long position;

		protected int crlfLength;

		public TraceReader(string fileName, bool assembleMessages)
			: this(fileName, assembleMessages, new byte[262144])
		{
		}

		public TraceReader(string fileName, bool assembleMessages, byte[] readBuffer)
			: base(new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite), detectEncodingFromByteOrderMarks: true)
		{
			if (readBuffer == null)
			{
				throw new ArgumentNullException("readBuffer");
			}
			Array.Clear(readBuffer, 0, readBuffer.Length);
			buffer = readBuffer;
			Header = ReadLine();
			crlfLength = CurrentEncoding.GetByteCount("\r\n");
			if (Header != null && Header.StartsWith("Time", StringComparison.OrdinalIgnoreCase))
			{
				FileStartPosition = CurrentEncoding.GetPreamble().Length + CurrentEncoding.GetByteCount(Header) + crlfLength;
			}
			AssembleMessages = assembleMessages;
			position = FileStartPosition;
		}

		public virtual string[] ReadTraceLine()
		{
			if (position >= BaseStream.Length)
			{
				return null;
			}
			return ReadTraceLineIntoColumns();
		}

		protected string[] ReadBufferLine()
		{
			int bufferPosition = GetBufferPosition();
			using MemoryStream memoryStream = new MemoryStream(buffer, bufferPosition, bufsize - bufferPosition);
			using StreamReader streamReader = new StreamReader(memoryStream, CurrentEncoding);
			string text = streamReader.ReadLine();
			if (text != null)
			{
				position += CurrentEncoding.GetByteCount(text) + crlfLength;
				string[] array = text.Split('\t');
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = array[i].Trim();
				}
				return array;
			}
			return null;
		}

		protected string[] ReadTraceLineIntoColumns()
		{
			string[] array = ReadBufferLine();
			if (!AssembleMessages || array == null || (long)array.Length < 9L || !array[7].EndsWith("...", StringComparison.Ordinal) || array[0].EndsWith("*", StringComparison.Ordinal) || array[7].Length < 96003)
			{
				return array;
			}
			long num = position;
			uint num2 = ParseThreadId(array[2]);
			int num3 = 100;
			while (array[7].EndsWith("...", StringComparison.Ordinal))
			{
				string[] array2 = ReadBufferLine();
				if (array2 == null || (long)array2.Length < 9L)
				{
					break;
				}
				if (ParseThreadId(array2[2]) != num2)
				{
					if (num3-- <= 0)
					{
						break;
					}
					continue;
				}
				if (!array2[0].EndsWith("*", StringComparison.Ordinal) || !array2[7].StartsWith("...", StringComparison.Ordinal))
				{
					break;
				}
				array[7] = array[7].Substring(0, array[7].Length - 3) + array2[7].Substring(3);
				if (array2[7].Length < 96003)
				{
					break;
				}
			}
			position = num;
			return array;
		}

		public void Reposition(DateTime targetDT)
		{
			long fileStartPosition = FileStartPosition;
			long length = BaseStream.Length;
			position = (fileStartPosition + length) / 2;
			long num = 0L;
			while (length - fileStartPosition > 2)
			{
				if (position % 2 == 1)
				{
					position--;
				}
				FindStartOfLine();
				if (num == position)
				{
					break;
				}
				num = position;
				string[] array;
				while ((array = ReadBufferLine()) != null && (long)array.Length < 9L)
				{
				}
				if (array == null || !TryParseTime(array[0], out var dt))
				{
					break;
				}
				if (dt < targetDT)
				{
					fileStartPosition = position;
				}
				else
				{
					length = position;
				}
				position = (fileStartPosition + length) / 2;
			}
		}

		protected int GetBufferPosition()
		{
			long num = position - bufstart;
			if (bufsize == 0 || (num < 4096 && bufstart > FileStartPosition) || (num >= bufsize - 4096 && bufsize == buffer.Length))
			{
				bufstart = position - buffer.Length / 2;
				if (bufstart < FileStartPosition)
				{
					bufstart = FileStartPosition;
				}
				BaseStream.Seek(bufstart, SeekOrigin.Begin);
				bufsize = BaseStream.Read(buffer, 0, buffer.Length);
				num = position - bufstart;
			}
			return (int)num;
		}

		protected void FindStartOfLine()
		{
			long num;
			long num2;
			if (CurrentEncoding == Encoding.UTF8)
			{
				num = GetBufferPosition();
				num2 = num;
				while (num2 > 0 && buffer[num2] != 10)
				{
					num2--;
				}
				num2++;
			}
			else
			{
				num2 = GetBufferPosition();
				num = num2;
				int num3;
				do
				{
					num2 -= 2;
					if (num2 < 0)
					{
						break;
					}
					num3 = buffer[num2] + (buffer[num2 + 1] << 8);
				}
				while (num3 != 10);
				num2 += 2;
			}
			position -= num - num2;
		}
	}

	protected class ReverseTraceReader : TraceReader
	{
		public ReverseTraceReader(string fileName, bool assembleMessages)
			: this(fileName, assembleMessages, new byte[262144])
		{
		}

		public ReverseTraceReader(string fileName, bool assembleMessages, byte[] readBuffer)
			: base(fileName, assembleMessages, readBuffer)
		{
			position = base.BaseStream.Length;
		}

		public override string[] ReadTraceLine()
		{
			if (position <= FileStartPosition)
			{
				return null;
			}
			position -= 2L;
			FindStartOfLine();
			long num = position;
			string[] result = ReadTraceLineIntoColumns();
			position = num;
			return result;
		}
	}

	private static class NativeMethods
	{
		[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
		public static extern void GetTraceDirectory(StringBuilder sbPath, int cchPath);
	}

	[Guid("BABA40EA-09BC-4189-9573-2C8EC2CF615C")]
	public class FilterDefinition : SPAutoSerializingObject
	{
		[Persisted]
		public DateTime StartTime = DateTime.MinValue;

		[Persisted]
		public DateTime EndTime = DateTime.MaxValue;

		[Persisted]
		public string[] Process;

		[Persisted]
		public uint[] ThreadID;

		[Persisted]
		public string[] Area;

		[Persisted]
		public string[] Category;

		[Persisted]
		public string[] EventID;

		[Persisted]
		public string[] EventIDExcluded;

		[Persisted]
		public string[] EventIDIncluded;

		[Persisted]
		public TraceLevel Level = TraceLevel.Verbose;

		[Persisted]
		public string[] Message;

		[Persisted]
		public Guid[] Correlation;

		public KeyValuePair<string, string>[] Context;

		[Persisted]
		public string[] ContextKey;

		[Persisted]
		public string[] ContextValue;

		[Persisted]
		public bool ExcludeNestedCorrelation;

		private bool Initialized;

		public bool IsEmpty;

		private readonly HashSet<Guid> MatchedGuids = new HashSet<Guid>();

		private static string PreprocessPattern(string pattern)
		{
			return "^" + Regex.Escape(pattern).Replace("\\*", ".*").Replace("\\?", ".") + "$";
		}

		private static void PreprocessPatterns(string[] patterns)
		{
			if (patterns != null)
			{
				for (int i = 0; i < patterns.Length; i++)
				{
					patterns[i] = PreprocessPattern(patterns[i]);
				}
			}
		}

		private static void PreprocessPatterns(KeyValuePair<string, string>[] patterns)
		{
			if (patterns != null)
			{
				for (int i = 0; i < patterns.Length; i++)
				{
					ref KeyValuePair<string, string> reference = ref patterns[i];
					reference = new KeyValuePair<string, string>(PreprocessPattern(patterns[i].Key), PreprocessPattern(patterns[i].Value));
				}
			}
		}

		private void Initialize()
		{
			Initialized = true;
			if (ContextKey != null && ContextValue != null && ContextKey.Length == ContextValue.Length)
			{
				Context = new KeyValuePair<string, string>[ContextKey.Length];
				for (int i = 0; i < Context.Length; i++)
				{
					ref KeyValuePair<string, string> reference = ref Context[i];
					reference = new KeyValuePair<string, string>(ContextKey[i], ContextValue[i]);
				}
			}
			if (Process == null && ThreadID == null && Area == null && Category == null && EventID == null && Message == null && Level == TraceLevel.Verbose && Correlation == null && Context == null)
			{
				IsEmpty = true;
				return;
			}
			PreprocessPatterns(Process);
			PreprocessPatterns(Area);
			PreprocessPatterns(Category);
			PreprocessPatterns(EventID);
			PreprocessPatterns(EventIDExcluded);
			PreprocessPatterns(EventIDIncluded);
			PreprocessPatterns(Message);
			PreprocessPatterns(Context);
		}

		public bool IsMatch(string[] columns, Guid correlation, CorrelationData correlationData)
		{
			if (!Initialized)
			{
				Initialize();
			}
			if (IsEmpty)
			{
				return true;
			}
			if (MatchSingle(columns, correlation, correlationData))
			{
				return true;
			}
			if (ExcludeNestedCorrelation || correlation == Guid.Empty || (Correlation == null && Context == null))
			{
				return false;
			}
			if (correlationData.Tree.ContainsKey(correlation))
			{
				foreach (Guid item in correlationData.Tree[correlation])
				{
					if (MatchedGuids.Contains(item))
					{
						MatchedGuids.Add(correlation);
						return true;
					}
				}
			}
			return false;
		}

		private bool MatchSingle(string[] columns, Guid correlation, CorrelationData correlationData)
		{
			if ((long)columns.Length != 9)
			{
				return false;
			}
			string value = columns[5];
			if (EventIDExcluded != null && EventIDExcluded.Length > 0 && IsColumnMatch(value, EventIDExcluded))
			{
				return false;
			}
			if (EventIDIncluded != null && EventIDIncluded.Length > 0 && IsColumnMatch(value, EventIDIncluded))
			{
				MatchedGuids.Add(correlation);
				return true;
			}
			if (!IsColumnMatch(columns[1], Process))
			{
				return false;
			}
			if (!IsColumnMatch(ParseThreadId(columns[2]), ThreadID))
			{
				return false;
			}
			if (!IsColumnMatch(columns[3], Area))
			{
				return false;
			}
			if (!IsColumnMatch(columns[4], Category))
			{
				return false;
			}
			if (!IsColumnMatch(value, EventID))
			{
				return false;
			}
			TraceLevel traceLevel = ParseLevel(columns[6]);
			if (traceLevel > Level)
			{
				return false;
			}
			if (!IsColumnMatch(columns[7], Message))
			{
				return false;
			}
			if (!IsColumnMatch(correlation, Correlation))
			{
				return false;
			}
			if (Context != null)
			{
				Dictionary<string, string> correlationData2 = correlationData.GetCorrelationData(correlation, null);
				if (!IsColumnMatch(correlationData2, Context))
				{
					return false;
				}
			}
			MatchedGuids.Add(correlation);
			return true;
		}

		private static bool IsColumnMatch<T>(T value, ICollection<T> patterns)
		{
			if (patterns == null || patterns.Count == 0)
			{
				return true;
			}
			foreach (T pattern in patterns)
			{
				if (value.Equals(pattern))
				{
					return true;
				}
			}
			return false;
		}

		private static bool IsColumnMatch(IEnumerable<KeyValuePair<string, string>> value, ICollection<KeyValuePair<string, string>> patterns)
		{
			if (patterns == null || patterns.Count == 0)
			{
				return true;
			}
			if (value == null)
			{
				return false;
			}
			foreach (KeyValuePair<string, string> item in value)
			{
				foreach (KeyValuePair<string, string> pattern in patterns)
				{
					if (IsStringMatch(item.Key, pattern.Key) && IsStringMatch(item.Value, pattern.Value))
					{
						return true;
					}
				}
			}
			return false;
		}

		private static bool IsColumnMatch(string value, ICollection<string> patterns)
		{
			if (patterns == null || patterns.Count == 0)
			{
				return true;
			}
			foreach (string pattern in patterns)
			{
				if (IsStringMatch(value, pattern))
				{
					return true;
				}
			}
			return false;
		}

		private static bool IsStringMatch(string value, string pattern)
		{
			if (pattern[0] != '!')
			{
				return Regex.IsMatch(value, pattern, RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.CultureInvariant);
			}
			return !Regex.IsMatch(value, pattern.Substring(1), RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.CultureInvariant);
		}
	}

	public class CorrelationData
	{
		private const int MAX_CORRELATION_NESTINGLEVEL = 32;

		private int m_depth;

		protected internal readonly Dictionary<string, Dictionary<Guid, string>> Data = new Dictionary<string, Dictionary<Guid, string>>(StringComparer.OrdinalIgnoreCase);

		protected internal readonly Dictionary<Guid, List<Guid>> Tree = new Dictionary<Guid, List<Guid>>();

		public void ParseTree(Guid guid, string message)
		{
			if (!Tree.ContainsKey(guid))
			{
				Tree.Add(guid, new List<Guid>());
			}
			if (!string.IsNullOrEmpty(message) && message.IndexOf("Transfer", StringComparison.OrdinalIgnoreCase) > 0)
			{
				Guid guid2 = new Guid(message.Substring(message.Length - 36));
				if (!Tree.ContainsKey(guid2))
				{
					Tree.Add(guid2, new List<Guid>());
				}
				if (!Tree[guid].Contains(guid2))
				{
					Tree[guid].Add(guid2);
				}
			}
		}

		public void ParseCorrelationData(Guid guid, string s)
		{
			if (guid == Guid.Empty)
			{
				return;
			}
			string[] array = s.Split(new char[1] { '=' }, 2);
			if (array.Length == 2)
			{
				string key = array[0];
				string value = array[1];
				if (!Data.ContainsKey(key))
				{
					Data.Add(key, new Dictionary<Guid, string>());
				}
				if (Data[key].ContainsKey(guid))
				{
					Data[key][guid] = value;
				}
				else
				{
					Data[key].Add(guid, value);
				}
			}
		}

		public Dictionary<string, string> GetCorrelationData(Guid guid, string[] contextKey)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			try
			{
				m_depth++;
				if (guid == Guid.Empty || Data.Count == 0 || m_depth > 32)
				{
					return dictionary;
				}
				if (contextKey != null)
				{
					foreach (string key in contextKey)
					{
						if (Data.ContainsKey(key) && Data[key].TryGetValue(guid, out var value))
						{
							dictionary.Add(key, value);
						}
					}
				}
				else
				{
					foreach (string key2 in Data.Keys)
					{
						if (Data[key2].TryGetValue(guid, out var value2))
						{
							dictionary.Add(key2, value2);
						}
					}
				}
				if (Tree.TryGetValue(guid, out var value3))
				{
					foreach (Guid item in value3)
					{
						foreach (KeyValuePair<string, string> correlationDatum in GetCorrelationData(item, contextKey))
						{
							if (!dictionary.ContainsKey(correlationDatum.Key))
							{
								dictionary.Add(correlationDatum.Key, correlationDatum.Value);
							}
						}
					}
				}
			}
			finally
			{
				m_depth--;
			}
			return dictionary;
		}

		public Dictionary<Guid, List<Guid>> GetCorrelationTree()
		{
			Dictionary<Guid, List<Guid>> dictionary = new Dictionary<Guid, List<Guid>>(Tree.Count);
			foreach (KeyValuePair<Guid, List<Guid>> item in Tree)
			{
				dictionary.Add(item.Key, null);
			}
			foreach (KeyValuePair<Guid, List<Guid>> item2 in Tree)
			{
				foreach (Guid item3 in item2.Value)
				{
					if (dictionary[item3] == null)
					{
						dictionary[item3] = new List<Guid>();
					}
					if (!dictionary[item3].Contains(item2.Key))
					{
						dictionary[item3].Add(item2.Key);
					}
				}
			}
			return dictionary;
		}
	}

	protected const uint colTimestamp = 0u;

	protected const uint colProcess = 1u;

	protected const uint colThreadID = 2u;

	protected const uint colArea = 3u;

	protected const uint colCategory = 4u;

	protected const uint colEventID = 5u;

	protected const uint colLevel = 6u;

	protected const uint colMessage = 7u;

	protected const uint colCorrelation = 8u;

	protected const uint colCount = 9u;

	protected const int MAX_MESSAGE_LENGTH = 96000;

	protected Configuration Config;

	protected bool gatherCorrelation;

	protected readonly CorrelationData m_CorrelationData = new CorrelationData();

	private static ConcurrentDictionary<string, CachedFileTime> s_CachedFileTime = new ConcurrentDictionary<string, CachedFileTime>();

	internal List<string> m_CacheFiles = new List<string>();

	private string[] IgnoredFilePrefixes = new string[4] { "Upgrade", "pscdiag", "SiteUpgrade", "Powershell" };

	public static string GetTraceDirectory()
	{
		StringBuilder stringBuilder = new StringBuilder(260);
		ULS.Initialize();
		NativeMethods.GetTraceDirectory(stringBuilder, stringBuilder.Capacity + 1);
		return stringBuilder.ToString();
	}

	protected static DateTime ParseTime(string s)
	{
		if (s.EndsWith("*", StringComparison.Ordinal))
		{
			s = s.Substring(0, s.Length - 1);
		}
		return DateTime.Parse(s, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal);
	}

	protected static bool TryParseTime(string s, out DateTime dt)
	{
		try
		{
			dt = ParseTime(s);
			return true;
		}
		catch (FormatException)
		{
			dt = DateTime.MinValue;
			return false;
		}
	}

	protected static uint ParseThreadId(string s)
	{
		if (!s.ToUpperInvariant().StartsWith("0X", StringComparison.Ordinal))
		{
			return uint.Parse(s, NumberStyles.None, NumberFormatInfo.InvariantInfo);
		}
		return uint.Parse(s.Substring(2), NumberStyles.HexNumber, NumberFormatInfo.InvariantInfo);
	}

	public static TraceLevel ParseLevel(string level)
	{
		try
		{
			return (TraceLevel)Enum.Parse(typeof(TraceLevel), level, ignoreCase: true);
		}
		catch (ArgumentException)
		{
			return TraceLevel.Unassigned;
		}
	}

	public IEnumerable<string> GetFiles(bool allFiles)
	{
		if (!string.IsNullOrEmpty(Config.File))
		{
			yield return Config.File;
			yield break;
		}
		string[] names = Directory.GetFiles(Config.Directory, "*-??????*-????*.log");
		FileInfo[] files = new FileInfo[names.Length];
		for (int i = 0; i < names.Length; i++)
		{
			files[i] = new FileInfo(names[i]);
		}
		Array.Sort(files, new FileTimeComparer());
		for (int j = 0; j < files.Length; j++)
		{
			yield return files[j].FullName;
		}
	}

	public IEnumerable<string> GetFiles(DateTime start, DateTime end)
	{
		List<FileInfo> files = new List<FileInfo>();
		ExamineFileTimesQuick(ref start, ref end, files);
		files.Sort(new FileTimeComparer());
		foreach (FileInfo fi in files)
		{
			yield return fi.FullName;
		}
	}

	public IEnumerable<LogFileEntry> GetRecords()
	{
		if (Config.ContextKey != null)
		{
			bool assembleMessages = Config.AssembleMessages;
			Config.AssembleMessages = false;
			gatherCorrelation = true;
			foreach (string file2 in GetFiles(allFiles: false))
			{
				foreach (LogFileEntry item in ProcessFile(file2))
				{
					_ = item;
				}
			}
			gatherCorrelation = false;
			Config.AssembleMessages = assembleMessages;
		}
		IEnumerable<string> files = ((Config.Filter == null || !(Config.Filter.StartTime != DateTime.MinValue)) ? GetFiles(allFiles: false) : GetFiles(Config.Filter.StartTime, Config.Filter.EndTime));
		foreach (string file in files)
		{
			foreach (LogFileEntry item2 in ProcessFile(file))
			{
				yield return item2;
			}
		}
	}

	private void ExamineFileTimesQuick(ref DateTime start, ref DateTime end, List<FileInfo> relevantFiles)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(Config.Directory);
		FileInfo[] files = directoryInfo.GetFiles("*-??????*-????*.log");
		SortedList<string, FileInfo> sortedList = new SortedList<string, FileInfo>();
		FileInfo[] array = files;
		foreach (FileInfo fileInfo in array)
		{
			bool flag = false;
			string[] ignoredFilePrefixes = IgnoredFilePrefixes;
			foreach (string value in ignoredFilePrefixes)
			{
				if (fileInfo.Name.StartsWith(value, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				sortedList.Add(fileInfo.Name, fileInfo);
			}
		}
		int num = FindIndex(sortedList.Values, start, 0);
		int num2 = FindIndex(sortedList.Values, end, num);
		for (int k = num; k <= num2 && k < sortedList.Values.Count; k++)
		{
			relevantFiles.Add(sortedList.Values[k]);
		}
	}

	private int FindIndex(IList<FileInfo> files, DateTime desiredValue, int startIdx)
	{
		if (files.Count == 0)
		{
			return 0;
		}
		int num = files.Count - 1;
		byte[] buffer = new byte[4096];
		do
		{
			int num2 = startIdx + (num - startIdx) / 2;
			FileInfo fi = files[num2];
			if (!ExamineFileTime(fi, buffer, out var startOfFile, out var endOfFile))
			{
				startIdx++;
				continue;
			}
			if (startOfFile < desiredValue && endOfFile > desiredValue)
			{
				return num2;
			}
			if (startOfFile < desiredValue)
			{
				startIdx = ((startIdx == num2) ? (startIdx + 1) : num2);
			}
			else if (endOfFile > desiredValue)
			{
				num = num2;
			}
		}
		while (startIdx < num);
		return num;
	}

	private bool ExamineFileTime(FileInfo fi, byte[] buffer, out DateTime startOfFile, out DateTime endOfFile)
	{
		startOfFile = DateTime.MinValue;
		endOfFile = DateTime.MinValue;
		CachedFileTime value;
		bool flag = s_CachedFileTime.TryGetValue(fi.FullName, out value);
		if (flag && value.LastWriteTimeUtc == fi.LastWriteTimeUtc)
		{
			startOfFile = value.Start;
			endOfFile = value.End;
		}
		else
		{
			if (!flag)
			{
				using (TraceReader traceReader = new TraceReader(fi.FullName, assembleMessages: false, buffer))
				{
					string[] array = traceReader.ReadTraceLine();
					if (array != null && (long)array.Length >= 9L)
					{
						traceReader.ReadLine();
						if (!TryParseTime(array[0], out startOfFile))
						{
							startOfFile = DateTime.MinValue;
						}
					}
				}
				value.Start = startOfFile;
			}
			using (TraceReader traceReader2 = new ReverseTraceReader(fi.FullName, assembleMessages: false, buffer))
			{
				string[] array2 = traceReader2.ReadTraceLine();
				if (array2 != null && (long)array2.Length >= 9L)
				{
					traceReader2.ReadLine();
					if (!TryParseTime(array2[0], out endOfFile))
					{
						endOfFile = DateTime.MinValue;
					}
				}
			}
			value.End = endOfFile;
			value.LastWriteTimeUtc = fi.LastWriteTimeUtc;
			s_CachedFileTime[fi.FullName] = value;
		}
		if (startOfFile == DateTime.MinValue || endOfFile == DateTime.MinValue)
		{
			return false;
		}
		return true;
	}

	public IEnumerable<LogFileEntry> ProcessFile(string fileName)
	{
		_ = string.Empty;
		if (fileName.StartsWith("\\\\"))
		{
			Path.GetPathRoot(fileName);
		}
		bool fileAdded = false;
		using TraceReader file = new TraceReader(fileName, Config.AssembleMessages);
		string[] columns = file.ReadTraceLine();
		if (string.IsNullOrEmpty(Config.File) && (columns == null || (long)columns.Length < 9L || !TryParseTime(columns[0], out var dt)))
		{
			yield break;
		}
		Reposition(file);
		string[] array;
		do
		{
			if ((long)columns.Length >= 9L && (!Config.AssembleMessages || !columns[0].EndsWith("*", StringComparison.Ordinal)) && TryParseTime(columns[0], out dt))
			{
				if (dt < Config.Filter.StartTime)
				{
					if (!Config.ForwardScan)
					{
						break;
					}
				}
				else if (dt > Config.Filter.EndTime)
				{
					if (Config.ForwardScan)
					{
						break;
					}
				}
				else
				{
					LogFileEntry r = ProcessLine(columns, dt);
					if (r != null)
					{
						if (!fileAdded)
						{
							fileAdded = true;
							m_CacheFiles.Add(fileName);
						}
						yield return r;
					}
				}
			}
			columns = (array = file.ReadTraceLine());
		}
		while (array != null);
	}

	private void Reposition(TraceReader file)
	{
		for (int i = 0; i < 5; i++)
		{
			try
			{
				file.Reposition(Config.Filter.StartTime);
				break;
			}
			catch
			{
				Thread.Sleep(100);
			}
		}
	}

	protected LogFileEntry ProcessLine(string[] columns, DateTime dt)
	{
		Guid guid = Guid.Empty;
		try
		{
			if (!string.IsNullOrEmpty(columns[8]))
			{
				guid = new Guid(columns[8]);
			}
		}
		catch (FormatException)
		{
		}
		if (gatherCorrelation)
		{
			if (guid != Guid.Empty)
			{
				if (columns[4].EndsWith("Correlation Data", StringComparison.OrdinalIgnoreCase))
				{
					if (columns[7].Contains("="))
					{
						m_CorrelationData.ParseCorrelationData(guid, columns[7]);
					}
					m_CorrelationData.ParseTree(guid, columns[7]);
				}
				else
				{
					m_CorrelationData.ParseTree(guid, null);
				}
			}
			return null;
		}
		if (!Config.Filter.IsMatch(columns, guid, m_CorrelationData))
		{
			return null;
		}
		LogFileEntry logFileEntry = new LogFileEntry();
		logFileEntry.Timestamp = dt;
		logFileEntry.Continuation = columns[0].EndsWith("*", StringComparison.Ordinal);
		logFileEntry.Process = columns[1];
		logFileEntry.ThreadID = ParseThreadId(columns[2]);
		logFileEntry.Area = columns[3];
		logFileEntry.Category = columns[4];
		logFileEntry.EventID = columns[5];
		logFileEntry.Level = columns[6];
		logFileEntry.Message = columns[7];
		logFileEntry.Correlation = guid;
		logFileEntry.Context = m_CorrelationData.GetCorrelationData(guid, Config.ContextKey);
		return logFileEntry;
	}

	public ULSLogFileProcessor(Configuration config)
	{
		Config = config;
		if (Config.Filter.ContextKey != null && Config.Filter.ContextValue != null)
		{
			Config.ContextKey = new string[0];
		}
	}
}
