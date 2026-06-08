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
public sealed class WebPartPageMaintenanceMessage : FormComponent
{
	protected override string DefaultTemplateName => "WebPartPageMaintenanceMessage";

	public override bool ComponentRequiresPostback => false;

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.ItemContext.InSavePostBack)
			{
				return false;
			}
			if (base.ControlMode == SPControlMode.Edit)
			{
				return base.Visible;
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
	protected override void CreateChildControls()
	{
		if (base.ControlMode == SPControlMode.Display || base.ControlMode == SPControlMode.New)
		{
			return;
		}
		SPListItem listItem = base.ItemContext.ListItem;
		if (listItem == null)
		{
			return;
		}
		string text = (string)listItem["FileLeafRef"];
		if (!string.IsNullOrEmpty(text) && text.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
		{
			base.CreateChildControls();
			HyperLink hyperLink = (HyperLink)TemplateContainer.FindControl("WebPartMaintenancePageLink");
			if (hyperLink == null)
			{
				throw new ArgumentException("Corrupted WebPartEditMessage template.");
			}
			hyperLink.NavigateUrl = Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/spcontnt.aspx") + "?url=" + SPHttpUtility.UrlKeyValueEncode((string)listItem["ServerUrl"]);
		}
	}
}
