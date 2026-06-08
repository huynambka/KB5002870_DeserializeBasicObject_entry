using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class SummaryLinkItemEcbMenu : SummaryLinkEcbMenu
{
	private string itemId;

	public string ItemId
	{
		get
		{
			return itemId;
		}
		set
		{
			itemId = value;
		}
	}

	public SummaryLinkItemEcbMenu()
	{
		((Menu)this).ImageAlternativeText = Resources.GetString("SummaryLinkAltLinkEditMenu");
	}

	protected override void Render(HtmlTextWriter output)
	{
		SummaryLink tokenValuesForItem = base.OwningControl.SummaryLinkValue.SummaryLinks[ItemId];
		setTokenValuesForItem(tokenValuesForItem);
		((Menu)this).Render(output);
	}

	private void setTokenValuesForItem(SummaryLink link)
	{
		((Menu)this).TokenNamesAndValues.Add("mode", SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueEncode("Edit")));
		((Menu)this).TokenNamesAndValues.Add("loginname", SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueEncode(link.LoginName)));
		((Menu)this).TokenNamesAndValues.Add("linkid", SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueEncode(link.Order.ToString(CultureInfo.InvariantCulture))));
		((Menu)this).TokenNamesAndValues.Add("sipaddress", SPHttpUtility.EcmaScriptStringLiteralEncode(link.SipAddress));
		((Menu)this).TokenNamesAndValues.Add("title", SPHttpUtility.EcmaScriptStringLiteralEncode(link.Title));
		((Menu)this).TokenNamesAndValues.Add("description", SPHttpUtility.EcmaScriptStringLiteralEncode(link.Description));
		((Menu)this).TokenNamesAndValues.Add("linkurl", SPHttpUtility.EcmaScriptStringLiteralEncode(link.LinkUrl));
		((Menu)this).TokenNamesAndValues.Add("linktooltip", SPHttpUtility.EcmaScriptStringLiteralEncode(link.LinkToolTip));
		((Menu)this).TokenNamesAndValues.Add("imageurl", SPHttpUtility.EcmaScriptStringLiteralEncode(link.ImageUrl));
		((Menu)this).TokenNamesAndValues.Add("imagealttext", SPHttpUtility.EcmaScriptStringLiteralEncode(link.ImageUrlAltText));
		((Menu)this).TokenNamesAndValues.Add("styles", base.OwningControl.getEncodedStyleQueryStringValue(SummaryLinkWebPart.styleType.Link));
		string itemDisplayName = base.OwningControl.getItemDisplayName(link.Style);
		((Menu)this).TokenNamesAndValues.Add("style", SPHttpUtility.EcmaScriptStringLiteralEncode(itemDisplayName));
		((Menu)this).TokenNamesAndValues.Add("openinnewwindow", SPHttpUtility.EcmaScriptStringLiteralEncode(link.OpenInNewWindow.ToString(CultureInfo.InvariantCulture)));
		((Menu)this).TokenNamesAndValues.Add("groups", base.OwningControl.getEncodedGroupQueryStringValue());
		((Menu)this).TokenNamesAndValues.Add("group", SPHttpUtility.EcmaScriptStringLiteralEncode(link.Group));
		((Menu)this).TokenNamesAndValues.Add("postBackReference", base.OwningControl.getEncodedPostBackEventReference());
	}
}
