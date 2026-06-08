using System;

namespace Microsoft.Office.Server.Search.Connector;

internal class AccessDeniedException : SearchException
{
	internal AccessDeniedException(string message)
		: base(ErrorCode.PRTH_E_ACCESS_DENIED, message)
	{
	}

	internal AccessDeniedException(Exception innerException, string message)
		: base(ErrorCode.PRTH_E_ACCESS_DENIED, message, innerException)
	{
	}
}
