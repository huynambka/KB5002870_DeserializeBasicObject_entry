using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ReturnToSiteButton : SPLinkButton
{
	private void AddSTSReturnToSiteLink()
	{
		if (DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
		{
			((Control)(object)this).Visible = false;
			return;
		}
		bool flag = false;
		HttpRequest request = ((Control)(object)this).Page.Request;
		if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(request, "Source")))
		{
			((SPLinkButton)this).NavigateUrl = SPRequestParameterUtility.GetValue<string>(request, "Source");
			string text = SPRequestParameterUtility.GetValue<string>(request, "Title");
			if (text == null)
			{
				text = string.Empty;
			}
			((SPLinkButton)this).Text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)1933), new object[1] { text });
			flag = true;
		}
		if (!flag)
		{
			((Control)(object)this).Visible = false;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		AddSTSReturnToSiteLink();
		((SPLinkButton)this).OnPreRender(e);
	}
}
