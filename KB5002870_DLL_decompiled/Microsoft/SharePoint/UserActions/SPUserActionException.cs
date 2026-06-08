using System;

namespace Microsoft.SharePoint.UserActions;

internal class SPUserActionException : Exception
{
	internal SPUserActionErrorCode ErrorCode { get; private set; }

	internal SPUserActionException(string message, SPUserActionErrorCode errorCode)
		: base(message)
	{
		ErrorCode = errorCode;
	}
}
