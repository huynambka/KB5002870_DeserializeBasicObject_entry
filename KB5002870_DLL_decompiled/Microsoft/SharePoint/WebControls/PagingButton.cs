using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PagingButton : TemplateBasedControl
{
	protected override string DefaultTemplateName => "PagingButton";

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			try
			{
				SPList parentList = base.RenderContext.ViewContext.View.ParentList;
				if (parentList != null && !parentList.DoesUserHavePermissionsForUI(SPBasePermissions.ViewFormPages, checkFolder: true))
				{
					return false;
				}
				return base.Visible;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6625088u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Failed to Check Visible property for PagingButton. Exception: {1}", ex);
			}
			return false;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		Literal literal = (Literal)TemplateContainer.FindControl("WebPartQualifier");
		if (literal != null)
		{
			literal.Text = base.RenderContext.ViewContext.Qualifier;
		}
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			ScriptLink.RegisterOnDemand(Page, "offline.js", localizable: false);
		}
	}
}
