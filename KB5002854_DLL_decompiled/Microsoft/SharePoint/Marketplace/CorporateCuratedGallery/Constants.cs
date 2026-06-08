namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal class Constants
{
	internal const string SPAppCTypeIDString = "0x01010C";

	internal const string MOECTypeIDString = "0x01010D";

	internal const string AppRequestCTypeIdString = "0x0112";

	internal const string DescriptionFieldID = "{5B90EE3E-12A0-44C7-86C6-D8FBC461777D}";

	internal const string ShortDescriptionFieldID = "{CF57B756-A2B6-43BD-ACE3-6FD4D8AD90F8}";

	internal const string IsAppPackageEnabledFieldID = "{0985248F-8044-4C6F-B535-EB3AC2773D44}";

	internal const string StatusFieldID = "{0985248F-8044-4C6F-B535-EB3AC2773D44}";

	internal const string IsFeaturedFieldID = "{B9D82342-9580-4BA1-9742-174CFCCBC77F}";

	internal const string TitleFieldID = "{fa564e0f-0c70-4ab9-b863-0177e6ddd247}";

	internal const string SPAppCategoryFieldID = "{7CBABA9F-D082-4E55-96B9-62CA9A541769}";

	internal const string ContentTypeIDFieldID = "{03e45e84-1992-4d42-9116-26f756012634}";

	internal const string CreatedFieldID = "{8c06beca-0777-48f7-91c7-6da68bc07b69}";

	internal const string IsValidAppPackageFieldID = "{01DF698E-7495-428C-A04F-99C8EDA6B3CD}";

	internal const string IsClientSideSolutionFieldID = "{2B6EEA14-803B-47D2-959F-4947BF4E978C}";

	internal const string ProductIDFieldID = "{031CD33C-6486-4B08-AF1B-8D2B05EB3854}";

	internal const string AppSubtypeIDFieldName = "AppSubtypeID";

	internal const string AssetIDFieldName = "AssetID";

	internal const string DescriptionFieldName = "AppDescription";

	internal const string DocIconFieldName = "DocIcon";

	internal const string EditFieldName = "Edit";

	internal const string EditorFieldName = "Editor";

	internal const string FileLeafRefFieldName = "FileLeafRef";

	internal const string ImageURL1FieldName = "AppImageURL1";

	internal const string ImageURL2FieldName = "AppImageURL2";

	internal const string ImageURL3FieldName = "AppImageURL3";

	internal const string ImageURL4FieldName = "AppImageURL4";

	internal const string ImageURL5FieldName = "AppImageURL5";

	internal const string IsAppPackageEnabledFieldName = "IsAppPackageEnabled";

	internal const string IsDefaultAppMetadataLocaleFieldName = "IsDefaultAppMetadataLocale";

	internal const string IsValidAppPackageFieldName = "IsValidAppPackage";

	internal const string LinkFilenameFieldName = "LinkFilename";

	internal const string ModifiedFieldName = "Modified";

	internal const string MetadataLocaleFieldName = "AppMetadataLocale";

	internal const string PermissionXMLFieldName = "AppPermissionXML";

	internal const string PrerequisitesXMLFieldName = "AppPrerequisitesXML";

	internal const string ProductIDFieldName = "AppProductID";

	internal const string PublisherFieldName = "AppPublisher";

	internal const string ShortDescriptionFieldName = "AppShortDescription";

	internal const string SPAppCategoryFieldName = "SharePointAppCategory";

	internal const string ThumbnailURLFieldName = "AppThumbnailURL";

	internal const string TitleFieldName = "Title";

	internal const string VersionFieldName = "AppVersion";

	internal const string VideoURLFieldName = "AppVideoURL";

	internal const string AppRequestsIsSiteLicenseFieldName = "AppRequestIsSiteLicense";

	internal const string IsAutoHostedAppName = "IsAutoHostedApp";

	internal const string AppTitleInfoFieldName = "AppTitleInfo";

	internal const string IsClientSideSolutionDeployedName = "IsClientSideSolutionDeployed";

	internal const string IsClientSideSolutionCurrentVersionDeployedName = "IsClientSideSolutionCurrentVersionDeployed";

	internal const string IsClientSideSolution = "IsClientSideSolution";

	internal const string AppRequestInstallationSiteIdFieldName = "AppRequestInstallationSiteId";

	internal const string AppRequestInstallationWebIdFieldName = "AppRequestInstallationWebId";

	internal const string AppRequestPermissionXMLFieldName = "AppRequestPermissionXML";

	internal const string AppRequestCatalogFieldName = "AppRequestCatalog";

	internal const string AppRequestManageFieldName = "AppRequestManage";

	internal const string AppRequestUniqueIdFieldName = "UniqueId";

	internal const string OfficeExtensionIDFieldName = "OEID";

	internal const string OfficeExtensionTitleFieldName = "OETitle";

	internal const string OfficeExtensionVersionFieldName = "OEVersion";

	internal const string OfficeExtensionTypeFieldName = "OEType";

	internal const string OfficeExtensionDefaultLocaleFieldName = "OEDefaultLocale";

	internal const string OfficeExtensionRequestedWidthFieldName = "OEDefaultWidth";

	internal const string OfficeExtensionRequestedHeightFieldName = "OEDefaultHeight";

	internal const string OfficeExtensionKillbitFieldName = "OERevoked";

	internal const string OfficeExtensionIsValidFieldName = "OEIsValid";

	internal const string FeaturedContentViewName = "$Resources:core,Marketplace_CorporateCatalog_FeaturedContentView;";

	internal const string DisabledContentViewName = "$Resources:core,Marketplace_CorporateCatalog_DisabledContentView;";

	internal const string FeaturedContentViewQuery = "<Where><Eq><FieldRef Name=\"IsFeaturedApp\" /><Value Type=\"Boolean\">1</Value></Eq></Where>";

	internal const string DisabledContentViewQuery = "<Where><Or><Eq><FieldRef Name=\"IsValidAppPackage\" /><Value Type=\"Boolean\">0</Value></Eq><Eq><FieldRef Name=\"IsAppPackageEnabled\" /><Value Type=\"Boolean\">0</Value></Eq></Or></Where>";

	internal const int CorporateCatalogRowLimit = 30;

	internal const string CorporateCuratedGallerySettingsFeatureID = "F8BEA737-255E-4758-AB82-E34BB46F5828";

	internal const string CorporateCatalogFeatureID = "0AC11793-9C2F-4CAC-8F22-33F93FAC18F2";

	internal const string SiteCollectionCatalogFeatureID = "{88DC6E04-3256-401B-9851-8E07674BB0D6}";

	internal const string OfficeExtensionCatalogFeatureID = "61E874CD-3AC3-4531-8628-28C3ACB78279";

	internal const string AppRequestsListFeatureID = "334DFC83-8655-48A1-B79D-68B7F6C63222";

	internal const string SharePointAppExtension = "SPAPP";

	internal const string HostSiteIdPropertyName = "__AppCatSiteId";

	internal const string CorporateCatalogIdPropertyName = "__AppCatListId";

	internal const string MarketplaceUniqueIdPropertyName = "__MarketplaceUniqueCatId";

	internal const string MarketplaceRuleListIdPropertyName = "__MarketplaceRuleListId";

	internal const string ResourcesFile = "core";

	internal const string HostSiteTitleResourceToken = "$Resources:core,Marketplace_CorporateCuratedGalleryHostSiteTitle;";

	internal const string HostSiteDescriptionResourceToken = "$Resources:core,Marketplace_CorporateCuratedGalleryHostSiteDescription;";

	internal const string HostSiteWebTemplate = "APPCATALOG#0";

	internal const string DefaultLocale = "$Resources:core,Lang_Default";

	internal const string DefaultVersion = "1.0.0.0";

	internal const string CategoryId_All = "All";

	internal const int MaxTextFieldLength = 255;

	internal const int MaxAppCount = 500;

	internal const string AppCatalogImageHandler = "AppCatalogImage.ashx";

	internal const string ImageUrlKeyName = "ImageUrl";

	internal const string ClientSideAssetLibraryName = "ClientSideAssets";

	internal const string ClientSideAssetLibraryBareUrlPlaceholder = "HTTPS://SPCLIENTSIDEASSETLIBRARY/";
}
