using System;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

public sealed class SendMailMessageResponse
{
	public SendMailMessageResponseCode ResponseCode { get; set; }

	public Exception InnerException { get; set; }
}
