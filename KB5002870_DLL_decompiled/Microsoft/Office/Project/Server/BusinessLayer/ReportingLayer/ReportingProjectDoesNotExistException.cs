using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

[Serializable]
internal class ReportingProjectDoesNotExistException : Exception
{
	internal ReportingProjectDoesNotExistException()
	{
	}

	internal ReportingProjectDoesNotExistException(string message)
		: base(message)
	{
	}

	internal ReportingProjectDoesNotExistException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected ReportingProjectDoesNotExistException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
