using System;
using System.Security.Permissions;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IAddSourcePageView
{
	bool IsSite { get; }

	GridViewRowCollection Rows { get; }

	string PageErrorMsg { get; set; }

	EventHandler<GridViewRowEventArgs> SourceRowBound { get; set; }

	string ManualSourceUrl { get; }

	int PageIndex { get; }

	int PageSize { get; }

	string SearchFilter { get; }
}
