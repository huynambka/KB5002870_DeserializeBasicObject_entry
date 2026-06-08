using System;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Services.BackgroundTasks;

internal sealed class TaskThreadCollection
{
	private List<TaskThread> m_list = new List<TaskThread>();

	private LockInfo m_lock = new LockInfo();

	internal void Add(TaskThread thread)
	{
		using (new ExcelServerLock(m_lock))
		{
			if (Contains(thread.Name))
			{
				throw new ArgumentException("A thread by this name has already been added.");
			}
			m_list.Add(thread);
		}
	}

	internal bool Contains(string name)
	{
		TaskThread taskThread;
		using (new ExcelServerLock(m_lock))
		{
			taskThread = m_list.Find((TaskThread taskThread2) => taskThread2.Name.Equals(name, StringComparison.Ordinal));
		}
		return taskThread != null;
	}

	internal TaskThread[] ToArray()
	{
		using (new ExcelServerLock(m_lock))
		{
			return m_list.ToArray();
		}
	}
}
