using System;

namespace Microsoft.SharePoint.Comments;

internal class SPCommentException : Exception
{
	internal SPCommentErrorCode ErrorCode { get; private set; }

	internal SPCommentException(string message, SPCommentErrorCode errorCode)
		: base(message)
	{
		ErrorCode = errorCode;
	}
}
