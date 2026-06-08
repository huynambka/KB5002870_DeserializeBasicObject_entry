using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class FilteredView<TFiltered, TBase> : IDataModelingObjectCollection<TFiltered>, ICollection<TFiltered>, IEnumerable<TFiltered>, IEnumerable where TFiltered : TBase where TBase : IDataModelingObject
{
	private IDataModelingObjectCollection<TBase> baseList;

	private Func<TFiltered, bool> userFilter;

	private Func<TBase, bool> typeFilter;

	private Func<TBase, bool> combinedFilter;

	public TFiltered this[string name]
	{
		get
		{
			TBase val = baseList[name];
			if (!combinedFilter(val))
			{
				throw new ArgumentOutOfRangeException("name");
			}
			return (TFiltered)(object)val;
		}
	}

	public DataModelingSandbox Sandbox => baseList.Sandbox;

	public int Count => baseList.Count(combinedFilter);

	public bool IsReadOnly => baseList.IsReadOnly;

	public FilteredView(IDataModelingObjectCollection<TBase> list, Func<TFiltered, bool> memberFilter)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (memberFilter == null)
		{
			throw new ArgumentNullException("memberFilter");
		}
		baseList = list;
		userFilter = memberFilter;
		typeFilter = (TBase item) => item is TFiltered;
		combinedFilter = (TBase item) => typeFilter(item) && userFilter((TFiltered)(object)item);
	}

	public bool Contains(string name)
	{
		return baseList.Any((TBase item) => combinedFilter(item) && string.CompareOrdinal(item.Name, name) == 0);
	}

	public bool TryGetObject(string name, out TFiltered result)
	{
		result = (TFiltered)(object)baseList.FirstOrDefault((TBase item) => combinedFilter(item) && string.CompareOrdinal(item.Name, name) == 0);
		return result != null;
	}

	public bool Remove(string name)
	{
		if (TryGetObject(name, out var result))
		{
			return baseList.Remove((TBase)(object)result);
		}
		return false;
	}

	public void SuspendUpdate()
	{
		baseList.SuspendUpdate();
	}

	public void ResumeUpdate()
	{
		baseList.ResumeUpdate();
	}

	public void ResumeUpdate(SandboxUpdateOptions updateOptions)
	{
		baseList.ResumeUpdate(updateOptions);
	}

	public void UpdateNowOrLater()
	{
	}

	public void Add(TFiltered item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (!userFilter(item))
		{
			throw new ArgumentOutOfRangeException("item");
		}
		baseList.Add((TBase)(object)item);
	}

	public void Clear()
	{
		List<TBase> list = new List<TBase>(baseList.Where(combinedFilter));
		foreach (TBase item in list)
		{
			baseList.Remove(item);
		}
	}

	public bool Contains(TFiltered item)
	{
		if (!combinedFilter((TBase)(object)item))
		{
			return false;
		}
		return baseList.Contains((TBase)(object)item);
	}

	public void CopyTo(TFiltered[] array, int arrayIndex)
	{
		List<TFiltered> list = new List<TFiltered>(baseList.Where(combinedFilter).Cast<TFiltered>());
		list.CopyTo(array, arrayIndex);
	}

	public bool Remove(TFiltered item)
	{
		if (combinedFilter((TBase)(object)item))
		{
			return baseList.Remove((TBase)(object)item);
		}
		return false;
	}

	public IEnumerator<TFiltered> GetEnumerator()
	{
		return baseList.Where(combinedFilter).Cast<TFiltered>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return baseList.Where(combinedFilter).GetEnumerator();
	}
}
