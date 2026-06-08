using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices.BackEnd;

[Serializable]
public class StorageException : Exception
{
	public int ErrorCode { get; private set; }

	public Dictionary<string, string> Errors { get; private set; }

	public StorageSRData SRData { get; private set; }

	public StorageException()
	{
	}

	public StorageException(string message)
		: base(message)
	{
	}

	public StorageException(string message, int errorCode)
		: base(message)
	{
		ErrorCode = errorCode;
	}

	public StorageException(string message, Dictionary<string, string> errors)
		: base(message)
	{
		Errors = errors;
	}

	public StorageException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public StorageException(StorageSRData data)
		: base(null)
	{
		SRData = data;
	}

	public StorageException(StorageSRData data, Exception innerException)
		: base(null, innerException)
	{
		SRData = data;
	}

	protected StorageException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info.AddValue("SRData", SRData);
	}
}
