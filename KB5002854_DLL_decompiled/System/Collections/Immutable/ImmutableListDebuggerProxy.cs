using System.Diagnostics;
using Validation;

namespace System.Collections.Immutable;

internal class ImmutableListDebuggerProxy<T>
{
	private readonly ImmutableList<T> _list;

	private T[] _cachedContents;

	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	public T[] Contents
	{
		get
		{
			if (_cachedContents == null)
			{
				_cachedContents = _list.ToArray(_list.Count);
			}
			return _cachedContents;
		}
	}

	public ImmutableListDebuggerProxy(ImmutableList<T> list)
	{
		Requires.NotNull(list, "list");
		_list = list;
	}
}
