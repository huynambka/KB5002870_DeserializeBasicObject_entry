using System;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[Serializable]
public class WorkerLoadFailedException : PcsManagerException
{
	public PSErrorID ErrorID { get; private set; }

	public WorkerLoadFailedException()
	{
	}

	public WorkerLoadFailedException(string errorMessage, PSErrorID errorId)
		: base(errorMessage)
	{
		ErrorID = errorId;
	}

	public WorkerLoadFailedException(string message, PSErrorID errorId, Exception innerException)
		: base(message, innerException)
	{
		ErrorID = errorId;
	}

	protected WorkerLoadFailedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
