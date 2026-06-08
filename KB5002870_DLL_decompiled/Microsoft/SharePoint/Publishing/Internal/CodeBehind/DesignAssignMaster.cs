using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class DesignAssignMaster : DesignPage
{
	private const string ChangeSiteMasterPagePageName = "ChangeSiteMasterPage.aspx";

	protected EncodedLiteral assignMasterPageText;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		base.SubTitle = Resources.GetString("HtmlDesignManagerAssignMasterTitle");
		string currentServerRelativeLayoutsUrl = DesignPage.GetCurrentServerRelativeLayoutsUrl("ChangeSiteMasterPage.aspx");
		((Literal)(object)assignMasterPageText).Text = string.Format(CultureInfo.InvariantCulture, HttpContext.GetGlobalResourceObject("cms", "htmldesignpage_assignmasterdescription", CultureInfo.CurrentUICulture).ToString(), SPUtility.ConcatUrls(((UnsecuredLayoutsPageBase)this).Site.ServerRelativeUrl, "/_catalogs/masterpage/"), HttpContext.GetGlobalResourceObject("cms", "htmldesignpage_assignmastervisitgallerytooltip", CultureInfo.CurrentUICulture).ToString(), currentServerRelativeLayoutsUrl, DesignPage.GetLinkAsPopUpPage(currentServerRelativeLayoutsUrl, null, maximizeDialog: false), HttpContext.GetGlobalResourceObject("cms", "htmldesignpage_assignmasterpagetooltip", CultureInfo.CurrentUICulture).ToString());
	}
}
