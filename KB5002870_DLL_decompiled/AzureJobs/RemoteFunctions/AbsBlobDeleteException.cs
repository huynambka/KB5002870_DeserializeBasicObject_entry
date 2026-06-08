using System;
using System.Runtime.Serialization;

namespace AzureJobs.RemoteFunctions;

[Serializable]
public sealed class AbsBlobDeleteException : Exception
{
	public BlobDeleteError Reason { get; set; }

	public AbsBlobDeleteException()
		: this(null, BlobDeleteError.Unknown)
	{
	}

	public AbsBlobDeleteException(string message)
		: this(message, BlobDeleteError.Unknown)
	{
	}

	public AbsBlobDeleteException(BlobDeleteError reason)
		: this(null, reason)
	{
	}

	public AbsBlobDeleteException(string message, BlobDeleteError reason)
		: base(message)
	{
		Reason = reason;
	}

	public AbsBlobDeleteException(string message, Exception innerException)
		: this(message, innerException, BlobDeleteError.Unknown)
	{
	}

	public AbsBlobDeleteException(string message, Exception innerException, BlobDeleteError reason)
		: base(message, innerException)
	{
		Reason = reason;
	}

	private AbsBlobDeleteException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		Reason = BlobDeleteError.Unknown;
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
