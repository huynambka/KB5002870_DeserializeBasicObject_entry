using System;

namespace Microsoft.SharePoint.Likes;

internal class SPLikeException : Exception
{
	internal SPLikeErrorCode ErrorCode { get; private set; }

	internal SPLikeException(string message, SPLikeErrorCode errorCode)
		: base(message)
	{
		ErrorCode = errorCode;
	}
}
