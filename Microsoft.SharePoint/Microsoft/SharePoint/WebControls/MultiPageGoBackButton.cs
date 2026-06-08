using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002353 RID: 9043
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MultiPageGoBackButton : GoBackButton
	{
		// Token: 0x06016288 RID: 90760 RVA: 0x0087B330 File Offset: 0x00879530
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			SPListItem listItem = base.ItemContext.ListItem;
			if (base.ControlMode != SPControlMode.New && listItem != null && !listItem.IsNew && (byte)((int)listItem["_Level"]) == 255)
			{
				Button button = (Button)this.TemplateContainer.FindControl("diidIOGoBack");
				if (base.List != null && base.List.BaseTemplate == SPListTemplateType.WebPageLibrary)
				{
					button.OnClientClick = "if (!CancelMultiPageConfirmation('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResourcePath.GetDecodedUrlOrDefault(this.ListItem.File.ServerRelativePath)) + "')) return false;";
					return;
				}
				button.OnClientClick = "if (!CancelMultiPageConfirmation('" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.RedirectUrl) + "')) return false;";
			}
		}

		// Token: 0x06016289 RID: 90761 RVA: 0x0087B404 File Offset: 0x00879604
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			bool flag = false;
			if (e is CommandEventArgs)
			{
				CommandEventArgs e2 = (CommandEventArgs)e;
				if (e2.CommandName == "CancelItem")
				{
					flag = true;
					string text;
					if (base.List != null && base.List.BaseTemplate == SPListTemplateType.WebPageLibrary)
					{
						text = SPResourcePath.GetDecodedUrlOrDefault(this.ListItem.File.ServerRelativePath);
					}
					else
					{
						text = base.RedirectUrl;
					}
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
						this.Context.Response.Write("<script type='text/javascript'>window.frameElement.cancelPopUp();</script>");
						this.Context.Response.Flush();
						this.Context.Response.End();
					}
					else
					{
						SPUtility.Redirect(text, SPRedirectFlags.Default, this.Context);
					}
				}
			}
			return flag;
		}
	}
}
