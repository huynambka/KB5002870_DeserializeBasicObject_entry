using System;
using System.Globalization;
using System.Web;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class PayPalControlDialog : WebHostingDialogBase
{
	protected const string PayPalLinkFormat = "<a href=\"http://{0}\" target=\"_blank\">{0}</a>";

	protected override string ResourcePrefix => "PayPalControlDialog";

	protected void Page_Load(object sender, EventArgs e)
	{
	}

	protected string GetPayPalStep1InnerHTML()
	{
		string text = string.Format(CultureInfo.CurrentCulture, "<a href=\"http://{0}\" target=\"_blank\">{0}</a>", new object[1] { GetStringRaw("PayPalUrl") });
		return string.Format(CultureInfo.CurrentCulture, HttpUtility.HtmlEncode(GetStringRaw("PayPalSteps_1")), new object[1] { text });
	}
}
