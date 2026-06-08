using System;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

[Serializable]
public class BpmWebPartException : BpmException
{
	public BpmWebPartException(Exception ex)
		: base(ex?.Message, ex)
	{
	}

	public BpmWebPartException(string message)
		: base(message)
	{
	}

	public BpmWebPartException(string message, Exception e)
		: base(message, e)
	{
	}

	public BpmWebPartException(string message, ErrorCode errorCode)
		: base(message, errorCode)
	{
	}//IL_0002: Unknown result type (might be due to invalid IL or missing references)


	public BpmWebPartException(string message, Exception ex, ErrorCode errorCode)
		: base(message, ex, errorCode)
	{
	}//IL_0003: Unknown result type (might be due to invalid IL or missing references)

}
