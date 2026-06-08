using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Http.Properties;

namespace System.Web.Http.Filters;

public class HttpFilterCollection : IEnumerable<FilterInfo>, IEnumerable
{
	private readonly List<FilterInfo> _filters = new List<FilterInfo>();

	public int Count => _filters.Count;

	public void Add(IFilter filter)
	{
		if (filter == null)
		{
			throw Error.ArgumentNull("filter");
		}
		_filters.Add(CreateFilterInfo(filter));
	}

	public void AddRange(IEnumerable<IFilter> filters)
	{
		if (filters == null)
		{
			throw Error.ArgumentNull("filters");
		}
		IFilter[] array = filters.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SRResources.CollectionParameterContainsNullElement, new object[1] { "filters" }), "filters");
			}
		}
		for (int j = 0; j < array.Length; j++)
		{
			_filters.Add(CreateFilterInfo(array[j]));
		}
	}

	private static FilterInfo CreateFilterInfo(IFilter filter)
	{
		return new FilterInfo(filter, FilterScope.Global);
	}

	public void Clear()
	{
		_filters.Clear();
	}

	public bool Contains(IFilter filter)
	{
		return _filters.Any((FilterInfo f) => f.Instance == filter);
	}

	public IEnumerator<FilterInfo> GetEnumerator()
	{
		return _filters.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Remove(IFilter filter)
	{
		_filters.RemoveAll((FilterInfo f) => f.Instance == filter);
	}
}
