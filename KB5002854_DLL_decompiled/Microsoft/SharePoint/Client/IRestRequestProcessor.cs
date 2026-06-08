using System.Collections.Generic;
using System.Collections.Specialized;

namespace Microsoft.SharePoint.Client;

internal interface IRestRequestProcessor
{
	IDictionary<string, string> Headers { get; }

	string HttpMethod { get; }

	NameValueCollection QueryStrings { get; }
}
