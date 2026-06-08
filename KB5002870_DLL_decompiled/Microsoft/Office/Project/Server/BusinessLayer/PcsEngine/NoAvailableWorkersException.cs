using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[Serializable]
public class NoAvailableWorkersException : PcsManagerException
{
	public NoAvailableWorkersException()
	{
	}

	public NoAvailableWorkersException(string errorMessage)
		: base(errorMessage)
	{
	}

	public NoAvailableWorkersException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected NoAvailableWorkersException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
