using System;

namespace Microsoft.SharePoint.DocumentPreview;

internal class RemotePreviewServiceException : Exception
{
	public RemotePreviewServiceException(Exception innerException)
		: base(innerException.Message, innerException)
	{
	}

	public RemotePreviewServiceException()
	{
	}
}
