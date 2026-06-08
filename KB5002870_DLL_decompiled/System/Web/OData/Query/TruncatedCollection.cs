using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace System.Web.OData.Query;

public class TruncatedCollection<T> : List<T>, ITruncatedCollection, IEnumerable<T>, ICountOptionCollection, IEnumerable
{
	private const int MinPageSize = 1;

	private bool _isTruncated;

	private int _pageSize;

	private long? _totalCount;

	public int PageSize => _pageSize;

	public bool IsTruncated => _isTruncated;

	public long? TotalCount => _totalCount;

	public TruncatedCollection(IEnumerable<T> source, int pageSize)
		: base(source.Take(checked(pageSize + 1)))
	{
		Initialize(pageSize);
	}

	public TruncatedCollection(IQueryable<T> source, int pageSize)
		: base((IEnumerable<T>)source.Take(checked(pageSize + 1)))
	{
		Initialize(pageSize);
	}

	public TruncatedCollection(IEnumerable<T> source, int pageSize, long? totalCount)
		: base((pageSize > 0) ? source.Take(checked(pageSize + 1)) : source)
	{
		if (pageSize > 0)
		{
			Initialize(pageSize);
		}
		_totalCount = totalCount;
	}

	public TruncatedCollection(IQueryable<T> source, int pageSize, long? totalCount)
		: base((IEnumerable<T>)((pageSize > 0) ? source.Take(checked(pageSize + 1)) : source))
	{
		if (pageSize > 0)
		{
			Initialize(pageSize);
		}
		_totalCount = totalCount;
	}

	private void Initialize(int pageSize)
	{
		if (pageSize < 1)
		{
			throw Error.ArgumentMustBeGreaterThanOrEqualTo("pageSize", pageSize, 1);
		}
		_pageSize = pageSize;
		if (base.Count > pageSize)
		{
			_isTruncated = true;
			RemoveAt(base.Count - 1);
		}
	}
}
