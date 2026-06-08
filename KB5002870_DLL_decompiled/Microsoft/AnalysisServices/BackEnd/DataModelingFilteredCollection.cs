using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public class DataModelingFilteredCollection<OBJ, SOURCE> where OBJ : IDataModelingCompatibilityObject where SOURCE : IEnumerable<OBJ>
{
	private IDataModelingCompatibilityFilter filter;

	private SOURCE source;

	private List<OBJ> filtered;

	private bool isFilteredDirty;

	private object filteredLock = new object();

	private object sourceLock = new object();

	protected SOURCE Source => source;

	protected IList<OBJ> Filtered
	{
		get
		{
			lock (filteredLock)
			{
				if (filtered != null && !isFilteredDirty)
				{
					return filtered;
				}
				filtered = new List<OBJ>();
				lock (sourceLock)
				{
					foreach (OBJ item in source)
					{
						if (IsValid(item))
						{
							filtered.Add(item);
						}
					}
				}
				isFilteredDirty = false;
				return filtered;
			}
		}
	}

	protected DataModelingFilteredCollection(IDataModelingCompatibilityFilter filter, SOURCE source)
	{
		this.filter = filter;
		this.source = source;
		filtered = null;
	}

	protected virtual bool IsValid(IDataModelingCompatibilityObject obj)
	{
		if (filter != null)
		{
			return filter.IsValid(obj);
		}
		return true;
	}

	protected bool IsFiltered(OBJ obj)
	{
		lock (filteredLock)
		{
			return Filtered.Contains(obj);
		}
	}

	protected virtual void ResetFilteredList()
	{
		lock (filteredLock)
		{
			isFilteredDirty = true;
		}
	}

	protected void ExecuteAndReset(Action action, bool takeLock = true)
	{
		try
		{
			if (takeLock)
			{
				lock (sourceLock)
				{
					action();
					return;
				}
			}
			action();
		}
		finally
		{
			ResetFilteredList();
		}
	}

	protected T ExecuteAndReset<T>(Func<T> action, bool takeLock = true)
	{
		try
		{
			if (takeLock)
			{
				lock (sourceLock)
				{
					return action();
				}
			}
			return action();
		}
		finally
		{
			ResetFilteredList();
		}
	}
}
