using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ViewWebPartXmlButton : FormButton
{
	private string m_command = "Ribbon.DocLibListForm.Edit.Actions.ViewWebPartXml";

	public override string ButtonID
	{
		get
		{
			if (base.ButtonID == null)
			{
				return "diidIOViewXML";
			}
			return base.ButtonID;
		}
	}

	[Category("Behavior")]
	[DefaultValue("")]
	public override string RibbonCommand => m_command;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (string.IsNullOrEmpty(base.Text))
		{
			base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextViewXml"));
		}
		if (string.IsNullOrEmpty(AccessKey))
		{
			AccessKey = SPResource.GetString("ButtonTextViewXmlAK");
		}
		if (string.IsNullOrEmpty(base.ImageUrl))
		{
			base.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/icxml.gif";
		}
		if (string.IsNullOrEmpty(base.NavigateUrl))
		{
			string text = (string)base.Item["FileRef"];
			if (!string.IsNullOrEmpty(text))
			{
				base.NavigateUrl = base.Web.GetServerRelativeUrlFromUrl(text);
			}
			else
			{
				ULS.SendTraceTag(7153873u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Monitorable, "Failed to fetch NavigationUrl for list {0}, Item {1}. Item[SPGlobal.FieldNames.strFileRef] is empty", (base.List == null) ? base.Web.Url : base.List.DefaultViewUrl, base.Item.ID);
			}
		}
		base.PermissionContext = PermissionContext.CurrentItem;
		if (base.Permissions == SPBasePermissions.EmptyMask)
		{
			base.Permissions = SPBasePermissions.ViewListItems;
		}
	}
}
