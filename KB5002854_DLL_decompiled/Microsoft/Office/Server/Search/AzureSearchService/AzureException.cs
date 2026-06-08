using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.AzureSearchService;

[ComVisible(false)]
internal class AzureException : ApplicationException
{
	internal uint ExceptionCode { get; set; }

	internal AzureException(string message)
		: this(2147749328u, message)
	{
	}

	internal AzureException(uint exceptionCode, string message)
		: base(message)
	{
		ExceptionCode = exceptionCode;
	}
}
