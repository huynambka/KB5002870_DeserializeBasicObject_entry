using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MicroService.Internal;

internal class MediaTAUrlGenerator
{
	internal enum MediaAnalysisProfile
	{
		All,
		Spo,
		Url
	}

	private enum UrlType
	{
		PreAuthorizedAccess,
		Vroom
	}

	public const string ThumbnailUrlPropertyName = ".thumbnailUrl";

	public const string VideoManifestUrlPropertyName = ".videoManifestUrl";

	public const string PdfConversionUrlPropertyName = ".pdfConversionUrl";

	public const string OfficeBundleGetFragmentPropertyName = ".officeBundleGetFragment";

	public const string OfficeBundleGeneratePropertyName = ".officeBundleGenerate";

	public const string MediaBaseUrlPropertyName = ".mediaBaseUrl";

	public const string MediaBaseUrlSecondaryPropertyName = ".mediaBaseUrlSecondary";

	public const string PushChannelBaseUrlPropertyName = ".pushChannelBaseUrl";

	public const string SpResourceUrlPropertyName = ".spResourceUrl";

	public const string CallerStackPropertyName = ".callerStack";

	public const string CorrelationIdPropertyName = ".correlationId";

	public const string TransformUrlPropertyName = ".transformUrl";

	public const string SpItemUrlPropertyName = ".spItemUrl";

	public const string AccessTokenPropertyName = ".accessToken";

	public const string DriveAccessTokenPropertyName = ".driveAccessToken";

	public const string DriveUrlPropertyName = ".driveUrl";

	public const string DriveAccessTokenPropertyNameV21 = ".driveAccessTokenV21";

	public const string DriveUrlPropertyNameV21 = ".driveUrlV21";

	public const string InputFileTypePropertyName = ".fileType";

	public const string HasThumbnailUrlPropertyName = ".hasThumbnail";

	public const string HasVideoManifestUrlPropertyName = ".hasVideoManifest";

	public const string HasPdfConversionUrlPropertyName = ".hasPdf";

	public const string HasOfficeBundleUrlPropertyName = ".hasOfficePreview";

	public const string HasBxfUrlPropertyName = ".hasBxf";

	public const string HasGlbUrlPropertyName = ".hasGlb";

	public const string HasHtmlUrlPropertyName = ".hasHtml";

	public const string CtagPropertyName = ".ctag";

	internal const string MediaBaseUrlTemplate = "{.mediaBaseUrl}";

	internal const string ActionMethodTemplate = "{.method}";

	internal const string SpResourceUrlTemplate = "{.spResourceUrl}";

	internal const string CallerStackUrlTemplate = "{.callerStack}";

	internal const string CorrelationIdUrlTemplate = "{.correlationId}";

	internal const string SPItemUrlTemplate = "{.spItemUrl}";

	internal const string DriveAccessTokenTemplate = "{.driveAccessToken}";

	internal const string DriveAccessTokenV21Template = "{.driveAccessTokenV21}";

	internal const string InputFileTypeTemplate = "{.fileType}";

	internal const string TransformActionName = "transform";

	internal const string ThumbnailMethodName = "thumbnail";

	internal const string PdfConversionMethodName = "pdf";

	internal const string BxfMethodName = "bxf";

	internal const string GlbMethodName = "glb";

	internal const string HtmlMethodName = "html";

	internal const string OfficeBundleGetFragmentMethodName = "OfficeBundleFragment";

	internal const string OfficeBundleGenerateMethodName = "OfficeBundle";

	internal const string VideoManifestMethodName = "videomanifest";

	internal const string InputFormatQueryParamName = "inputFormat";

	internal const string CallerStackQueryParamName = "cs";

	internal const string CorrelationIdQueryParamName = "correlationId";

	internal const string SourceProviderQueryParamName = "provider";

	internal const string SpoProviderQueryParamValue = "spo";

	internal const string UrlProviderQueryParamValue = "url";

	internal const string DocIdParamName = "docid";

	internal const string FileLevelParamName = "version";

	internal const string WidthQueryParamName = "width";

	internal const string HeightQueryParamName = "height";

	internal const string AnalyzeQueueAPIActionName = "/api/AnalyzeQueue";

	internal const string AnalyzeMethodName = "Analyze";

	internal const string BatchAnalyzeMethodName = "AnalyzeBatch";

	internal const string AnalyzeProfileQueryParamName = "profile";

	internal const string LcidQueryParamName = "lcid";

	internal const string MaintenanceActionName = "maintenance";

	internal const string ExtendCacheMethodName = "extendCacheExpiration";

	internal const int MaxAnalysisBatchSize = 100;

	internal const int PreAuthorizedAccessUrlExpirationHours = 6;

	internal const int ProofTokenExpirationHours = 6;

	private static readonly Guid KillSwitchId_MediaTAUrlGeneratorAccessToken = new Guid("DA9FC453-81CE-4E6F-B45C-E031EFA84905");

	private static readonly Guid KillSwitchId_Version21DriveUrls = new Guid("5FACB5CB-D49C-4ADE-8AB2-336EA09BF126");

	private static readonly Guid KillSwitchId_AddMediaTAServiceUrlSecondary = new Guid("A0BAA20D-ECE6-4A41-A9BC-D59524DED16C");

	private static readonly Guid KillSwitchId_UseHttpUtilityEncoding = new Guid("4CD8EF98-0C8A-4563-A183-A092E8607EE2");

	internal static readonly HashSet<string> ThumbnailTypesExclusionList = new HashSet<string>(new string[97]
	{
		"ade", "adp", "app", "application", "asp", "aspx", "bas", "cer", "chm", "com",
		"cpl", "crt", "csh", "der", "dll", "dot", "dotm", "dotx", "exe", "fxp",
		"gadget", "hlp", "hta", "inf", "ins", "isp", "its", "jse", "ksh", "lnk",
		"mad", "maf", "mag", "mam", "maq", "mar", "mas", "mat", "mau", "mav",
		"maw", "mda", "mdb", "mde", "mdt", "mdw", "mdz", "msc", "msh", "msh1",
		"msh2", "mshxml", "msh1xml", "msh2xml", "msi", "msp", "mst", "ods", "one", "onepkg",
		"onetoc", "onetoc2", "ops", "pcd", "pif", "plg", "prf", "prg", "pst", "reg",
		"scf", "scr", "sct", "shb", "shs", "ps1xml", "ps2", "ps2xml", "psc1", "psc2",
		"tmp", "url", "vbe", "vbs", "vsmacros", "vsw", "wav", "wpl", "ws", "wsc",
		"wsf", "wsh", "xls", "xlsm", "xlsx", "xnk", "zip"
	}, StringComparer.OrdinalIgnoreCase);

	internal static readonly HashSet<string> VideoMediaTypes = new HashSet<string>(new string[18]
	{
		"mts", "m2ts", "mp4", "mov", "wmv", "avi", "asf", "m4v", "3gp", "3g2",
		"3gp2", "3gpp", "m1v", "ts", "mp4v", "ogg", "webm", "movie"
	}, StringComparer.OrdinalIgnoreCase);

	internal static readonly HashSet<string> PdfConvertableTypes = new HashSet<string>(new string[28]
	{
		"csv", "doc", "docx", "eml", "epub", "htm", "html", "markdown", "md", "msg",
		"odp", "ods", "odt", "pot", "potm", "potx", "pps", "ppsx", "ppsxm", "ppt",
		"pptm", "pptx", "rtf", "tif", "tiff", "xls", "xlsm", "xlsx"
	}, StringComparer.OrdinalIgnoreCase);

	internal static readonly HashSet<string> OfficeBundleTypes = new HashSet<string>(new string[18]
	{
		"doc", "docx", "ppt", "pptx", "odp", "pot", "potm", "potx", "pps", "ppsm",
		"ppsx", "pptm", "vsdx", "vsd", "vsdm", "xlsx", "xlsm", "xlsb"
	}, StringComparer.OrdinalIgnoreCase);

	internal static readonly HashSet<string> BxfConvertableTypes = new HashSet<string>(new string[7] { "cool", "fbx", "glb", "obj", "ply", "stl", "3mf" }, StringComparer.OrdinalIgnoreCase);

	internal static readonly HashSet<string> GlbConvertableTypes = new HashSet<string>(new string[7] { "cool", "fbx", "glb", "obj", "ply", "stl", "3mf" }, StringComparer.OrdinalIgnoreCase);

	internal static readonly HashSet<string> HtmlConvertableTypes = new HashSet<string>(new string[5] { "eml", "htm", "md", "markdown", "msg" }, StringComparer.OrdinalIgnoreCase);

	internal static readonly HashSet<string> SupportedTypesForAnalysis = new HashSet<string>(new string[4] { "docx", "jpeg", "jpg", "pptx" }, StringComparer.OrdinalIgnoreCase);

	private UrlType? _resourceUrlType;

	private string _spResourceUrl;

	private string _spItemUrl;

	private bool _hasProofToken;

	private bool _shouldPrefetchAndCacheSSR;

	private string _prefetchAndCacheSSRCorrelationId;

	internal SPWeb SpWeb { get; private set; }

	internal SPSite SpSite { get; private set; }

	internal SPListItem SpListItem { get; private set; }

	internal SPFileLevel SpListItemLevel { get; private set; }

	internal Guid SiteId { get; private set; }

	internal Guid WebId { get; private set; }

	internal string SpServerHostUrl { get; private set; }

	internal Guid ListId { get; private set; }

	internal Guid UniqueId { get; private set; }

	internal string FileType { get; private set; }

	internal uint Language { get; private set; }

	public string CallerStack => MicroServiceUtilities.GetCallerStack();

	public string CorrelationId
	{
		get
		{
			Guid guid = ULS.CorrelationGetVisibleID();
			if (!(guid != Guid.Empty))
			{
				return null;
			}
			return guid.ToString();
		}
	}

	public static string MediaBaseUrl => MediaTAServiceManager.MediaTAServiceHostUrl;

	public static string MediaBaseUrlSecondary => MediaTAServiceManager.MediaTAServiceHostUrlSecondary;

	public string SpResourceUrl
	{
		get
		{
			if (_spResourceUrl == null)
			{
				if (ResourceUrlType == UrlType.Vroom && _hasProofToken)
				{
					_spResourceUrl = GetSpResourceUrlWithProofToken();
				}
				else
				{
					_spResourceUrl = SpItemUrl;
				}
			}
			return _spResourceUrl;
		}
	}

	public string SpItemUrl
	{
		get
		{
			if (_spItemUrl == null)
			{
				switch (ResourceUrlType)
				{
				case UrlType.PreAuthorizedAccess:
					_spItemUrl = SPShareByLinkImplementation.GetPreAuthorizedAccessUrl(SpWeb, SpListItem, isContainer: false, UniqueId, TimeSpan.FromHours(6.0));
					break;
				case UrlType.Vroom:
				{
					bool version = false;
					if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MediaTAUseVroomV21))
					{
						version = true;
					}
					string uri = FileServiceHelper.GenerateFileAccessUrl(SpServerHostUrl, SiteId, WebId, ListId, UniqueId, version);
					UriBuilder uriBuilder = new UriBuilder(uri);
					uriBuilder.Query = SPHttpUtility.UrlKeyValueEncode("version", SpListItemLevel.ToString());
					_spItemUrl = uriBuilder.Uri.OriginalString;
					break;
				}
				default:
					throw new ArgumentOutOfRangeException(null, "ResourceUrlType");
				}
			}
			return _spItemUrl;
		}
	}

	private UrlType ResourceUrlType
	{
		get
		{
			if (!_resourceUrlType.HasValue)
			{
				bool flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MediaTAForThumbnailUseProofToken);
				_resourceUrlType = ((flag || SpWeb == null || SpListItem == null) ? UrlType.Vroom : UrlType.PreAuthorizedAccess);
			}
			return _resourceUrlType.Value;
		}
	}

	private string MediaTAProvider
	{
		get
		{
			if (ResourceUrlType == UrlType.Vroom)
			{
				return "spo";
			}
			return "url";
		}
	}

	public MediaTAUrlGenerator(SPWeb spWeb, SPListItem spListItem, Guid uniqueId, string fileType, SPFileLevel itemLevel = SPFileLevel.Published)
	{
		if (spWeb == null)
		{
			throw new ArgumentNullException("spWeb");
		}
		if (spWeb.Site == null)
		{
			throw new ArgumentNullException("spWeb.Site");
		}
		if (spListItem == null)
		{
			throw new ArgumentNullException("spListItem");
		}
		if (spListItem.ParentList == null)
		{
			throw new ArgumentNullException("spListItem.ParentList");
		}
		SpWeb = spWeb;
		SpSite = spWeb.Site;
		SpListItem = spListItem;
		Initialize(spWeb.ID, spWeb.Site.ID, spWeb.Site.ServerUrl, spListItem.ParentList.ID, uniqueId, fileType, itemLevel, spWeb.Language, hasProofToken: true);
	}

	public MediaTAUrlGenerator(SPWeb spWeb, string spServerHostUrl, Guid listId, Guid uniqueId, string fileType, SPFileLevel itemLevel = SPFileLevel.Published)
		: this(spWeb, spServerHostUrl, listId, uniqueId, fileType, itemLevel, shouldPrefetchAndCacheSSR: false, string.Empty)
	{
	}

	public MediaTAUrlGenerator(SPWeb spWeb, string spServerHostUrl, Guid listId, Guid uniqueId, string fileType, SPFileLevel itemLevel, bool shouldPrefetchAndCacheSSR)
	{
		if (spWeb == null)
		{
			throw new ArgumentNullException("spWeb");
		}
		if (spWeb.Site == null)
		{
			throw new ArgumentNullException("spWeb.Site");
		}
		SpWeb = spWeb;
		SpSite = spWeb.Site;
		Initialize(spWeb.ID, spWeb.Site.ID, spServerHostUrl, listId, uniqueId, fileType, itemLevel, spWeb.Language, hasProofToken: true, shouldPrefetchAndCacheSSR, string.Empty);
	}

	public MediaTAUrlGenerator(SPWeb spWeb, string spServerHostUrl, Guid listId, Guid uniqueId, string fileType, SPFileLevel itemLevel, bool shouldPrefetchAndCacheSSR, string prefetchAndCacheSSRCorrelationId)
	{
		if (spWeb == null)
		{
			throw new ArgumentNullException("spWeb");
		}
		if (spWeb.Site == null)
		{
			throw new ArgumentNullException("spWeb.Site");
		}
		SpWeb = spWeb;
		SpSite = spWeb.Site;
		Initialize(spWeb.ID, spWeb.Site.ID, spServerHostUrl, listId, uniqueId, fileType, itemLevel, spWeb.Language, hasProofToken: true, shouldPrefetchAndCacheSSR, prefetchAndCacheSSRCorrelationId);
	}

	public MediaTAUrlGenerator(Guid webId, Guid siteId, string spServerHostUrl, Guid listId, Guid uniqueId, string fileType, uint lcid, bool hasProofToken)
		: this(webId, siteId, spServerHostUrl, listId, uniqueId, fileType, SPFileLevel.Published, lcid, hasProofToken)
	{
	}

	public MediaTAUrlGenerator(Guid webId, Guid siteId, string spServerHostUrl, Guid listId, Guid uniqueId, string fileType, SPFileLevel itemLevel = SPFileLevel.Published, uint lcid = 1033u, bool hasProofToken = true)
	{
		if (string.IsNullOrEmpty(spServerHostUrl))
		{
			throw new ArgumentNullException("spServerHostUrl");
		}
		Initialize(webId, siteId, spServerHostUrl, listId, uniqueId, fileType, itemLevel, lcid, hasProofToken);
	}

	private void Initialize(Guid webId, Guid siteId, string serverHostUrl, Guid listId, Guid itemUniqueId, string fileType, SPFileLevel itemLevel, uint lcid, bool hasProofToken)
	{
		Initialize(webId, siteId, serverHostUrl, listId, itemUniqueId, fileType, itemLevel, lcid, hasProofToken, shouldPrefetchAndCacheSSR: false, string.Empty);
	}

	private void Initialize(Guid webId, Guid siteId, string serverHostUrl, Guid listId, Guid itemUniqueId, string fileType, SPFileLevel itemLevel, uint lcid, bool hasProofToken, bool shouldPrefetchAndCacheSSR, string prefetchAndCacheSSRCorrelationId)
	{
		WebId = webId;
		SiteId = siteId;
		SpServerHostUrl = serverHostUrl;
		ListId = listId;
		SpListItemLevel = itemLevel;
		UniqueId = itemUniqueId;
		FileType = CheckFileType(fileType);
		Language = lcid;
		_hasProofToken = hasProofToken;
		_shouldPrefetchAndCacheSSR = shouldPrefetchAndCacheSSR;
		_prefetchAndCacheSSRCorrelationId = prefetchAndCacheSSRCorrelationId;
	}

	private static string CheckFileType(string fileType)
	{
		if (!string.IsNullOrEmpty(fileType))
		{
			return fileType.TrimStart('.');
		}
		return fileType;
	}

	public string GenerateThumbnailUrl(bool generateUrlTemplate, int? width = null, int? height = null)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GenerateThumbnailUrl", TaggingUtilities.ReserveTag(18649989u), TaggingUtilities.ReserveTag(18649990u), TaggingUtilities.ReserveTag(18649991u));
		if (width.HasValue != height.HasValue)
		{
			ArgumentException ex = new ArgumentException("Arguments 'width' and 'height' should either both be provided or both be null");
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw ex;
		}
		if (FileType == null || ThumbnailTypesExclusionList.Contains(FileType))
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18649992u), string.Format(CultureInfo.InvariantCulture, "ThumbnailUrl not generated for file type '{0}' in exclusion list", new object[1] { FileType }));
			return null;
		}
		string text = GenerateMediaTAUrl("transform", "thumbnail", generateUrlTemplate);
		if (width.HasValue && height.HasValue)
		{
			text += string.Format(CultureInfo.InvariantCulture, "&{0}={1}&{2}={3}", "width", width.Value, "height", height.Value);
		}
		ULS.SendTraceTag(18649993u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "ThumbnailUrl generated: {0}", text);
		sPReliabilityMonitor.Success();
		return text;
	}

	public string GenerateVideoManifestUrl(bool generateUrlTemplate, string format = null, string template = null)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GenerateVideoManifestUrl", TaggingUtilities.ReserveTag(18649994u), TaggingUtilities.ReserveTag(18649995u), TaggingUtilities.ReserveTag(18649996u));
		if (FileType != null && VideoMediaTypes.Contains(FileType))
		{
			string text = GenerateMediaTAUrl("transform", "videomanifest", generateUrlTemplate);
			if (!string.IsNullOrEmpty(format))
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}={3}", text, (text.IndexOf("?", StringComparison.OrdinalIgnoreCase) >= 0) ? "&" : "?", "format", format);
			}
			if (!string.IsNullOrEmpty(template))
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}={3}", text, (text.IndexOf("?", StringComparison.OrdinalIgnoreCase) >= 0) ? "&" : "?", "part", template);
			}
			ULS.SendTraceTag(18649997u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "VideoManifestUrl generated: {0}", text);
			sPReliabilityMonitor.Success();
			return text;
		}
		sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18649998u), string.Format(CultureInfo.InvariantCulture, "VideoManifestUrl not generated for non-video file type {0}", new object[1] { FileType }));
		return null;
	}

	public string GeneratePdfConversionUrl(bool generateUrlTemplate)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GeneratePdfConversionUrl", TaggingUtilities.ReserveTag(18649999u), TaggingUtilities.ReserveTag(18650000u), TaggingUtilities.ReserveTag(18650001u));
		if (FileType != null && PdfConvertableTypes.Contains(FileType))
		{
			string text = GenerateMediaTAUrl("transform", "pdf", generateUrlTemplate);
			ULS.SendTraceTag(18650002u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "PdfConversionUrl generated: {0}", text);
			sPReliabilityMonitor.Success();
			return text;
		}
		sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18650003u), string.Format(CultureInfo.InvariantCulture, "PdfConversionUrl not supported for file type {0}", new object[1] { FileType }));
		return null;
	}

	public string GenerateOfficeBundleGetFragmentUrl(bool generateUrlTemplate)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GenerateOfficeBundleGetFragmentUrl", TaggingUtilities.ReserveTag(19747486u), TaggingUtilities.ReserveTag(19747487u), TaggingUtilities.ReserveTag(19747488u));
		if (FileType != null && OfficeBundleTypes.Contains(FileType))
		{
			string text = GenerateMediaTAUrl("transform", "OfficeBundleFragment", generateUrlTemplate);
			ULS.SendTraceTag(19747489u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "OfficeBundleUrl generated: {0}", text);
			sPReliabilityMonitor.Success();
			return text;
		}
		sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19747490u), string.Format(CultureInfo.InvariantCulture, "OfficeBundleGetFragmentUrl not supported for file type {0}", new object[1] { FileType }));
		return null;
	}

	public string GenerateOfficeBundleGenerateUrl(bool generateUrlTemplate)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GenerateOfficeBundleGenerateUrl", TaggingUtilities.ReserveTag(19747491u), TaggingUtilities.ReserveTag(19747520u), TaggingUtilities.ReserveTag(19747521u));
		if (FileType != null && OfficeBundleTypes.Contains(FileType))
		{
			string text = GenerateMediaTAUrl("transform", "OfficeBundle", generateUrlTemplate);
			ULS.SendTraceTag(19747522u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "OfficeBundleUrl generated: {0}", text);
			sPReliabilityMonitor.Success();
			return text;
		}
		sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19747523u), string.Format(CultureInfo.InvariantCulture, "GenerateOfficeBundleGenerateUrl not supported for file type {0}", new object[1] { FileType }));
		return null;
	}

	public string GenerateExtendCacheExpirationUrl(bool generateUrlTemplate)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GenerateExtendCacheExpirationUrl", TaggingUtilities.ReserveTag(35143832u), TaggingUtilities.ReserveTag(35143833u), TaggingUtilities.ReserveTag(35143834u));
		if (FileType != null && OfficeBundleTypes.Contains(FileType))
		{
			string text = GenerateMediaTAUrl("maintenance", "extendCacheExpiration", generateUrlTemplate);
			ULS.SendTraceTag(35143835u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "GenerateExtendCacheExpirationUrl generated: {0}", text);
			sPReliabilityMonitor.Success();
			return text;
		}
		sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(35143836u), string.Format(CultureInfo.InvariantCulture, "GenerateExtendCacheExpirationUrl not supported for file type {0}", new object[1] { FileType }));
		return null;
	}

	public bool HasMediaOperationUrl(string operationName)
	{
		bool result = false;
		if (!string.IsNullOrEmpty(FileType))
		{
			switch (operationName)
			{
			case "thumbnail":
				result = !ThumbnailTypesExclusionList.Contains(FileType);
				break;
			case "pdf":
				result = PdfConvertableTypes.Contains(FileType);
				break;
			case "videomanifest":
				result = VideoMediaTypes.Contains(FileType);
				break;
			case "OfficeBundle":
				result = OfficeBundleTypes.Contains(FileType);
				break;
			case "bxf":
				result = BxfConvertableTypes.Contains(FileType);
				break;
			case "glb":
				result = GlbConvertableTypes.Contains(FileType);
				break;
			case "html":
				result = HtmlConvertableTypes.Contains(FileType);
				break;
			}
		}
		return result;
	}

	public string GenerateMediaTAUrl(string action, string method, bool generateUrlTemplate)
	{
		if (FileType == null)
		{
			throw new InvalidOperationException("Cannot generate media TA url since fileType passed to MediaTAUrlGenerator constructor was null");
		}
		return FormatMediaTAUrl(generateUrlTemplate ? "{.mediaBaseUrl}" : MediaBaseUrl, action, method, MediaTAProvider, FileType, generateUrlTemplate ? "{.callerStack}" : (CallerStack ?? string.Empty), generateUrlTemplate ? "{.correlationId}" : (CorrelationId ?? string.Empty), generateUrlTemplate ? "{.spResourceUrl}" : SPHttpUtility.UrlKeyValueEncode(SpResourceUrl));
	}

	public static string GenerateMediaTAUrlTemplate(string action, string method)
	{
		string provider = "url";
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MediaTAForThumbnailUseProofToken))
		{
			provider = "spo";
		}
		string text = FormatMediaTAUrl("{.mediaBaseUrl}", action, method, provider, "{.fileType}", "{.callerStack}", null, "{.spItemUrl}");
		string text2 = "{.driveAccessToken}";
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MediaTAUseVroomV21))
		{
			text2 = "{.driveAccessTokenV21}";
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}&{1}", new object[2] { text, text2 });
	}

	private static string FormatMediaTAUrl(string baseUrl, string action, string method, string provider, string inputFormat, string callerStack, string correlationId, string docId)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.IsNullOrEmpty(method) ? "{.method}" : SPHttpUtility.UrlKeyValueEncode(method));
		stringBuilder.Append("?");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("provider", provider));
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&{0}={1}", new object[2] { "inputFormat", inputFormat });
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&{0}={1}", new object[2] { "cs", callerStack });
		if (!string.IsNullOrEmpty(correlationId))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&{0}={1}", new object[2] { "correlationId", correlationId });
		}
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&{0}={1}", new object[2] { "docid", docId });
		return SPUrlUtility.CombineUrl(baseUrl, SPHttpUtility.UrlKeyValueEncode(action), stringBuilder.ToString());
	}

	internal static Dictionary<string, string> GetListSchemaData(SPWeb web, Guid siteId, Guid listId, string spServerHostUrl)
	{
		if (web == null)
		{
			throw new ArgumentNullException("spWeb");
		}
		if (siteId == Guid.Empty)
		{
			throw new ArgumentNullException("siteId");
		}
		if (listId == Guid.Empty)
		{
			throw new ArgumentNullException("listId");
		}
		if (string.IsNullOrWhiteSpace(spServerHostUrl))
		{
			throw new ArgumentNullException("spServerHostUrl");
		}
		Guid iD = web.ID;
		string text = FileServiceHelper.GenerateFileAccessUrl(spServerHostUrl, siteId, iD, listId, null);
		Uri uri = new Uri(text);
		Uri rootUri = new Uri(uri.GetLeftPart(UriPartial.Authority));
		string text2 = FileServiceHelper.GenerateFileAccessUrl(spServerHostUrl, siteId, iD, listId, null, version21: true);
		Uri uri2 = new Uri(text2);
		Uri rootUri2 = new Uri(uri2.GetLeftPart(UriPartial.Authority));
		DateTime expirationDateTime = DateTime.UtcNow.AddHours(6.0);
		string value;
		string value2;
		if (IsExpFeatureEnabled(ExpFeatureId.MediaTAUseHashedProofToken))
		{
			ULS.SendTraceTag(23868113u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "{0}: Setting mediaTA drive hashed token for the Url {1}", "MediaTAUrlGenerator:GetListSchemaData", text);
			string hashedProofToken = ProofTokenUtility.GetHashedProofToken(web, uri, expirationDateTime, bypassWebUrlValidation: true);
			value = string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2] { "access_token", hashedProofToken });
			string hashedProofToken2 = ProofTokenUtility.GetHashedProofToken(web, uri2, expirationDateTime, bypassWebUrlValidation: true);
			value2 = string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2] { "access_token", hashedProofToken2 });
		}
		else
		{
			ULS.SendTraceTag(19796422u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "{0}: Setting mediaTA drive token for the Url {1}", "MediaTAUrlGenerator:GetListSchemaData", text);
			ProofTokenUtility.GetAccessProofToken(uri, rootUri, expirationDateTime, out var proofToken, out var accessToken);
			value = string.Format(CultureInfo.InvariantCulture, "{0}={1}&{2}={3}", "access_token", accessToken, "prooftoken", proofToken);
			ProofTokenUtility.GetAccessProofToken(uri2, rootUri2, expirationDateTime, out var proofToken2, out var accessToken2);
			value2 = string.Format(CultureInfo.InvariantCulture, "{0}={1}&{2}={3}", "access_token", accessToken2, "prooftoken", proofToken2);
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add(".driveAccessToken", value);
		dictionary.Add(".driveUrl", text);
		if (!SPKillSwitch.IsActivated(KillSwitchId_Version21DriveUrls, "05/11/2017", "Adds Vroom version 2.1 drive URL and access token"))
		{
			dictionary.Add(".driveAccessTokenV21", value2);
			dictionary.Add(".driveUrlV21", text2);
		}
		dictionary.Add(".mediaBaseUrl", MediaTAServiceManager.MediaTAServiceHostUrl);
		if (!SPKillSwitch.IsActivated(KillSwitchId_AddMediaTAServiceUrlSecondary, "11/18/2017", "ODWeb_AddMediaTAServiceHostUrlSecondary"))
		{
			dictionary.Add(".mediaBaseUrlSecondary", MediaTAServiceManager.MediaTAServiceHostUrlSecondary);
		}
		dictionary.Add(".pushChannelBaseUrl", PushChannelManager.ServiceHostUrl);
		dictionary.Add(".callerStack", MicroServiceUtilities.GetCallerStack() ?? string.Empty);
		Guid guid = ULS.CorrelationGetVisibleID();
		dictionary.Add(".correlationId", (guid != Guid.Empty) ? guid.ToString() : string.Empty);
		dictionary.Add(".transformUrl", GenerateMediaTAUrlTemplate("transform", string.Empty));
		dictionary.Add(".thumbnailUrl", GenerateMediaTAUrlTemplate("transform", "thumbnail"));
		dictionary.Add(".videoManifestUrl", GenerateMediaTAUrlTemplate("transform", "videomanifest"));
		dictionary.Add(".pdfConversionUrl", GenerateMediaTAUrlTemplate("transform", "pdf"));
		dictionary.Add(".officeBundleGenerate", GenerateMediaTAUrlTemplate("transform", "OfficeBundle"));
		dictionary.Add(".officeBundleGetFragment", GenerateMediaTAUrlTemplate("transform", "OfficeBundleFragment"));
		return dictionary;
	}

	public static string GetMediaBatchAnalysisUrl()
	{
		string text = GenerateMediaTAActionUrl("/api/AnalyzeQueue", "AnalyzeBatch", generateTemplate: false);
		if (!SPKillSwitch.IsActivated(new Guid("C6ED2909-80EE-4F18-9D75-7C527EB0AFD2"), "7/3/2017", "ODWeb_AppendCorrelationIdInMediaAnalysis"))
		{
			Guid guid = ULS.CorrelationGetVisibleID();
			return string.Format("{0}?{1}={2}", text, "correlationId", (guid != Guid.Empty) ? guid.ToString() : "");
		}
		return text;
	}

	internal string GetSpResourceUrlWithProofToken(bool forWebUser = false)
	{
		if (forWebUser && SpWeb == null)
		{
			throw new InvalidOperationException("The SpWeb is null.");
		}
		string text = null;
		UriBuilder uriBuilder = new UriBuilder(SpItemUrl);
		uriBuilder.Query = string.Empty;
		Uri rootUri = new Uri(uriBuilder.Uri.GetLeftPart(UriPartial.Authority));
		Uri uriWithProofToken;
		if (SpWeb != null && IsExpFeatureEnabled(ExpFeatureId.MediaTAUseHashedProofToken))
		{
			uriWithProofToken = ProofTokenUtility.AddHashedProofTokenToUri(SpWeb, uriBuilder.Uri, DateTime.UtcNow.AddHours(6.0), bypassWebUrlValidation: true, forWebUser);
		}
		else if (!ProofTokenUtility.TryAddProofTokenToSPUri(uriBuilder.Uri, rootUri, DateTime.UtcNow.AddHours(6.0), out uriWithProofToken))
		{
			uriWithProofToken = uriBuilder.Uri;
		}
		UriBuilder uriBuilder2 = new UriBuilder(uriWithProofToken);
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uriBuilder2.Query);
		nameValueCollection["version"] = SPHttpUtility.UrlKeyValueEncode(SpListItemLevel.ToString());
		if (_shouldPrefetchAndCacheSSR)
		{
			if (SPKillSwitch.IsActivated(KillSwitchId_UseHttpUtilityEncoding, "04/06/2017", "UseHttpUtilityEncoding"))
			{
				nameValueCollection["usecachedssr"] = SPHttpUtility.UrlKeyValueEncode("1");
			}
			else
			{
				nameValueCollection["usecachedssr"] = HttpUtility.UrlEncode("1");
			}
			if (!string.IsNullOrWhiteSpace(_prefetchAndCacheSSRCorrelationId))
			{
				if (SPKillSwitch.IsActivated(KillSwitchId_UseHttpUtilityEncoding, "04/06/2017", "UseHttpUtilityEncoding"))
				{
					nameValueCollection["prefetchSSRCorrelationId"] = SPHttpUtility.UrlKeyValueEncode(_prefetchAndCacheSSRCorrelationId);
				}
				else
				{
					nameValueCollection["prefetchSSRCorrelationId"] = HttpUtility.UrlEncode(_prefetchAndCacheSSRCorrelationId);
				}
			}
		}
		uriBuilder2.Query = nameValueCollection.ToString();
		return uriBuilder2.Uri.AbsoluteUri;
	}

	private static string GenerateMediaTAActionUrl(string action, string method, bool generateTemplate)
	{
		string text = (generateTemplate ? "{.mediaBaseUrl}" : MediaTAServiceManager.MediaTAServiceHostUrl);
		if (IsExpFeatureEnabled(ExpFeatureId.MediaTAHostBypassEdgeUrl))
		{
			text = text.Replace("-media", ".media");
		}
		return SPUrlUtility.CombineUrl(text, action, string.IsNullOrEmpty(method) ? "{.method}" : SPHttpUtility.UrlKeyValueEncode(method));
	}

	private static bool IsExpFeatureEnabled(ExpFeatureId featureId)
	{
		if (SPContext.Current == null)
		{
			return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(featureId);
		}
		return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, featureId);
	}
}
