using System;

namespace Microsoft.AnalysisServices.Streaming.Azure;

[Serializable]
public sealed class StreamingNativeException : BaseStreamingException
{
	private readonly int m_hResult;

	protected override int StreamingHResultCode => m_hResult;

	public StreamingNativeException(ErrorCode errorCode, string errorDescription, bool isRetryExceeded, Exception inner = null)
		: base(errorDescription, inner)
	{
		m_hResult = (int)errorCode;
		if (isRetryExceeded)
		{
			m_hResult += 100;
		}
	}
}
