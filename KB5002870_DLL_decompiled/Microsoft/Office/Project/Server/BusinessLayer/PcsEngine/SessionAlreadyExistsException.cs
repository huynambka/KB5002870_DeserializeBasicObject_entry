using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[Serializable]
public class SessionAlreadyExistsException : ProjectEngineUpdateException
{
	public SessionAlreadyExistsException()
	{
	}

	public SessionAlreadyExistsException(string errorMessage)
		: base(errorMessage)
	{
	}

	public SessionAlreadyExistsException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected SessionAlreadyExistsException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
