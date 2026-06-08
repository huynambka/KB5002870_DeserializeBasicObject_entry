using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.SoapServer;

internal class SoapErrors
{
	internal enum SoapErrorsEnum
	{
		SoapXmlArgumentError,
		SoapParameterError,
		SoapXmlArgumentTypeError,
		SoapMethodNoID,
		SoapMethodDuplicateID,
		ViewGone,
		ListGone,
		SoapFieldNotFound,
		SoapInvalidYear,
		CheckInWithMissingFields
	}

	private static string[] s_errorIDS = new string[10] { "SoapXmlArgumentError", "SoapParameterError", "SoapXmlArgumentTypeError", "SoapMethodNoID", "SoapMethodDuplicateID", "ViewGone", "ListGone", "SoapFieldNotFound", "SoapInvalidYear", "CheckInWithMissingFields" };

	private static readonly int s_errorRangeStart = -2113929216;

	internal static ErrorCodeAndString GetErrorInfo(SoapErrorsEnum errorEnum)
	{
		return new ErrorCodeAndString((int)(s_errorRangeStart + errorEnum), SPResource.GetString(s_errorIDS[(int)errorEnum]));
	}

	public static COMException MakeCOMException(SoapErrorsEnum error, object[] args)
	{
		ErrorCodeAndString errorInfo = GetErrorInfo(error);
		string message = string.Format(errorInfo.ErrorString, args);
		return new COMException(message, errorInfo.ErrorCode);
	}
}
