using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PagePublishDateIndicator : WebControl
{
	internal const string SharedView = "Shared";

	internal const string PersonalView = "Personal";

	internal const string IndicatorTitleResourceFile = "cms";

	internal const string IndicatorTitleResourceName = "statusindicator_publicationstartdate_label";

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		SPList contextualList = ConsoleUtilities.ContextualList;
		if (contextualList == null || !ScheduledItem.GetIsSchedulingEnabledOnList(contextualList))
		{
			return;
		}
		ICachedListItem contextualListItemCached = ConsoleUtilities.ContextualListItemCached;
		if (contextualListItemCached == null)
		{
			writer.Write(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Resources.GetFormattedString("PageDetailsNoPublishDate")));
			return;
		}
		writer.Write("<table cellpadding=0 cellspacing=0><tr><td class=\"ms-consolestatus\"><b>" + HttpContext.GetGlobalResourceObject("cms", "statusindicator_publicationstartdate_label", CultureInfo.CurrentUICulture).ToString() + "</b></td><td class=\"ms-consolestatus\"><b>:</b></td><td class=\"ms-consolestatus\">&nbsp;</td><td class=\"ms-consolestatus\">");
		string text = EditPropertiesAction.EditPageUrl(Page, contextualListItemCached);
		ICachedPage cachedPage = contextualListItemCached as ICachedPage;
		bool flag = ConsoleUtilities.ContextualPersonalizationScope(Page) == PersonalizationScope.Shared;
		bool flag2 = ConsoleUtilities.IsCheckedOutByOtherUser(contextualListItemCached);
		if (flag && !flag2)
		{
			writer.Write("<a id=\"" + HttpEncodingUtility.HtmlAttributeEncode(ID + "_anchor") + "\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(text)) + "\" title=\"");
			writer.Write(SPHttpUtility.HtmlEncode(Resources.GetFormattedString("ConsoleEditPublicationScheduleTooltip")));
			writer.Write("\">");
		}
		if (cachedPage != null)
		{
			writer.Write(ConsoleUtilities.GetPageStartPublishDateText(cachedPage));
		}
		else
		{
			writer.Write(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Resources.GetFormattedString("PageDetailsNoPublishDate")));
		}
		if (flag)
		{
			writer.Write("</a>");
		}
		writer.Write("</td></tr></table>");
	}
}
