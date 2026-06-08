using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class FileLocationPage : BasePublishingPage
{
	protected EncodedLiteral messageText;

	protected override SPBasePermissions RightsRequired => CommonUtilities.DesignerRequiredRightsMask;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		((Control)(object)this).EnsureChildControls();
		string text = CommonUtilities.ConcatFileSystemPaths("", ((Control)(object)this).Page.Request.QueryString["location"]);
		((Literal)(object)messageText).Text = string.Format(CultureInfo.InvariantCulture, HttpContext.GetGlobalResourceObject("cms", "htmldesignpreviewwithstatus_filelocation_pagetext", CultureInfo.CurrentUICulture).ToString(), new object[1] { SPHttpUtility.HtmlEncode(text) });
	}
}
