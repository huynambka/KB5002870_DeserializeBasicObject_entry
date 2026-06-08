using System;
using System.IO;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class WebAdminPageBase : LayoutsPageBase
{
	protected string KEY_CancelSource = "CancelSource";

	protected bool IsReadOnly
	{
		get
		{
			if (((UnsecuredLayoutsPageBase)this).Site != null)
			{
				return ((UnsecuredLayoutsPageBase)this).Site.ReadOnly;
			}
			return false;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (((UnsecuredLayoutsPageBase)this).Web.CurrentUser == null)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		if (!IsLayoutFolderInTheWeb(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl))
		{
			throw new FileNotFoundException();
		}
	}

	protected void CancelButtonClick(object sender, EventArgs e)
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, KEY_CancelSource);
		if (SPUtility.RedirectValidate(value, ((Control)(object)this).Context))
		{
			SPUtility.Redirect(value, (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
		else
		{
			SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
	}

	public static bool IsLayoutFolderInTheWeb(string strServerRelativeWebUrl)
	{
		string originalServerRelativeRequestUrl = SPUtility.OriginalServerRelativeRequestUrl;
		originalServerRelativeRequestUrl = SPHttpUtility.UrlPathDecode(originalServerRelativeRequestUrl, false).ToLower();
		int num = originalServerRelativeRequestUrl.IndexOf("/_layouts/");
		if (num > 0 && strServerRelativeWebUrl.ToLower() == originalServerRelativeRequestUrl.Substring(0, num))
		{
			return true;
		}
		if (num == 0 && strServerRelativeWebUrl == "/")
		{
			return true;
		}
		return false;
	}
}
