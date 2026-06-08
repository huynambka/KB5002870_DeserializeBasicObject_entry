using System;

namespace Microsoft.SharePoint.DocumentPreview;

internal class RemotePreviewServiceBadGatewayException : Exception
{
	public RemotePreviewServiceBadGatewayException(Exception innerException)
		: base(innerException.Message, innerException)
	{
	}

	public RemotePreviewServiceBadGatewayException()
	{
	}
}
