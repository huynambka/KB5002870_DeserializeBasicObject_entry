namespace Microsoft.SharePoint.SoapServer;

internal class ErrorCodeAndString
{
	private int m_ErrorCode;

	private string m_errorString;

	public string ErrorString => m_errorString;

	public int ErrorCode => m_ErrorCode;

	internal ErrorCodeAndString(int errorCode, string errorString)
	{
		m_ErrorCode = errorCode;
		m_errorString = errorString;
	}
}
