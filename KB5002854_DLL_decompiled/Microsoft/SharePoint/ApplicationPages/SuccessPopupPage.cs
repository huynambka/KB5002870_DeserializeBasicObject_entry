using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SuccessPopupPage : Page
{
	protected EncodedLiteral pageTitle;

	protected EncodedLiteral pageDescription;

	protected Literal pageBody;

	protected Button okButton;

	public static void Transfer(HttpContext context, string title, string subtitle, string bodyHtml)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		SetMessage(context, title, subtitle, bodyHtml);
		context.Server.Transfer("/_admin/SuccessPopup.aspx");
	}

	public static void SetMessage(HttpContext context, string title, string subtitle, string bodyHtml)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		context.Items["popupTitle"] = title;
		context.Items["popupSubTitle"] = subtitle;
		context.Items["popupBody"] = bodyHtml;
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		base.OnInit(e);
		okButton = ((DialogMaster)Page.Master).OkButton;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		((Literal)(object)pageTitle).Text = SPHttpUtility.NoEncode((string)Context.Items["popupTitle"]);
		((Literal)(object)pageDescription).Text = SPHttpUtility.NoEncode((string)Context.Items["popupSubTitle"]);
		pageBody.Text = SPHttpUtility.NoEncode((string)Context.Items["popupBody"]);
		okButton.Attributes.Add("onclick", "window.frameElement.commitPopup();");
	}
}
