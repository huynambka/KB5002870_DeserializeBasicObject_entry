using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ChangeContentType : FormComponent
{
	private const string OneFieldOnly = "OnlyIncludeOneField";

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.ControlMode != SPControlMode.Edit)
			{
				return false;
			}
			if (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "OnlyIncludeOneField", SPRequestParameterSource.QueryString))
			{
				return false;
			}
			if (base.List == null || !base.List.ContentTypesEnabled || !base.Visible)
			{
				return false;
			}
			int num = 0;
			foreach (SPContentType contentType in base.ItemContext.ContentTypes)
			{
				if (base.ItemContext.FormContext.IsFolder || !contentType.Id.IsChildOf(SPBuiltInContentTypeId.Folder))
				{
					num++;
				}
			}
			return num > 1;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	protected override string DefaultTemplateName => "ChangeContentType";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (!Visible)
		{
			return;
		}
		EnsureChildControls();
		DropDownList dropDownList = (DropDownList)TemplateContainer.FindControl("ContentTypeChoice");
		if (!Page.IsPostBack)
		{
			foreach (SPContentType contentType in base.ItemContext.ContentTypes)
			{
				if (base.ItemContext.FormContext.IsFolder || !contentType.Id.IsChildOf(SPBuiltInContentTypeId.Folder))
				{
					dropDownList.Items.Add(new ListItem(contentType.Name, contentType.Id.ToString()));
				}
			}
			dropDownList.Attributes["onchange"] = "javascript:ChangeContentType(\"" + dropDownList.ClientID + "\");return false;";
		}
		dropDownList.SelectedValue = base.ItemContext.ContentType.Id.ToString();
		Label label = (Label)TemplateContainer.FindControl("ContentTypeDescription");
		label.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(base.ItemContext.ContentType.Description);
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			label.CssClass = "ms-metadata";
		}
	}
}
