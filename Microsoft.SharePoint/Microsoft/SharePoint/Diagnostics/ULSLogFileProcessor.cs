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

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002C1D RID: 11293
	internal class ULSLogFileProcessor
	{
		// Token: 0x0601B3F2 RID: 111602 RVA: 0x0095C524 File Offset: 0x0095A724
		public static string GetTraceDirectory()
		{
			StringBuilder stringBuilder = new StringBuilder(260);
			ULS.Initialize();
			ULSLogFileProcessor.NativeMethods.GetTraceDirectory(stringBuilder, stringBuilder.Capacity + 1);
			return stringBuilder.ToString();
		}

		// Token: 0x0601B3F3 RID: 111603 RVA: 0x0095C555 File Offset: 0x0095A755
		protected static DateTime ParseTime(string s)
		{
			if (s.EndsWith("*", StringComparison.Ordinal))
			{
				s = s.Substring(0, s.Length - 1);
			}
			return DateTime.Parse(s, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.AllowInnerWhite | DateTimeStyles.AssumeLocal);
		}

		// Token: 0x0601B3F4 RID: 111604 RVA: 0x0095C584 File Offset: 0x0095A784
		protected static bool TryParseTime(string s, out DateTime dt)
		{
			bool flag;
			try
			{
				dt = ULSLogFileProcessor.ParseTime(s);
				flag = true;
			}
			catch (FormatException)
			{
				dt = DateTime.MinValue;
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601B3F5 RID: 111605 RVA: 0x0095C5C4 File Offset: 0x0095A7C4
		protected static uint ParseThreadId(string s)
		{
			if (!s.ToUpperInvariant().StartsWith("0X", StringComparison.Ordinal))
			{
				return uint.Parse(s, NumberStyles.None, NumberFormatInfo.InvariantInfo);
			}
			return uint.Parse(s.Substring(2), NumberStyles.HexNumber, NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x0601B3F6 RID: 111606 RVA: 0x0095C5FC File Offset: 0x0095A7FC
		public static ULSLogFileProcessor.TraceLevel ParseLevel(string level)
		{
			ULSLogFileProcessor.TraceLevel traceLevel;
			try
			{
				traceLevel = (ULSLogFileProcessor.TraceLevel)Enum.Parse(typeof(ULSLogFileProcessor.TraceLevel), level, true);
			}
			catch (ArgumentException)
			{
				traceLevel = ULSLogFileProcessor.TraceLevel.Unassigned;
			}
			return traceLevel;
		}

		// Token: 0x0601B3F7 RID: 111607 RVA: 0x0095C7F4 File Offset: 0x0095A9F4
		public IEnumerable<string> GetFiles(bool allFiles)
		{
			if (!string.IsNullOrEmpty(this.Config.File))
			{
				yield return this.Config.File;
			}
			else
			{
				string[] names = Directory.GetFiles(this.Config.Directory, "*-??????*-????*.log");
				FileInfo[] files = new FileInfo[names.Length];
				for (int j = 0; j < names.Length; j++)
				{
					files[j] = new FileInfo(names[j]);
				}
				Array.Sort<FileInfo>(files, new ULSLogFileProcessor.FileTimeComparer());
				for (int i = 0; i < files.Length; i++)
				{
					yield return files[i].FullName;
				}
			}
			yield break;
		}

		// Token: 0x0601B3F8 RID: 111608 RVA: 0x0095C9EC File Offset: 0x0095ABEC
		public IEnumerable<string> GetFiles(DateTime start, DateTime end)
		{
			List<FileInfo> files = new List<FileInfo>();
			this.ExamineFileTimesQuick(ref start, ref end, files);
			files.Sort(new ULSLogFileProcessor.FileTimeComparer());
			foreach (FileInfo fi in files)
			{
				yield return fi.FullName;
			}
			yield break;
		}

		// Token: 0x0601B3F9 RID: 111609 RVA: 0x0095CDB8 File Offset: 0x0095AFB8
		public IEnumerable<LogFileEntry> GetRecords()
		{
			if (this.Config.ContextKey != null)
			{
				bool assembleMessages = this.Config.AssembleMessages;
				this.Config.AssembleMessages = false;
				this.gatherCorrelation = true;
				foreach (string text in this.GetFiles(false))
				{
					foreach (LogFileEntry logFileEntry in this.ProcessFile(text))
					{
					}
				}
				this.gatherCorrelation = false;
				this.Config.AssembleMessages = assembleMessages;
			}
			IEnumerable<string> files;
			if (this.Config.Filter != null && this.Config.Filter.StartTime != DateTime.MinValue)
			{
				files = this.GetFiles(this.Config.Filter.StartTime, this.Config.Filter.EndTime);
			}
			else
			{
				files = this.GetFiles(false);
			}
			foreach (string file in files)
			{
				foreach (LogFileEntry record in this.ProcessFile(file))
				{
					yield return record;
				}
			}
			yield break;
		}

		// Token: 0x0601B3FA RID: 111610 RVA: 0x0095CDD8 File Offset: 0x0095AFD8
		private void ExamineFileTimesQuick(ref DateTime start, ref DateTime end, List<FileInfo> relevantFiles)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(this.Config.Directory);
			FileInfo[] files = directoryInfo.GetFiles("*-??????*-????*.log");
			SortedList<string, FileInfo> sortedList = new SortedList<string, FileInfo>();
			foreach (FileInfo fileInfo in files)
			{
				bool flag = false;
				foreach (string text in this.IgnoredFilePrefixes)
				{
					if (fileInfo.Name.StartsWith(text, StringComparison.OrdinalIgnoreCase))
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
			int num = this.FindIndex(sortedList.Values, start, 0);
			int num2 = this.FindIndex(sortedList.Values, end, num);
			int num3 = num;
			while (num3 <= num2 && num3 < sortedList.Values.Count)
			{
				relevantFiles.Add(sortedList.Values[num3]);
				num3++;
			}
		}

		// Token: 0x0601B3FB RID: 111611 RVA: 0x0095CED0 File Offset: 0x0095B0D0
		private int FindIndex(IList<FileInfo> files, DateTime desiredValue, int startIdx)
		{
			if (files.Count == 0)
			{
				return 0;
			}
			int num = files.Count - 1;
			byte[] array = new byte[4096];
			int num2;
			for (;;)
			{
				num2 = startIdx + (num - startIdx) / 2;
				FileInfo fileInfo = files[num2];
				DateTime dateTime;
				DateTime dateTime2;
				if (!this.ExamineFileTime(fileInfo, array, out dateTime, out dateTime2))
				{
					startIdx++;
				}
				else
				{
					if (dateTime < desiredValue && dateTime2 > desiredValue)
					{
						break;
					}
					if (dateTime < desiredValue)
					{
						startIdx = ((startIdx == num2) ? (startIdx + 1) : num2);
					}
					else if (dateTime2 > desiredValue)
					{
						num = num2;
					}
				}
				if (startIdx >= num)
				{
					return num;
				}
			}
			return num2;
		}

		// Token: 0x0601B3FC RID: 111612 RVA: 0x0095CF60 File Offset: 0x0095B160
		private bool ExamineFileTime(FileInfo fi, byte[] buffer, out DateTime startOfFile, out DateTime endOfFile)
		{
			startOfFile = DateTime.MinValue;
			endOfFile = DateTime.MinValue;
			ULSLogFileProcessor.CachedFileTime cachedFileTime;
			bool flag = ULSLogFileProcessor.s_CachedFileTime.TryGetValue(fi.FullName, out cachedFileTime);
			if (flag && cachedFileTime.LastWriteTimeUtc == fi.LastWriteTimeUtc)
			{
				startOfFile = cachedFileTime.Start;
				endOfFile = cachedFileTime.End;
			}
			else
			{
				if (!flag)
				{
					using (ULSLogFileProcessor.TraceReader traceReader = new ULSLogFileProcessor.TraceReader(fi.FullName, false, buffer))
					{
						string[] array = traceReader.ReadTraceLine();
						if (array != null && (long)array.Length >= 9L)
						{
							traceReader.ReadLine();
							if (!ULSLogFileProcessor.TryParseTime(array[(int)((UIntPtr)0)], out startOfFile))
							{
								startOfFile = DateTime.MinValue;
							}
						}
					}
					cachedFileTime.Start = startOfFile;
				}
				using (ULSLogFileProcessor.TraceReader traceReader2 = new ULSLogFileProcessor.ReverseTraceReader(fi.FullName, false, buffer))
				{
					string[] array2 = traceReader2.ReadTraceLine();
					if (array2 != null && (long)array2.Length >= 9L)
					{
						traceReader2.ReadLine();
						if (!ULSLogFileProcessor.TryParseTime(array2[(int)((UIntPtr)0)], out endOfFile))
						{
							endOfFile = DateTime.MinValue;
						}
					}
				}
				cachedFileTime.End = endOfFile;
				cachedFileTime.LastWriteTimeUtc = fi.LastWriteTimeUtc;
				ULSLogFileProcessor.s_CachedFileTime[fi.FullName] = cachedFileTime;
			}
			return !(startOfFile == DateTime.MinValue) && !(endOfFile == DateTime.MinValue);
		}

		// Token: 0x0601B3FD RID: 111613 RVA: 0x0095D460 File Offset: 0x0095B660
		public IEnumerable<LogFileEntry> ProcessFile(string fileName)
		{
			string empty = string.Empty;
			if (fileName.StartsWith("\\\\"))
			{
				Path.GetPathRoot(fileName);
			}
			bool fileAdded = false;
			using (ULSLogFileProcessor.TraceReader file = new ULSLogFileProcessor.TraceReader(fileName, this.Config.AssembleMessages))
			{
				string[] columns = file.ReadTraceLine();
				if (string.IsNullOrEmpty(this.Config.File))
				{
					if (columns == null || (long)columns.Length < 9L)
					{
						yield break;
					}
					DateTime dt;
					if (!ULSLogFileProcessor.TryParseTime(columns[(int)((UIntPtr)0)], out dt))
					{
						yield break;
					}
				}
				this.Reposition(file);
				for (;;)
				{
					DateTime dt;
					if ((long)columns.Length >= 9L && (!this.Config.AssembleMessages || !columns[(int)((UIntPtr)0)].EndsWith("*", StringComparison.Ordinal)) && ULSLogFileProcessor.TryParseTime(columns[(int)((UIntPtr)0)], out dt))
					{
						if (dt < this.Config.Filter.StartTime)
						{
							if (!this.Config.ForwardScan)
							{
								break;
							}
						}
						else if (dt > this.Config.Filter.EndTime)
						{
							if (this.Config.ForwardScan)
							{
								goto Block_13;
							}
						}
						else
						{
							LogFileEntry r = this.ProcessLine(columns, dt);
							if (r != null)
							{
								if (!fileAdded)
								{
									fileAdded = true;
									this.m_CacheFiles.Add(fileName);
								}
								yield return r;
							}
						}
					}
					if ((columns = file.ReadTraceLine()) == null)
					{
						goto Block_16;
					}
				}
				yield break;
				Block_13:
				yield break;
				Block_16:;
			}
			yield break;
		}

		// Token: 0x0601B3FE RID: 111614 RVA: 0x0095D484 File Offset: 0x0095B684
		private void Reposition(ULSLogFileProcessor.TraceReader file)
		{
			for (int i = 0; i < 5; i++)
			{
				try
				{
					file.Reposition(this.Config.Filter.StartTime);
					break;
				}
				catch
				{
					Thread.Sleep(100);
				}
			}
		}

		// Token: 0x0601B3FF RID: 111615 RVA: 0x0095D4D0 File Offset: 0x0095B6D0
		protected LogFileEntry ProcessLine(string[] columns, DateTime dt)
		{
			Guid guid = Guid.Empty;
			try
			{
				if (!string.IsNullOrEmpty(columns[(int)((UIntPtr)8)]))
				{
					guid = new Guid(columns[(int)((UIntPtr)8)]);
				}
			}
			catch (FormatException)
			{
			}
			if (this.gatherCorrelation)
			{
				if (guid != Guid.Empty)
				{
					if (columns[(int)((UIntPtr)4)].EndsWith("Correlation Data", StringComparison.OrdinalIgnoreCase))
					{
						if (columns[(int)((UIntPtr)7)].Contains("="))
						{
							this.m_CorrelationData.ParseCorrelationData(guid, columns[(int)((UIntPtr)7)]);
						}
						this.m_CorrelationData.ParseTree(guid, columns[(int)((UIntPtr)7)]);
					}
					else
					{
						this.m_CorrelationData.ParseTree(guid, null);
					}
				}
				return null;
			}
			if (!this.Config.Filter.IsMatch(columns, guid, this.m_CorrelationData))
			{
				return null;
			}
			return new LogFileEntry
			{
				Timestamp = dt,
				Continuation = columns[(int)((UIntPtr)0)].EndsWith("*", StringComparison.Ordinal),
				Process = columns[(int)((UIntPtr)1)],
				ThreadID = ULSLogFileProcessor.ParseThreadId(columns[(int)((UIntPtr)2)]),
				Area = columns[(int)((UIntPtr)3)],
				Category = columns[(int)((UIntPtr)4)],
				EventID = columns[(int)((UIntPtr)5)],
				Level = columns[(int)((UIntPtr)6)],
				Message = columns[(int)((UIntPtr)7)],
				Correlation = guid,
				Context = this.m_CorrelationData.GetCorrelationData(guid, this.Config.ContextKey)
			};
		}

		// Token: 0x0601B400 RID: 111616 RVA: 0x0095D624 File Offset: 0x0095B824
		public ULSLogFileProcessor(ULSLogFileProcessor.Configuration config)
		{
			this.Config = config;
			if (this.Config.Filter.ContextKey != null && this.Config.Filter.ContextValue != null)
			{
				this.Config.ContextKey = new string[0];
			}
		}

		// Token: 0x04011EC3 RID: 73411
		protected const uint colTimestamp = 0U;

		// Token: 0x04011EC4 RID: 73412
		protected const uint colProcess = 1U;

		// Token: 0x04011EC5 RID: 73413
		protected const uint colThreadID = 2U;

		// Token: 0x04011EC6 RID: 73414
		protected const uint colArea = 3U;

		// Token: 0x04011EC7 RID: 73415
		protected const uint colCategory = 4U;

		// Token: 0x04011EC8 RID: 73416
		protected const uint colEventID = 5U;

		// Token: 0x04011EC9 RID: 73417
		protected const uint colLevel = 6U;

		// Token: 0x04011ECA RID: 73418
		protected const uint colMessage = 7U;

		// Token: 0x04011ECB RID: 73419
		protected const uint colCorrelation = 8U;

		// Token: 0x04011ECC RID: 73420
		protected const uint colCount = 9U;

		// Token: 0x04011ECD RID: 73421
		protected const int MAX_MESSAGE_LENGTH = 96000;

		// Token: 0x04011ECE RID: 73422
		protected ULSLogFileProcessor.Configuration Config;

		// Token: 0x04011ECF RID: 73423
		protected bool gatherCorrelation;

		// Token: 0x04011ED0 RID: 73424
		protected readonly ULSLogFileProcessor.CorrelationData m_CorrelationData = new ULSLogFileProcessor.CorrelationData();

		// Token: 0x04011ED1 RID: 73425
		private static ConcurrentDictionary<string, ULSLogFileProcessor.CachedFileTime> s_CachedFileTime = new ConcurrentDictionary<string, ULSLogFileProcessor.CachedFileTime>();

		// Token: 0x04011ED2 RID: 73426
		internal List<string> m_CacheFiles = new List<string>();

		// Token: 0x04011ED3 RID: 73427
		private string[] IgnoredFilePrefixes = new string[] { "Upgrade", "pscdiag", "SiteUpgrade", "Powershell" };

		// Token: 0x02002C1E RID: 11294
		public struct Configuration
		{
			// Token: 0x04011ED4 RID: 73428
			public string File;

			// Token: 0x04011ED5 RID: 73429
			public string Directory;

			// Token: 0x04011ED6 RID: 73430
			public string[] ContextKey;

			// Token: 0x04011ED7 RID: 73431
			public bool AssembleMessages;

			// Token: 0x04011ED8 RID: 73432
			public ULSLogFileProcessor.FilterDefinition Filter;

			// Token: 0x04011ED9 RID: 73433
			public bool ForwardScan;
		}

		// Token: 0x02002C1F RID: 11295
		private struct CachedFileTime
		{
			// Token: 0x04011EDA RID: 73434
			public DateTime Start;

			// Token: 0x04011EDB RID: 73435
			public DateTime End;

			// Token: 0x04011EDC RID: 73436
			public DateTime LastWriteTimeUtc;
		}

		// Token: 0x02002C20 RID: 11296
		public enum TraceLevel
		{
			// Token: 0x04011EDE RID: 73438
			Unassigned,
			// Token: 0x04011EDF RID: 73439
			Critical,
			// Token: 0x04011EE0 RID: 73440
			Exception = 4,
			// Token: 0x04011EE1 RID: 73441
			Error = 4,
			// Token: 0x04011EE2 RID: 73442
			Assert = 6,
			// Token: 0x04011EE3 RID: 73443
			Warning = 8,
			// Token: 0x04011EE4 RID: 73444
			Unexpected = 10,
			// Token: 0x04011EE5 RID: 73445
			Monitorable = 15,
			// Token: 0x04011EE6 RID: 73446
			Information = 18,
			// Token: 0x04011EE7 RID: 73447
			Info = 18,
			// Token: 0x04011EE8 RID: 73448
			High = 20,
			// Token: 0x04011EE9 RID: 73449
			Medium = 50,
			// Token: 0x04011EEA RID: 73450
			Debug = 50,
			// Token: 0x04011EEB RID: 73451
			Verbose = 100,
			// Token: 0x04011EEC RID: 73452
			VerboseEx = 200
		}

		// Token: 0x02002C21 RID: 11297
		protected class FileTimeComparer : IComparer<FileInfo>
		{
			// Token: 0x0601B402 RID: 111618 RVA: 0x0095D6C4 File Offset: 0x0095B8C4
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
				if (!(lastWriteTime != lastWriteTime2))
				{
					return string.Compare(f1.Name, f2.Name, StringComparison.OrdinalIgnoreCase);
				}
				if (!(lastWriteTime < lastWriteTime2))
				{
					return 1;
				}
				return -1;
			}
		}

		// Token: 0x02002C22 RID: 11298
		public class TraceReader : StreamReader
		{
			// Token: 0x0601B404 RID: 111620 RVA: 0x0095D73C File Offset: 0x0095B93C
			public TraceReader(string fileName, bool assembleMessages)
				: this(fileName, assembleMessages, new byte[262144])
			{
			}

			// Token: 0x0601B405 RID: 111621 RVA: 0x0095D750 File Offset: 0x0095B950
			public TraceReader(string fileName, bool assembleMessages, byte[] readBuffer)
				: base(new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite), true)
			{
				if (readBuffer == null)
				{
					throw new ArgumentNullException("readBuffer");
				}
				Array.Clear(readBuffer, 0, readBuffer.Length);
				this.buffer = readBuffer;
				this.Header = base.ReadLine();
				this.crlfLength = this.CurrentEncoding.GetByteCount("\r\n");
				if (this.Header != null && this.Header.StartsWith("Time", StringComparison.OrdinalIgnoreCase))
				{
					this.FileStartPosition = (long)(this.CurrentEncoding.GetPreamble().Length + this.CurrentEncoding.GetByteCount(this.Header) + this.crlfLength);
				}
				this.AssembleMessages = assembleMessages;
				this.position = this.FileStartPosition;
			}

			// Token: 0x0601B406 RID: 111622 RVA: 0x0095D809 File Offset: 0x0095BA09
			public virtual string[] ReadTraceLine()
			{
				if (this.position >= this.BaseStream.Length)
				{
					return null;
				}
				return this.ReadTraceLineIntoColumns();
			}

			// Token: 0x0601B407 RID: 111623 RVA: 0x0095D828 File Offset: 0x0095BA28
			protected string[] ReadBufferLine()
			{
				int bufferPosition = this.GetBufferPosition();
				string[] array2;
				using (MemoryStream memoryStream = new MemoryStream(this.buffer, bufferPosition, this.bufsize - bufferPosition))
				{
					using (StreamReader streamReader = new StreamReader(memoryStream, this.CurrentEncoding))
					{
						string text = streamReader.ReadLine();
						if (text != null)
						{
							this.position += (long)(this.CurrentEncoding.GetByteCount(text) + this.crlfLength);
							string[] array = text.Split(new char[] { '\t' });
							for (int i = 0; i < array.Length; i++)
							{
								array[i] = array[i].Trim();
							}
							array2 = array;
						}
						else
						{
							array2 = null;
						}
					}
				}
				return array2;
			}

			// Token: 0x0601B408 RID: 111624 RVA: 0x0095D904 File Offset: 0x0095BB04
			protected string[] ReadTraceLineIntoColumns()
			{
				string[] array = this.ReadBufferLine();
				if (!this.AssembleMessages || array == null || (long)array.Length < 9L || !array[(int)((UIntPtr)7)].EndsWith("...", StringComparison.Ordinal) || array[(int)((UIntPtr)0)].EndsWith("*", StringComparison.Ordinal) || array[(int)((UIntPtr)7)].Length < 96003)
				{
					return array;
				}
				long num = this.position;
				uint num2 = ULSLogFileProcessor.ParseThreadId(array[(int)((UIntPtr)2)]);
				int num3 = 100;
				while (array[(int)((UIntPtr)7)].EndsWith("...", StringComparison.Ordinal))
				{
					string[] array2 = this.ReadBufferLine();
					if (array2 == null || (long)array2.Length < 9L)
					{
						break;
					}
					if (ULSLogFileProcessor.ParseThreadId(array2[(int)((UIntPtr)2)]) != num2)
					{
						if (num3-- <= 0)
						{
							break;
						}
					}
					else
					{
						if (!array2[(int)((UIntPtr)0)].EndsWith("*", StringComparison.Ordinal) || !array2[(int)((UIntPtr)7)].StartsWith("...", StringComparison.Ordinal))
						{
							break;
						}
						array[(int)((UIntPtr)7)] = array[(int)((UIntPtr)7)].Substring(0, array[(int)((UIntPtr)7)].Length - 3) + array2[(int)((UIntPtr)7)].Substring(3);
						if (array2[(int)((UIntPtr)7)].Length < 96003)
						{
							break;
						}
					}
				}
				this.position = num;
				return array;
			}

			// Token: 0x0601B409 RID: 111625 RVA: 0x0095DA28 File Offset: 0x0095BC28
			public void Reposition(DateTime targetDT)
			{
				long fileStartPosition = this.FileStartPosition;
				long length = this.BaseStream.Length;
				this.position = (fileStartPosition + length) / 2L;
				long num = 0L;
				while (length - fileStartPosition > 2L)
				{
					if (this.position % 2L == 1L)
					{
						this.position -= 1L;
					}
					this.FindStartOfLine();
					if (num == this.position)
					{
						return;
					}
					num = this.position;
					string[] array;
					while ((array = this.ReadBufferLine()) != null && (long)array.Length < 9L)
					{
					}
					if (array == null)
					{
						return;
					}
					DateTime dateTime;
					if (!ULSLogFileProcessor.TryParseTime(array[(int)((UIntPtr)0)], out dateTime))
					{
						return;
					}
					if (dateTime < targetDT)
					{
						fileStartPosition = this.position;
					}
					else
					{
						length = this.position;
					}
					this.position = (fileStartPosition + length) / 2L;
				}
			}

			// Token: 0x0601B40A RID: 111626 RVA: 0x0095DAE8 File Offset: 0x0095BCE8
			protected int GetBufferPosition()
			{
				long num = this.position - this.bufstart;
				if (this.bufsize == 0 || (num < 4096L && this.bufstart > this.FileStartPosition) || (num >= (long)(this.bufsize - 4096) && this.bufsize == this.buffer.Length))
				{
					this.bufstart = this.position - (long)(this.buffer.Length / 2);
					if (this.bufstart < this.FileStartPosition)
					{
						this.bufstart = this.FileStartPosition;
					}
					this.BaseStream.Seek(this.bufstart, SeekOrigin.Begin);
					this.bufsize = this.BaseStream.Read(this.buffer, 0, this.buffer.Length);
					num = this.position - this.bufstart;
				}
				return (int)num;
			}

			// Token: 0x0601B40B RID: 111627 RVA: 0x0095DBBC File Offset: 0x0095BDBC
			protected void FindStartOfLine()
			{
				long num;
				long num2;
				if (this.CurrentEncoding == Encoding.UTF8)
				{
					num = (long)this.GetBufferPosition();
					num2 = num;
					while (num2 > 0L && this.buffer[(int)(checked((IntPtr)num2))] != 10)
					{
						num2 -= 1L;
					}
					num2 += 1L;
				}
				else
				{
					num2 = (long)this.GetBufferPosition();
					num = num2;
					int num3;
					do
					{
						num2 -= 2L;
						if (num2 < 0L)
						{
							break;
						}
						num3 = (int)this.buffer[(int)(checked((IntPtr)num2))] + ((int)this.buffer[(int)(checked((IntPtr)(unchecked(num2 + 1L))))] << 8);
					}
					while (num3 != 10);
					num2 += 2L;
				}
				this.position -= num - num2;
			}

			// Token: 0x04011EED RID: 73453
			public const int MAX_ASSEMBLE_GAP = 100;

			// Token: 0x04011EEE RID: 73454
			public readonly string Header;

			// Token: 0x04011EEF RID: 73455
			public readonly long FileStartPosition;

			// Token: 0x04011EF0 RID: 73456
			public readonly bool AssembleMessages;

			// Token: 0x04011EF1 RID: 73457
			protected byte[] buffer;

			// Token: 0x04011EF2 RID: 73458
			protected long bufstart;

			// Token: 0x04011EF3 RID: 73459
			protected int bufsize;

			// Token: 0x04011EF4 RID: 73460
			protected long position;

			// Token: 0x04011EF5 RID: 73461
			protected int crlfLength;
		}

		// Token: 0x02002C23 RID: 11299
		protected class ReverseTraceReader : ULSLogFileProcessor.TraceReader
		{
			// Token: 0x0601B40C RID: 111628 RVA: 0x0095DC47 File Offset: 0x0095BE47
			public ReverseTraceReader(string fileName, bool assembleMessages)
				: this(fileName, assembleMessages, new byte[262144])
			{
			}

			// Token: 0x0601B40D RID: 111629 RVA: 0x0095DC5B File Offset: 0x0095BE5B
			public ReverseTraceReader(string fileName, bool assembleMessages, byte[] readBuffer)
				: base(fileName, assembleMessages, readBuffer)
			{
				this.position = base.BaseStream.Length;
			}

			// Token: 0x0601B40E RID: 111630 RVA: 0x0095DC78 File Offset: 0x0095BE78
			public override string[] ReadTraceLine()
			{
				if (this.position <= this.FileStartPosition)
				{
					return null;
				}
				this.position -= 2L;
				base.FindStartOfLine();
				long position = this.position;
				string[] array = base.ReadTraceLineIntoColumns();
				this.position = position;
				return array;
			}
		}

		// Token: 0x02002C24 RID: 11300
		private static class NativeMethods
		{
			// Token: 0x0601B40F RID: 111631
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern void GetTraceDirectory(StringBuilder sbPath, int cchPath);
		}

		// Token: 0x02002C25 RID: 11301
		[Guid("BABA40EA-09BC-4189-9573-2C8EC2CF615C")]
		public class FilterDefinition : SPAutoSerializingObject
		{
			// Token: 0x0601B410 RID: 111632 RVA: 0x0095DCC0 File Offset: 0x0095BEC0
			private static string PreprocessPattern(string pattern)
			{
				return "^" + Regex.Escape(pattern).Replace("\\*", ".*").Replace("\\?", ".") + "$";
			}

			// Token: 0x0601B411 RID: 111633 RVA: 0x0095DCF8 File Offset: 0x0095BEF8
			private static void PreprocessPatterns(string[] patterns)
			{
				if (patterns != null)
				{
					for (int i = 0; i < patterns.Length; i++)
					{
						patterns[i] = ULSLogFileProcessor.FilterDefinition.PreprocessPattern(patterns[i]);
					}
				}
			}

			// Token: 0x0601B412 RID: 111634 RVA: 0x0095DD24 File Offset: 0x0095BF24
			private static void PreprocessPatterns(KeyValuePair<string, string>[] patterns)
			{
				if (patterns != null)
				{
					for (int i = 0; i < patterns.Length; i++)
					{
						patterns[i] = new KeyValuePair<string, string>(ULSLogFileProcessor.FilterDefinition.PreprocessPattern(patterns[i].Key), ULSLogFileProcessor.FilterDefinition.PreprocessPattern(patterns[i].Value));
					}
				}
			}

			// Token: 0x0601B413 RID: 111635 RVA: 0x0095DD78 File Offset: 0x0095BF78
			private void Initialize()
			{
				this.Initialized = true;
				if (this.ContextKey != null && this.ContextValue != null && this.ContextKey.Length == this.ContextValue.Length)
				{
					this.Context = new KeyValuePair<string, string>[this.ContextKey.Length];
					for (int i = 0; i < this.Context.Length; i++)
					{
						this.Context[i] = new KeyValuePair<string, string>(this.ContextKey[i], this.ContextValue[i]);
					}
				}
				if (this.Process == null && this.ThreadID == null && this.Area == null && this.Category == null && this.EventID == null && this.Message == null && this.Level == ULSLogFileProcessor.TraceLevel.Verbose && this.Correlation == null && this.Context == null)
				{
					this.IsEmpty = true;
					return;
				}
				ULSLogFileProcessor.FilterDefinition.PreprocessPatterns(this.Process);
				ULSLogFileProcessor.FilterDefinition.PreprocessPatterns(this.Area);
				ULSLogFileProcessor.FilterDefinition.PreprocessPatterns(this.Category);
				ULSLogFileProcessor.FilterDefinition.PreprocessPatterns(this.EventID);
				ULSLogFileProcessor.FilterDefinition.PreprocessPatterns(this.EventIDExcluded);
				ULSLogFileProcessor.FilterDefinition.PreprocessPatterns(this.EventIDIncluded);
				ULSLogFileProcessor.FilterDefinition.PreprocessPatterns(this.Message);
				ULSLogFileProcessor.FilterDefinition.PreprocessPatterns(this.Context);
			}

			// Token: 0x0601B414 RID: 111636 RVA: 0x0095DEA4 File Offset: 0x0095C0A4
			public bool IsMatch(string[] columns, Guid correlation, ULSLogFileProcessor.CorrelationData correlationData)
			{
				if (!this.Initialized)
				{
					this.Initialize();
				}
				if (this.IsEmpty)
				{
					return true;
				}
				if (this.MatchSingle(columns, correlation, correlationData))
				{
					return true;
				}
				if (this.ExcludeNestedCorrelation || correlation == Guid.Empty || (this.Correlation == null && this.Context == null))
				{
					return false;
				}
				if (correlationData.Tree.ContainsKey(correlation))
				{
					foreach (Guid guid in correlationData.Tree[correlation])
					{
						if (this.MatchedGuids.Contains(guid))
						{
							this.MatchedGuids.Add(correlation);
							return true;
						}
					}
					return false;
				}
				return false;
			}

			// Token: 0x0601B415 RID: 111637 RVA: 0x0095DF74 File Offset: 0x0095C174
			private bool MatchSingle(string[] columns, Guid correlation, ULSLogFileProcessor.CorrelationData correlationData)
			{
				if ((long)columns.Length != 9L)
				{
					return false;
				}
				string text = columns[(int)((UIntPtr)5)];
				if (this.EventIDExcluded != null && this.EventIDExcluded.Length > 0 && ULSLogFileProcessor.FilterDefinition.IsColumnMatch(text, this.EventIDExcluded))
				{
					return false;
				}
				if (this.EventIDIncluded != null && this.EventIDIncluded.Length > 0 && ULSLogFileProcessor.FilterDefinition.IsColumnMatch(text, this.EventIDIncluded))
				{
					this.MatchedGuids.Add(correlation);
					return true;
				}
				if (!ULSLogFileProcessor.FilterDefinition.IsColumnMatch(columns[(int)((UIntPtr)1)], this.Process))
				{
					return false;
				}
				if (!ULSLogFileProcessor.FilterDefinition.IsColumnMatch<uint>(ULSLogFileProcessor.ParseThreadId(columns[(int)((UIntPtr)2)]), this.ThreadID))
				{
					return false;
				}
				if (!ULSLogFileProcessor.FilterDefinition.IsColumnMatch(columns[(int)((UIntPtr)3)], this.Area))
				{
					return false;
				}
				if (!ULSLogFileProcessor.FilterDefinition.IsColumnMatch(columns[(int)((UIntPtr)4)], this.Category))
				{
					return false;
				}
				if (!ULSLogFileProcessor.FilterDefinition.IsColumnMatch(text, this.EventID))
				{
					return false;
				}
				ULSLogFileProcessor.TraceLevel traceLevel = ULSLogFileProcessor.ParseLevel(columns[(int)((UIntPtr)6)]);
				if (traceLevel > this.Level)
				{
					return false;
				}
				if (!ULSLogFileProcessor.FilterDefinition.IsColumnMatch(columns[(int)((UIntPtr)7)], this.Message))
				{
					return false;
				}
				if (!ULSLogFileProcessor.FilterDefinition.IsColumnMatch<Guid>(correlation, this.Correlation))
				{
					return false;
				}
				if (this.Context != null)
				{
					Dictionary<string, string> correlationData2 = correlationData.GetCorrelationData(correlation, null);
					if (!ULSLogFileProcessor.FilterDefinition.IsColumnMatch(correlationData2, this.Context))
					{
						return false;
					}
				}
				this.MatchedGuids.Add(correlation);
				return true;
			}

			// Token: 0x0601B416 RID: 111638 RVA: 0x0095E0AC File Offset: 0x0095C2AC
			private static bool IsColumnMatch<T>(T value, ICollection<T> patterns)
			{
				if (patterns == null || patterns.Count == 0)
				{
					return true;
				}
				foreach (T t in patterns)
				{
					if (value.Equals(t))
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x0601B417 RID: 111639 RVA: 0x0095E118 File Offset: 0x0095C318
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
				foreach (KeyValuePair<string, string> keyValuePair in value)
				{
					foreach (KeyValuePair<string, string> keyValuePair2 in patterns)
					{
						if (ULSLogFileProcessor.FilterDefinition.IsStringMatch(keyValuePair.Key, keyValuePair2.Key) && ULSLogFileProcessor.FilterDefinition.IsStringMatch(keyValuePair.Value, keyValuePair2.Value))
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x0601B418 RID: 111640 RVA: 0x0095E1D4 File Offset: 0x0095C3D4
			private static bool IsColumnMatch(string value, ICollection<string> patterns)
			{
				if (patterns == null || patterns.Count == 0)
				{
					return true;
				}
				foreach (string text in patterns)
				{
					if (ULSLogFileProcessor.FilterDefinition.IsStringMatch(value, text))
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x0601B419 RID: 111641 RVA: 0x0095E234 File Offset: 0x0095C434
			private static bool IsStringMatch(string value, string pattern)
			{
				if (pattern[0] != '!')
				{
					return Regex.IsMatch(value, pattern, RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.CultureInvariant);
				}
				return !Regex.IsMatch(value, pattern.Substring(1), RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.CultureInvariant);
			}

			// Token: 0x04011EF6 RID: 73462
			[Persisted]
			public DateTime StartTime = DateTime.MinValue;

			// Token: 0x04011EF7 RID: 73463
			[Persisted]
			public DateTime EndTime = DateTime.MaxValue;

			// Token: 0x04011EF8 RID: 73464
			[Persisted]
			public string[] Process;

			// Token: 0x04011EF9 RID: 73465
			[Persisted]
			public uint[] ThreadID;

			// Token: 0x04011EFA RID: 73466
			[Persisted]
			public string[] Area;

			// Token: 0x04011EFB RID: 73467
			[Persisted]
			public string[] Category;

			// Token: 0x04011EFC RID: 73468
			[Persisted]
			public string[] EventID;

			// Token: 0x04011EFD RID: 73469
			[Persisted]
			public string[] EventIDExcluded;

			// Token: 0x04011EFE RID: 73470
			[Persisted]
			public string[] EventIDIncluded;

			// Token: 0x04011EFF RID: 73471
			[Persisted]
			public ULSLogFileProcessor.TraceLevel Level = ULSLogFileProcessor.TraceLevel.Verbose;

			// Token: 0x04011F00 RID: 73472
			[Persisted]
			public string[] Message;

			// Token: 0x04011F01 RID: 73473
			[Persisted]
			public Guid[] Correlation;

			// Token: 0x04011F02 RID: 73474
			public KeyValuePair<string, string>[] Context;

			// Token: 0x04011F03 RID: 73475
			[Persisted]
			public string[] ContextKey;

			// Token: 0x04011F04 RID: 73476
			[Persisted]
			public string[] ContextValue;

			// Token: 0x04011F05 RID: 73477
			[Persisted]
			public bool ExcludeNestedCorrelation;

			// Token: 0x04011F06 RID: 73478
			private bool Initialized;

			// Token: 0x04011F07 RID: 73479
			public bool IsEmpty;

			// Token: 0x04011F08 RID: 73480
			private readonly HashSet<Guid> MatchedGuids = new HashSet<Guid>();
		}

		// Token: 0x02002C26 RID: 11302
		public class CorrelationData
		{
			// Token: 0x0601B41B RID: 111643 RVA: 0x0095E294 File Offset: 0x0095C494
			public void ParseTree(Guid guid, string message)
			{
				if (!this.Tree.ContainsKey(guid))
				{
					this.Tree.Add(guid, new List<Guid>());
				}
				if (!string.IsNullOrEmpty(message) && message.IndexOf("Transfer", StringComparison.OrdinalIgnoreCase) > 0)
				{
					Guid guid2 = new Guid(message.Substring(message.Length - 36));
					if (!this.Tree.ContainsKey(guid2))
					{
						this.Tree.Add(guid2, new List<Guid>());
					}
					if (!this.Tree[guid].Contains(guid2))
					{
						this.Tree[guid].Add(guid2);
					}
				}
			}

			// Token: 0x0601B41C RID: 111644 RVA: 0x0095E334 File Offset: 0x0095C534
			public void ParseCorrelationData(Guid guid, string s)
			{
				if (guid == Guid.Empty)
				{
					return;
				}
				string[] array = s.Split(new char[] { '=' }, 2);
				if (array.Length == 2)
				{
					string text = array[0];
					string text2 = array[1];
					if (!this.Data.ContainsKey(text))
					{
						this.Data.Add(text, new Dictionary<Guid, string>());
					}
					if (this.Data[text].ContainsKey(guid))
					{
						this.Data[text][guid] = text2;
						return;
					}
					this.Data[text].Add(guid, text2);
				}
			}

			// Token: 0x0601B41D RID: 111645 RVA: 0x0095E3CC File Offset: 0x0095C5CC
			public Dictionary<string, string> GetCorrelationData(Guid guid, string[] contextKey)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				try
				{
					this.m_depth++;
					if (guid == Guid.Empty || this.Data.Count == 0 || this.m_depth > 32)
					{
						return dictionary;
					}
					if (contextKey != null)
					{
						foreach (string text in contextKey)
						{
							string text2;
							if (this.Data.ContainsKey(text) && this.Data[text].TryGetValue(guid, out text2))
							{
								dictionary.Add(text, text2);
							}
						}
					}
					else
					{
						foreach (string text3 in this.Data.Keys)
						{
							string text4;
							if (this.Data[text3].TryGetValue(guid, out text4))
							{
								dictionary.Add(text3, text4);
							}
						}
					}
					List<Guid> list;
					if (this.Tree.TryGetValue(guid, out list))
					{
						foreach (Guid guid2 in list)
						{
							foreach (KeyValuePair<string, string> keyValuePair in this.GetCorrelationData(guid2, contextKey))
							{
								if (!dictionary.ContainsKey(keyValuePair.Key))
								{
									dictionary.Add(keyValuePair.Key, keyValuePair.Value);
								}
							}
						}
					}
				}
				finally
				{
					this.m_depth--;
				}
				return dictionary;
			}

			// Token: 0x0601B41E RID: 111646 RVA: 0x0095E5D0 File Offset: 0x0095C7D0
			public Dictionary<Guid, List<Guid>> GetCorrelationTree()
			{
				Dictionary<Guid, List<Guid>> dictionary = new Dictionary<Guid, List<Guid>>(this.Tree.Count);
				foreach (KeyValuePair<Guid, List<Guid>> keyValuePair in this.Tree)
				{
					dictionary.Add(keyValuePair.Key, null);
				}
				foreach (KeyValuePair<Guid, List<Guid>> keyValuePair2 in this.Tree)
				{
					foreach (Guid guid in keyValuePair2.Value)
					{
						if (dictionary[guid] == null)
						{
							dictionary[guid] = new List<Guid>();
						}
						if (!dictionary[guid].Contains(keyValuePair2.Key))
						{
							dictionary[guid].Add(keyValuePair2.Key);
						}
					}
				}
				return dictionary;
			}

			// Token: 0x04011F09 RID: 73481
			private const int MAX_CORRELATION_NESTINGLEVEL = 32;

			// Token: 0x04011F0A RID: 73482
			private int m_depth;

			// Token: 0x04011F0B RID: 73483
			protected internal readonly Dictionary<string, Dictionary<Guid, string>> Data = new Dictionary<string, Dictionary<Guid, string>>(StringComparer.OrdinalIgnoreCase);

			// Token: 0x04011F0C RID: 73484
			protected internal readonly Dictionary<Guid, List<Guid>> Tree = new Dictionary<Guid, List<Guid>>();
		}
	}
}
