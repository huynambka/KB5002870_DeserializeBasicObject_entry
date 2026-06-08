using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class MoreColorsPage : RteDialogPageBase
{
	private class RegisterScriptControl : Control
	{
		protected override void Render(HtmlTextWriter writer)
		{
			base.Render(writer);
			MoreColorsPage moreColorsPage = (MoreColorsPage)(object)Page;
			SPPageContentManager.RegisterStartupScript(Page, typeof(MoreColorsPage), ((Control)(object)moreColorsPage).ClientID, "$create(SP.Application.UI.MoreColorsPage, { moreColorsPicker: $get('" + moreColorsPage.moreColorsPicker.ClientID + "').control }, null, null, document.body);");
		}
	}

	protected MoreColorsPicker moreColorsPicker;

	protected override void Render(HtmlTextWriter writer)
	{
		((Page)(object)this).Form.Controls.Add(new RegisterScriptControl());
		((UnsecuredLayoutsPageBase)this).Render(writer);
	}
}
