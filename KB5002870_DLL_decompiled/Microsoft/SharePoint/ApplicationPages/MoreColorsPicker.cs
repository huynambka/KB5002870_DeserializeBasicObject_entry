using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class MoreColorsPicker : UserControl
{
	protected HtmlInputText colorValue;

	public string ColorValue
	{
		get
		{
			return colorValue.Value;
		}
		set
		{
			colorValue.Value = value;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
		SPPageContentManager.RegisterStartupScript(Page, typeof(MoreColorsPicker), ClientID, "$create(SP.Application.UI.MoreColorsPicker, null, null, null, $get('" + ClientID + "'));");
	}
}
