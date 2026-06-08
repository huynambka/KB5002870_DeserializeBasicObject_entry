using System.Diagnostics;
using Validation;

namespace System.Collections.Immutable;

internal class ImmutableSortedSetDebuggerProxy<T>
{
	private readonly ImmutableSortedSet<T> _set;

	private T[] _contents;

	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	public T[] Contents
	{
		get
		{
			if (_contents == null)
			{
				_contents = _set.ToArray(_set.Count);
			}
			return _contents;
		}
	}

	public ImmutableSortedSetDebuggerProxy(ImmutableSortedSet<T> set)
	{
		Requires.NotNull(set, "set");
		_set = set;
	}
}
