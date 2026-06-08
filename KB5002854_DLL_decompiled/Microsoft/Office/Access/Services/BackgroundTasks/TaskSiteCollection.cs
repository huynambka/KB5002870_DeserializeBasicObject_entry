using System;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Services.BackgroundTasks;

internal sealed class TaskSiteCollection
{
	private List<TaskSite> m_list = new List<TaskSite>();

	private LockInfo m_lock = new LockInfo();

	private int m_version;

	internal int Version => m_version;

	private List<TaskSite> TaskSites => m_list;

	internal void Add(TaskSite newSite)
	{
		using (new ExcelServerLock(m_lock))
		{
			if (Contains(newSite.Name))
			{
				throw new ArgumentException("A task with the same name already exists in this collection.");
			}
			TaskSites.Add(newSite);
			UnsafeBumpVersion();
		}
	}

	internal bool Contains(string name)
	{
		TaskSite taskSite;
		using (new ExcelServerLock(m_lock))
		{
			taskSite = TaskSites.Find((TaskSite site) => site.Name.Equals(name, StringComparison.Ordinal));
		}
		return taskSite != null;
	}

	internal TaskSite[] ToArray(ref int version)
	{
		TaskSite[] array = null;
		using (new ExcelServerLock(m_lock))
		{
			array = m_list.ToArray();
			version = Version;
			return array;
		}
	}

	private void UnsafeBumpVersion()
	{
		m_version++;
	}
}
