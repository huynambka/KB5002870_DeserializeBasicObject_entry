using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.RecordsManagement.Reporting;

[Serializable]
public class InvalidQueryException : Exception
{
	internal InvalidQueryException()
	{
	}

	internal InvalidQueryException(SerializationInfo si, StreamingContext sc)
		: base(si, sc)
	{
	}

	internal InvalidQueryException(string message)
		: base(message)
	{
	}
}
