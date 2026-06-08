using System;
using System.Globalization;
using System.Text;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.CodeBehind;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Publishing.WebServices;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Design;

internal static class ComponentMarkup
{
	[Flags]
	internal enum PageDirectives
	{
		None = 0,
		WebControlsNameSpace = 1,
		WebPartPagesNameSpace = 2,
		MUISelectorControl = 4,
		WelcomeControl = 8,
		PublishingWebControlsNameSpace = 0x10,
		PublishingNavigationNameSpace = 0x20,
		SearchWebControlsNameSpace = 0x40,
		PublishingRibbonControl = 0x80
	}

	internal const string PageHead = "<!--SID:00 -->\r\n<meta name=\"GENERATOR\" content=\"Microsoft SharePoint\"/>\r\n<meta http-equiv=\"Content-type\" content=\"text/html; charset=utf-8\" />\r\n<meta http-equiv=\"X-UA-Compatible\" content=\"IE=10\"/>\r\n<meta http-equiv=\"Expires\" content=\"0\"/>\r\n<SharePoint:RobotsMetaTag runat=\"server\" />\r\n<SharePoint:PageTitle runat=\"server\">\r\n    <asp:ContentPlaceHolder id=\"PlaceHolderPageTitle\" runat=\"server\">\r\n        <SharePoint:ProjectProperty Property=\"Title\" runat=\"server\" />\r\n    </asp:ContentPlaceHolder>\r\n</SharePoint:PageTitle>\r\n\r\n<SharePoint:StartScript runat=\"server\" />\r\n<SharePoint:CssLink runat=\"server\" Version=\"15\" />\r\n<SharePoint:CacheManifestLink runat=\"server\"/>\r\n<SharePoint:PageRenderMode runat=\"server\" RenderModeType=\"Standard\" />\r\n\r\n<SharePoint:ScriptLink language=\"javascript\" name=\"core.js\" OnDemand=\"true\" runat=\"server\" Localizable=\"false\" />\r\n<SharePoint:ScriptLink language=\"javascript\" name=\"menu.js\" OnDemand=\"true\" runat=\"server\" Localizable=\"false\" />\r\n<SharePoint:ScriptLink language=\"javascript\" name=\"callout.js\" OnDemand=\"true\" runat=\"server\" Localizable=\"false\"/>\r\n<SharePoint:ScriptLink language=\"javascript\" name=\"sharing.js\" OnDemand=\"true\" runat=\"server\" Localizable=\"false\" />\r\n<SharePoint:ScriptLink language=\"javascript\" name=\"suitelinks.js\" OnDemand=\"true\" runat=\"server\" Localizable=\"false\" />\r\n\r\n<SharePoint:CustomJSUrl runat=\"server\"/>\r\n<SharePoint:SoapDiscoveryLink runat=\"server\"/>\r\n<SharePoint:AjaxDelta id=\"DeltaPlaceHolderAdditionalPageHead\" Container=\"false\" runat=\"server\">\r\n    <asp:ContentPlaceHolder id=\"PlaceHolderAdditionalPageHead\" runat=\"server\"/>\r\n    <SharePoint:DelegateControl runat=\"server\" ControlId=\"AdditionalPageHead\" AllowMultipleControls=\"true\"/>\r\n    <asp:ContentPlaceHolder id=\"PlaceHolderBodyAreaClass\" runat=\"server\" />\r\n</SharePoint:AjaxDelta>\r\n\r\n<SharePoint:CssRegistration Name=\"Themable/corev15.css\" runat=\"server\" />\r\n<SharePoint:AjaxDelta id=\"DeltaSPWebPartManager\" runat=\"server\">\r\n    <WebPartPages:SPWebPartManager runat=\"server\" />\r\n</SharePoint:AjaxDelta>\r\n";

	internal const string WebPartZone = "<div xmlns-output:ie=\"ie\">\r\n    <WebPartPages:WebPartZone runat=\"server\" AllowPersonalization=\"false\" ID=\"x{1}\" FrameType=\"TitleBarOnly\" Orientation=\"Vertical\">\r\n        <ZoneTemplate>\r\n            <!--DC: {0} -->\r\n        </ZoneTemplate>\r\n    </WebPartPages:WebPartZone>\r\n</div>";

	internal const string SignIn = "<SharePoint:SPSecurityTrimmedControl runat=\"server\" AuthenticationRestrictions=\"AnonymousUsersOnly\">\r\n    <wssucw:Welcome runat=\"server\" EnableViewState=\"false\" />\r\n</SharePoint:SPSecurityTrimmedControl>";

	internal const string EditModePanelShowInEdit = "<Publishing:EditModePanel runat=\"server\" CssClass=\"edit-mode-panel\">\r\n    <div class=\"DefaultContentBlock\" style=\"border:medium black solid; background:yellow; color:black; margin:20px; padding:10px;\">\r\n        {0}\r\n    </div>\r\n</Publishing:EditModePanel>";

	internal const string EditModePageField = "<Publishing:EditModePanel runat=\"server\" CssClass=\"edit-mode-panel\"><{0}:{1} FieldName=\"{2}\" runat=\"server\"/></Publishing:EditModePanel>";

	internal const string EditModePanelShowInRead = "<Publishing:EditModePanel runat=\"server\" PageDisplayMode=\"Display\">\r\n    <div class=\"DefaultContentBlock\" style=\"border:medium black solid; background:yellow; color:black; margin:20px; padding:10px;\">\r\n        {0}\r\n    </div>\r\n</Publishing:EditModePanel>";

	internal const string SecurityTrimmedAuthors = "<SharePoint:SPSecurityTrimmedControl runat=\"server\" Permissions=\"AddAndCustomizePages\">\r\n    <div class=\"DefaultContentBlock\" style=\"border:medium black solid; background:yellow; color:black; margin:20px; padding:10px;\">\r\n        {0}\r\n    </div>\r\n</SharePoint:SPSecurityTrimmedControl>";

	internal const string SecurityTrimmedAuthenticated = "<SharePoint:SPSecurityTrimmedControl runat=\"server\" Permissions=\"ViewPages\">\r\n    <div class=\"DefaultContentBlock\" style=\"border:medium black solid; background:yellow; color:black; margin:20px; padding:10px;\">\r\n        {0}\r\n    </div>\r\n</SharePoint:SPSecurityTrimmedControl>";

	internal const string SecurityTrimmedAdministrators = "<SharePoint:SPSecurityTrimmedControl runat=\"server\" Permissions=\"FullMask \">\r\n    <div class=\"DefaultContentBlock\" style=\"border:medium black solid; background:yellow; color:black; margin:20px; padding:10px;\">\r\n        {0}\r\n    </div>\r\n</SharePoint:SPSecurityTrimmedControl>";

	internal const string MobilePanel = "<Publishing:DeviceChannelPanel runat=\"server\" IncludedChannels=\"\">\r\n    <div class=\"DefaultContentBlock\" style=\"border:medium black solid; background:yellow; color:black; margin:20px; padding:10px;\">\r\n        {0}\r\n    </div>\r\n</Publishing:DeviceChannelPanel>";

	internal const string ItemDisplayTemplate = "";

	internal const string CustomMarkup = "";

	internal const string SiteLogo = "<SharePoint:AjaxDelta BlockElement=\"true\" runat=\"server\">\r\n    <SharePoint:SPSimpleSiteLink CssClass=\"ms-siteicon-a\" runat=\"server\" ID=\"x{1}\" >\r\n        <SharePoint:SiteLogoImage CssClass=\"ms-siteicon-img\" name=\"onetidHeadbnnr0\" ID=\"x{2}\" LogoImageUrl=\"/{0}/images/siteIcon.png\" runat=\"server\"/>\r\n    </SharePoint:SPSimpleSiteLink>\r\n</SharePoint:AjaxDelta>\r\n";

	internal const string SiteTitle = "<SharePoint:AjaxDelta runat=\"server\">\r\n    <SharePoint:SPLinkButton runat=\"server\" NavigateUrl=\"~site/\">\r\n        <SharePoint:ProjectProperty Property=\"Title\" runat=\"server\" />\r\n    </SharePoint:SPLinkButton>\r\n</SharePoint:AjaxDelta>";

	internal const string SiteElement = "<SharePoint:AjaxDelta BlockElement=\"true\" runat=\"server\">\r\n    <Publishing:SiteElementControl runat=\"server\" FieldName=\"{0}\"></Publishing:SiteElementControl>\r\n</SharePoint:AjaxDelta>\r\n";

	internal const string TopNavigationNoFlyoutWithStartNode = "<SharePoint:AjaxDelta ID=\"DeltaTopNavigation\" BlockElement=\"true\" CssClass=\"ms-displayInline ms-core-navigation ms-dialogHidden\" runat=\"server\">\r\n    <SharePoint:DelegateControl runat=\"server\" ControlId=\"TopNavigationDataSource\" Id=\"topNavigationDelegate\" >\r\n        <Template_Controls>\r\n            <asp:SiteMapDataSource ShowStartingNode=\"True\" SiteMapProvider=\"SPNavigationProvider\" ID=\"topSiteMap\" runat=\"server\" StartingNodeUrl=\"sid:1002\"/>\r\n        </Template_Controls>\r\n    </SharePoint:DelegateControl>\r\n    <a name=\"startNavigation\"> </a>\r\n    <asp:ContentPlaceHolder ID=\"PlaceHolderTopNavBar\" runat=\"server\">\r\n        <SharePoint:AspMenu ID=\"TopNavigationMenu\" runat=\"server\" EnableViewState=\"false\" DataSourceID=\"topSiteMap\" AccessKey=\"&lt;%$Resources:wss,navigation_accesskey%&gt;\" UseSimpleRendering=\"true\" UseSeparateCss=\"false\" Orientation=\"Horizontal\" StaticDisplayLevels=\"2\" AdjustForShowStartingNode=\"false\" MaximumDynamicDisplayLevels=\"0\" SkipLinkText=\"\" />\r\n    </asp:ContentPlaceHolder>\r\n</SharePoint:AjaxDelta>\r\n";

	internal const string QuickLaunch = "<div id=\"sideNavBox\" class=\"ms-dialogHidden ms-forceWrap ms-noList\">\r\n    <SharePoint:AjaxDelta ID=\"DeltaPlaceHolderLeftNavBar\" BlockElement=\"true\" CssClass=\"ms-core-navigation\" runat=\"server\">\r\n        <asp:ContentPlaceHolder ID=\"PlaceHolderLeftNavBar\" runat=\"server\">\r\n            <asp:ContentPlaceHolder ID=\"PlaceHolderLeftNavBarTop\" runat=\"server\" />\r\n            <asp:ContentPlaceHolder ID=\"PlaceHolderQuickLaunchTop\" runat=\"server\"/>\r\n            <asp:ContentPlaceHolder ID=\"PlaceHolderLeftNavBarDataSource\" runat=\"server\" />\r\n            <asp:ContentPlaceHolder ID=\"PlaceHolderCalendarNavigator\" runat=\"server\" />\r\n            <asp:ContentPlaceHolder ID=\"PlaceHolderLeftActions\" runat=\"server\" />\r\n\r\n            <SharePoint:SPNavigationManager ID=\"QuickLaunchNavigationManager\" runat=\"server\" QuickLaunchControlId=\"v4QuickLaunchMenu\" ContainedControl=\"QuickLaunch\" EnableViewState=\"false\">\r\n                <SharePoint:DelegateControl runat=\"server\" ControlId=\"QuickLaunchDataSource\"> \r\n                    <Template_Controls>\r\n                        <PublishingNavigation:PortalSiteMapDataSource runat=\"server\" ID=\"SiteMapDS\" SiteMapProvider=\"CurrentNavigation\" EnableViewState=\"false\" StartFromCurrentNode=\"true\" ShowStartingNode=\"false\" TrimNonCurrentTypes=\"Heading\" />\r\n                    </Template_Controls>\r\n                </SharePoint:DelegateControl>\r\n                <SharePoint:AspMenu ID=\"V4QuickLaunchMenu\"  runat=\"server\"  EnableViewState=\"false\" DataSourceId=\"QuickLaunchSiteMap\" UseSimpleRendering=\"true\" Orientation=\"Vertical\" StaticDisplayLevels=\"3\" AdjustForShowStartingNode=\"true\" MaximumDynamicDisplayLevels=\"0\" SkipLinkText=\"\" />\r\n            </SharePoint:SPNavigationManager>\r\n            <SharePoint:SPNavigationManager ID=\"TreeViewNavigationManagerV4\" runat=\"server\" ContainedControl=\"TreeView\" CssClass=\"ms-tv-box\">\r\n                <SharePoint:SPLinkButton runat=\"server\" NavigateUrl=\"~site/{0}/viewlsts.aspx\" ID=\"idNavLinkSiteHierarchyV4\" Text=\"&lt;%$Resources:wss,treeview_header%&gt;\" accesskey=\"&lt;%$Resources:wss,quiklnch_allcontent_AK%&gt;\" CssClass=\"ms-tv-header\" />\r\n                <SharePoint:DelegateControl runat=\"server\" ControlId=\"TreeViewAndDataSource\">\r\n                    <Template_Controls>\r\n                        <SharePoint:SPHierarchyDataSourceControl runat=\"server\" ID=\"TreeViewDataSourceV4\" RootContextObject=\"Web\" IncludeDiscussionFolders=\"true\" />\r\n                        <SharePoint:SPRememberScroll runat=\"server\" ID=\"TreeViewRememberScrollV4\" onscroll=\"javascript:_spRecordScrollPositions(this);\" style=\"overflow: auto;\">\r\n                            <SharePoint:SPTreeView ID=\"WebTreeViewV4\" runat=\"server\" ShowLines=\"false\" DataSourceId=\"TreeViewDataSourceV4\" ExpandDepth=\"0\" SelectedNodeStyle-CssClass=\"ms-tv-selected\" NodeStyle-CssClass=\"ms-tv-item\" SkipLinkText=\"\" NodeIndent=\"12\"\tExpandImageUrl=\"/{0}/images/tvclosed.png\" ExpandImageUrlRtl=\"/{0}/images/tvclosedrtl.png\" CollapseImageUrl=\"/{0}/images/tvopen.png\" CollapseImageUrlRtl=\"/{0}/images/tvopenrtl.png\" NoExpandImageUrl=\"/{0}/images/tvblank.gif\"/>\r\n                        </SharePoint:SPRememberScroll>\r\n                    </Template_Controls>\r\n                </SharePoint:DelegateControl>\r\n            </SharePoint:SPNavigationManager>\r\n            <asp:ContentPlaceHolder ID=\"PlaceHolderQuickLaunchBottom\" runat=\"server\">\r\n                <hr />\r\n                <SharePoint:ClusteredSPLinkButton ID=\"idNavLinkViewAllV4\" runat=\"server\" Permissions=\"ViewFormPages\" NavigateUrl=\"~site/{0}/viewlsts.aspx\" Text=\"&lt;%$Resources:wss,quiklnch_allcontent_short%&gt;\" accesskey=\"&lt;%$Resources:wss,quiklnch_allcontent_AK%&gt;\" CssClass=\"ms-core-listMenu-item\"/>\r\n            </asp:ContentPlaceHolder>\r\n        </asp:ContentPlaceHolder>\r\n    </SharePoint:AjaxDelta>\r\n</div>";

	internal const string Breadcrumb = "<div class=\"ms-breadcrumb-dropdownBox\">\r\n    <SharePoint:AjaxDelta ID=\"DeltaBreadcrumbDropdown\" runat=\"server\">\r\n        <SharePoint:PopoutMenu runat=\"server\" ID=\"GlobalBreadCrumbNavPopout\" IconUrl=\"/{0}/images/spmpv15.png\" IconAlt=\"&lt;%$Resources:wss,master_breadcrumbIconAlt%&gt;\" ThemeKey=\"v15breadcrumb\" IconOffsetX=\"0\" IconOffsetY=\"0\" IconWidth=\"16\" IconHeight=\"16\" AnchorCss=\"ms-breadcrumb-anchor\" AnchorOpenCss=\"ms-breadcrumb-anchor-open\" MenuCss=\"ms-breadcrumb-menu ms-noList\">\r\n            <div class=\"ms-breadcrumb-top\">\r\n                <asp:Label runat=\"server\" CssClass=\"ms-breadcrumb-header\" Text=\"&lt;%$Resources:wss,master_breadcrumbHeader%&gt;\" />\r\n            </div>\r\n            <asp:ContentPlaceHolder ID=\"PlaceHolderTitleBreadcrumb\" runat=\"server\">\r\n                <SharePoint:ListSiteMapPath runat=\"server\" SiteMapProviders=\"SPSiteMapProvider,SPContentMapProvider\" RenderCurrentNodeAsLink=\"false\" PathSeparator=\"\" CssClass=\"ms-breadcrumb\" NodeStyle-CssClass=\"ms-breadcrumbNode\" CurrentNodeStyle-CssClass=\"ms-breadcrumbCurrentNode\" RootNodeStyle-CssClass=\"ms-breadcrumbRootNode\" NodeImageOffsetX=\"0\" NodeImageOffsetY=\"353\" NodeImageWidth=\"16\" NodeImageHeight=\"16\" NodeImageUrl=\"/{0}/images/fgimg.png\" RTLNodeImageOffsetX=\"0\" RTLNodeImageOffsetY=\"376\" RTLNodeImageWidth=\"16\" RTLNodeImageHeight=\"16\" RTLNodeImageUrl=\"/{0}/images/fgimg.png\" HideInteriorRootNodes=\"true\" SkipLinkText=\"\" />\r\n            </asp:ContentPlaceHolder>\r\n        </SharePoint:PopoutMenu>\r\n    </SharePoint:AjaxDelta>\r\n</div>";

	internal const string SearchboxDelegateControl = "<SharePoint:DelegateControl\r\n        runat=\"server\"\r\n        ControlId=\"SmallSearchInputBox\" /> ";

	internal const string Searchbox = "<SearchWC:SearchBoxScriptWebPart\r\n        UseSiteCollectionSettings=\"true\"  \r\n        EmitStyleReference=\"false\" \r\n        ShowQuerySuggestions=\"false\" \r\n        ChromeType=\"None\" \r\n        UseSharedSettings=\"true\"\r\n        TryInplaceQuery=\"false\"\r\n        ServerInitialRender=\"true\"\r\n        runat=\"server\"/> ";

	internal const string SmallRibbon = "\r\n<SharePoint:SPSecurityTrimmedControl runat=\"server\" HideFromSearchCrawler=\"true\" EmitDiv=\"true\">\r\n<div id=\"TurnOnAccessibility\" style=\"display:none\" class=\"s4-notdlg noindex\">\r\n    <a id=\"linkTurnOnAcc\" href=\"#\" class=\"ms-accessible ms-acc-button\" onclick=\"SetIsAccessibilityFeatureEnabled(true);UpdateAccessibilityUI();document.getElementById('linkTurnOffAcc').focus();return false;\">\r\n        <SharePoint:EncodedLiteral runat=\"server\" text=\"&lt;%$Resources:wss,master_turnonaccessibility%&gt;\" EncodeMethod=\"HtmlEncode\"/>\r\n    </a>\r\n</div>\r\n<div id=\"TurnOffAccessibility\" style=\"display:none\" class=\"s4-notdlg noindex\">\r\n    <a id=\"linkTurnOffAcc\" href=\"#\" class=\"ms-accessible ms-acc-button\" onclick=\"SetIsAccessibilityFeatureEnabled(false);UpdateAccessibilityUI();document.getElementById('linkTurnOnAcc').focus();return false;\">\r\n        <SharePoint:EncodedLiteral runat=\"server\" text=\"&lt;%$Resources:wss,master_turnoffaccessibility%&gt;\" EncodeMethod=\"HtmlEncode\"/>\r\n    </a>\r\n</div>\r\n</SharePoint:SPSecurityTrimmedControl>\r\n<div id=\"ms-designer-ribbon\">\r\n    <!--SID:02 {{{0}}}-->\r\n    <!--PS: {1} --><div class=\"DefaultContentBlock\" style=\"background:rgb(0, 114, 198); color:white; width:100%; padding:8px; height:64px; overflow:hidden;\">{3}</div><!--PE: {2} -->\r\n</div>\r\n{4}";

	internal const string Ribbon = "<PublishingRibbon:PublishingRibbon runat=\"server\" />";

	internal const string ContentPlaceHolderMain = "<SharePoint:AjaxDelta ID=\"DeltaPlaceHolderMain\" IsMainContent=\"true\" runat=\"server\">\r\n    <asp:ContentPlaceHolder ID=\"PlaceHolderMain\" runat=\"server\">\r\n        <div class=\"DefaultContentBlock\" style=\"border:medium black solid; background:yellow; color:black; margin:20px; padding:10px;\">\r\n            {0}\r\n        </div>\r\n    </asp:ContentPlaceHolder>\r\n</SharePoint:AjaxDelta>";

	internal const string EditModePanelCss = "<Publishing:EditModePanel runat=\"server\" id=\"editmodestyles\">\r\n    <SharePoint:CssRegistration name=\"&lt;% $SPUrl:~sitecollection/Style Library/~language/Themable/Core Styles/editmode15.css %&gt;\"\r\n        After=\"&lt;% $SPUrl:~sitecollection/Style Library/~language/Themable/Core Styles/pagelayouts15.css %&gt;\" runat=\"server\"/>\r\n</Publishing:EditModePanel>\r\n";

	internal const string PageLayoutField = "<{0}:{1} FieldName=\"{2}\" runat=\"server\"/>";

	internal static void AddPageDirectives(XElement markupNode, PageDirectives include)
	{
		if ((include & PageDirectives.WebControlsNameSpace) == PageDirectives.WebControlsNameSpace)
		{
			DesignUtilities.AddPageDirective(markupNode, "SharePoint", "Namespace=\"Microsoft.SharePoint.WebControls\" Assembly=\"" + AssemblyFullNames.SharePointDll + "\"");
		}
		if ((include & PageDirectives.WebPartPagesNameSpace) == PageDirectives.WebPartPagesNameSpace)
		{
			DesignUtilities.AddPageDirective(markupNode, "WebPartPages", "Namespace=\"Microsoft.SharePoint.WebPartPages\" Assembly=\"" + AssemblyFullNames.SharePointDll + "\"");
		}
		if ((include & PageDirectives.MUISelectorControl) == PageDirectives.MUISelectorControl)
		{
			DesignUtilities.AddPageDirective(markupNode, "wssucmui", "TagName=\"MUISelector\" Src=\"~/" + SPUtility.ContextControlTemplatesFolder + "/MUISelector.ascx\"");
		}
		if ((include & PageDirectives.WelcomeControl) == PageDirectives.WelcomeControl)
		{
			DesignUtilities.AddPageDirective(markupNode, "wssucw", "TagName=\"Welcome\" Src=\"~/" + SPUtility.ContextControlTemplatesFolder + "/Welcome.ascx\"");
		}
		if ((include & PageDirectives.PublishingRibbonControl) == PageDirectives.PublishingRibbonControl)
		{
			DesignUtilities.AddPageDirective(markupNode, "PublishingRibbon", "TagName=\"PublishingRibbon\" Src=\"~/" + SPUtility.ContextControlTemplatesFolder + "/Ribbon.ascx\"");
		}
		if ((include & PageDirectives.PublishingWebControlsNameSpace) == PageDirectives.PublishingWebControlsNameSpace)
		{
			DesignUtilities.AddPageDirective(markupNode, "Publishing", "Namespace=\"Microsoft.SharePoint.Publishing.WebControls\" Assembly=\"" + AssemblyFullNames.PublishingDll + "\"");
		}
		if ((include & PageDirectives.PublishingNavigationNameSpace) == PageDirectives.PublishingNavigationNameSpace)
		{
			DesignUtilities.AddPageDirective(markupNode, "PublishingNavigation", "Namespace=\"Microsoft.SharePoint.Publishing.Navigation\" Assembly=\"" + AssemblyFullNames.PublishingDll + "\"");
		}
		if ((include & PageDirectives.SearchWebControlsNameSpace) == PageDirectives.SearchWebControlsNameSpace)
		{
			DesignUtilities.AddPageDirective(markupNode, "SearchWC", "Namespace=\"Microsoft.Office.Server.Search.WebControls\" Assembly=\"" + AssemblyFullNames.SearchDll + "\"");
		}
		DesignUtilities.AddPageDirective(markupNode, "xmlns-output", "XmlnsOutput");
		DesignUtilities.AddPageDirective(markupNode, "asp", "NET");
	}

	internal static void SetMarkupOnComponent(Component component, string markup, PageDirectives include)
	{
		XElement markupNode = new XElement("markup");
		AddPageDirectives(markupNode, include);
		component.MarkupTree = DesignUtilities.SetMarkupTree(markupNode, markup);
	}

	internal static SPField GetPageField(string pageUrl, string fieldName)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ContentTypeIdFieldValue contentTypeFieldValue = ComponentRibbonHelper.GetContentTypeFieldValue(pageUrl);
		SPWeb web = SPContext.Current.Web;
		SPContentTypeCollection contentTypes = web.ContentTypes;
		SPContentType val = contentTypes[contentTypeFieldValue.Id];
		return val.Fields[fieldName];
	}

	internal static void SetComponentForPageFields(Component component, SPField field, string markup, PageDirectives include, bool shouldBeValueField)
	{
		Type type = (shouldBeValueField ? typeof(FieldValue) : SharepointPublishingToolboxService.GetFieldRenderingControlType(field));
		string text = "PageField" + type.Name;
		string dllInfo = string.Format(CultureInfo.InvariantCulture, "Namespace=\"{0}\" Assembly=\"{1}\"", new object[2]
		{
			type.Namespace,
			type.Assembly.FullName
		});
		XElement xElement = new XElement("markup");
		DesignUtilities.AddPageDirective(xElement, text, dllInfo);
		AddPageDirectives(xElement, include);
		markup = string.Format(CultureInfo.InvariantCulture, markup, new object[3]
		{
			text,
			type.Name,
			field.Id.ToString()
		});
		component.MarkupTree = DesignUtilities.SetMarkupTree(xElement, markup);
		string text2 = SPHttpUtility.HtmlEncode(field.Title);
		component.Name = Resources.GetFormattedString("HtmlDesignPageFieldsName", text2);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(Resources.GetString("HtmlDesignPageFieldsDescriptionIntro"));
		string staticName;
		if ((staticName = field.StaticName) != null && staticName == "PublishingPageImage")
		{
			stringBuilder.Append(Resources.GetFormattedString("HtmlDesignPageFieldDescriptionPublishingPageImage", CommonUtilities.ConcatUrls(SPContext.Current.Site.ServerRelativeUrl, SPUtility.ContextLayoutsFolder, "ImageRenditionSettings.aspx")));
		}
		else
		{
			stringBuilder.Append(Resources.GetFormattedString("HtmlDesignPageFieldsDescriptionBody", GetFieldDescription(field)));
		}
		component.Description = stringBuilder.ToString();
		component.Icon = SPUtility.ContextImagesRoot + "pagefields32.png";
	}

	internal static void SetComponentForPageFields(Component component, SPField field, bool shouldBeValueField)
	{
		SetComponentForPageFields(component, field, "<{0}:{1} FieldName=\"{2}\" runat=\"server\"/>", PageDirectives.None, shouldBeValueField);
	}

	internal static void SetComponentForPageFields(Component component, SPField field)
	{
		SetComponentForPageFields(component, field, "<{0}:{1} FieldName=\"{2}\" runat=\"server\"/>", PageDirectives.None, shouldBeValueField: false);
	}

	internal static void SetComponentForSiteElement(Component component, string fieldName, PageDirectives include)
	{
		XElement markupNode = new XElement("markup");
		AddPageDirectives(markupNode, include);
		AddPageDirectives(markupNode, PageDirectives.WebControlsNameSpace);
		string markup = string.Format(CultureInfo.InvariantCulture, "<SharePoint:AjaxDelta BlockElement=\"true\" runat=\"server\">\r\n    <Publishing:SiteElementControl runat=\"server\" FieldName=\"{0}\"></Publishing:SiteElementControl>\r\n</SharePoint:AjaxDelta>\r\n", new object[1] { SPHttpUtility.HtmlEncode(fieldName) });
		component.MarkupTree = DesignUtilities.SetMarkupTree(markupNode, markup);
		component.Name = Resources.GetString("HtmlDesignSiteElementName");
		component.Description = Resources.GetString("HtmlDesignSiteElementDescription");
		component.Icon = "/_layouts/images/discussHH.png";
	}

	internal static void PopulateComponentSpecificValues(string componentName, string fieldName, string pageUrl, Component componentObj)
	{
		//IL_0929: Unknown result type (might be due to invalid IL or missing references)
		if (string.Compare(componentName, "PageHeadContents", StringComparison.OrdinalIgnoreCase) == 0)
		{
			componentObj.Name = Resources.GetString("HtmlDesignPageHeadContentsName");
			componentObj.Description = Resources.GetString("HtmlDesignPageHeadContentsDescription");
			componentObj.HasDivAround = false;
			componentObj.Icon = "/_layouts/images/discussHH.png";
			string markup = string.Format(CultureInfo.InvariantCulture, "<!--SID:00 -->\r\n<meta name=\"GENERATOR\" content=\"Microsoft SharePoint\"/>\r\n<meta http-equiv=\"Content-type\" content=\"text/html; charset=utf-8\" />\r\n<meta http-equiv=\"X-UA-Compatible\" content=\"IE=10\"/>\r\n<meta http-equiv=\"Expires\" content=\"0\"/>\r\n<SharePoint:RobotsMetaTag runat=\"server\" />\r\n<SharePoint:PageTitle runat=\"server\">\r\n    <asp:ContentPlaceHolder id=\"PlaceHolderPageTitle\" runat=\"server\">\r\n        <SharePoint:ProjectProperty Property=\"Title\" runat=\"server\" />\r\n    </asp:ContentPlaceHolder>\r\n</SharePoint:PageTitle>\r\n\r\n<SharePoint:StartScript runat=\"server\" />\r\n<SharePoint:CssLink runat=\"server\" Version=\"15\" />\r\n<SharePoint:CacheManifestLink runat=\"server\"/>\r\n<SharePoint:PageRenderMode runat=\"server\" RenderModeType=\"Standard\" />\r\n\r\n<SharePoint:ScriptLink language=\"javascript\" name=\"core.js\" OnDemand=\"true\" runat=\"server\" Localizable=\"false\" />\r\n<SharePoint:ScriptLink language=\"javascript\" name=\"menu.js\" OnDemand=\"true\" runat=\"server\" Localizable=\"false\" />\r\n<SharePoint:ScriptLink language=\"javascript\" name=\"callout.js\" OnDemand=\"true\" runat=\"server\" Localizable=\"false\"/>\r\n<SharePoint:ScriptLink language=\"javascript\" name=\"sharing.js\" OnDemand=\"true\" runat=\"server\" Localizable=\"false\" />\r\n<SharePoint:ScriptLink language=\"javascript\" name=\"suitelinks.js\" OnDemand=\"true\" runat=\"server\" Localizable=\"false\" />\r\n\r\n<SharePoint:CustomJSUrl runat=\"server\"/>\r\n<SharePoint:SoapDiscoveryLink runat=\"server\"/>\r\n<SharePoint:AjaxDelta id=\"DeltaPlaceHolderAdditionalPageHead\" Container=\"false\" runat=\"server\">\r\n    <asp:ContentPlaceHolder id=\"PlaceHolderAdditionalPageHead\" runat=\"server\"/>\r\n    <SharePoint:DelegateControl runat=\"server\" ControlId=\"AdditionalPageHead\" AllowMultipleControls=\"true\"/>\r\n    <asp:ContentPlaceHolder id=\"PlaceHolderBodyAreaClass\" runat=\"server\" />\r\n</SharePoint:AjaxDelta>\r\n\r\n<SharePoint:CssRegistration Name=\"Themable/corev15.css\" runat=\"server\" />\r\n<SharePoint:AjaxDelta id=\"DeltaSPWebPartManager\" runat=\"server\">\r\n    <WebPartPages:SPWebPartManager runat=\"server\" />\r\n</SharePoint:AjaxDelta>\r\n");
			SetMarkupOnComponent(componentObj, markup, PageDirectives.WebControlsNameSpace | PageDirectives.WebPartPagesNameSpace);
		}
		else if (string.Compare(componentName, "ItemDisplayTemplate", StringComparison.OrdinalIgnoreCase) == 0)
		{
			componentObj.Name = Resources.GetString("HtmlDesignItemDisplayTemplateName");
			componentObj.Description = Resources.GetString("HtmlDesignItemDisplayTemplateDescription");
			componentObj.Icon = "/_layouts/images/discussHH.png";
			SetMarkupOnComponent(componentObj, "", PageDirectives.None);
		}
		else if (string.Compare(componentName, "CustomMarkup", StringComparison.OrdinalIgnoreCase) == 0)
		{
			componentObj.Name = Resources.GetString("HtmlDesignCustomMarkupName");
			componentObj.Description = Resources.GetString("HtmlDesignCustomMarkupDescription");
			componentObj.Icon = SPUtility.ContextImagesRoot + "custommarkup32.png";
			SetMarkupOnComponent(componentObj, "", PageDirectives.None);
		}
		else if (string.Compare(componentName, "DeviceChannelPanel", StringComparison.OrdinalIgnoreCase) == 0)
		{
			componentObj.Name = Resources.GetString("HtmlDesignMobilePanelName");
			string text = CommonUtilities.ConcatUrls(SPContext.Current.Site.ServerRelativeUrl, "DeviceChannels");
			string text2 = DesignPage.GetLinkAsPopUpPage(text, null, maximizeDialog: true) + " return false;";
			componentObj.Description = Resources.GetFormattedString("HtmlDesignMobilePanelDescription", text, text2);
			componentObj.Icon = SPUtility.ContextImagesRoot + "mobilepanel32.png";
			componentObj.IsContainer = true;
			string markup2 = FormatContainerMarkup("<Publishing:DeviceChannelPanel runat=\"server\" IncludedChannels=\"\">\r\n    <div class=\"DefaultContentBlock\" style=\"border:medium black solid; background:yellow; color:black; margin:20px; padding:10px;\">\r\n        {0}\r\n    </div>\r\n</Publishing:DeviceChannelPanel>", "HtmlDesignMobileContentContent");
			SetMarkupOnComponent(componentObj, markup2, PageDirectives.PublishingWebControlsNameSpace);
		}
		else if (string.Compare(componentName, "PageFields", StringComparison.OrdinalIgnoreCase) == 0)
		{
			SPField pageField = GetPageField(pageUrl, fieldName);
			SetComponentForPageFields(componentObj, pageField);
		}
		else if (string.Compare(componentName, "SiteLogo", StringComparison.OrdinalIgnoreCase) == 0)
		{
			componentObj.Name = Resources.GetString("HtmlDesignSiteLogoName");
			componentObj.Description = Resources.GetString("HtmlDesignSiteLogoDescription");
			componentObj.Icon = SPUtility.ContextImagesRoot + "sitelogo32.png";
			string markup3 = string.Format(CultureInfo.InvariantCulture, "<SharePoint:AjaxDelta BlockElement=\"true\" runat=\"server\">\r\n    <SharePoint:SPSimpleSiteLink CssClass=\"ms-siteicon-a\" runat=\"server\" ID=\"x{1}\" >\r\n        <SharePoint:SiteLogoImage CssClass=\"ms-siteicon-img\" name=\"onetidHeadbnnr0\" ID=\"x{2}\" LogoImageUrl=\"/{0}/images/siteIcon.png\" runat=\"server\"/>\r\n    </SharePoint:SPSimpleSiteLink>\r\n</SharePoint:AjaxDelta>\r\n", new object[3]
			{
				SPUtility.ContextLayoutsFolder,
				Guid.NewGuid().ToString("N"),
				Guid.NewGuid().ToString("N")
			});
			SetMarkupOnComponent(componentObj, markup3, PageDirectives.WebControlsNameSpace);
		}
		else if (string.Compare(componentName, "SiteTitle", StringComparison.OrdinalIgnoreCase) == 0)
		{
			componentObj.Name = Resources.GetString("HtmlDesignSiteTitleName");
			componentObj.Description = Resources.GetString("HtmlDesignSiteTitleDescription");
			componentObj.Icon = SPUtility.ContextImagesRoot + "sitetitle32.png";
			SetMarkupOnComponent(componentObj, "<SharePoint:AjaxDelta runat=\"server\">\r\n    <SharePoint:SPLinkButton runat=\"server\" NavigateUrl=\"~site/\">\r\n        <SharePoint:ProjectProperty Property=\"Title\" runat=\"server\" />\r\n    </SharePoint:SPLinkButton>\r\n</SharePoint:AjaxDelta>", PageDirectives.WebControlsNameSpace);
		}
		else if (string.Compare(componentName, "SiteElement", StringComparison.OrdinalIgnoreCase) == 0)
		{
			SetComponentForSiteElement(componentObj, fieldName, PageDirectives.PublishingWebControlsNameSpace);
		}
		else if (string.Compare(componentName, "TopNavigationNoFlyoutWithStartNode", StringComparison.OrdinalIgnoreCase) == 0)
		{
			componentObj.Name = Resources.GetString("HtmlDesignTopNavigationName");
			componentObj.Description = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("HtmlDesignTopNavigationDescription"), new object[1] { SiteAdminUrls.GetUrl(SiteAdminPages.NavigationSettings) });
			componentObj.Icon = SPUtility.ContextImagesRoot + "topnavigation32.png";
			SetMarkupOnComponent(componentObj, "<SharePoint:AjaxDelta ID=\"DeltaTopNavigation\" BlockElement=\"true\" CssClass=\"ms-displayInline ms-core-navigation ms-dialogHidden\" runat=\"server\">\r\n    <SharePoint:DelegateControl runat=\"server\" ControlId=\"TopNavigationDataSource\" Id=\"topNavigationDelegate\" >\r\n        <Template_Controls>\r\n            <asp:SiteMapDataSource ShowStartingNode=\"True\" SiteMapProvider=\"SPNavigationProvider\" ID=\"topSiteMap\" runat=\"server\" StartingNodeUrl=\"sid:1002\"/>\r\n        </Template_Controls>\r\n    </SharePoint:DelegateControl>\r\n    <a name=\"startNavigation\"> </a>\r\n    <asp:ContentPlaceHolder ID=\"PlaceHolderTopNavBar\" runat=\"server\">\r\n        <SharePoint:AspMenu ID=\"TopNavigationMenu\" runat=\"server\" EnableViewState=\"false\" DataSourceID=\"topSiteMap\" AccessKey=\"&lt;%$Resources:wss,navigation_accesskey%&gt;\" UseSimpleRendering=\"true\" UseSeparateCss=\"false\" Orientation=\"Horizontal\" StaticDisplayLevels=\"2\" AdjustForShowStartingNode=\"false\" MaximumDynamicDisplayLevels=\"0\" SkipLinkText=\"\" />\r\n    </asp:ContentPlaceHolder>\r\n</SharePoint:AjaxDelta>\r\n", PageDirectives.WebControlsNameSpace);
		}
		else if (string.Compare(componentName, "QuickLaunch", StringComparison.OrdinalIgnoreCase) == 0)
		{
			componentObj.Name = Resources.GetString("HtmlDesignQuickLaunchName");
			componentObj.Description = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("HtmlDesignQuickLaunchDescription"), new object[1] { SiteAdminUrls.GetUrl(SiteAdminPages.NavigationSettings) });
			componentObj.Icon = SPUtility.ContextImagesRoot + "quicklaunch32.png";
			SetMarkupOnComponent(componentObj, "<div id=\"sideNavBox\" class=\"ms-dialogHidden ms-forceWrap ms-noList\">\r\n    <SharePoint:AjaxDelta ID=\"DeltaPlaceHolderLeftNavBar\" BlockElement=\"true\" CssClass=\"ms-core-navigation\" runat=\"server\">\r\n        <asp:ContentPlaceHolder ID=\"PlaceHolderLeftNavBar\" runat=\"server\">\r\n            <asp:ContentPlaceHolder ID=\"PlaceHolderLeftNavBarTop\" runat=\"server\" />\r\n            <asp:ContentPlaceHolder ID=\"PlaceHolderQuickLaunchTop\" runat=\"server\"/>\r\n            <asp:ContentPlaceHolder ID=\"PlaceHolderLeftNavBarDataSource\" runat=\"server\" />\r\n            <asp:ContentPlaceHolder ID=\"PlaceHolderCalendarNavigator\" runat=\"server\" />\r\n            <asp:ContentPlaceHolder ID=\"PlaceHolderLeftActions\" runat=\"server\" />\r\n\r\n            <SharePoint:SPNavigationManager ID=\"QuickLaunchNavigationManager\" runat=\"server\" QuickLaunchControlId=\"v4QuickLaunchMenu\" ContainedControl=\"QuickLaunch\" EnableViewState=\"false\">\r\n                <SharePoint:DelegateControl runat=\"server\" ControlId=\"QuickLaunchDataSource\"> \r\n                    <Template_Controls>\r\n                        <PublishingNavigation:PortalSiteMapDataSource runat=\"server\" ID=\"SiteMapDS\" SiteMapProvider=\"CurrentNavigation\" EnableViewState=\"false\" StartFromCurrentNode=\"true\" ShowStartingNode=\"false\" TrimNonCurrentTypes=\"Heading\" />\r\n                    </Template_Controls>\r\n                </SharePoint:DelegateControl>\r\n                <SharePoint:AspMenu ID=\"V4QuickLaunchMenu\"  runat=\"server\"  EnableViewState=\"false\" DataSourceId=\"QuickLaunchSiteMap\" UseSimpleRendering=\"true\" Orientation=\"Vertical\" StaticDisplayLevels=\"3\" AdjustForShowStartingNode=\"true\" MaximumDynamicDisplayLevels=\"0\" SkipLinkText=\"\" />\r\n            </SharePoint:SPNavigationManager>\r\n            <SharePoint:SPNavigationManager ID=\"TreeViewNavigationManagerV4\" runat=\"server\" ContainedControl=\"TreeView\" CssClass=\"ms-tv-box\">\r\n                <SharePoint:SPLinkButton runat=\"server\" NavigateUrl=\"~site/{0}/viewlsts.aspx\" ID=\"idNavLinkSiteHierarchyV4\" Text=\"&lt;%$Resources:wss,treeview_header%&gt;\" accesskey=\"&lt;%$Resources:wss,quiklnch_allcontent_AK%&gt;\" CssClass=\"ms-tv-header\" />\r\n                <SharePoint:DelegateControl runat=\"server\" ControlId=\"TreeViewAndDataSource\">\r\n                    <Template_Controls>\r\n                        <SharePoint:SPHierarchyDataSourceControl runat=\"server\" ID=\"TreeViewDataSourceV4\" RootContextObject=\"Web\" IncludeDiscussionFolders=\"true\" />\r\n                        <SharePoint:SPRememberScroll runat=\"server\" ID=\"TreeViewRememberScrollV4\" onscroll=\"javascript:_spRecordScrollPositions(this);\" style=\"overflow: auto;\">\r\n                            <SharePoint:SPTreeView ID=\"WebTreeViewV4\" runat=\"server\" ShowLines=\"false\" DataSourceId=\"TreeViewDataSourceV4\" ExpandDepth=\"0\" SelectedNodeStyle-CssClass=\"ms-tv-selected\" NodeStyle-CssClass=\"ms-tv-item\" SkipLinkText=\"\" NodeIndent=\"12\"\tExpandImageUrl=\"/{0}/images/tvclosed.png\" ExpandImageUrlRtl=\"/{0}/images/tvclosedrtl.png\" CollapseImageUrl=\"/{0}/images/tvopen.png\" CollapseImageUrlRtl=\"/{0}/images/tvopenrtl.png\" NoExpandImageUrl=\"/{0}/images/tvblank.gif\"/>\r\n                        </SharePoint:SPRememberScroll>\r\n                    </Template_Controls>\r\n                </SharePoint:DelegateControl>\r\n            </SharePoint:SPNavigationManager>\r\n            <asp:ContentPlaceHolder ID=\"PlaceHolderQuickLaunchBottom\" runat=\"server\">\r\n                <hr />\r\n                <SharePoint:ClusteredSPLinkButton ID=\"idNavLinkViewAllV4\" runat=\"server\" Permissions=\"ViewFormPages\" NavigateUrl=\"~site/{0}/viewlsts.aspx\" Text=\"&lt;%$Resources:wss,quiklnch_allcontent_short%&gt;\" accesskey=\"&lt;%$Resources:wss,quiklnch_allcontent_AK%&gt;\" CssClass=\"ms-core-listMenu-item\"/>\r\n            </asp:ContentPlaceHolder>\r\n        </asp:ContentPlaceHolder>\r\n    </SharePoint:AjaxDelta>\r\n</div>", PageDirectives.WebControlsNameSpace | PageDirectives.PublishingNavigationNameSpace);
		}
		else if (string.Compare(componentName, "Breadcrumb", StringComparison.OrdinalIgnoreCase) == 0)
		{
			componentObj.Name = Resources.GetString("HtmlDesignBreadcrumbName");
			componentObj.Description = Resources.GetString("HtmlDesignBreadcrumbDescription");
			componentObj.Icon = SPUtility.ContextImagesRoot + "breadcrumb32.png";
			string markup4 = string.Format(CultureInfo.InvariantCulture, "<div class=\"ms-breadcrumb-dropdownBox\">\r\n    <SharePoint:AjaxDelta ID=\"DeltaBreadcrumbDropdown\" runat=\"server\">\r\n        <SharePoint:PopoutMenu runat=\"server\" ID=\"GlobalBreadCrumbNavPopout\" IconUrl=\"/{0}/images/spmpv15.png\" IconAlt=\"&lt;%$Resources:wss,master_breadcrumbIconAlt%&gt;\" ThemeKey=\"v15breadcrumb\" IconOffsetX=\"0\" IconOffsetY=\"0\" IconWidth=\"16\" IconHeight=\"16\" AnchorCss=\"ms-breadcrumb-anchor\" AnchorOpenCss=\"ms-breadcrumb-anchor-open\" MenuCss=\"ms-breadcrumb-menu ms-noList\">\r\n            <div class=\"ms-breadcrumb-top\">\r\n                <asp:Label runat=\"server\" CssClass=\"ms-breadcrumb-header\" Text=\"&lt;%$Resources:wss,master_breadcrumbHeader%&gt;\" />\r\n            </div>\r\n            <asp:ContentPlaceHolder ID=\"PlaceHolderTitleBreadcrumb\" runat=\"server\">\r\n                <SharePoint:ListSiteMapPath runat=\"server\" SiteMapProviders=\"SPSiteMapProvider,SPContentMapProvider\" RenderCurrentNodeAsLink=\"false\" PathSeparator=\"\" CssClass=\"ms-breadcrumb\" NodeStyle-CssClass=\"ms-breadcrumbNode\" CurrentNodeStyle-CssClass=\"ms-breadcrumbCurrentNode\" RootNodeStyle-CssClass=\"ms-breadcrumbRootNode\" NodeImageOffsetX=\"0\" NodeImageOffsetY=\"353\" NodeImageWidth=\"16\" NodeImageHeight=\"16\" NodeImageUrl=\"/{0}/images/fgimg.png\" RTLNodeImageOffsetX=\"0\" RTLNodeImageOffsetY=\"376\" RTLNodeImageWidth=\"16\" RTLNodeImageHeight=\"16\" RTLNodeImageUrl=\"/{0}/images/fgimg.png\" HideInteriorRootNodes=\"true\" SkipLinkText=\"\" />\r\n            </asp:ContentPlaceHolder>\r\n        </SharePoint:PopoutMenu>\r\n    </SharePoint:AjaxDelta>\r\n</div>", new object[1] { SPUtility.ContextLayoutsFolder });
			SetMarkupOnComponent(componentObj, markup4, PageDirectives.WebControlsNameSpace);
		}
		else if (string.Compare(componentName, "SearchBox", StringComparison.OrdinalIgnoreCase) == 0)
		{
			componentObj.Name = Resources.GetString("HtmlDesignSearchBoxName");
			componentObj.Description = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("HtmlDesignSearchBoxDescription"), new object[1] { SiteAdminUrls.GetUrl(SiteAdminPages.SearchSettings) });
			componentObj.Icon = SPUtility.ContextImagesRoot + "searchbox32.png";
			SPSite site = SPContext.Current.Site;
			if (site.IsSmallBusinessWebsite())
			{
				SetMarkupOnComponent(componentObj, "<SharePoint:DelegateControl\r\n        runat=\"server\"\r\n        ControlId=\"SmallSearchInputBox\" /> ", PageDirectives.WebControlsNameSpace);
			}
			else
			{
				SetMarkupOnComponent(componentObj, "<SearchWC:SearchBoxScriptWebPart\r\n        UseSiteCollectionSettings=\"true\"  \r\n        EmitStyleReference=\"false\" \r\n        ShowQuerySuggestions=\"false\" \r\n        ChromeType=\"None\" \r\n        UseSharedSettings=\"true\"\r\n        TryInplaceQuery=\"false\"\r\n        ServerInitialRender=\"true\"\r\n        runat=\"server\"/> ", PageDirectives.SearchWebControlsNameSpace);
			}
		}
		else if (string.Compare(componentName, "Ribbon", StringComparison.OrdinalIgnoreCase) == 0)
		{
			componentObj.Name = Resources.GetString("HtmlDesignRibbonName");
			componentObj.Description = Resources.GetString("HtmlDesignRibbonDescription");
			componentObj.Icon = "/_layouts/images/discussHH.png";
			componentObj.HasDivAround = false;
			string markup5 = string.Format(CultureInfo.InvariantCulture, "\r\n<SharePoint:SPSecurityTrimmedControl runat=\"server\" HideFromSearchCrawler=\"true\" EmitDiv=\"true\">\r\n<div id=\"TurnOnAccessibility\" style=\"display:none\" class=\"s4-notdlg noindex\">\r\n    <a id=\"linkTurnOnAcc\" href=\"#\" class=\"ms-accessible ms-acc-button\" onclick=\"SetIsAccessibilityFeatureEnabled(true);UpdateAccessibilityUI();document.getElementById('linkTurnOffAcc').focus();return false;\">\r\n        <SharePoint:EncodedLiteral runat=\"server\" text=\"&lt;%$Resources:wss,master_turnonaccessibility%&gt;\" EncodeMethod=\"HtmlEncode\"/>\r\n    </a>\r\n</div>\r\n<div id=\"TurnOffAccessibility\" style=\"display:none\" class=\"s4-notdlg noindex\">\r\n    <a id=\"linkTurnOffAcc\" href=\"#\" class=\"ms-accessible ms-acc-button\" onclick=\"SetIsAccessibilityFeatureEnabled(false);UpdateAccessibilityUI();document.getElementById('linkTurnOnAcc').focus();return false;\">\r\n        <SharePoint:EncodedLiteral runat=\"server\" text=\"&lt;%$Resources:wss,master_turnoffaccessibility%&gt;\" EncodeMethod=\"HtmlEncode\"/>\r\n    </a>\r\n</div>\r\n</SharePoint:SPSecurityTrimmedControl>\r\n<div id=\"ms-designer-ribbon\">\r\n    <!--SID:02 {{{0}}}-->\r\n    <!--PS: {1} --><div class=\"DefaultContentBlock\" style=\"background:rgb(0, 114, 198); color:white; width:100%; padding:8px; height:64px; overflow:hidden;\">{3}</div><!--PE: {2} -->\r\n</div>\r\n{4}", Resources.GetString("HtmlDesignRibbonName"), Resources.GetString("HtmlDesignStartPreviewComment"), Resources.GetString("HtmlDesignEndPreviewComment"), Resources.GetString("HtmlDesignRibbonPreview"), "<SharePoint:SPSecurityTrimmedControl runat=\"server\" AuthenticationRestrictions=\"AnonymousUsersOnly\">\r\n    <wssucw:Welcome runat=\"server\" EnableViewState=\"false\" />\r\n</SharePoint:SPSecurityTrimmedControl>");
			SetMarkupOnComponent(componentObj, markup5, PageDirectives.WebControlsNameSpace | PageDirectives.WelcomeControl);
		}
		else if (string.Compare(componentName, "SignIn", StringComparison.OrdinalIgnoreCase) == 0)
		{
			componentObj.Name = Resources.GetString("HtmlDesignSignInName");
			componentObj.Description = Resources.GetString("HtmlDesignSignInDescription");
			componentObj.Icon = SPUtility.ContextImagesRoot + "signin32.png";
			SetMarkupOnComponent(componentObj, "<SharePoint:SPSecurityTrimmedControl runat=\"server\" AuthenticationRestrictions=\"AnonymousUsersOnly\">\r\n    <wssucw:Welcome runat=\"server\" EnableViewState=\"false\" />\r\n</SharePoint:SPSecurityTrimmedControl>", PageDirectives.WebControlsNameSpace | PageDirectives.WelcomeControl);
		}
		else if (string.Compare(componentName, "EditModePanelShowInEdit", StringComparison.OrdinalIgnoreCase) == 0)
		{
			componentObj.Name = Resources.GetString("HtmlDesignEditModePanelName");
			componentObj.Description = Resources.GetString("HtmlDesignEditModePanelDescription");
			componentObj.Icon = SPUtility.ContextImagesRoot + "editmodepanelinedit32.png";
			componentObj.IsContainer = true;
			string markup6 = FormatContainerMarkup("<Publishing:EditModePanel runat=\"server\" CssClass=\"edit-mode-panel\">\r\n    <div class=\"DefaultContentBlock\" style=\"border:medium black solid; background:yellow; color:black; margin:20px; padding:10px;\">\r\n        {0}\r\n    </div>\r\n</Publishing:EditModePanel>", "HtmlDesignEditModeContentContent");
			SetMarkupOnComponent(componentObj, markup6, PageDirectives.PublishingWebControlsNameSpace);
		}
		else if (string.Compare(componentName, "EditModePanelShowInRead", StringComparison.OrdinalIgnoreCase) == 0)
		{
			componentObj.Name = Resources.GetString("HtmlDesignEditModePanelName");
			componentObj.Description = Resources.GetString("HtmlDesignEditModePanelDescription");
			componentObj.Icon = SPUtility.ContextImagesRoot + "editmodepanelinread32.png";
			componentObj.IsContainer = true;
			string markup7 = FormatContainerMarkup("<Publishing:EditModePanel runat=\"server\" PageDisplayMode=\"Display\">\r\n    <div class=\"DefaultContentBlock\" style=\"border:medium black solid; background:yellow; color:black; margin:20px; padding:10px;\">\r\n        {0}\r\n    </div>\r\n</Publishing:EditModePanel>", "HtmlDesignEditModeContentContent");
			SetMarkupOnComponent(componentObj, markup7, PageDirectives.PublishingWebControlsNameSpace);
		}
		else if (string.Compare(componentName, "SecurityTrimmedAdministrators", StringComparison.OrdinalIgnoreCase) == 0)
		{
			componentObj.Name = Resources.GetString("HtmlDesignSecurityTrimName");
			componentObj.Description = Resources.GetString("HtmlDesignSecurityTrimDescription");
			componentObj.Icon = SPUtility.ContextImagesRoot + "securitytrimadministrators32.png";
			componentObj.IsContainer = true;
			string markup8 = FormatContainerMarkup("<SharePoint:SPSecurityTrimmedControl runat=\"server\" Permissions=\"FullMask \">\r\n    <div class=\"DefaultContentBlock\" style=\"border:medium black solid; background:yellow; color:black; margin:20px; padding:10px;\">\r\n        {0}\r\n    </div>\r\n</SharePoint:SPSecurityTrimmedControl>", "HtmlDesignSecurityTrimContentContent");
			SetMarkupOnComponent(componentObj, markup8, PageDirectives.WebControlsNameSpace);
		}
		else if (string.Compare(componentName, "SecurityTrimmedAuthenticated", StringComparison.OrdinalIgnoreCase) == 0)
		{
			componentObj.Name = Resources.GetString("HtmlDesignSecurityTrimName");
			componentObj.Description = Resources.GetString("HtmlDesignSecurityTrimDescription");
			componentObj.Icon = SPUtility.ContextImagesRoot + "securitytrimauthenticated32.png";
			componentObj.IsContainer = true;
			string markup9 = FormatContainerMarkup("<SharePoint:SPSecurityTrimmedControl runat=\"server\" Permissions=\"ViewPages\">\r\n    <div class=\"DefaultContentBlock\" style=\"border:medium black solid; background:yellow; color:black; margin:20px; padding:10px;\">\r\n        {0}\r\n    </div>\r\n</SharePoint:SPSecurityTrimmedControl>", "HtmlDesignSecurityTrimContentContent");
			SetMarkupOnComponent(componentObj, markup9, PageDirectives.WebControlsNameSpace);
		}
		else if (string.Compare(componentName, "SecurityTrimmedAuthors", StringComparison.OrdinalIgnoreCase) == 0)
		{
			componentObj.Name = Resources.GetString("HtmlDesignSecurityTrimName");
			componentObj.Description = Resources.GetString("HtmlDesignSecurityTrimDescription");
			componentObj.Icon = SPUtility.ContextImagesRoot + "securitytrimauthors32.png";
			componentObj.IsContainer = true;
			string markup10 = FormatContainerMarkup("<SharePoint:SPSecurityTrimmedControl runat=\"server\" Permissions=\"AddAndCustomizePages\">\r\n    <div class=\"DefaultContentBlock\" style=\"border:medium black solid; background:yellow; color:black; margin:20px; padding:10px;\">\r\n        {0}\r\n    </div>\r\n</SharePoint:SPSecurityTrimmedControl>", "HtmlDesignSecurityTrimContentContent");
			SetMarkupOnComponent(componentObj, markup10, PageDirectives.WebControlsNameSpace);
		}
		else if (string.Compare(componentName, "WebPartZone", StringComparison.OrdinalIgnoreCase) == 0)
		{
			componentObj.Name = Resources.GetString("HtmlDesignWebPartZoneName");
			componentObj.Description = Resources.GetString("HtmlDesignWebPartZoneDescription");
			componentObj.Icon = SPUtility.ContextImagesRoot + "webpartzone32.png";
			componentObj.IsContainer = true;
			string markup11 = string.Format(CultureInfo.InvariantCulture, "<div xmlns-output:ie=\"ie\">\r\n    <WebPartPages:WebPartZone runat=\"server\" AllowPersonalization=\"false\" ID=\"x{1}\" FrameType=\"TitleBarOnly\" Orientation=\"Vertical\">\r\n        <ZoneTemplate>\r\n            <!--DC: {0} -->\r\n        </ZoneTemplate>\r\n    </WebPartPages:WebPartZone>\r\n</div>", new object[2]
			{
				Resources.GetString("HtmlDesignWebPartZoneContent"),
				Guid.NewGuid().ToString("N")
			});
			SetMarkupOnComponent(componentObj, markup11, PageDirectives.WebPartPagesNameSpace);
		}
		else if (string.Compare(componentName, "ContentPlaceHolderMain", StringComparison.OrdinalIgnoreCase) == 0)
		{
			componentObj.Name = Resources.GetString("HtmlDesignContentPlaceHolderMainName");
			componentObj.IsContainer = true;
			string markup12 = FormatContainerMarkup("<SharePoint:AjaxDelta ID=\"DeltaPlaceHolderMain\" IsMainContent=\"true\" runat=\"server\">\r\n    <asp:ContentPlaceHolder ID=\"PlaceHolderMain\" runat=\"server\">\r\n        <div class=\"DefaultContentBlock\" style=\"border:medium black solid; background:yellow; color:black; margin:20px; padding:10px;\">\r\n            {0}\r\n        </div>\r\n    </asp:ContentPlaceHolder>\r\n</SharePoint:AjaxDelta>", "HtmlDesignMasterContainerContent");
			SetMarkupOnComponent(componentObj, markup12, PageDirectives.WebControlsNameSpace);
		}
		else
		{
			if (string.Compare(componentName, "EditModePanelCss", StringComparison.OrdinalIgnoreCase) != 0)
			{
				ULS.SendTraceTag(262401u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ComponentConfigureControls: Wrong Component Name was specified for the invocation of the ComponentConfigureControls page.");
				throw new SPException(Resources.GetString("HtmlDesignWrongComponentNamePassedError"));
			}
			componentObj.Name = Resources.GetString("HtmlDesignEditModePanelName");
			componentObj.IsContainer = false;
			componentObj.HasDivAround = false;
			SetMarkupOnComponent(componentObj, "<Publishing:EditModePanel runat=\"server\" id=\"editmodestyles\">\r\n    <SharePoint:CssRegistration name=\"&lt;% $SPUrl:~sitecollection/Style Library/~language/Themable/Core Styles/editmode15.css %&gt;\"\r\n        After=\"&lt;% $SPUrl:~sitecollection/Style Library/~language/Themable/Core Styles/pagelayouts15.css %&gt;\" runat=\"server\"/>\r\n</Publishing:EditModePanel>\r\n", PageDirectives.WebControlsNameSpace | PageDirectives.PublishingWebControlsNameSpace);
		}
		if (string.Compare(componentName, "PageFields", StringComparison.OrdinalIgnoreCase) == 0)
		{
			componentObj.ComponentName = componentObj.Name;
		}
		else
		{
			componentObj.ComponentName = componentName;
		}
	}

	private static string GetFieldDescription(SPField field)
	{
		SPContext current = SPContext.Current;
		if (current == null || field == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<strong>");
		stringBuilder.Append(Resources.GetString("HtmlDesignPageFieldAboutHeader"));
		stringBuilder.Append("</strong><br/><br/>");
		string description = field.Description;
		if (!string.IsNullOrWhiteSpace(description))
		{
			stringBuilder.Append(description);
		}
		else
		{
			stringBuilder.Append(Resources.GetString("HtmlDesignPageFieldMissingDescription"));
		}
		return stringBuilder.ToString();
	}

	private static string FormatContainerMarkup(string markup, string stringId)
	{
		return string.Format(CultureInfo.InvariantCulture, markup, new object[1] { Resources.GetString(stringId) });
	}
}
