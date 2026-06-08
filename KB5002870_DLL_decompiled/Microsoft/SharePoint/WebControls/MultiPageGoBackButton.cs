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
public class MultiPageGoBackButton : GoBackButton
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		SPListItem listItem = base.ItemContext.ListItem;
		if (base.ControlMode != SPControlMode.New && listItem != null && !listItem.IsNew && (byte)(int)listItem["_Level"] == byte.MaxValue)
		{
			Button button = (Button)TemplateContainer.FindControl("diidIOGoBack");
			if (base.List != null && base.List.BaseTemplate == SPListTemplateType.WebPageLibrary)
			{
				button.OnClientClick = "if (!CancelMultiPageConfirmation('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResourcePath.GetDecodedUrlOrDefault(ListItem.File.ServerRelativePath)) + "')) return false;";
			}
			else
			{
				button.OnClientClick = "if (!CancelMultiPageConfirmation('" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.RedirectUrl) + "')) return false;";
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool OnBubbleEvent(object source, EventArgs e)
	{
		bool result = false;
		if (e is CommandEventArgs)
		{
			CommandEventArgs e2 = (CommandEventArgs)e;
			if (e2.CommandName == "CancelItem")
			{
				result = true;
				string url = ((base.List == null || base.List.BaseTemplate != SPListTemplateType.WebPageLibrary) ? base.RedirectUrl : SPResourcePath.GetDecodedUrlOrDefault(ListItem.File.ServerRelativePath));
				if (base.Item is SPListItem && ((SPListItem)base.Item).ParentList.ParentWeb.Site.WebApplication.RecycleBinEnabled && !((SPListItem)base.Item).ListItems.HasExternalDataSource)
				{
					((SPListItem)base.Item).Recycle();
				}
				else
				{
					base.Item.Delete();
				}
				if (base.ItemContext.IsPopUI)
				{
					Context.Response.Write("<script type='text/javascript'>window.frameElement.cancelPopUp();</script>");
					Context.Response.Flush();
					Context.Response.End();
				}
				else
				{
					SPUtility.Redirect(url, SPRedirectFlags.Default, Context);
				}
			}
		}
		return result;
	}
}
