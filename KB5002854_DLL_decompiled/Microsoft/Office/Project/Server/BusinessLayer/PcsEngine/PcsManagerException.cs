using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[Serializable]
public class PcsManagerException : Exception
{
	public PcsManagerException()
	{
	}

	public PcsManagerException(string message)
		: base(message)
	{
	}

	public PcsManagerException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected PcsManagerException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
