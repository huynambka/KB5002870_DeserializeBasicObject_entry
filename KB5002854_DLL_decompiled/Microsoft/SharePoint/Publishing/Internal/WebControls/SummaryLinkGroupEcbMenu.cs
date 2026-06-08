using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class SummaryLinkGroupEcbMenu : SummaryLinkEcbMenu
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

	public SummaryLinkGroupEcbMenu()
	{
		((Menu)this).ImageAlternativeText = Resources.GetString("SummaryLinkAltGroupEditMenu");
	}

	protected override void Render(HtmlTextWriter output)
	{
		SummaryLink tokenValuesForGroup = base.OwningControl.SummaryLinkValue.SummaryLinks[ItemId];
		setTokenValuesForGroup(tokenValuesForGroup);
		((Menu)this).Render(output);
	}

	private void setTokenValuesForGroup(SummaryLink link)
	{
		((Menu)this).TokenNamesAndValues.Add("mode", SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueEncode("Edit")));
		((Menu)this).TokenNamesAndValues.Add("linkid", SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueEncode(link.Order.ToString(CultureInfo.InvariantCulture))));
		((Menu)this).TokenNamesAndValues.Add("group", SPHttpUtility.EcmaScriptStringLiteralEncode(link.Title));
		((Menu)this).TokenNamesAndValues.Add("groups", base.OwningControl.getEncodedGroupQueryStringValue());
		((Menu)this).TokenNamesAndValues.Add("postBackReference", base.OwningControl.getEncodedPostBackEventReference());
	}
}
