using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server;

internal sealed class ExcelServerLock : MandatoryUsingObject, IDisposable
{
	internal class SavedLockInfo
	{
		private int m_id;

		private StackTrace m_stack;

		private string m_stringTrace;

		internal int Id => m_id;

		internal string StackTrace
		{
			get
			{
				if (m_stringTrace == null)
				{
					m_stringTrace = new HelperMethods.ExcelServerStackTracer(m_stack).ToString();
				}
				return m_stringTrace;
			}
		}

		internal SavedLockInfo(ILockInfo info)
		{
			m_id = info.Id;
			m_stack = new StackTrace(2, fNeedFileInfo: true);
		}

		public override bool Equals(object obj)
		{
			if (!(obj is SavedLockInfo savedLockInfo))
			{
				return false;
			}
			return savedLockInfo.m_id == m_id;
		}

		public override int GetHashCode()
		{
			return m_id;
		}
	}

	internal class Pattern
	{
		private List<SavedLockInfo> m_pattern;

		private int? m_hash;

		internal int Count => m_pattern.Count;

		internal SavedLockInfo this[int i] => m_pattern[i];

		internal Pattern()
		{
			m_pattern = new List<SavedLockInfo>(10);
		}

		private Pattern(List<SavedLockInfo> pattern)
		{
			m_pattern = pattern;
		}

		public override int GetHashCode()
		{
			if (m_hash.HasValue)
			{
				return m_hash.Value;
			}
			uint num = 0u;
			for (int i = 0; i < m_pattern.Count / 2; i++)
			{
				SavedLockInfo savedLockInfo = m_pattern[i * 2];
				SavedLockInfo savedLockInfo2 = m_pattern[i * 2 + 1];
				uint num2 = (uint)(savedLockInfo?.Id ?? 0);
				uint num3 = (uint)(savedLockInfo2?.Id ?? 0);
				num = ((num2 <= 65535 && num3 <= 65535) ? (num ^ (num2 | (num3 << 16))) : (num ^ (num2 ^ num3)));
			}
			if (m_pattern.Count % 2 == 1 && m_pattern[m_pattern.Count - 1] != null)
			{
				num ^= (uint)m_pattern[m_pattern.Count - 1].Id;
			}
			m_hash = (int)num;
			return m_hash.Value;
		}

		public override bool Equals(object obj)
		{
			if (!(obj is Pattern pattern))
			{
				return false;
			}
			if (pattern.m_pattern.Count != m_pattern.Count)
			{
				return false;
			}
			if (pattern.GetHashCode() != GetHashCode())
			{
				return false;
			}
			for (int i = 0; i < m_pattern.Count; i++)
			{
				if (m_pattern[i] == null)
				{
					return object.ReferenceEquals(m_pattern[i], pattern.m_pattern[i]);
				}
				if (!m_pattern[i].Equals(pattern.m_pattern[i]))
				{
					return false;
				}
			}
			return true;
		}

		internal Pattern Clone()
		{
			return new Pattern(new List<SavedLockInfo>(m_pattern));
		}

		internal void AddLock(ILockInfo info)
		{
			foreach (SavedLockInfo item2 in m_pattern)
			{
				if (item2 != null && item2.Id == info.Id)
				{
					info = null;
					break;
				}
			}
			SavedLockInfo item = null;
			if (info != null)
			{
				item = new SavedLockInfo(info);
			}
			m_pattern.Add(item);
			m_hash = null;
		}

		internal void RemoveLastLock(ILockInfo info)
		{
			if (m_pattern.Count == 0)
			{
				throw new LocksOutOfOrder();
			}
			SavedLockInfo savedLockInfo = m_pattern[m_pattern.Count - 1];
			if (savedLockInfo != null && savedLockInfo.Id != info.Id)
			{
				throw new LocksOutOfOrder();
			}
			m_pattern.RemoveAt(m_pattern.Count - 1);
			m_hash = null;
		}
	}

	private class LocksOutOfOrder : Exception
	{
		internal LocksOutOfOrder()
			: base("Locks were taken or released out of order!")
		{
		}
	}

	private const int InitialLockListSize = 20;

	private static LocalDataStoreSlot s_slot = Thread.AllocateDataSlot();

	private static Dictionary<Pattern, Pattern> s_patternList = new Dictionary<Pattern, Pattern>();

	private ILockInfo m_lockInfo;

	private static Pattern CurrentPattern
	{
		get
		{
			Pattern pattern = null;
			try
			{
				pattern = (Pattern)Thread.GetData(s_slot);
				if (pattern == null)
				{
					pattern = new Pattern();
					Thread.SetData(s_slot, pattern);
				}
			}
			catch (Exception)
			{
			}
			return pattern;
		}
	}

	public ExcelServerLock(ILockInfo lockInfo, int milliseconds)
	{
		m_lockInfo = lockInfo;
		TryEnter(m_lockInfo, milliseconds);
	}

	public ExcelServerLock(ILockInfo lockInfo)
		: this(lockInfo, 540000)
	{
	}

	void IDisposable.Dispose()
	{
		GC.SuppressFinalize(this);
		if (m_lockInfo != null)
		{
			Exit(m_lockInfo);
			m_lockInfo = null;
		}
	}

	internal static void TryEnter(ILockInfo lockObject, int millisecondsTimeout)
	{
		int tickCount = Environment.TickCount;
		if (Monitor.TryEnter(lockObject, millisecondsTimeout))
		{
			return;
		}
		int num = Environment.TickCount - tickCount;
		if (num < 1000 && millisecondsTimeout >= 1000)
		{
			ULS.ShipAssertTag(5276513u, UlsInformation.CalculationServer, condition: false);
			Thread.Sleep(500);
			if (!Monitor.TryEnter(lockObject, millisecondsTimeout))
			{
				throw new TimeoutException();
			}
		}
		throw new TimeoutException();
	}

	internal static void TryEnter(ILockInfo lockObject)
	{
		TryEnter(lockObject, 540000);
	}

	internal static void Exit(ILockInfo lockObject)
	{
		Monitor.Exit(lockObject);
	}

	[Conditional("DEBUG")]
	internal static void AnalyzeLocks()
	{
		LockAnalysisTree lockAnalysisTree = new LockAnalysisTree();
		Pattern[] array;
		lock (s_patternList)
		{
			ULS.SendTraceTag(5276514u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Analyzing {0} lock patterns.", s_patternList.Count);
			array = new Pattern[s_patternList.Count];
			s_patternList.Values.CopyTo(array, 0);
		}
		ULS.SendTraceTag(5276515u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Building lock tree...");
		Pattern[] array2 = array;
		foreach (Pattern pattern in array2)
		{
			LockAnalysisTree.LockNode dependant = null;
			for (int j = 0; j < pattern.Count; j++)
			{
				SavedLockInfo savedLockInfo = pattern[j];
				if (savedLockInfo != null)
				{
					dependant = lockAnalysisTree.AddDepending(savedLockInfo, dependant);
				}
			}
		}
		ULS.SendTraceTag(5276544u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Searching for circular locks.");
		lockAnalysisTree.FindCircularLocks();
		ULS.SendTraceTag(5276545u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Finished search.");
	}

	[Conditional("DEBUG")]
	internal static void PushLock(ILockInfo newLock)
	{
		Pattern currentPattern = CurrentPattern;
		if (currentPattern == null)
		{
			return;
		}
		currentPattern.AddLock(newLock);
		lock (s_patternList)
		{
			if (!s_patternList.ContainsKey(currentPattern))
			{
				Pattern pattern = currentPattern.Clone();
				s_patternList.Add(pattern, pattern);
			}
		}
	}

	[Conditional("DEBUG")]
	internal static void PopLock(ILockInfo lockObject)
	{
		CurrentPattern?.RemoveLastLock(lockObject);
	}
}
