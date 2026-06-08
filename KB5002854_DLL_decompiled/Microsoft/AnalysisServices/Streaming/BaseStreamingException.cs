using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices.Streaming;

[Serializable]
public abstract class BaseStreamingException : Exception, ISerializable
{
	private const int BaseHRFacilityCode = -1052966912;

	protected abstract int StreamingHResultCode { get; }

	internal BaseStreamingException()
	{
		InitializeHResult();
	}

	internal BaseStreamingException(string message)
		: base(message)
	{
		InitializeHResult();
	}

	internal BaseStreamingException(string message, Exception innerException)
		: base(message, innerException)
	{
		InitializeHResult();
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	internal BaseStreamingException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		InitializeHResult();
	}

	internal static int GetHResultFromCode(int hResultCode)
	{
		return -1052966912 + hResultCode;
	}

	private void InitializeHResult()
	{
		base.HResult = GetHResultFromCode(StreamingHResultCode);
	}
}
