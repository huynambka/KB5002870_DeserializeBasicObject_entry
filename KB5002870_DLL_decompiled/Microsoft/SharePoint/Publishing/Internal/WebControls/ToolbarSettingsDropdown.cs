using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class ToolbarSettingsDropdown : ToolbarDropdown
{
	private const string ListSettingsUrlKeyword = "ListSettingsUrl";

	private const string SiteSettingsUrlKeyword = "SiteSettingsUrl";

	private const string SiteSettingsMenuItemId = "TBSiteSettings";

	private const string ListSettingsMenuItemId = "TBListSettings";

	private const string FavoritesTemplateId = "TBSettingsMenuTemplate";

	private const string ToolbarDropdownSettings = "SmtToolbarDropdownSettings";

	private const string FavoritesUrlKeyword = "FavUrl";

	private const string FavoritesTitleKeyword = "FavTitle";

	private const string SmtLinkUrl = "SmtLinkUrl";

	private string favUrl;

	private string favTitle;

	private string linkUrl;

	internal string FavoritesUrl
	{
		get
		{
			return favUrl;
		}
		set
		{
			favUrl = value;
		}
	}

	internal string FavoritesTitle
	{
		get
		{
			return favTitle;
		}
		set
		{
			favTitle = value;
		}
	}

	internal string LinkUrl
	{
		get
		{
			return linkUrl;
		}
		set
		{
			linkUrl = value;
		}
	}

	public ToolbarSettingsDropdown(string id, string menuText, string title, string accessKey, string image, string imageAlt, string cssStyle, string width, bool displayState, bool enabledState, string nodeIdentity, string parentIdentity)
		: base(id, menuText, title, accessKey, image, imageAlt, cssStyle, width, displayState, enabledState, nodeIdentity, parentIdentity)
	{
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		EnsureChildControls();
	}

	protected override void SetupMenuItems()
	{
		base.SetupMenuItems();
		dropdownMenu.TokenNamesAndValues.Add("ListSettingsUrl", SPHttpUtility.HtmlUrlAttributeEncode(base.NavigateRelativeUrl));
		dropdownMenu.TokenNamesAndValues.Add("SiteSettingsUrl", SPHttpUtility.HtmlUrlAttributeEncode(base.NavigateRelativeUrl));
		dropdownMenu.TokenNamesAndValues.Add("FavUrl", SPHttpUtility.HtmlUrlAttributeEncode(FavoritesUrl));
		dropdownMenu.TokenNamesAndValues.Add("FavTitle", SPHttpUtility.HtmlEncode(FavoritesTitle));
		dropdownMenu.TokenNamesAndValues.Add("SmtLinkUrl", SPHttpUtility.HtmlUrlAttributeEncode(LinkUrl));
	}

	protected override void CreateChildControls()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		base.CreateChildControls();
		dropdownMenu = new Menu(base.Title);
		((Control)(object)dropdownMenu).ID = CommonUtilities.GetUniqueControlId("SmtToolbarDropdownSettings");
		string uniqueControlId = CommonUtilities.GetUniqueControlId("SmtToolbarDropdownSettings");
		dropdownMenu.ClientIdOverride = uniqueControlId;
		dropdownMenu.AlignmentElementOverrideClientId = uniqueControlId + "_t";
		dropdownMenu.TemplateId = "TBSettingsMenuTemplate";
		((WebControl)(object)dropdownMenu).AccessKey = AccessKey;
		Controls.Add((Control)(object)dropdownMenu);
		dropdownMenu.MenuFormat = (MenuFormat)2;
		dropdownMenu.HoverCellActiveCssClass = "ms-menubuttonactivehover";
		dropdownMenu.HoverCellInActiveCssClass = "ms-menubuttoninactivehover";
		((WebControl)(object)dropdownMenu).Style.Add("vertical-align", "middle");
		wssObject = ObjectSerializer.GetObjectSerializer(nodeIdentity);
		StringBuilder stringBuilder = new StringBuilder();
		if (wssObject.Type == "SPList")
		{
			base.NavigateRelativeUrl = SmtUrlGenerator.GetListPropertiesLink(wssObject.CachedList);
			stringBuilder.Append("TBSiteSettings");
		}
		else if (wssObject.Type == "SPWeb" || wssObject.Type == "Area")
		{
			base.NavigateRelativeUrl = SmtUrlGenerator.GetWebPropertiesLink(wssObject.Web);
			stringBuilder.Append("TBListSettings");
		}
		else
		{
			stringBuilder.Append("TBListSettings");
			stringBuilder.Append(",");
			stringBuilder.Append("TBSiteSettings");
		}
		if (!Page.Request.Browser.Browser.Equals("IE", StringComparison.OrdinalIgnoreCase))
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(",TBFavorites");
			}
			else
			{
				stringBuilder.Append("TBFavorites");
			}
		}
		SPAlternateUrlCollection alternateUrls = SPContext.Current.Site.WebApplication.AlternateUrls;
		if (alternateUrls.Count > 0)
		{
			SPUrlZone val = ((SPContext.Current == null || SPContext.Current.Site == null) ? ((SPUrlZone)0) : SPContext.Current.Site.Zone);
			SPAlternateUrl responseUrl = alternateUrls.GetResponseUrl(val);
			FavoritesUrl = CommonUtilities.ConcatUrls(responseUrl.Uri.AbsoluteUri, LinkUrl);
		}
		else
		{
			FavoritesUrl = CommonUtilities.ConcatUrls(CommonUtilities.CurrentUri.Scheme + "://" + CommonUtilities.CurrentUri.Host + ":" + CommonUtilities.CurrentUri.Port, LinkUrl);
		}
		FavoritesTitle = Resources.GetString("SmtToolTitle") + " - " + wssObject.Title;
		if (stringBuilder.Length > 0)
		{
			dropdownMenu.HiddenMenuItemIds = stringBuilder.ToString().Trim();
		}
		dropdownMenu.InitializeControlIds(NamingContainer);
	}
}
