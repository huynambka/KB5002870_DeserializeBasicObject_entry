using System;
using System.Diagnostics;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient.MsoID;

[Serializable]
internal sealed class IDCRLException : Exception
{
	internal int errorCode;

	internal string errorMsg;

	internal string customMessage = "IDCRL Exception";

	internal int ErrorCode => errorCode;

	internal string ErrorMessage => errorMsg;

	internal IDCRLException(string message)
		: base(message)
	{
	}

	internal IDCRLException(int errorcode, string message, Exception innerException)
		: base(message, innerException)
	{
		SetException(errorcode);
	}

	internal IDCRLException(int errorcode)
	{
		SetException(errorcode);
	}

	private void SetException(int errorcode)
	{
		errorCode = errorcode;
		base.HResult = errorcode;
		StackTrace stackTrace = new StackTrace();
		string name = stackTrace.GetFrame(2).GetMethod().Name;
		string text = customMessage + " In Method: " + name + " \r\nIDCRL ErrorCode : " + errorcode.ToString("X", CultureInfo.InvariantCulture);
		errorMsg = text;
	}
}
