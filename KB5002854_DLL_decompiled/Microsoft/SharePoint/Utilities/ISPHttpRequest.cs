using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface ISPHttpRequest
{
	string HttpMethod { get; }

	string UserAgent { get; }

	string Url { get; }

	NameValueCollection Headers { get; }

	string FilePath { get; }
}
