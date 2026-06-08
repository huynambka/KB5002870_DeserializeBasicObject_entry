using System.Diagnostics;
using System.Linq;

namespace System.Collections.Immutable;

internal class ImmutableQueueDebuggerProxy<T>
{
	private readonly ImmutableQueue<T> _queue;

	private T[] _contents;

	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	public T[] Contents
	{
		get
		{
			if (_contents == null)
			{
				_contents = _queue.ToArray();
			}
			return _contents;
		}
	}

	public ImmutableQueueDebuggerProxy(ImmutableQueue<T> queue)
	{
		_queue = queue;
	}
}
