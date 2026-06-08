using System;
using System.Threading;

namespace Microsoft.SharePoint.Administration.Backup;

internal sealed class BackupThreadPool
{
	private const int MaxThreads = 10;

	private BackupThread[] m_ThreadPool;

	private bool m_HasFailure;

	internal BackupThread[] Threads => m_ThreadPool;

	public bool HasFailure
	{
		get
		{
			return m_HasFailure;
		}
		set
		{
			m_HasFailure = value;
		}
	}

	public int Count => Threads.Length;

	public BackupThreadPool(int value)
	{
		if (value < 1 || value > 10)
		{
			throw new ArgumentOutOfRangeException();
		}
		m_ThreadPool = new BackupThread[value];
	}

	public void Add(BackupThread newThread)
	{
		if (newThread.Node.CurrentPhase != SPBackupRestorePhaseType.Error)
		{
			WaitForOne();
			int num = EmptySpace();
			Threads[num] = newThread;
			newThread.Index = num;
			newThread.ThreadPool = this;
			newThread.Start();
		}
	}

	public bool IsEmpty()
	{
		for (int i = 0; i < Count; i++)
		{
			if (Threads[i] != null)
			{
				return false;
			}
		}
		return true;
	}

	public void WaitForOne()
	{
		while (EmptySpace() == -1)
		{
			Sleep();
		}
	}

	public void WaitForAll()
	{
		while (!IsEmpty())
		{
			Sleep();
		}
	}

	private int EmptySpace()
	{
		for (int i = 0; i < Count; i++)
		{
			if (Threads[i] == null)
			{
				return i;
			}
		}
		return -1;
	}

	private void Sleep()
	{
		Thread.Sleep(10);
	}
}
