using System.Diagnostics;
using Validation;

namespace System.Collections.Immutable;

internal class ImmutableHashSetDebuggerProxy<T>
{
	private readonly ImmutableHashSet<T> _set;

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

	public ImmutableHashSetDebuggerProxy(ImmutableHashSet<T> set)
	{
		Requires.NotNull(set, "set");
		_set = set;
	}
}
