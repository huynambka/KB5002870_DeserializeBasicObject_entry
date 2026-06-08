using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ListViewSelector : TemplateBasedControl
{
	protected override string DefaultTemplateName => "ViewSelector";

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			SPList parentList = base.RenderContext.ViewContext.View.ParentList;
			if (parentList != null && !parentList.DoesUserHavePermissionsForUI(SPBasePermissions.ViewFormPages, checkFolder: true))
			{
				return false;
			}
			SPView view = base.RenderContext.ViewContext.View;
			if (view == null || string.IsNullOrEmpty(view.Title) || !view.IsListView)
			{
				return false;
			}
			return base.Visible;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}
}
