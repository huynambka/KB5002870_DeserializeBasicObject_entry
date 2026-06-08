using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.ClickPredict;

[Serializable]
public class ModelLoadException : Exception
{
	public ModelLoadException()
	{
	}

	public ModelLoadException(string message)
		: base(message)
	{
	}

	public ModelLoadException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected ModelLoadException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
