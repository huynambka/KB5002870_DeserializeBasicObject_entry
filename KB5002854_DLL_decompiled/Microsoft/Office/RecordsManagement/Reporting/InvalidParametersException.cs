using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.RecordsManagement.Reporting;

[Serializable]
public class InvalidParametersException : Exception
{
	internal InvalidParametersException()
	{
	}

	internal InvalidParametersException(SerializationInfo si, StreamingContext sc)
		: base(si, sc)
	{
	}

	internal InvalidParametersException(string message)
		: base(message)
	{
	}
}
