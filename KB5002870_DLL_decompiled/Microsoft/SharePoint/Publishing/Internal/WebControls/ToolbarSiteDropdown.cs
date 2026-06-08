using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class ToolbarSiteDropdown : ToolbarDropdown
{
	private const string SiteMenuTemplate = "TBSiteMenuTemplate";

	private const string SiteNewSiteUrl = "SiteNewSiteUrl";

	private const string SiteNewPageUrl = "SiteNewPageUrl";

	private const string SiteNewListUrl = "SiteNewListUrl";

	private const string CancelSourceParam = "CancelSourceParam";

	public ToolbarSiteDropdown()
	{
	}

	public ToolbarSiteDropdown(string id, string menuText, string title, string accessKey, string image, string imageAlt, string cssStyle, string width, bool displayState, bool enabledState, string nodeIdentity, string parentIdentity)
		: base(id, menuText, title, accessKey, image, imageAlt, cssStyle, width, displayState, enabledState, nodeIdentity, parentIdentity)
	{
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		EnsureChildControls();
	}

	protected override void CreateChildControls()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		base.CreateChildControls();
		dropdownMenu = new Menu(base.Title);
		((Control)(object)dropdownMenu).ID = CommonUtilities.GetUniqueControlId("SmtToolbarDropdownNew");
		Controls.Add((Control)(object)dropdownMenu);
		string uniqueControlId = CommonUtilities.GetUniqueControlId("SmtToolbarDropdownNew");
		dropdownMenu.ClientIdOverride = uniqueControlId;
		dropdownMenu.AlignmentElementOverrideClientId = uniqueControlId + "_t";
		((WebControl)(object)dropdownMenu).AccessKey = AccessKey;
		dropdownMenu.MenuFormat = (MenuFormat)2;
		dropdownMenu.HoverCellActiveCssClass = "ms-menubuttonactivehover";
		dropdownMenu.HoverCellInActiveCssClass = "ms-menubuttoninactivehover";
		dropdownMenu.TemplateId = "TBSiteMenuTemplate";
		dropdownMenu.InitializeControlIds(NamingContainer);
		base.ChildControlsCreated = true;
	}

	protected override void SetupMenuItems()
	{
		base.SetupMenuItems();
		SPWeb web = wssObject.Web;
		StringBuilder stringBuilder = new StringBuilder();
		if (!wssObject.Type.Equals("Area") || !((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)2050))
		{
			stringBuilder.Append("TBSiteNewPage,");
		}
		if (!((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)2048))
		{
			stringBuilder.Append("TBSiteNewList,");
		}
		if (!((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)8388608))
		{
			stringBuilder.Append("TBSiteNewSite,");
		}
		string value = "&" + SmtContextManager.ConvertSourceToCancelSource(base.SourceParameter);
		dropdownMenu.TokenNamesAndValues.Add("CancelSourceParam", value);
		dropdownMenu.TokenNamesAndValues.Add("SiteNewSiteUrl", SPHttpUtility.HtmlUrlAttributeEncode(SmtUrlGenerator.GetCreateSiteLink(web)));
		dropdownMenu.TokenNamesAndValues.Add("SiteNewPageUrl", SPHttpUtility.HtmlUrlAttributeEncode(SmtUrlGenerator.GetCreatePublishingWebNewPageLink(web.ServerRelativeUrl)));
		dropdownMenu.TokenNamesAndValues.Add("SiteNewListUrl", SPHttpUtility.HtmlUrlAttributeEncode(SmtUrlGenerator.GetCreateListLink(web)));
		if (stringBuilder.Length > 0)
		{
			dropdownMenu.HiddenMenuItemIds = stringBuilder.ToString().TrimEnd(",".ToCharArray());
		}
	}
}
