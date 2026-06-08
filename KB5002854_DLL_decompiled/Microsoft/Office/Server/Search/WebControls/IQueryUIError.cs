using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface IQueryUIError
{
	bool IsFatal { get; }

	void AddMessage(ErrorLevel el, string msg);

	string ToHtmlString();
}
