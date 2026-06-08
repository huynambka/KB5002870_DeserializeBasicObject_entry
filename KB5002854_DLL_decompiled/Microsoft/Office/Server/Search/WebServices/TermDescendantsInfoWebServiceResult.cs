using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebServices;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TermDescendantsInfoWebServiceResult
{
	public string Error { get; set; }

	public object DescendantsInfo { get; set; }

	public TermDescendantsInfoWebServiceResult()
	{
		Error = string.Empty;
	}
}
