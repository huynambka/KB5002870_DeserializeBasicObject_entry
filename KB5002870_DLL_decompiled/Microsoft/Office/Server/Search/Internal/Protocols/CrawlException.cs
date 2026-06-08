using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols;

[ComVisible(false)]
internal class CrawlException : ApplicationException
{
	internal uint ExceptionCode { get; set; }

	internal CrawlException(string message)
		: this(0u, message)
	{
	}

	internal CrawlException(uint exceptionCode, string message)
		: base(message)
	{
		ExceptionCode = exceptionCode;
	}
}
