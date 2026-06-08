using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TimeCardModeSwitcher : WebControl, INamingContainer
{
	private ITemplate simpleTemplate;

	private ITemplate detailTemplate;

	public ITemplate SimpleTemplate
	{
		get
		{
			return simpleTemplate;
		}
		set
		{
			simpleTemplate = value;
		}
	}

	public ITemplate DetailTemplate
	{
		get
		{
			return detailTemplate;
		}
		set
		{
			detailTemplate = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		base.RenderContents(writer);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		ITimeCardSettings timeCardSettings = TimeCardSettings.Create(GroupBoardUtility.TimeCardList.ID);
		ITemplate template = ((!timeCardSettings.CalcDetails) ? SimpleTemplate : DetailTemplate);
		template.InstantiateIn(this);
	}
}
