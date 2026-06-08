using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class LocationField : TextField
{
	private HtmlInputHidden m_isDirty;

	protected override string DefaultTemplateName => "GroupBoardLocationField";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		EnsureChildControls();
		base.OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (m_isDirty != null && textBox != null)
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(LocationField), "LocatioonFieldId", "var gGbwLocationIsDirtyID = '" + m_isDirty.ClientID + "'; var gGbwLocationTextID = '" + textBox.ClientID + "';");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (base.ControlMode == SPControlMode.New)
		{
			m_isDirty = (HtmlInputHidden)TemplateContainer.FindControl("IsDirty");
			if (m_isDirty != null && base.ControlMode != SPControlMode.New)
			{
				m_isDirty.Value = "true";
			}
			textBox.Attributes.Add("onchange", "GbwLocationDirty(this)");
		}
	}
}
