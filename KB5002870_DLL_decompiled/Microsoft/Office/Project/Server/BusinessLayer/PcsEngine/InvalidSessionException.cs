using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[Serializable]
public class InvalidSessionException : PcsManagerException
{
	public Guid WorkerGuid { get; private set; }

	public Guid TrackingGuid { get; private set; }

	public InvalidSessionException()
	{
	}

	public InvalidSessionException(string message)
		: base(message)
	{
	}

	public InvalidSessionException(string message, Guid workerGuid, Guid trackingGuid)
		: base(message)
	{
		WorkerGuid = workerGuid;
		TrackingGuid = trackingGuid;
	}

	public InvalidSessionException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected InvalidSessionException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
