using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebServices;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TermRefinementInfoWebServiceResult
{
	public string Error { get; set; }

	public object TermRefinementInfo { get; set; }

	public TermRefinementInfoWebServiceResult()
	{
		Error = string.Empty;
	}
}
