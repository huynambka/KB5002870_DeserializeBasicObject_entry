using System.Globalization;
using System.Runtime.Serialization;
using System.Web.UI;
using Microsoft.Office.Access.Services.OM;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Services.MossHost.UI;

internal abstract class ChromeRendererBase
{
	[DataContract]
	protected class SettingsLink
	{
		[DataMember(Name = "displayName")]
		public string DisplayName;

		[DataMember(Name = "onClick")]
		public string OnClick;
	}

	[DataContract]
	protected class NavigationOptions
	{
		[DataMember(Name = "userName")]
		public string UserName;

		[DataMember(Name = "appTitle")]
		public string AppTitle;

		[DataMember(Name = "siteTitle")]
		public string SiteTitle;

		[DataMember(Name = "siteUrl")]
		public string SiteUrl;

		[DataMember(Name = "formId")]
		public string FormID;

		[DataMember(Name = "appHelpPageOnClick")]
		public string AppHelpPageOnClick;

		[DataMember(Name = "settingsLinks")]
		public SettingsLink[] SettingsLinks;

		[DataMember(Name = "bottomHeaderVisible")]
		public bool BottomHeaderVisible;

		[DataMember(Name = "rightToLeft")]
		public bool RightToLeft;

		[DataMember(Name = "appWebUrl")]
		public string AppWebUrl;

		[DataMember(Name = "onCssLoaded")]
		public string OnCssLoaded;

		[DataMember(Name = "clientTag")]
		public int ClientTag;
	}

	private const string SurveyFormId = "816";

	internal ChromeRenderOptions RenderOptions { get; private set; }

	public ChromeRendererBase(ChromeRenderOptions renderOptions)
	{
		RenderOptions = renderOptions;
	}

	public abstract void Render(HtmlTextWriter writer);

	protected static string GetOpenInAccessLink()
	{
		string value = SPUtility.ReplaceEmbeddedPrefixedUrlsWithServerRelativeUrls("~siteLayouts/accsvc/OpenInAccess.aspx");
		value = StringUtilities.EncodeForHttpHeader(value, encodeUnicode: true);
		return string.Format(CultureInfo.InvariantCulture, "Access.Helper.downloadInPlace('{0}'); return false;", new object[1] { value });
	}

	protected static NavigationOptions CreateNavigationOptions(SafeSPWeb web)
	{
		NavigationOptions navigationOptions = new NavigationOptions();
		navigationOptions.UserName = ContextScope.Current.User.Name;
		navigationOptions.AppTitle = web.Title;
		navigationOptions.AppWebUrl = web.Url;
		navigationOptions.SiteTitle = StringManager.GetString(StringManager.StringId.SiteMenu_NavigateUp);
		navigationOptions.SiteUrl = web.ParentWeb.NonHostHeaderUrl;
		navigationOptions.FormID = "816";
		navigationOptions.AppHelpPageOnClick = string.Empty;
		navigationOptions.BottomHeaderVisible = false;
		navigationOptions.RightToLeft = web.RegionalSettings.IsUIRightToLeft;
		navigationOptions.OnCssLoaded = "Access.ElementExpansionManager.OnCssLoaded()";
		navigationOptions.ClientTag = web.ClientTag;
		return navigationOptions;
	}
}
