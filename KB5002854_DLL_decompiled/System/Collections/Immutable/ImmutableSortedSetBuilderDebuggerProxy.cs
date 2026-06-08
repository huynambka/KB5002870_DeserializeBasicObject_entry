using System.Diagnostics;
using Validation;

namespace System.Collections.Immutable;

internal class ImmutableSortedSetBuilderDebuggerProxy<T>
{
	private readonly ImmutableSortedSet<T>.Builder _set;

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

	public ImmutableSortedSetBuilderDebuggerProxy(ImmutableSortedSet<T>.Builder builder)
	{
		Requires.NotNull(builder, "builder");
		_set = builder;
	}
}
