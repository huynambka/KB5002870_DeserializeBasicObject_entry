using System;

namespace Cobalt.Base.Graphing;

[Serializable]
public class GraphRefCountingError : Exception
{
	public GraphRefCountingError()
	{
	}

	public GraphRefCountingError(string message)
		: base(message)
	{
	}
}
