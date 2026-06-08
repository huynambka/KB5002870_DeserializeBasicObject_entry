using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[Serializable]
public class ProjectEngineUpdateException : PcsManagerException
{
	public ProjectEngineUpdateException()
	{
	}

	public ProjectEngineUpdateException(string errorMessage)
		: base(errorMessage)
	{
	}

	public ProjectEngineUpdateException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected ProjectEngineUpdateException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
