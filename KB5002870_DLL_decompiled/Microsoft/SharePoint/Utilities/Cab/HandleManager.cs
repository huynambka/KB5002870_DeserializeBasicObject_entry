using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities.Cab;

internal sealed class HandleManager<T> where T : class
{
	private List<T> handles;

	internal T this[int handle]
	{
		get
		{
			if (handle > 0 && handle <= handles.Count)
			{
				return handles[handle - 1];
			}
			return null;
		}
	}

	internal HandleManager()
	{
		handles = new List<T>();
	}

	internal int AllocHandle(T obj)
	{
		handles.Add(obj);
		return handles.Count;
	}

	internal void FreeHandle(int handle)
	{
		if (handle > 0 && handle <= handles.Count)
		{
			handles[handle - 1] = null;
		}
	}
}
