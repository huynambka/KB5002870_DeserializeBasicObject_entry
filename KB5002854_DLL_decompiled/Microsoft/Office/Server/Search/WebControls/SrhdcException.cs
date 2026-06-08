using System;

namespace Microsoft.Office.Server.Search.WebControls;

internal class SrhdcException : Exception
{
	private int errorCode;

	public int ErrorCode => errorCode;

	public SrhdcException(string message, int hresult)
		: base(message)
	{
		errorCode = hresult;
	}

	public SrhdcException(string message, Exception innerException, int hresult)
		: base(message, innerException)
	{
		errorCode = hresult;
	}
}
