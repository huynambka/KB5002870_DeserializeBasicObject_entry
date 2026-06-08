using System;

namespace Cobalt.Base.Graphing;

[Serializable]
public class GraphCycleException : Exception
{
	public GraphCycleException()
	{
	}

	public GraphCycleException(string message)
		: base(message)
	{
	}
}
