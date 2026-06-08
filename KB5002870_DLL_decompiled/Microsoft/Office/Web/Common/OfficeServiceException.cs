using System;

namespace Microsoft.Office.Web.Common;

public class OfficeServiceException : Exception
{
	public OfficeServiceException()
	{
	}

	public OfficeServiceException(string exceptionMessage)
		: base(exceptionMessage)
	{
	}

	public OfficeServiceException(string exceptionMessage, Exception innerException)
		: base(exceptionMessage, innerException)
	{
	}
}
