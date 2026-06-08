using System;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Connector;

[Serializable]
public abstract class SearchException : Exception
{
	public int AssociatedHResult => base.HResult;

	protected SearchException(ErrorCode errorCode)
	{
		base.HResult = (int)errorCode;
	}

	protected SearchException(ErrorCode errorCode, string message)
		: base(message)
	{
		base.HResult = (int)errorCode;
	}

	protected SearchException(ErrorCode errorCode, string message, Exception innerException)
		: base(message, innerException)
	{
		base.HResult = (int)errorCode;
	}

	protected static string FormatError(string message, params object[] args)
	{
		return string.Format(CultureInfo.CurrentUICulture, message, args);
	}
}
