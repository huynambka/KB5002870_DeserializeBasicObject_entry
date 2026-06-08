using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class DesignWelcomePage : DesignPage
{
	protected EncodedLiteral welcomePageText;

	protected EncodedLiteral welcomePageBullet1;

	protected EncodedLiteral welcomePageBullet2;

	protected EncodedLiteral welcomePageTextEnd;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		base.SubTitle = Resources.GetString("HtmlDesignManagerWelcomePageTitle");
		((Literal)(object)welcomePageText).Text = string.Format(CultureInfo.InvariantCulture, Resources.GetString("HtmlDesignManagerWelcomePageTextMain"), new object[1] { "https://go.microsoft.com/fwlink/?LinkId=402673" });
		((Literal)(object)welcomePageBullet1).Text = string.Format(CultureInfo.InvariantCulture, Resources.GetString("HtmlDesignManagerWelcomePageTextBullet1"), new object[1] { GetUrl(SiteAdminPages.DesignImport) });
		((Literal)(object)welcomePageBullet2).Text = string.Format(CultureInfo.InvariantCulture, Resources.GetString("HtmlDesignManagerWelcomePageTextBullet2"), new object[1] { GetUrl(SiteAdminPages.DesignGallery) });
		((Literal)(object)welcomePageTextEnd).Text = string.Format(CultureInfo.InvariantCulture, Resources.GetString("HtmlDesignManagerWelcomePageTextEnd"), new object[1] { "https://go.microsoft.com/fwlink/?LinkId=402674" });
	}

	private static string GetUrl(SiteAdminPages adminPage)
	{
		bool flag = SPKillSwitch.IsActivated(new Guid("60F10755-AC3E-4962-BF1C-0D032454F236"), "2/1/2018", "DesignWelcomePageXSS");
		string text = SiteAdminUrls.GetUrl(adminPage);
		if (!flag)
		{
			text = SPHttpUtility.HtmlEncode(text);
		}
		return text;
	}
}
