using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class GoToCopySourceLink : FormComponent
{
	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.ControlMode == SPControlMode.New || base.ItemContext.InSavePostBack || !CopySourceInfo.IsCopySourceValid(ListItem.CopySource))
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

	public override bool ComponentRequiresPostback => false;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		SPHttpUtility.NoEncode("<a href=\"", output);
		Uri uri = new Uri(ListItem.CopySource);
		string text = uri.Scheme + "://" + uri.Host;
		if (uri.Port != 80)
		{
			text = text + ":" + uri.Port;
		}
		SPHttpUtility.HtmlEncode(text, output);
		SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/copyutil.aspx?GoToDispForm=1&Use=url&ItemUrl=", output);
		SPHttpUtility.UrlKeyValueEncode(ListItem.CopySource, output);
		SPHttpUtility.NoEncode("\">", output);
		SPHttpUtility.HtmlEncode(SPResource.GetString("CopyGoToCopySource"), output);
		SPHttpUtility.NoEncode("</a>", output);
	}
}
