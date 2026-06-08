using System;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

public class CollaborationMailboxPage : DeltaPage
{
	protected override void OnPreInit(EventArgs e)
	{
		if (!(((Page)this).Request.Params["AjaxDelta"] == "1"))
		{
			if (SPContext.Current.Web.Features[CollaborationMailboxFeatureReceiver.CollaborationMailboxFeatureId] == null)
			{
				string text = ((Page)this).Request.Params["install"];
				if (!(text == "1"))
				{
					throw new InvalidOperationException("Site Mailbox Feature not active");
				}
				SPWeb web = SPContext.Current.Web;
				if (((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)1073741824))
				{
					string text2 = "storefront.aspx#vw=AppDetailsView,app=1%3B502a2d54%2D6102%2D4757%2Daaa0%2Da90586106368,clg=2";
					SPUtility.Redirect(SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(web.ServerRelativeUrl, SPUtility.GetLayoutsFolder(web)), text2), (SPRedirectFlags)1, HttpContext.Current);
					return;
				}
			}
			if (CollaborationMailboxInternalService.IsWebLinked(SPContext.Current.Web))
			{
				string oWACacheAddress = CollaborationMailboxInternalService.GetOWACacheAddress(SPContext.Current.Web);
				if (oWACacheAddress != null)
				{
					SPUtility.Redirect(oWACacheAddress, (SPRedirectFlags)2, HttpContext.Current);
					return;
				}
			}
		}
		((Page)(object)this).MasterPageFile = "mailbox.master";
		((DeltaPage)this).OnPreInit(e);
	}
}
