using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[Serializable]
public class DeniedByEventHandlerException : ProjectEngineUpdateException
{
	public DeniedByEventHandlerException()
	{
	}

	public DeniedByEventHandlerException(string errorMessage)
		: base(errorMessage)
	{
	}

	public DeniedByEventHandlerException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected DeniedByEventHandlerException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
