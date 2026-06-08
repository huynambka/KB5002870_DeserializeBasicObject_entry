using System;

namespace Microsoft.Office.Server.Search.Analytics.AzureClient;

public class ParseScsAzureEndpointException : Exception
{
	internal ParseScsAzureEndpointException(string message)
		: base(message)
	{
	}
}
