using System.Diagnostics;
using System.Linq;
using Validation;

namespace System.Collections.Immutable;

internal class ImmutableStackDebuggerProxy<T>
{
	private readonly ImmutableStack<T> _stack;

	private T[] _contents;

	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	public T[] Contents
	{
		get
		{
			if (_contents == null)
			{
				_contents = _stack.ToArray();
			}
			return _contents;
		}
	}

	public ImmutableStackDebuggerProxy(ImmutableStack<T> stack)
	{
		Requires.NotNull(stack, "stack");
		_stack = stack;
	}
}
