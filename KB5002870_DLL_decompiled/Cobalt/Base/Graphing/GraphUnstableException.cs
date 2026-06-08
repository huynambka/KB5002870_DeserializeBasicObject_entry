using System;

namespace Cobalt.Base.Graphing;

[Serializable]
public class GraphUnstableException : Exception
{
	public GraphUnstableException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
