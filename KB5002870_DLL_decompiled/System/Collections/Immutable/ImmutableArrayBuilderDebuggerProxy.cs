using System.Diagnostics;

namespace System.Collections.Immutable;

internal sealed class ImmutableArrayBuilderDebuggerProxy<T>
{
	private readonly ImmutableArray<T>.Builder _builder;

	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	public T[] A => _builder.ToArray();

	public ImmutableArrayBuilderDebuggerProxy(ImmutableArray<T>.Builder builder)
	{
		_builder = builder;
	}
}
