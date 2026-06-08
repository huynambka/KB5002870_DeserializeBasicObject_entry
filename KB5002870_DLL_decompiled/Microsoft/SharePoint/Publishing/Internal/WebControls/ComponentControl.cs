using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Design;
using Microsoft.SharePoint.Publishing.Internal.CodeBehind;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ComponentControl : Control
{
	internal Component Component
	{
		get
		{
			if (Page.Master is SnippetMasterPage snippetMasterPage)
			{
				return snippetMasterPage.ComponentObject;
			}
			return null;
		}
	}
}
