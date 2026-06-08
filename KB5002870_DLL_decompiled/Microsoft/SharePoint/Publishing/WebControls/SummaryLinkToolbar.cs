using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SummaryLinkToolbar : Control
{
	private const string ToolbarBeginHtml = "<div class=\"ms-toolbarContainer\" width=\"100%\">";

	private const string ToolbarBeginHtmlNew = "<div class=\"ms-summaryLinksToolbar\" width=\"100%\">";

	private const string ToolbarSeparatorHtml = "";

	private const string ToolbarEndHtml = "<div style=\"clear:both\"></div></div>";

	private SummaryLinkWebPart slwp;

	private static string editLinkImageUrl => SiteAdminUrls.GetLayoutsFileUrl("IMAGES/rtelnk.gif", localized: true, relativeToCurrentWeb: false);

	private static string editGroupImageUrl => SiteAdminUrls.GetLayoutsFileUrl("IMAGES/SLNewGroup.GIF", localized: false, relativeToCurrentWeb: false);

	private static string editStyleImageUrl => SiteAdminUrls.GetLayoutsFileUrl("IMAGES/ConfigureStylesLayout.GIF", localized: true, relativeToCurrentWeb: false);

	private static string sortLinksImageUrl => SiteAdminUrls.GetLayoutsFileUrl("IMAGES/Reorder.GIF", localized: false, relativeToCurrentWeb: false);

	public SummaryLinkToolbar(SummaryLinkWebPart slwp)
	{
		this.slwp = slwp;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Control toolbar = getToolbar();
		Controls.Add(toolbar);
		base.CreateChildControls();
	}

	private Control getToolbar()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected O, but got Unknown
		RepeatedControls val = new RepeatedControls();
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			val.HeaderHtml = "<div class=\"ms-summaryLinksToolbar\" width=\"100%\">";
			SPLinkButton val2 = new SPLinkButton();
			((Control)(object)val2).ID = "AddSummaryLink_NewLink";
			val2.ImageUrl = editLinkImageUrl;
			val2.Text = SPHttpUtility.HtmlEncode(Resources.GetString("SummaryLinkNewLinkLabelText"));
			((WebControl)(object)val2).ToolTip = Resources.GetString("SummaryLinkNewLinkToolTip");
			val2.OnClientClick = slwp.getNewItemOnClickScript();
			SPLinkButton val3 = val2;
			StyleLinkButton(val3);
			((Control)(object)val).Controls.Add((Control)(object)val3);
			SPLinkButton val4 = new SPLinkButton();
			((Control)(object)val4).ID = "AddSummaryLink_NewGroup";
			val4.ImageUrl = editGroupImageUrl;
			val4.Text = SPHttpUtility.HtmlEncode(Resources.GetString("SummaryLinkNewGroupLabelText"));
			((WebControl)(object)val4).ToolTip = Resources.GetString("SummaryLinkNewGroupToolTip");
			val4.OnClientClick = slwp.getNewGroupOnClickScript();
			SPLinkButton val5 = val4;
			StyleLinkButton(val5);
			((Control)(object)val).Controls.Add((Control)(object)val5);
			SPLinkButton val6 = new SPLinkButton();
			((Control)(object)val6).ID = "AddSummaryLink_EditView";
			val6.ImageUrl = editStyleImageUrl;
			val6.Text = SPHttpUtility.HtmlEncode(Resources.GetString("SummaryLinkEditViewLabelText"));
			((WebControl)(object)val6).ToolTip = Resources.GetString("SummaryLinkEditViewToolTip");
			val6.OnClientClick = slwp.getConfigureStylesAndLayoutOnClickScript();
			SPLinkButton val7 = val6;
			StyleLinkButton(val7);
			((Control)(object)val).Controls.Add((Control)(object)val7);
			SPLinkButton val8 = new SPLinkButton();
			((Control)(object)val8).ID = "AddSummaryLink_SortLinks";
			val8.ImageUrl = sortLinksImageUrl;
			val8.Text = SPHttpUtility.HtmlEncode(Resources.GetString("SummaryLinkSortLinksLabelText"));
			((WebControl)(object)val8).ToolTip = Resources.GetString("SummaryLinkSortLinksToolTip");
			val8.OnClientClick = slwp.getSortLinksOnClickScript();
			SPLinkButton val9 = val8;
			StyleLinkButton(val9);
			((Control)(object)val).Controls.Add((Control)(object)val9);
		}
		else
		{
			val.HeaderHtml = "<div class=\"ms-toolbarContainer\" width=\"100%\">";
			SelectorToolbarButton selectorToolbarButton = new SelectorToolbarButton();
			selectorToolbarButton.ID = "AddSummaryLink_NewLink";
			selectorToolbarButton.SelectorClientID = ClientID;
			selectorToolbarButton.ImageUrl = editLinkImageUrl;
			selectorToolbarButton.ButtonText = SPHttpUtility.HtmlEncode(Resources.GetString("SummaryLinkNewLinkLabelText"));
			selectorToolbarButton.ToolTip = Resources.GetString("SummaryLinkNewLinkToolTip");
			selectorToolbarButton.ActionUrl = slwp.getNewItemOnClickScript();
			((Control)(object)val).Controls.Add(selectorToolbarButton);
			SelectorToolbarButton selectorToolbarButton2 = new SelectorToolbarButton();
			selectorToolbarButton2.ID = "AddSummaryLink_NewGroup";
			selectorToolbarButton2.SelectorClientID = ClientID;
			selectorToolbarButton2.ImageUrl = editGroupImageUrl;
			selectorToolbarButton2.ButtonText = SPHttpUtility.HtmlEncode(Resources.GetString("SummaryLinkNewGroupLabelText"));
			selectorToolbarButton2.ToolTip = Resources.GetString("SummaryLinkNewGroupToolTip");
			selectorToolbarButton2.ActionUrl = slwp.getNewGroupOnClickScript();
			((Control)(object)val).Controls.Add(selectorToolbarButton2);
			SelectorToolbarButton selectorToolbarButton3 = new SelectorToolbarButton();
			selectorToolbarButton3.ID = "AddSummaryLink_EditView";
			selectorToolbarButton3.SelectorClientID = ClientID;
			selectorToolbarButton3.ImageUrl = editStyleImageUrl;
			selectorToolbarButton3.ButtonText = SPHttpUtility.HtmlEncode(Resources.GetString("SummaryLinkEditViewLabelText"));
			selectorToolbarButton3.ToolTip = Resources.GetString("SummaryLinkEditViewToolTip");
			selectorToolbarButton3.ActionUrl = slwp.getConfigureStylesAndLayoutOnClickScript();
			((Control)(object)val).Controls.Add(selectorToolbarButton3);
			SelectorToolbarButton selectorToolbarButton4 = new SelectorToolbarButton();
			selectorToolbarButton4.ID = "AddSummaryLink_SortLinks";
			selectorToolbarButton4.SelectorClientID = ClientID;
			selectorToolbarButton4.ImageUrl = sortLinksImageUrl;
			selectorToolbarButton4.ButtonText = SPHttpUtility.HtmlEncode(Resources.GetString("SummaryLinkSortLinksLabelText"));
			selectorToolbarButton4.ToolTip = Resources.GetString("SummaryLinkSortLinksToolTip");
			selectorToolbarButton4.ActionUrl = slwp.getSortLinksOnClickScript();
			((Control)(object)val).Controls.Add(selectorToolbarButton4);
		}
		val.FooterHtml = "<div style=\"clear:both\"></div></div>";
		val.SeparatorHtml = "";
		return (Control)(object)val;
	}

	private static void StyleLinkButton(SPLinkButton btn)
	{
		((WebControl)(object)btn).Style["display"] = "inline-block";
		((WebControl)(object)btn).Style["margin"] = "0px 2px";
	}
}
