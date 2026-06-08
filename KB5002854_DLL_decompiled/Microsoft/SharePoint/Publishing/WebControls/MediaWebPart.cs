using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:MediaWebPart")]
public sealed class MediaWebPart : WebPart, IDesignTimeHtmlProvider
{
	private const string MediaPlayerConfigLocation = "SharePoint/MediaAssets";

	private const char MediaPlayerConfigExtensionsSeparator = ',';

	private const string MediaPlayerConfigMediaExtensionsKey = "mediaFileExtensions";

	private const string MediaPlayerConfigImageExtensionsKey = "imageFileExtensions";

	private const string MediaPlayerConfigTransparentImageExtensionsKey = "transparentImageFileExtensions";

	private const string MediaPlayerConfigSilverlightExtensionsKey = "silverlightMediaFileExtensions";

	private const string MediaPlayerConfigHtml5AudioFileExtensionsKey = "html5AudioFileExtensions";

	internal const string ScriptTagRegex = "(<|%3C|&#60;|&lt;)script[^>]*(>|%3E|&#62;|&gt;)([\\s\\S]+?)(<|%3C|&#60;|&lt;)\\/script(>|%3E|&#62;|&gt;)";

	internal const string ScriptEndTagRegex = "(<|%3C|&#60;|&lt;)\\/script(>|%3E|&#62;|&gt;)";

	private const string RibbonContextualGroupId = "Ribbon.ContextualTabs.Media";

	private const string RibbonContextualGroupCommand = "MediaContextualTab";

	private const string RibbonTabId = "Ribbon.ContextualTabs.Media.Options";

	private const string HiddenSourceFieldSuffix = "mediasource";

	private const string AlternateStyleName = "AlternateMediaPlayer.xaml";

	private const string IframeAttributeRegexString = "<\\s*iframe[^>]* {0}=[\\\"|'](?<{0}>[^\\\"|']*)[\\\"|'][^>]*>";

	internal const string DefaultPreviewImageSource = "~sitecollection/Style Library/Media Player/VideoPreview.png";

	private const string SilverlightTemplate = "\r\n            <object id=\"{0}\" type=\"application/x-silverlight-2\" data=\"data:application/x-silverlight-2,\" width=\"{1}\" height=\"{2}\">\r\n                <param name=\"source\" value=\"{6}\"/>\r\n                <param name=\"enableHtmlAccess\" value=\"true\"/>\r\n                <param name=\"windowless\" value=\"{3}\" />\r\n                <param name=\"background\" value=\"#80808080\" />\r\n                {4}\r\n\r\n                {5}\r\n            </object>\r\n";

	private const string Html5Template = "<div class=\"mediaPlayerContainer{0}\" style=\"width:100%; height:100%\"><video id=\"{1}\" {2} {3} onloadstart=\"{4};{5}\">{6}{7}</video></div>";

	private const string Html5VDimensionsTemplate = "width=\"{0}\" height=\"{1}\"";

	private const string Html5SourceTemplate = "<source src=\"{0}\" data-label=\"{1}\" {2}>";

	private const string Html5TitleTemplate = "{0} {1}";

	private const string Html5TitleLinkTemplate = "<a href=\"{0}\" target=\"_blank\">{1}</a>";

	private const string Html5FullScreenClassName = "mediaPlayerFullScreen";

	private const string SilverlightParamTemplate = "<param name=\"{0}\" value=\"{1}\" />";

	private const string SilverlightPromptTemplate = "<a href=\"https://go.microsoft.com/fwlink/?LinkID=124807\" style=\"text-decoration: none;\"><img src=\"https://go.microsoft.com/fwlink/?LinkId=108181\" alt=\"{0}\" style=\"border-style: none\"/></a>";

	internal const string MediaPlayerStylesFolderUrl = "Style Library/Media Player";

	private const string SilverlightLayoutsRelativeSourcePath = "clientbin/mediaplayer.xap";

	private const string ScriptBooleanTrue = "true";

	private const string ScriptBooleanFalse = "false";

	private const string SilverlightInitParamSeparator = ",";

	private const string SilverlightInitParamSeparatorEncoded = "%2C";

	private const string MediaSourceTypeAttributeTemplate = "type='{0}'";

	private const string MediaSourceTypeAttributeWithCodecsTemplate = "type='{0}; codecs=\"{1}\"'";

	private const string MediaWebPartPreviewUrl = "~sitecollection/Style Library/Media Player/MediaWebPartPreview.png";

	private static Hashtable mediaPlayerConfig = WebConfigurationManager.GetSection("SharePoint/MediaAssets") as Hashtable;

	private static IEnumerable<string> mediaFileExtensions = GetMediaFileExtensions();

	private static IEnumerable<string> imageFileExtensions = GetImageFileExtensions();

	private static IEnumerable<string> transparentImageFileExtensions = GetTransparentImageFileExtensions();

	private static IEnumerable<string> silverlightMediaFileExtensions = GetSilverlightMediaFileExtenstions();

	private static IEnumerable<string> html5AudioFileExtensions = GetHtml5AudioFileExtenstions();

	private static object webPartIdsLock = new object();

	private static IEnumerable<SilverLightTemplateInfo> silverlightTemplates;

	private HtmlInputHidden hiddenInput;

	private bool updated;

	private bool setInitialProperties;

	private string previewImageSource;

	private bool? editMode;

	private Uri titleLinkUri;

	private static string mediaPlayerEditModeScriptLoadingScript;

	internal static string mediaPlayerEditModeScriptLoadingScriptKey = "mediaPlayerEditModeScriptLoadingScriptKey";

	private StringBuilder silverLightInitParams = new StringBuilder();

	private StringBuilder html5VideoTagAttributes = new StringBuilder();

	private StringBuilder html5PlayerInitParams = new StringBuilder();

	private StringBuilder mediaSourcesTagBuilder = new StringBuilder();

	private static Dictionary<Guid, string> webPartAdderIds = new Dictionary<Guid, string>();

	private SPListItem contextItem;

	public static IEnumerable<string> MediaFileExtensions => mediaFileExtensions;

	internal static IEnumerable<string> ImageFileExtensions => imageFileExtensions;

	internal static IEnumerable<string> TransparentImageFileExtensions => transparentImageFileExtensions;

	public static IEnumerable<string> SilverlightMediaFileExtensions => silverlightMediaFileExtensions;

	internal static IEnumerable<string> Html5AudioFileExtensions => html5AudioFileExtensions;

	internal static IEnumerable<SilverLightTemplateInfo> SilverlightTemplates
	{
		get
		{
			if (silverlightTemplates == null)
			{
				silverlightTemplates = GetSilverlightStyles();
			}
			return silverlightTemplates;
		}
	}

	[Category("MediaWebPartWebCategoryBehavior")]
	[ManagedLink(Fixup = true)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string TemplateSource { get; set; }

	[LocalizedCategory("MediaWebPartWebCategoryBehavior")]
	[LocalizedWebDisplayName("MediaWebPartWebDisplayNamePreviewImageSource")]
	[ManagedLink(Fixup = true)]
	[Personalizable(PersonalizationScope.Shared)]
	[ReadOnly(true)]
	[WebBrowsable(true)]
	public string PreviewImageSource
	{
		get
		{
			return previewImageSource ?? ((string)SPUrlExpressionBuilder.EvaluateUrlExpression("~sitecollection/Style Library/Media Player/VideoPreview.png"));
		}
		set
		{
			previewImageSource = value;
		}
	}

	[Category("MediaWebPartWebCategoryBehavior")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool IsPreviewImageSourceOverridenForVideoSet { get; set; }

	[LocalizedCategory("MediaWebPartWebCategoryBehavior")]
	[LocalizedWebDisplayName("MediaWebPartWebDisplayNameMediaSource")]
	[ManagedLink(Fixup = true)]
	[Personalizable(PersonalizationScope.Shared)]
	[ReadOnly(true)]
	[WebBrowsable(true)]
	public string MediaSource { get; set; }

	[Category("MediaWebPartWebCategoryBehavior")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public MediaDisplayMode DisplayMode { get; set; }

	[Category("MediaWebPartWebCategoryBehavior")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool AutoPlay { get; set; }

	[Category("MediaWebPartWebCategoryBehavior")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool Loop { get; set; }

	[Category("MediaWebPartWebCategoryBehavior")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool ShowEmbedControl { get; set; }

	[Category("MediaWebPartWebCategoryBehavior")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool ConfigureFromContext { get; set; }

	[Category("MediaWebPartWebCategoryBehavior")]
	[ManagedLink(Fixup = true)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string VideoSetSource { get; set; }

	[Category("MediaWebPartWebCategoryBehavior")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public IEnumerable<VideoRendition> Renditions { get; set; }

	[Category("MediaWebPartWebCategoryBehavior")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string VideoSetEmbedCode { get; set; }

	public string PlayerLoadedClientScript { get; set; }

	public string PlayerResizedClientScript { get; set; }

	private string InlineWidth
	{
		get
		{
			if (Width.IsEmpty || !base.IsStandalone)
			{
				return "100%";
			}
			return Width.ToString(CultureInfo.InvariantCulture);
		}
	}

	private string InlineHeight
	{
		get
		{
			if (Height.IsEmpty || !base.IsStandalone)
			{
				return "100%";
			}
			return Height.ToString(CultureInfo.InvariantCulture);
		}
	}

	internal MediaFieldValue MediaFieldValue
	{
		get
		{
			UpdateWebPartProperties();
			return MediaFieldValue.FromMediaWebPart(this);
		}
		set
		{
			ApplyMediaFieldValue(value);
		}
	}

	internal bool EditMode
	{
		get
		{
			bool? flag = editMode;
			if (!flag.HasValue)
			{
				if (!base.IsStandalone)
				{
					return PageUtility.IsPageCurrentlyInSomeEditMode(Page);
				}
				return false;
			}
			return flag == true;
		}
		set
		{
			editMode = value;
		}
	}

	internal bool EmbedMode { get; set; }

	internal bool EmbedModePreview { get; set; }

	internal string OwnerName { get; set; }

	internal Uri OwnerProfilePageUri { get; set; }

	internal Uri TitleLinkUri
	{
		get
		{
			if (titleLinkUri == null && !ConfigureFromContext && !string.IsNullOrEmpty(VideoSetSource) && !EmbedMode)
			{
				titleLinkUri = new Uri(VideoSetSource, UriKind.RelativeOrAbsolute);
			}
			return titleLinkUri;
		}
		set
		{
			titleLinkUri = value;
		}
	}

	internal float StartPlayBackAt { get; set; }

	internal bool StartInFullScreen { get; set; }

	internal static string MediaPlayerEditModeScriptLoadingScript
	{
		get
		{
			if (mediaPlayerEditModeScriptLoadingScript == null)
			{
				string scriptInfoList = "\r\n[['SP.Ribbon.js', 'SP.Ribbon', true],\r\n ['SP.Publishing.Resources.resx', 'SP.Publishing.Resources', false],\r\n ['SP.UI.Pub.Ribbon.js', 'Pub.Ribbon', true]]";
				mediaPlayerEditModeScriptLoadingScript = PublishingRibbon.GetScriptLoadingScriptCode("EnsureMediaPlayerEditModeScripts", scriptInfoList, "PublishingRibbonUpdateRibbon");
			}
			return mediaPlayerEditModeScriptLoadingScript;
		}
	}

	private bool RegisterResizeScript
	{
		get
		{
			if (string.IsNullOrEmpty(PlayerResizedClientScript))
			{
				return SPUtility.ContextCompatibilityLevel < 15;
			}
			return true;
		}
	}

	private bool IsSimpleEditModeEnabled => VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexMediaWebPartUseSimpleEditMode);

	private bool UseSimpleEditMode
	{
		get
		{
			if (IsSimpleEditModeEnabled)
			{
				return !RequiresCustomEditFunction;
			}
			return false;
		}
	}

	private string EditModeFunctionName
	{
		get
		{
			if (!UseSimpleEditMode)
			{
				return "load_" + ClientID;
			}
			return "_mediaPlayer_enablePlayerForEdit";
		}
	}

	private string EditModeFunctionParameters
	{
		get
		{
			string text = string.Format(CultureInfo.InvariantCulture, ", {0}", new object[1] { updated ? "1" : "0" });
			return string.Format(CultureInfo.InvariantCulture, "(this{0})", new object[1] { UseSimpleEditMode ? text : "" });
		}
	}

	private bool RequiresCustomEditFunction => !string.IsNullOrEmpty(PlayerLoadedClientScript);

	internal static string WebPartAdderId
	{
		get
		{
			lock (webPartIdsLock)
			{
				return getWebPartAdderId();
			}
		}
	}

	private SPListItem ContextItem
	{
		get
		{
			if (contextItem == null && SPContext.Current != null)
			{
				contextItem = SPContext.Current.ListItem;
			}
			return contextItem;
		}
	}

	private static IEnumerable<string> GetFileExtensionsFromConfig(string configKey)
	{
		if (mediaPlayerConfig != null && mediaPlayerConfig.ContainsKey(configKey))
		{
			string text = (string)mediaPlayerConfig[configKey];
			return text.Split(',');
		}
		return null;
	}

	private static IEnumerable<string> GetMediaFileExtensions()
	{
		IEnumerable<string> enumerable = GetFileExtensionsFromConfig("mediaFileExtensions");
		if (enumerable == null)
		{
			enumerable = new string[11]
			{
				"wmv", "wma", "avi", "mpg", "mp3", "mp4", "asf", "ogg", "ogv", "oga",
				"webm"
			};
		}
		return enumerable;
	}

	private static IEnumerable<string> GetImageFileExtensions()
	{
		IEnumerable<string> enumerable = GetFileExtensionsFromConfig("imageFileExtensions");
		if (enumerable == null)
		{
			enumerable = new string[13]
			{
				"gif", "jpg", "jpeg", "jpe", "jfif", "bmp", "dib", "png", "tif", "tiff",
				"ico", "wdp", "hdp"
			};
		}
		return enumerable;
	}

	private static IEnumerable<string> GetTransparentImageFileExtensions()
	{
		IEnumerable<string> enumerable = GetFileExtensionsFromConfig("transparentImageFileExtensions");
		if (enumerable == null)
		{
			enumerable = new string[4] { "gif", "png", "tif", "tiff" };
		}
		return enumerable;
	}

	internal static IEnumerable<string> GetSilverlightMediaFileExtenstions()
	{
		IEnumerable<string> enumerable = GetFileExtensionsFromConfig("silverlightMediaFileExtensions");
		if (enumerable == null)
		{
			enumerable = new string[5] { "wmv", "wma", "mp3", "mp4", "asf" };
		}
		return enumerable;
	}

	internal static IEnumerable<string> GetHtml5AudioFileExtenstions()
	{
		IEnumerable<string> enumerable = GetFileExtensionsFromConfig("html5AudioFileExtensions");
		if (enumerable == null)
		{
			enumerable = new string[3] { "wav", "mp3", "oga" };
		}
		return enumerable;
	}

	private static IEnumerable<SilverLightTemplateInfo> GetSilverlightStyles()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		List<SilverLightTemplateInfo> styles = new List<SilverLightTemplateInfo>(2);
		styles.Add(new SilverLightTemplateInfo
		{
			title = Resources.GetString("MediaPlayerDefaultStyleTitle"),
			url = null
		});
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			SPFileCollection files = SPContext.Current.Site.RootWeb.GetFolder("Style Library/Media Player").Files;
			(from SPFile file in (IEnumerable)files
				where file.Name.EndsWith(".xaml", StringComparison.OrdinalIgnoreCase)
				select file).Aggregate(styles, delegate(List<SilverLightTemplateInfo> list, SPFile file)
			{
				string title = ((!file.Name.Equals("AlternateMediaPlayer.xaml", StringComparison.OrdinalIgnoreCase)) ? ((!string.IsNullOrEmpty(file.Title)) ? file.Title : SPUtility.GetUrlFileName(file.Url)) : Resources.GetString("MediaPlayerAlternateStyleTitle"));
				styles.Add(new SilverLightTemplateInfo
				{
					title = title,
					url = new Uri(file.ServerRelativeUrl, UriKind.RelativeOrAbsolute)
				});
				return styles;
			});
		}
		catch (UnauthorizedAccessException)
		{
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return styles;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		hiddenInput = new HtmlInputHidden();
		hiddenInput.ID = "HiddenInput";
		Controls.Add(hiddenInput);
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current != null)
		{
			if (string.IsNullOrEmpty(VideoSetEmbedCode))
			{
				((Ribbon)(object)current).MakeTabAvailable("Ribbon.ContextualTabs.Media.Options");
			}
			else
			{
				((Ribbon)(object)current).DisableVisibilityContext("Ribbon.ContextualTabs.Media.Options");
			}
		}
	}

	private string GetHiddenSourceFieldName()
	{
		if (ID != null && ID.Length >= 36)
		{
			string text = ID.Substring(checked(ID.Length - 36));
			return text.Replace('_', '-') + "mediasource";
		}
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		UpdateWebPartProperties();
		if (!Hidden || EditMode)
		{
			if (ConfigureFromContext)
			{
				SetWebPartPropertiesFromContext();
			}
			else if (EditMode && !updated && !string.IsNullOrEmpty(VideoSetSource) && (!ConsoleUtilities.ContextualList.ForceCheckout || (int)ConsoleUtilities.ContextualFile.CheckOutType != 2))
			{
				updated = true;
				PersistUpdatedProperties();
			}
		}
		base.OnLoad(e);
	}

	private void UpdateWebPartProperties()
	{
		if (updated || (!Page.IsPostBack && !Page.IsCallback))
		{
			return;
		}
		if (hiddenInput != null && !string.IsNullOrEmpty(hiddenInput.Value))
		{
			MediaFieldValue mfv = MediaFieldValue.FromJsonString(hiddenInput.Value);
			ApplyMediaFieldValue(mfv);
			updated = true;
		}
		else
		{
			string hiddenSourceFieldName = GetHiddenSourceFieldName();
			if (!string.IsNullOrEmpty(hiddenSourceFieldName))
			{
				string text = Page.Request.Form[hiddenSourceFieldName];
				if (!string.IsNullOrEmpty(text))
				{
					MediaSource = text;
					VideoSetSource = text;
					updated = true;
					setInitialProperties = true;
				}
			}
		}
		PersistUpdatedProperties();
	}

	private void PersistUpdatedProperties()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		if (!updated)
		{
			return;
		}
		if (!string.IsNullOrEmpty(VideoSetSource))
		{
			SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "MediaWebPart:PersistUpdatedProperties - Looking up latest properties for video set at {0}", new object[1] { VideoSetSource }), 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(2) });
			try
			{
				CommonUtilities.RunActionOnListItemFromUrl(VideoSetSource, null, TryUpdatePropertiesFromVideoSetSource);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		if (TemplateSource != null && !TemplateSource.StartsWith(CommonUtilities.ConcatUrls(SPContext.Current.Site.ServerRelativeUrl, "Style Library/Media Player"), StringComparison.OrdinalIgnoreCase))
		{
			TemplateSource = null;
		}
		if (base.WebPartManager == null)
		{
			return;
		}
		SetPersonalizationDirty();
		WebPartManager webPartManager = base.WebPartManager;
		SPWebPartManager val2 = (SPWebPartManager)(object)((webPartManager is SPWebPartManager) ? webPartManager : null);
		if (val2 == null)
		{
			return;
		}
		Guid storageKey = val2.GetStorageKey((WebPart)this);
		try
		{
			if (((WebPartManager)(object)val2).Personalization.Scope == PersonalizationScope.Shared)
			{
				val2.SaveChanges(storageKey);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(963064426u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Failed to save settings for MediaWebPart. Exception: {0}", ex);
			throw;
		}
	}

	private void ApplyMediaFieldValue(MediaFieldValue mfv)
	{
		Title = mfv.Title;
		TemplateSource = mfv.TemplateSource;
		if (!string.IsNullOrEmpty(VideoSetSource) && !IsPreviewImageSourceOverridenForVideoSet)
		{
			IsPreviewImageSourceOverridenForVideoSet = IsPreviewImageSourceModified(mfv);
		}
		PreviewImageSource = mfv.PreviewImageSource;
		MediaSource = mfv.MediaSource;
		AutoPlay = mfv.AutoPlay;
		Loop = mfv.Loop;
		Width = Unit.Parse(mfv.InlineWidth, CultureInfo.InvariantCulture);
		Height = Unit.Parse(mfv.InlineHeight, CultureInfo.InvariantCulture);
		ShowEmbedControl = mfv.ShowEmbedControl;
		ConfigureFromContext = mfv.ConfigureFromContext;
		VideoSetSource = mfv.VideoSetSource;
		Renditions = mfv.Renditions;
	}

	private bool IsPreviewImageSourceModified(MediaFieldValue mfv)
	{
		Uri uri = new Uri(PreviewImageSource, UriKind.RelativeOrAbsolute);
		Uri uri2 = new Uri(mfv.PreviewImageSource, UriKind.RelativeOrAbsolute);
		if (uri.IsAbsoluteUri != uri2.IsAbsoluteUri && SPContext.Current.Site != null)
		{
			if (!uri.IsAbsoluteUri)
			{
				uri = new Uri(SPContext.Current.Site.MakeFullUrl(PreviewImageSource));
			}
			else
			{
				uri2 = new Uri(SPContext.Current.Site.MakeFullUrl(PreviewImageSource));
			}
		}
		return Uri.Compare(uri2, uri, UriComponents.PathAndQuery, UriFormat.UriEscaped, StringComparison.OrdinalIgnoreCase) != 0;
	}

	private object TryUpdatePropertiesFromVideoSetSource(SPListItem videoSetItem, object additionalData)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (videoSetItem != null)
		{
			SPContentTypeId contentTypeId = videoSetItem.ContentTypeId;
			flag = ((SPContentTypeId)(ref contentTypeId)).IsChildOf(MediaConstants.VideoSetContentTypeId);
			if (!flag)
			{
				SPContentTypeId contentTypeId2 = videoSetItem.ContentTypeId;
				if (((SPContentTypeId)(ref contentTypeId2)).IsChildOf(ContentTypeId.Video) && videoSetItem.File != null && videoSetItem.File.ParentFolder != null && videoSetItem.File.ParentFolder.ProgID == "Sharepoint.VideoSet")
				{
					flag = true;
					videoSetItem = videoSetItem.File.ParentFolder.Item;
				}
			}
			if (flag)
			{
				SetWebPartPropertiesForVideoSet(videoSetItem);
			}
			else
			{
				SPUserEngagement.WriteLog("MediaWebPartRenderFromLegacyVideo", (Dictionary<string, object>)null);
			}
		}
		VideoSetSource = (flag ? SPUrlUtility.CombineUrl(videoSetItem.Web.Url, videoSetItem.Url) : null);
		return flag;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		CssRegistration.Register((SPContext.Current.Web.UIVersion < 15) ? "controls.css" : "controls15.css");
		ScriptLink.Register(Page, "mediaplayer.js", false);
		ScriptLink.RegisterOnDemand(Page, "SP.Publishing.Resources.resx", false);
		ScriptLink.RegisterOnDemand(Page, "SP.js", false);
		PublishingRibbon.RegisterScriptListEnsuringFunction(Page);
		if (EditMode)
		{
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			dictionary.Add("SP.Ribbon.js", value: false);
			dictionary.Add("SP.UI.Pub.Ribbon.js", value: false);
			dictionary.Add("AssetPickers.js", SPUtility.ContextCompatibilityLevel < 15);
			Dictionary<string, bool> scriptList = dictionary;
			PublishingRibbon.RegisterFilesOnDemand(Page, typeof(MediaWebPart), scriptList, mediaPlayerEditModeScriptLoadingScriptKey, MediaPlayerEditModeScriptLoadingScript);
			ScriptManager.RegisterStartupScript(Page, typeof(MediaWebPart), "init", "if (!window.mediaPlayer) window.mediaPlayer = {};\r\nmediaPlayer.availableSkins = " + SilverlightTemplates.ToJson(null) + ";\r\nmediaPlayer.mediaExtensions = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(MediaFileExtensions.Aggregate(string.Empty, (string extensions, string next) => extensions + next + ",")) + "';\r\n", addScriptTags: true);
		}
		WebPartZoneBase zone = base.Zone;
		WebPartZone val = (WebPartZone)(object)((zone is WebPartZone) ? zone : null);
		if (val != null)
		{
			WebPartChrome webPartChrome = base.Zone.WebPartChrome;
			SPChrome val2 = (SPChrome)(object)((webPartChrome is SPChrome) ? webPartChrome : null);
			if (val2 != null)
			{
				val2.GetSPChromeSettings((WebPart)this).OverflowAuto = false;
			}
		}
	}

	public string HandleScriptTag(string videoSetEmbedCode)
	{
		if (!string.IsNullOrEmpty(videoSetEmbedCode) && Regex.IsMatch(videoSetEmbedCode, "(<|%3C|&#60;|&lt;)script[^>]*(>|%3E|&#62;|&gt;)([\\s\\S]+?)(<|%3C|&#60;|&lt;)\\/script(>|%3E|&#62;|&gt;)", RegexOptions.IgnoreCase))
		{
			videoSetEmbedCode = Regex.Replace(videoSetEmbedCode, "(<|%3C|&#60;|&lt;)script[^>]*(>|%3E|&#62;|&gt;)([\\s\\S]+?)(<|%3C|&#60;|&lt;)\\/script(>|%3E|&#62;|&gt;)", "", RegexOptions.IgnoreCase);
			if (Regex.IsMatch(videoSetEmbedCode, "(<|%3C|&#60;|&lt;)\\/script(>|%3E|&#62;|&gt;)", RegexOptions.IgnoreCase))
			{
				videoSetEmbedCode = HandleScriptEndTag(videoSetEmbedCode);
			}
			ULS.SendTraceTag(539809155u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "script tags in videoSetEmbedCode have been removed");
		}
		return videoSetEmbedCode;
	}

	private string HandleScriptEndTag(string videoSetEmbedCode)
	{
		videoSetEmbedCode = Regex.Replace(videoSetEmbedCode, "(<|%3C|&#60;|&lt;)\\/script(>|%3E|&#62;|&gt;)", "", RegexOptions.IgnoreCase);
		return videoSetEmbedCode;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (!string.IsNullOrEmpty(VideoSetEmbedCode))
		{
			VideoSetEmbedCode = HandleScriptTag(VideoSetEmbedCode);
			output.RenderBeginTag("DIV");
			output.Write(VideoSetEmbedCode);
			output.RenderEndTag();
			SPUserEngagement.WriteLog("MediaWebPartRenderFromVideoSetEmbedCode", (Dictionary<string, object>)null);
			return;
		}
		SetupInitParameters();
		StringBuilder stringBuilder = new StringBuilder();
		if (silverLightInitParams.Length > 0)
		{
			stringBuilder.AppendFormat("<param name=\"{0}\" value=\"{1}\" />", "initParams", silverLightInitParams.ToString());
		}
		RegisterEditScriptBlock();
		if (EditMode)
		{
			if (IsSimpleEditModeEnabled)
			{
				stringBuilder.AppendFormat("<param name=\"{0}\" value=\"{1}\" />", "onload", EditModeFunctionName);
			}
			else
			{
				stringBuilder.AppendFormat("<param name=\"{0}\" value=\"{1}\" />", "onload", "load_" + ClientID);
			}
			if (RegisterResizeScript)
			{
				stringBuilder.AppendFormat("<param name=\"{0}\" value=\"{1}\" />", "onresize", "resize_" + ClientID);
			}
		}
		if (base.IsStandalone)
		{
			output.AddStyleAttribute(HtmlTextWriterStyle.Width, InlineWidth);
			output.AddStyleAttribute(HtmlTextWriterStyle.Height, InlineHeight);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
		}
		string text = null;
		text = ((SPUtility.ContextCompatibilityLevel >= 15) ? SPUtility.MakeBrowserCacheSafeLayoutsUrl("clientbin/mediaplayer.xap", false) : CommonUtilities.EnsureUrlStartsWithSlash(SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "clientbin/mediaplayer.xap")));
		string text2 = string.Format(CultureInfo.InvariantCulture, "\r\n            <object id=\"{0}\" type=\"application/x-silverlight-2\" data=\"data:application/x-silverlight-2,\" width=\"{1}\" height=\"{2}\">\r\n                <param name=\"source\" value=\"{6}\"/>\r\n                <param name=\"enableHtmlAccess\" value=\"true\"/>\r\n                <param name=\"windowless\" value=\"{3}\" />\r\n                <param name=\"background\" value=\"#80808080\" />\r\n                {4}\r\n\r\n                {5}\r\n            </object>\r\n", ClientID, "100%", "100%", "true", stringBuilder.ToString(), GetFallbackHtml(), text);
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			output.Write(text2);
		}
		else
		{
			string text3 = ((!Width.IsEmpty && !Height.IsEmpty) ? string.Format(CultureInfo.InvariantCulture, "width=\"{0}\" height=\"{1}\"", new object[2]
			{
				Width.Value.ToString(CultureInfo.InvariantCulture),
				Height.Value.ToString(CultureInfo.InvariantCulture)
			}) : string.Empty);
			string text4 = (EmbedMode ? string.Format(CultureInfo.InvariantCulture, " {0}", new object[1] { "mediaPlayerFullScreen" }) : string.Empty);
			string text5 = (IsSimpleEditModeEnabled ? (EditModeFunctionName + EditModeFunctionParameters) : ("load_" + ClientID + "(this)"));
			output.Write("<div class=\"mediaPlayerContainer{0}\" style=\"width:100%; height:100%\"><video id=\"{1}\" {2} {3} onloadstart=\"{4};{5}\">{6}{7}</video></div>", text4, ClientID, text3, html5VideoTagAttributes.ToString(), html5PlayerInitParams.ToString(), EditMode ? text5 : "", mediaSourcesTagBuilder.ToString(), text2);
		}
		RenderChildren(output);
		if (base.IsStandalone)
		{
			output.RenderEndTag();
		}
		SPUserEngagement.WriteLog("MediaWebPartRender", (Dictionary<string, object>)null);
	}

	private void RegisterEditScriptBlock()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!UseSimpleEditMode)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "function load_{0}(player) {{ var element = null; try {{ element = player.getHost(); }} catch(err) {{element = player; }} var elementId = element.id; if (!window.mediaPlayer) window.mediaPlayer = {{}}; if (!mediaPlayer.players) mediaPlayer.players = {{}}; mediaPlayer.players[elementId] = element; ", new object[1] { ClientID }).AppendFormat(CultureInfo.InvariantCulture, "ExecuteOrDelayUntilScriptLoaded(function() {{ Pub.Ribbon.PubRibbonComponent.mediaPlayerLoaded(mediaPlayer.players[elementId], {0}) }}, 'sp.ui.pub.ribbon.js'); ", new object[1] { updated ? "1" : "0" });
			if (RequiresCustomEditFunction)
			{
				ULS.SendTraceTag(8455874u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "MediaWebPart.RegisterEditScriptBlock - custom Player Loaded Client Script: {0}", PlayerLoadedClientScript);
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "var playerLoaded = {0}; playerLoaded(mediaPlayer.players[elementId]); ", new object[1] { PlayerLoadedClientScript });
			}
			stringBuilder.Append("}\n");
		}
		if (RegisterResizeScript)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "function resize_{0}(player) {{ var element = null; try {{ element = player.getHost(); }} catch(err) {{element = player; }} var elementId = element.id;", new object[1] { ClientID });
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				stringBuilder.Append("ExecuteOrDelayUntilScriptLoaded(function() { Pub.Ribbon.PubRibbonComponent.mediaPlayerResized(mediaPlayer.players[elementId]) }, 'sp.ui.pub.ribbon.js'); ");
			}
			if (!string.IsNullOrEmpty(PlayerResizedClientScript))
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "var playerResized = {0}; playerResized(mediaPlayer.players[elementId]); ", new object[1] { PlayerResizedClientScript });
			}
			stringBuilder.Append("}\n");
		}
		string text = stringBuilder.ToString();
		if (!IsSimpleEditModeEnabled || !string.IsNullOrWhiteSpace(text))
		{
			SPPageContentManager.RegisterStartupScript(Page, typeof(MediaWebPart), ClientID, text);
		}
	}

	private void SetupInitParameters()
	{
		html5PlayerInitParams.Append("new mediaPlayer.initHtml5Player(this");
		string mediaTitle = InitializeTitleParameters();
		InitializeMediaSourceParameters(mediaTitle);
		if (!string.IsNullOrEmpty(PreviewImageSource))
		{
			AddSilverlightInitParameter("previewImageSource", PreviewImageSource);
			html5VideoTagAttributes.Append(" poster=\"").Append(GetUrlEncodedAttributeValue(PreviewImageSource)).Append("\"");
		}
		string text = (string.IsNullOrEmpty(TemplateSource) ? MediaPlayerExtensions.GetDefaultMediaPlayerTemplateSource(SPContext.Current.Web) : TemplateSource);
		if (!string.IsNullOrEmpty(text))
		{
			AddSilverlightInitParameter("templateSource", text);
		}
		if (AutoPlay)
		{
			AddSilverlightInitParameter("autoPlay", "true");
			html5VideoTagAttributes.Append(" autoplay");
		}
		else
		{
			html5VideoTagAttributes.AppendFormat(CultureInfo.InvariantCulture, " src=\"{0}\"", new object[1] { GetUrlEncodedAttributeValue(CommonUtilities.EnsureUrlStartsWithSlash(SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "clientbin/mediaplaceholder.mp4"))) });
		}
		if (Loop)
		{
			AddSilverlightInitParameter("loop", "true");
			html5VideoTagAttributes.Append(" loop");
		}
		if (EmbedModePreview)
		{
			ShowEmbedControl = false;
		}
		if (ShowEmbedControl)
		{
			AddSilverlightInitParameter("showEmbedControl", "true");
		}
		AddHtml5InitParameter(ShowEmbedControl, typeof(bool));
		string text2 = VideoSetSource ?? string.Empty;
		AddSilverlightInitParameter("videoSetSource", text2);
		AddHtml5InitParameter(GetUrlEncodedAttributeValue(text2), typeof(string));
		AddHtml5InitParameter(EmbedMode, typeof(bool));
		AddHtml5InitParameter(StartInFullScreen, typeof(bool));
		AddSilverlightInitParameter("startPlayBackAt", StartPlayBackAt.ToString(CultureInfo.InvariantCulture));
		AddHtml5InitParameter(StartPlayBackAt, typeof(float));
		AddHtml5InitParameter(EmbedModePreview, typeof(bool));
		if (EmbedModePreview)
		{
			AddSilverlightInitParameter("embedModePreview", "true");
		}
		html5PlayerInitParams.Append(")");
	}

	private string InitializeTitleParameters()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		if (!string.IsNullOrEmpty(Title))
		{
			text = Title;
			text2 = SPHttpUtility.HtmlEncode(Title);
			AddSilverlightInitParameter("mediaTitle", text);
			html5VideoTagAttributes.Append("data-mediaTitle=\"").Append(SPHttpUtility.HtmlEncode(text)).Append("\"");
			if (TitleLinkUri != null)
			{
				text3 = TitleLinkUri.ToString();
				AddSilverlightInitParameter("titleLink", text3);
				text2 = string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\" target=\"_blank\">{1}</a>", new object[2]
				{
					EncodeUrlForScriptUseAsHtml(text3),
					SPHttpUtility.HtmlEncode(Title)
				});
			}
			if (EmbedMode && !string.IsNullOrEmpty(OwnerName))
			{
				string text4 = SPHttpUtility.HtmlEncode(OwnerName);
				AddSilverlightInitParameter("ownerTitleLinkText", text4);
				if (OwnerProfilePageUri != null)
				{
					string text5 = string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\" target=\"_blank\">{1}</a>", new object[2]
					{
						EncodeUrlForScriptUseAsHtml(OwnerProfilePageUri.ToString()),
						text4
					});
					text2 = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2] { text2, text5 });
					AddSilverlightInitParameter("ownerTitleLink", OwnerProfilePageUri.ToString());
				}
				else
				{
					text2 = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2] { text2, text4 });
				}
			}
		}
		AddHtml5InitParameter(text2, typeof(string));
		AddHtml5InitParameter(text3, typeof(string));
		return text;
	}

	private static string EncodeUrlForScriptUseAsHtml(string urlToEncode)
	{
		return SPHttpUtility.HtmlUrlAttributeEncode(urlToEncode);
	}

	private void InitializeMediaSourceParameters(string mediaTitle)
	{
		if (!string.IsNullOrEmpty(MediaSource))
		{
			if (Renditions != null && Renditions.Count() > 0)
			{
				Uri uri = null;
				try
				{
					uri = (SPUrlUtility.IsUrlRelative(MediaSource) ? new Uri(SPUtility.GetFullUrl(SPContext.Current.Site, MediaSource)) : new Uri(MediaSource));
				}
				catch (UriFormatException ex)
				{
					ULS.SendTraceTag(82521u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Failed to create Uri for MediaWebPart with MediaSource {0}. Exception: {1}", MediaSource, ex);
				}
				foreach (VideoRendition rendition in Renditions)
				{
					if (uri == rendition.Source)
					{
						mediaSourcesTagBuilder.Insert(0, GetSourceElementString(rendition));
					}
					else
					{
						mediaSourcesTagBuilder.AppendLine(GetSourceElementString(rendition));
					}
				}
				AddSilverlightInitParameter("renditions", VideoRenditionSerializer.SerializeToString(Renditions));
			}
			else
			{
				mediaSourcesTagBuilder.AppendLine(GetSourceElementString(MediaSource, mediaTitle, null));
			}
			AddSilverlightInitParameter("mediaSource", MediaSource);
		}
		else
		{
			mediaSourcesTagBuilder.AppendLine(GetSourceElementString(string.Empty, mediaTitle, null));
		}
	}

	private void AddHtml5InitParameter(object value, Type valueType)
	{
		string empty = string.Empty;
		empty = ((valueType == typeof(bool)) ? (((bool)value) ? "true" : "false") : ((!(valueType == typeof(string))) ? value.ToString() : SPHttpUtility.AddQuote(SPHttpUtility.EcmaScriptStringLiteralEncode(value as string), '\'')));
		if (html5PlayerInitParams.Length != 0)
		{
			html5PlayerInitParams.Append(",");
		}
		html5PlayerInitParams.Append(empty);
	}

	private void AddSilverlightInitParameter(string paramName, string paramValue)
	{
		if (silverLightInitParams.Length != 0)
		{
			silverLightInitParams.Append(",");
		}
		silverLightInitParams.Append(paramName).Append("=").Append(GetInitParamSeparatorEncodedString(paramValue));
	}

	private static string GetInitParamSeparatorEncodedString(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return str;
		}
		return SPHttpUtility.HtmlEncode(str.Replace(",", "%2C"));
	}

	private static string GetUrlEncodedAttributeValue(string unencodedValue)
	{
		return SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(unencodedValue));
	}

	private static string GetSourceElementString(VideoRendition renditionInfo)
	{
		CommonUtilities.ConfirmNotNull(renditionInfo, "renditionInfo");
		return GetSourceElementString((renditionInfo.Source != null) ? renditionInfo.Source.ToString() : string.Empty, renditionInfo.Label, renditionInfo.Codec);
	}

	private static string GetSourceElementString(string sourceUrl, string label, string codec)
	{
		string text = null;
		if (!string.IsNullOrEmpty(sourceUrl))
		{
			int num = sourceUrl.LastIndexOf(".", StringComparison.Ordinal);
			if (num > 0)
			{
				string text2 = null;
				text2 = MimeMapping.GetMimeMapping(sourceUrl);
				if (!string.IsNullOrEmpty(text2))
				{
					text = (string.IsNullOrEmpty(codec) ? string.Format(CultureInfo.InvariantCulture, "type='{0}'", new object[1] { text2 }) : string.Format(CultureInfo.InvariantCulture, "type='{0}; codecs=\"{1}\"'", new object[2] { text2, codec }));
				}
			}
		}
		return string.Format(CultureInfo.InvariantCulture, "<source src=\"{0}\" data-label=\"{1}\" {2}>", new object[3]
		{
			GetUrlEncodedAttributeValue(sourceUrl),
			SPHttpUtility.HtmlEncode(label ?? string.Empty),
			text ?? string.Empty
		});
	}

	private string GetFallbackHtml()
	{
		bool flag = SPKillSwitch.IsActivated(new Guid("00D576E0-B15C-4B31-B7A7-4DFC28F90E73"), "02/09/2018", "WEXSecurityDisallowDirectFileDownload");
		string text = SPHttpUtility.HtmlEncode(Resources.GetString("DownloadMediaLink"));
		string value = string.Format(CultureInfo.InvariantCulture, "<a href='{0}' class='media-link' title='{1}'>", new object[2]
		{
			GetUrlEncodedAttributeValue(MediaSource),
			text
		});
		string value2 = string.Format(CultureInfo.InvariantCulture, "<span class='media-title'>{0}</span>", new object[1] { text });
		StringBuilder stringBuilder = new StringBuilder();
		if (SPContext.Current.Site.WebApplication.AllowSilverlightPrompt)
		{
			stringBuilder.AppendFormat("<a href=\"https://go.microsoft.com/fwlink/?LinkID=124807\" style=\"text-decoration: none;\"><img src=\"https://go.microsoft.com/fwlink/?LinkId=108181\" alt=\"{0}\" style=\"border-style: none\"/></a>", SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentCulture, "GetSilverlightImageAlt", new object[0])));
			if (flag && MediaSource != null)
			{
				stringBuilder.Append(value);
				stringBuilder.Append(value2);
				stringBuilder.Append("</a>");
			}
		}
		else if (flag)
		{
			string text2 = null;
			string text3 = null;
			text2 = text2 + "width:" + InlineWidth.ToString(CultureInfo.InvariantCulture) + ";";
			text3 = text3 + "max-width:" + InlineWidth.ToString(CultureInfo.InvariantCulture) + ";";
			text3 = text3 + "max-height:" + InlineHeight.ToString(CultureInfo.InvariantCulture) + ";";
			stringBuilder.Append("<div style='").Append(text2).Append("'>");
			if (!string.IsNullOrEmpty(MediaSource))
			{
				stringBuilder.Append(value);
			}
			if (!string.IsNullOrEmpty(PreviewImageSource))
			{
				stringBuilder.Append("<img src='").Append(GetUrlEncodedAttributeValue(PreviewImageSource)).Append("' class='media-preview'")
					.Append(" style='" + text3 + "'")
					.Append("/>");
			}
			stringBuilder.Append(value2);
			if (!string.IsNullOrEmpty(MediaSource))
			{
				stringBuilder.Append("</a>");
			}
			stringBuilder.Append("</div>");
		}
		return stringBuilder.ToString();
	}

	private static string getWebPartAdderId()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		string mediaWebPartId = null;
		try
		{
			CodeToRunElevated val = null;
			SPSite site = SPContext.Current.Site;
			if (!webPartAdderIds.TryGetValue(site.ID, out mediaWebPartId))
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						//IL_000b: Unknown result type (might be due to invalid IL or missing references)
						//IL_0011: Expected O, but got Unknown
						//IL_0020: Unknown result type (might be due to invalid IL or missing references)
						//IL_0026: Expected O, but got Unknown
						SPSite val2 = new SPSite(site.ID);
						try
						{
							SPWeb rootWeb = val2.RootWeb;
							try
							{
								SPDocumentLibrary val3 = (SPDocumentLibrary)rootWeb.GetCatalog((SPListTemplateType)113);
								SPFile file = rootWeb.GetFile(((SPList)val3).RootFolder.ServerRelativeUrl + "/media.webpart");
								if (file != null && file.Exists && file.Item != null)
								{
									mediaWebPartId = string.Concat(((SPList)val3).ID, "=", file.Item.UniqueId);
								}
							}
							finally
							{
								((IDisposable)rootWeb)?.Dispose();
							}
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
				if (!string.IsNullOrEmpty(mediaWebPartId))
				{
					webPartAdderIds[site.ID] = mediaWebPartId;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19784844u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Unable to locate the WebPartAdderId for the MediaWebPart. Details: {0}", ex.ToString());
			throw;
		}
		return mediaWebPartId;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = null;
		string text2 = null;
		text = text + "width:" + InlineWidth.ToString(CultureInfo.InvariantCulture) + ";";
		text2 = text2 + "max-width:" + InlineWidth.ToString(CultureInfo.InvariantCulture) + ";";
		text = text + "height:" + InlineHeight.ToString(CultureInfo.InvariantCulture) + ";";
		text2 = text2 + "max-height:" + InlineHeight.ToString(CultureInfo.InvariantCulture) + ";";
		string title = Title;
		if (string.IsNullOrEmpty(title) && !string.IsNullOrEmpty(MediaSource))
		{
			title = SPUtility.GetUrlFileName(MediaSource);
		}
		stringBuilder.Append("<div style='").Append(text).Append("'>");
		string text3 = (string)SPUrlExpressionBuilder.EvaluateUrlExpression("~sitecollection/Style Library/Media Player/MediaWebPartPreview.png");
		stringBuilder.Append("<img src='").Append(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(text3, false))).Append("' class='mwp-preview'")
			.Append("style='" + text2 + "'")
			.Append("/>");
		stringBuilder.Append("</div>");
		return stringBuilder.ToString();
	}

	internal void SetWebPartPropertiesForVideoSet(SPListItem videoSetItem)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		string defaultMediaSourceUrl = CommonUtilities.GetDefaultMediaSourceUrl(videoSetItem);
		if (string.IsNullOrEmpty(defaultMediaSourceUrl))
		{
			object fieldValueIfContains = CommonUtilities.GetFieldValueIfContains(videoSetItem, FieldId.VideoSetEmbedCode);
			if (fieldValueIfContains != null)
			{
				string text = fieldValueIfContains as string;
				if (!string.IsNullOrEmpty(text))
				{
					if (!IsEmbedVideoSafe(text))
					{
						throw new SPException(Resources.GetString("ErrorDisallowedProtocol"));
					}
					ExternalVideoEmbedValidator externalVideoEmbed = ExternalVideoEmbedValidator.GetExternalVideoEmbed(text);
					if (externalVideoEmbed.IsEmbedVideoSafe(SPContext.Current.Site))
					{
						VideoSetEmbedCode = externalVideoEmbed.GetEmbedCode();
					}
				}
			}
		}
		MediaSource = defaultMediaSourceUrl;
		Renditions = VideoRenditionSerializer.DeserializeFromString(CommonUtilities.GetFieldValueIfContains(videoSetItem, FieldId.VideoSetRenditionsInfo) as string);
		ShowEmbedControl = CommonUtilities.GetBooleanValueFromField(videoSetItem, FieldId.VideoSetShowEmbedLink);
		VideoSetSource = SPUrlUtility.CombineUrl(videoSetItem.Web.Url, videoSetItem.Url);
		if (!IsPreviewImageSourceOverridenForVideoSet)
		{
			string urlValueFromFieldIfContains = CommonUtilities.GetUrlValueFromFieldIfContains(videoSetItem, SPBuiltInFieldId.AlternateThumbnailUrl);
			if (!string.IsNullOrEmpty(urlValueFromFieldIfContains))
			{
				PreviewImageSource = urlValueFromFieldIfContains;
			}
		}
		if (setInitialProperties)
		{
			SetInitialWebPartPropertiesFromItem(videoSetItem);
		}
		SPUserEngagement.WriteLog("MediaWebPartRenderFromVideoSet", (Dictionary<string, object>)null);
	}

	private static bool IsEmbedVideoSafe(string embedCode)
	{
		string source = string.Empty;
		Regex regex = new Regex(string.Format(CultureInfo.InvariantCulture, "<\\s*iframe[^>]* {0}=[\\\"|'](?<{0}>[^\\\"|']*)[\\\"|'][^>]*>", new object[1] { "src" }), RegexOptions.IgnoreCase | RegexOptions.Compiled);
		if (regex.IsMatch(embedCode))
		{
			source = regex.Match(embedCode).Groups["src"].Value.Trim();
		}
		return IsEmbedVideoSafe(SPContext.Current.Site, source);
	}

	internal static bool IsEmbedVideoSafe(SPSite site, string source)
	{
		if (string.IsNullOrEmpty(source))
		{
			return true;
		}
		string text = SPHttpUtility.HtmlDecode(source).Replace("&colon;", ":");
		if (site.IsScriptSafe(source) && SPUrlUtility.IsProtocolAllowed(source))
		{
			return SPUrlUtility.IsProtocolAllowed(text);
		}
		return false;
	}

	private void SetInitialWebPartPropertiesFromItem(SPListItem item)
	{
		string text = CommonUtilities.GetFieldValueIfContains(item, SPBuiltInFieldId.Title) as string;
		if (!string.IsNullOrEmpty(text))
		{
			Title = text;
		}
		Unit videoDimensionInPixels = CommonUtilities.GetVideoDimensionInPixels(item, FieldId.VideoWidthInPixels);
		Unit videoDimensionInPixels2 = CommonUtilities.GetVideoDimensionInPixels(item, FieldId.VideoHeightInPixels);
		bool flag = videoDimensionInPixels.Value > 0.0 && videoDimensionInPixels2.Value > 0.0;
		double num = 1.0;
		num = ((!flag) ? (MediaConstants.DefaultMediaWebPartWidth.Value / MediaConstants.DefaultMediaWebPartHeight.Value) : (videoDimensionInPixels.Value / videoDimensionInPixels2.Value));
		if (Width.IsEmpty)
		{
			if (Height.IsEmpty)
			{
				Width = MediaConstants.DefaultMediaWebPartWidth;
				Height = (flag ? new Unit(Width.Value / num) : MediaConstants.DefaultMediaWebPartHeight);
			}
			else
			{
				Width = new Unit(Height.Value * num);
			}
		}
		else if (Height.IsEmpty)
		{
			Height = new Unit(Width.Value / num);
		}
	}

	private void SetWebPartPropertiesFromContext()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		SetInitialWebPartPropertiesFromItem(ContextItem);
		if (ContextItem != null)
		{
			Title = string.Empty;
			SPContentTypeId contentTypeId = ContextItem.ContentTypeId;
			if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(MediaConstants.VideoSetContentTypeId))
			{
				SetWebPartPropertiesForVideoSet(ContextItem);
			}
			else if (!string.IsNullOrEmpty(ContextItem.Url))
			{
				MediaSource = SPUrlUtility.CombineUrl(ContextItem.Web.Url, ContextItem.Url);
			}
		}
	}
}
