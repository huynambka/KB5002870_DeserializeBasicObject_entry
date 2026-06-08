using System;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class MountPointPage : LayoutsPageBase
{
	protected override void OnLoad(EventArgs e)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		((LayoutsPageBase)this).OnLoad(e);
		SPUtility.EnsureAuthentication();
		Guid value = SPRequestParameterUtility.GetValue<Guid>(((Control)(object)this).Page.Request, "site", (SPRequestParameterSource)0);
		Guid value2 = SPRequestParameterUtility.GetValue<Guid>(((Control)(object)this).Page.Request, "web", (SPRequestParameterSource)0);
		Guid value3 = SPRequestParameterUtility.GetValue<Guid>(((Control)(object)this).Page.Request, "item", (SPRequestParameterSource)0);
		string text = null;
		try
		{
			SPSite val = new SPSite(value);
			try
			{
				SPWeb val2 = val.OpenWeb(value2);
				try
				{
					if (val2 != null)
					{
						SPFolder folder = val2.GetFolder(value3);
						if (folder != null)
						{
							text = val.MakeFullUrl(folder.ServerRelativeUrl);
						}
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception)
		{
			text = null;
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			SPUtility.RedirectToErrorPage(SPResource.GetString("ItemGone", new object[0]), (string)null, (string)null, ((Control)(object)this).Context);
		}
		else
		{
			SPUtility.Redirect(text, (SPRedirectFlags)2, ((Control)(object)this).Context);
		}
	}
}
