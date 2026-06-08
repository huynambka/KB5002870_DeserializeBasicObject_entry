using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "WebResponseInfo", ServerTypeId = "{73b6054a-aa40-41e4-a34f-5a6f898e6d4f}", ValueObject = true)]
internal class SPWebResponseInfo
{
	[ClientCallable]
	public int StatusCode { get; set; }

	[ClientCallable]
	public Dictionary<string, string> Headers { get; internal set; }

	[ClientCallable]
	public string Body { get; set; }
}
