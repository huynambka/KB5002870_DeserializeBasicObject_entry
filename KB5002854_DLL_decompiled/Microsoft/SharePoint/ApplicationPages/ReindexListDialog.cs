using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ReindexListDialog : ListPageBase
{
	protected Button reindexListButton;

	protected override void OnLoad(EventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		base.OnLoad(e);
		if ((int)base.List.BaseType == 1)
		{
			reindexListButton.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("libsetng_reindex_btext", new object[0]));
		}
	}

	protected void OnCloseButtonClick(object sender, EventArgs e)
	{
		((Page)(object)this).Response.Write("<script type='text/javascript'>window.frameElement.cancelPopUp();</script>");
		((Page)(object)this).Response.Flush();
		((Page)(object)this).Response.End();
	}

	protected void OnReindexListButtonClick(object sender, EventArgs e)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		base.List.SearchVersion = base.List.SearchVersion + 1;
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
		try
		{
			base.List.Update();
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
