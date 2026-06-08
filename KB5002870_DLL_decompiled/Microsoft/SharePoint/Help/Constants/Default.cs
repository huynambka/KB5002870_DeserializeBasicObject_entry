namespace Microsoft.SharePoint.Help.Constants;

internal class Default
{
	public const string KeymapFilenameLowerWss = "sts.xml";

	public const string KeymapFilenameLowerWssAdmin = "wssadmin.xml";

	public const string KeyNotFoundFallbackCollectionId = "MS.WSS.manifest";

	public const string PathNameHelpCss = "template\\layouts\\{0}\\styles\\Help.css";

	internal const int ProvisionThrottleCountBetweenSleeps = 37;

	internal const int ProvisionThrottlePerSleepDurationMs = 3001;

	internal const int ThrottleSleepDurationMsMax = 9999;

	internal const int ThrottleSleepDurationMsMin = 100;

	internal const int MaxContextCidNestingDepth = 16;

	internal const int MaxLinkRowsToDisplay = 30;

	internal const uint DefaultLocaleNumericId = 1033u;

	internal const string DefaultLanguageRegionNameForMetaTag = "en-US";

	internal const string CopyrightEncircledcAmpSpace = "&copy; ";

	public const string MetaTagNameForKeyword = "HelpAwsKeyword";

	public const string MaxLengthSearchString = "256";

	public const string HomeAspxFileName = "Help.aspx";

	public const string HC_Namespace_MS_Wss = "MS.Wss";

	public const string HC_Namespace_MS_Wss_Admin = "MS.Wss.Admin";

	public const bool ReferencedCollection_IncludeAll = true;

	public const int CacheDefaultSize = 250;

	public const string CollectionCabFileNameSuffix = ".HC";

	public const string CollectionCabFileExt = ".Cab";

	public const string CollectionCabFileSuffixExt = ".HC.Cab";

	public const string ManifestFileNameSuffix = ".manifest";

	public const string ManifestFileExt = ".xml";

	public const string CollectionManifestFileName = ".manifest.xml";

	public const string ManifestsDir = "Manifests";

	public const string HelpMetaDataFileExt = ".xml";

	public const string TopicFileExtensionNoDot = "htm";

	public const string RootSPFolderNameForHelp = "HelpFold";

	public const string UnderRootHCCabHarddriveFolderNameForHelp = "HCCab";

	public const string RootSubSPFolderForms = "Forms";

	public const string HelpGroupName = "HelpGroup";

	public const string Version = "19";

	public const string MetaDataDir = "MetaData";

	public const string ContentDir = "Content";

	public const string ImagesDir = "Images";

	public const string SupportFilesDir = "Support";

	public const string HelpRelativeFilePath = "template\\layouts\\help";

	public const string HelpKeyXmlCrossRefFileSubpath = "template\\xml\\help";

	public const char NameSpaceSeparatorCharForFile = '.';

	public const char NameSpaceSeparatorCharForFolder = '_';

	public const int TopicPageSize = 25;

	public const int MaxSearchResults = 100;

	public const int FileOpenRetryAttempts = 5;

	public const int FileOpenRetryInterval = 100;

	public const string ExternalMappingFilePrefix = "external";

	public const string SiteHelpLibraryUrl = "HelpLibraryUrl";

	public const string HasUniqueHelpSetting = "HasUniqueHelpSetting";

	public const string DefaultHelpCollectionKey = "HelpHome";

	public const string HelpContentsKey = "HelpContents";

	public const string HelpLibraryFeatureId = "071DE60D-4B02-4076-B001-B456E93146FE";

	public const string SharepointCollectionKey = "WSSEndUser";

	public const string ProductHelpSiteName = "Help";

	public const uint AllLocalesWildCard = 0u;

	public const uint MaxItemsToReturnInQuery = 100u;

	public const string EnabledHelpCollections = "EnabledHelpCollections";

	public const string DisabledHelpCollections = "DisabledHelpCollections";

	public const string MultiValueDelimiter = ";#";

	public const string MultiValueDelimiterForUrlParameters = ",";

	public const string ErrorMessageTitleExceptionField = "errorMessageTitle";

	public const string ErrorMessageBodyExceptionField = "errorMessageBody";

	public const string ErrorMessageIconExceptionField = "errorMessageIcon";

	public const string LocalesNotOnlineByDefault = "1030 ;# 1031 ;# 1040";
}
