using System;
using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ReindexSiteDialog : WebAdminPageBase
{
	protected void OnCloseButtonClick(object sender, EventArgs e)
	{
		((Page)(object)this).Response.Write("<script type='text/javascript'>window.frameElement.cancelPopUp();</script>");
		((Page)(object)this).Response.Flush();
		((Page)(object)this).Response.End();
	}

	protected void OnReindexSiteButtonClick(object sender, EventArgs e)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		((UnsecuredLayoutsPageBase)this).Web.SearchVersion = ((UnsecuredLayoutsPageBase)this).Web.SearchVersion + 1;
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
		try
		{
			((UnsecuredLayoutsPageBase)this).Web.Update();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		((Page)(object)this).Response.Write("<script type='text/javascript'>window.frameElement.commitPopup();</script>");
		((Page)(object)this).Response.Flush();
		((Page)(object)this).Response.End();
	}
}
