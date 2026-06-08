using System;

namespace Microsoft.SharePoint.Publishing.Internal;

internal sealed class Constants
{
	internal const string AssemblyName = "Microsoft.SharePoint.Publishing.dll";

	internal const string FieldNameName = "Name";

	internal const string FieldNameId = "ItemId";

	internal const int SystemUserId = 1073741823;

	internal const string ControlsCssCurrent = "controls15.css";

	internal const string ControlsCssPrevious = "controls.css";

	internal const int ControlsCssChangedVersion = 15;

	internal const string LocalSharepointResultSourceGuid = "8413cd39-2156-4e00-b54d-11efd9abdb89";

	internal const string LocalSharePointVideoSourceGuid = "78B793CE-7956-4669-AA3B-451FC5DEFEBF";

	internal const string VideoQueryText = "(path:\"{0}\") (ContentTypeId:0x010100F3754F12A9B6490D9622A01FE9D8F012*)";

	internal const string GlobalVideoQueryText = "(ContentTypeId:0x010100F3754F12A9B6490D9622A01FE9D8F012*)";

	internal const string VideoPortalClientContextScript = " var vpCtx = {}; ";

	internal const string ClientContextPropertyStatement = " vpCtx['{0}'] = '{1}'; ";

	internal const string VideoPortalSiteUrlCtxKey = "portalsiteurl";

	internal const string CurrentChannelSiteUrlCtxKey = "currentchannelsiteurl";

	internal const string CBSClientIdSuffix = "_csr";

	internal const string CBSClientTitleKeySuffix = "_title";

	internal const string CBSClientTitleUrlKeySuffix = "_titleurl";

	internal const string VideoPlayerPageUrlKey = "playerpageurl";

	internal const string VideoPlaybackUrlKey = "playerbackurl";

	internal const string CalloutImageUrlKey = "calloutimageurl";

	internal const string CalloutImageTitleKey = "calloutimagetitle";

	internal const string ArrowImageUrlKey = "arrowimageurl";

	internal const string ArrowImageTitleKey = "arrowimagetitle";

	internal const string VideoPlayerPageName = "videoplayer.aspx";

	internal const string VideoDownloadPageName = "download.aspx";

	internal const string VideoChannelPageUrlKey = "channelpageurl";

	internal const string ViewCountStringKey = "viewcountstring";

	internal const string CBSGroupTileHeightKeySuffix = "_grouptile_height";

	internal const string CBSGroupTileWidthKeySuffix = "_grouptile_width";

	internal const string CBSGroupTileTitleKeySuffix = "_grouptile_title";

	internal const string CBSGroupTileTitleUrlKeySuffix = "_grouptile_url";

	internal const string CBSGroupTileBackgroundStyleKeySuffix = "_grouptile_bgcolor";

	internal const string CBSGroupWidthKeySuffix = "_group_width";

	internal const string VideoTileWidthSingle = "vp-tile-width";

	internal const string VideoTileWidthDouble = "vp-tile-width-x2";

	internal const string VideoTileHeightSingle = "vp-tile-height";

	internal const string VideoTileHeightDouble = "vp-tile-height-x2";

	internal const int MaxCalloutDescriptionLength = 140;

	internal const string VideoSearchPageName = "videosearch.aspx";

	internal const string VideoParameterName = "v";

	internal const string DownloadParameterName = "SourceUrl";

	internal const string VideoChannelPageName = "videochannel.aspx";

	internal const string VideoChannelParameterName = "channel";

	internal const string VideoChannelViewModeParameterName = "viewMode";

	internal const string VideoChannelPartNamePrefix = "videoChannel";

	internal const string VideoQueryGroupName = "VideoPortalGroup";

	internal const string VideoChannelsPageName = "videochannels.aspx";

	internal const string VideoChannelsCreateParameter = "create";

	internal const string VideoPortalSettingsPageName = "videoportalsettings.aspx";

	internal const string VideoSortPageName = "videosort.aspx";

	internal const string VideoSortPageParameterName = "sort";

	internal const string VideoPopularPageUrlKey = "popularpageurl";

	internal const int VideoHomeChannelsCount = 3;

	internal const int VideoHomeVideosPerChannel = 4;

	internal const string VideoChannelRenderTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/System/Control_List_VPVideo.js";

	internal const string VideoChannelItemTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/System/Item_VPVideo.js";

	internal const string VideoChannelGroupTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/System/Group_VPVideo.js";

	internal const string SortFieldViewsRecent = "ViewsRecent";

	internal const string SortFieldJsonViewsRecent = "[{'p':'ViewsRecent','d':1}]";

	internal const string SortFieldLastModifiedTime = "LastModifiedTime";

	internal const string SortFieldJsonLastModifiedTime = "[{'p':'LastModifiedTime','d':1}]";

	internal const string SortFieldCreateTime = "Created";

	internal const string SortFieldJsonCreateTime = "[{'p':'Created','d':1}]";

	internal const string SortFieldFilename = "Filename";

	internal const string SortFieldJsonFilename = "[{'p':'Filename','d':0}]";

	internal const string ThumbnailWidthKey = "ThumbnailWidth";

	internal const string ThumbnailHeightKey = "ThumbnailHeight";

	internal const string VideoChannelPath = "/videochannel.aspx?channel=";

	internal const string PointPublishingVideoAppPath = "/PointPublishing.aspx?app=video&p=h";

	internal const string VideoRedirectPath = "/videoredirect.aspx";

	internal const string VideoHomePath = "/videohome.aspx";

	internal const string VideoChannelScope = "channelscope";

	internal const string HubPermissionKey = "HubPermission";

	internal const string ChannelPermissionKey = "ChannelPermission";

	internal const string SetGearClientMethod = "SetGear();";

	internal const string SetNavBarClientMethod = "SetPortalBar();";

	internal const string NavBarKey = "NavBar";

	internal const string UserPopupClientMethod = "DoRenderUserPopup();";

	internal const string UserPopupHub = "h";

	internal const string UserPopupChannel = "c";

	internal const string UserPopupView = "v";

	internal const string UserPopupChannelContext = "channel";

	internal const string UserPopupHubContext = "hub";

	internal const string UserPopupProfileProp = "VideoUserPopup";

	internal const string TitleKey = "Title";

	internal const string MessageKey = "Message";

	internal const string ResponsiveVideoPortalPageKey = "p";

	internal const string ResponsiveVideoPortalChannelIdKey = "chid";

	internal const string ResponsiveVideoPortalVideoIdKey = "vid";

	internal const string ChannelGroupColorTagWithVideoCountHtml = "\r\n            <div class=\"ms-font-xl ms-font-weight-semilight vp-channel-title\" style=\"border-color: {0}\">{1}</div>\r\n            <div class=\"ms-font-m vp-channel-subtitle\">{2}</div>";

	internal const string ChannelGroupColorTagWithVideosLinksHtml = "\r\n        <div class=\"vp-header-bottom\">\r\n            <span class=\"ms-font-xl ms-font-weight-semilight vp-channel-title\" style=\"border-color: {0}\">{1}</span>\r\n            <span class=\"ms-heroLink ms-font-l vp-channel-subtitle\">{2}</span>\r\n        </div>";

	internal const string ChannelGroupColorTagOnlyHtml = "\r\n            <div class=\"vp-channelContainer\">\r\n                <div class=\"ms-font-xl ms-font-weight-semilight vp-channel-title\" style=\"border-color: {0}\">{1}</div>\r\n            </div>";

	internal const string ChannelGroupTileHtml = "\r\n            <div class=\"vp-channelBox vp-tile-block vp-tile-defaultHeight vp-tile-width\" style=\"background-color: {2}\">\r\n                <div class=\"ms-font-xxl ms-font-color-white vp-groupTitle-text\">{3}</div>\r\n                <div class=\"ms-font-l ms-font-color-white vp-groupTitle-text\">{4}</div>\r\n            </div>";

	internal const string LinkedTileContainterHTML = "\r\n            <a title=\"{0}\" href=\"{1}\">{2}</a>\r\n            ";

	internal const string ChannelTileDefaultColor = "#039AAD";

	internal const int PointPublishingHubSiteTemplateId = 65;

	internal const int PointPublishingPersonalSiteTemplateId = 66;

	internal const int PointPublishingTopicSiteTemplateId = 67;

	public const SPListTemplateType AssetLibraryListTemplate = (SPListTemplateType)851;

	public const string SitePageContentTypeId = "0x0101009D1CB255DA76424F860D91F20E6C4118";

	internal const int SitePagePublishingTemplateId = 68;

	public static readonly Guid SitePagePublishingFeatureId = new Guid("F39DAD74-EA79-46EF-9EF7-FE2370754F6F");

	private Constants()
	{
	}
}
