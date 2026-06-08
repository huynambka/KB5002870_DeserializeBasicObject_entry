using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class FieldId
{
	internal static class Legacy
	{
		public static Guid Thumbnail => new Guid("BCDE52EA-BD4F-4a2a-9F50-3224D3BD2778");

		public static Guid ImageWidth => new Guid("FE5429DC-CD77-4dc4-B24C-C82105AE3B36");

		public static Guid ImageHeight => new Guid("ABB77A79-8021-405c-8BD1-45403FD6CF98");

		public static Guid ImageDimension => new Guid("664151A8-54FF-434c-A59A-401D3A00DD79");
	}

	public static Guid Description => SPBuiltInFieldId.Comments;

	public static Guid StartDate => new Guid("51d39414-03dc-4bd0-b777-d3e20cb350f7");

	public static Guid ExpiryDate => new Guid("a990e64f-faa3-49c1-aafa-885fda79de62");

	public static Guid LocalContactEmail => new Guid("c79dba91-e60b-400e-973d-c6d06f192720");

	public static Guid LocalContactName => new Guid("7546ad0d-6c33-4501-b470-fb3003ca14ba");

	public static Guid LocalContactImage => new Guid("dc47d55f-9bf9-494a-8d5b-e619214dd19a");

	public static Guid PageLayout => new Guid("0f800910-b30d-4c8f-b011-8189b2297094");

	public static Guid PublishingPageContent => new Guid("F55C4D88-1F2E-4ad9-AAA8-819AF4EE7EE8");

	public static Guid PublishingPageImage => new Guid("3de94b06-4120-41a5-b907-88773e493458");

	public static Guid HeaderStylesDefinitions => new Guid("a932ec3f-94c1-48b1-b6dc-41aaa6eb7e54");

	public static Guid Contact => new Guid("aea1a4dd-0f19-417d-8721-95a1d28762ab");

	public static Guid PreviewImage => new Guid("188ce56c-61e0-4d2a-9d3e-7561390668f7");

	public static Guid Hidden => new Guid("7581e709-5d87-42e7-9fe6-698ef5e86dd3");

	public static Guid AuthenticatedCacheProfile => new Guid("9A36D6C6-F7D4-4cce-8923-AD99A44E2F5B");

	public static Guid AnonymousCacheProfile => new Guid("BD51BBE5-9A06-4195-B385-E04FE47A33C8");

	public static Guid MigratedGuid => new Guid("75bed596-0661-4edd-9724-1d607ab8d3b5");

	public static Guid AssociatedContentType => new Guid("b510aac1-bba3-4652-ab70-2d756c29540f");

	public static Guid AssociatedVariations => new Guid("d211d750-4fe6-4d92-90e8-eb16dff196c8");

	public static Guid CacheDisplayName => new Guid("983f490b-fc53-4820-9354-e8de646b4b82");

	public static Guid CacheCacheability => new Guid("18f165be-6285-4a57-b3ab-4e9f913d299f");

	public static Guid CachePerformAclCheck => new Guid("db03cb99-cf1e-40b8-adc7-913f7181dac3");

	public static Guid CacheCheckForChanges => new Guid("5b4d927c-d383-496b-bc79-1e61bd383019");

	public static Guid CacheVaryByCustom => new Guid("4689a812-320e-4623-aab9-10ad68941126");

	public static Guid CacheEnabled => new Guid("d8f18167-7cff-4c4e-bdbe-e7b0f01678f3");

	public static Guid CacheDuration => new Guid("bdd1b3c3-18db-4acf-a963-e70ef4227fbc");

	public static Guid CacheVaryByHeader => new Guid("89587dfd-b9ca-4fae-8eb9-ba779e917d48");

	public static Guid CacheVaryByParam => new Guid("b8abfc64-c2bd-4c88-8cef-b040c1b9d8c0");

	public static Guid CacheVaryByRights => new Guid("d4a6af1d-c6d7-4045-8def-cefa25b9ec30");

	public static Guid CacheAllowWriters => new Guid("773ED051-58DB-4ff2-879B-08B21AB001E0");

	public static Guid CacheDisplayDescription => new Guid("9550e77a-4d10-464f-bc0c-102d5b1aec42");

	public static Guid CacheAuthenticatedUse => new Guid("0A90B5E8-185A-4dec-BF3C-E60AAE08373F");

	public static Guid ContentType => SPBuiltInFieldId.ContentType;

	public static Guid ContentTypeId => SPBuiltInFieldId.ContentTypeId;

	public static Guid CreatedBy => SPBuiltInFieldId.Author;

	public static Guid CreatedDate => SPBuiltInFieldId.Created;

	public static Guid LastModifiedBy => SPBuiltInFieldId.Editor;

	public static Guid LastModifiedDate => SPBuiltInFieldId.Modified;

	internal static Guid ID => SPBuiltInFieldId.ID;

	internal static Guid IsFurlPage => new Guid("50631C24-1371-4ECF-A5AE-ED41b03F4499");

	public static Guid Title => SPBuiltInFieldId.Title;

	internal static Guid TranslationStatusFieldId => new Guid("ac8d46df-a9f0-47f2-930f-952fa7a01ef8");

	internal static Guid IsMachineTranslationEnabledFieldId => new Guid("8484dbaf-e6d2-4f98-9aa7-e19f89260224");

	internal static Guid IsHumanTranslationEnabledFieldId => new Guid("d0f68163-2e6d-471B-b219-21022388fca6");

	internal static Guid MachineTranslationLanguageFieldId => new Guid("46a0375f-5bef-45ed-80de-40c57b6fe146");

	internal static Guid HumanTranslationLanguageFieldId => new Guid("1bcf39d2-94ad-4e70-a992-af2c51310918");

	public static Guid VariationGroupId => new Guid("914fdb80-7d4f-4500-bf4c-ce46ad7484a4");

	public static Guid VariationRelationshipLink => new Guid("766da693-38e5-4b1b-997f-e830b6dfcc7b");

	public static Guid ReusableTextType => new Guid("3a4b7f98-8d14-4800-8bf5-9ad1dd6a82ee");

	public static Guid ReusableText => new Guid("890e9d41-5a0e-4988-87bf-0fb9d80f60df");

	public static Guid ReusableHtml => new Guid("82dd22bf-433e-4260-b26e-5b8360dd9105");

	public static Guid AutomaticUpdate => new Guid("e977ed93-da24-4fcc-b77d-ac34eea7288f");

	public static Guid RollupImage => new Guid("543BC2CF-1F30-488e-8F25-6FE3B689D9AC");

	public static Guid NotificationListUrl => new Guid("789A7435-9C89-4d65-A472-D386ABA0EDF4");

	public static Guid NotificationListDeliveryDate => new Guid("E5BD81F1-C408-4abe-84E6-2119D568361E");

	public static Guid SummaryIcon => new Guid("897e4d29-edcf-42a4-951c-b6dbd6d1701f");

	public static Guid SummaryImage => new Guid("366ec12a-7e06-48fb-97d3-6d3094b3dcc2");

	public static Guid TargetItemId => new Guid("c546204c-9a88-41d9-913c-ad32cff7dc73");

	public static Guid SummaryAudience => new Guid("5f667e57-afc0-44e9-a33f-292b69060e8a");

	public static Guid SummaryGroup => new Guid("d42659b5-ded6-41da-a941-c66e06f0e574");

	public static Guid SpsDescription => new Guid("631ab9cc-6687-488d-ab1d-a65b364a0d44");

	public static Guid AudienceTargeting => new Guid("61cbb965-1e04-4273-b658-eedaa662f48d");

	public static Guid RedirectURL => new Guid("AC57186E-E90B-4711-A038-B6C6A62A57DC");

	public static Guid PublishingPageIcon => new Guid("3894ec3f-4674-4924-a440-8872bec40cf9");

	public static Guid SummaryLinks => new Guid("B3525EFE-59B5-4f0f-B1E4-6E26CB6EF6AA");

	public static Guid SummaryLinks2 => new Guid("27761311-936A-40ba-80CD-CA5E7A540A36");

	public static Guid ByLine => new Guid("D3429CC9-ADC4-439b-84A8-5679070F84CB");

	public static Guid ArticleDate => new Guid("71316CEA-40A0-49f3-8659-F0CEFDBDBD4F");

	public static Guid PublishingImageCaption => new Guid("66F500E9-7955-49ab-ABB1-663621727D10");

	public static Guid ShowInRibbon => new Guid("32E03F99-6949-466a-A4A6-057C21D4B516");

	public static Guid DocumentIdPersistId => new Guid("C010D384-479C-494f-968C-C413DBE3DE29");

	public static Guid DocumentId => new Guid("AE3E2A36-125D-45d3-9051-744B513536A6");

	public static Guid DocumentIdUrl => new Guid("3B63724F-3418-461f-868B-7706F69B029C");

	public static Guid PublishedLinksDisplayName => new Guid("C80F535B-A430-4273-8F4F-F3E95507B62A");

	public static Guid PublishedLinksUrl => new Guid("70B38565-A310-4546-84A7-709CFDC140CF");

	public static Guid PublishedLinksDescription => new Guid("92BBA27E-EEF6-41aa-B728-6DD9CAF2BDE2");

	public static Guid HoldRecordStatus => new Guid("3AFCC5C7-C6EF-44f8-9479-3561D72F9E8E");

	public static Guid DeclaredRecord => new Guid("F9A44731-84EB-43a4-9973-CD2953AD8646");

	public static Guid IsLocked => new Guid("740931E6-D79E-44a6-A752-A06EB23C11B0");

	public static Guid ExemptFromPolicy => new Guid("B0227F1A-B179-4D45-855B-A18F03706BCB");

	public static Guid ExpirationDate => new Guid("ACD16FDF-052F-40F7-BB7E-564C269C9FBC");

	public static Guid ExpirationDateSaved => new Guid("74E6AE8A-0E3E-4DCB-BBFF-B5A016D74D64");

	public static Guid IconOverlay => new Guid("B77CDBCF-5DCE-4937-85A7-9FC202705C91");

	public static Guid AverageRatings => new Guid("5a14d1ab-1513-48c7-97b3-657a5ba6c742");

	public static Guid RatingsCount => new Guid("b1996002-9167-45e5-a4df-b2c41c6723c7");

	internal static Guid RatedBy => new Guid("4D64B067-08C3-43DC-A87B-8B8E01673313");

	internal static Guid Ratings => new Guid("434F51FB-FFD2-4A0E-A03B-CA3131AC67BA");

	internal static Guid LikesCount => new Guid("6E4D832B-F610-41a8-B3E0-239608EFDA41");

	internal static Guid LikedBy => new Guid("2CDCD5EB-846D-4f4d-9AAF-73E8E73C7312");

	internal static Guid FromMaster => new Guid("E5BEF06D-165E-40fb-8D47-923D0F94FAB7");

	internal static Guid Associated => new Guid("2B67BCD7-14D4-4c13-85DD-605EB8109B5E");

	internal static Guid StatusAndPreview => new Guid("8BF5C77A-8A02-47A1-B361-9BF3DA831B56");

	internal static Guid PreviewUrl => new Guid("B98612E2-3BDA-4485-A510-2CFC4CBB99C8");

	internal static Guid VideoRenditionLabel => new Guid("FD7EF3C2-486E-40cd-B651-6BE6D1ABBE25");

	internal static Guid VideoRenditionBitRate => new Guid("CF42542F-DF94-4136-A0AC-29326FCCD565");

	internal static Guid MediaLengthInSeconds => new Guid("DE38F937-8578-435e-8CD3-50BE3EA59253");

	internal static Guid VideoWidthInPixels => new Guid("59CD571E-E2D9-485d-BB5D-E70D12F8D0B7");

	internal static Guid VideoHeightInPixels => new Guid("84CD09BD-85A9-461f-86E3-4C3C1738AD6B");

	internal static Guid VideoSetDescription => new Guid("B76B58EC-0549-4f00-9575-2FD28BD55010");

	internal static Guid VideoSetOwner => new Guid("2DE1DF7B-48E1-4c8e-BE0F-F00E504B9948");

	internal static Guid VideoSetThumbnailTimeIndex => new Guid("E4CD7CE1-9E29-497b-886E-619E5442ACAD");

	internal static Guid VideoSetDefaultEncoding => new Guid("1F300F90-C9D2-41f5-8EBB-7F2829A4C977");

	internal static Guid VideoSetUserOverrideEncoding => new Guid("28BB615A-BB92-43eb-9770-4F2926228DEE");

	internal static Guid VideoSetExternalLink => new Guid("1C2CC9D2-3C9F-4a46-8088-17287D608270");

	internal static Guid VideoSetEmbedCode => new Guid("AC836BB9-18E1-4f52-B614-E8885543C4C6");

	internal static Guid VideoSetShowDownloadLink => new Guid("9CB4D391-367F-4342-8F17-AC808799784A");

	internal static Guid VideoSetShowEmbedLink => new Guid("6E4EE0C4-4D06-4c04-8D02-58D10FDF912D");

	internal static Guid VideoSetRenditionsInfo => new Guid("F1393CE1-AC10-4696-987D-CFDCC40AD342");

	internal static Guid PeopleInMedia => new Guid("BCD999A7-9DCA-4824-A515-878BEE641ED3");

	internal static Guid VideoAssetId => new Guid("F7CB24FD-E31C-4737-95E8-DC0CB5D94D5E");

	internal static Guid VideoCategory => new Guid("3BD30F10-26A9-4128-8FF9-14B31D125597");

	internal static Guid VideoProcessingStatus => new Guid("25DCB455-5038-4AF2-B5DE-3D22E4119769");

	internal static Guid VideoStreamingDecryptionKeyId => new Guid("A5F5F5AD-136D-45EB-8E18-4CB3962B07F1");

	public static Guid ThePointChannelName => new Guid("FA564E0F-0C70-4AB9-B863-0177E6DDD247");

	public static Guid ThePointChannelDescription => new Guid("9DA97A8A-1DA5-4A77-98D3-4BC10456E700");

	public static Guid ThePointChannelTileColor => new Guid("4AD7ADCF-1644-4E3B-8663-8C288ABA0B94");

	public static Guid ThePointChannelSpotlightVideos => new Guid("BD7D09D6-70EF-4CF1-B6D0-250A5E4A3F71");

	public static Guid ThePointChannelVersion => new Guid("7D5FB522-A79D-4D58-BF90-735B85804E32");

	public static Guid ThePointHubSpotlightChannels => new Guid("91B38B1A-80CD-402E-ABCA-B892EE25570E");

	public static Guid ThePointHubSpotlightVideos => new Guid("BD7D09D6-70EF-4CF1-B6D0-250A5E4A3F71");

	internal static Guid ProductCatalogSource => new Guid("75772BBF-0C25-4710-B52C-7B78344AD136");

	internal static Guid ChannelPriority => new Guid("F0D93C70-7D82-44C1-8F9C-B51312D30319");

	internal static Guid ChannelName => new Guid("6E04D512-7A71-42EB-8F7E-F3FD88EB7A1D");

	internal static Guid ChannelAlias => new Guid("B5A4E101-ED09-42BB-B6AD-F1AC2D31A8B8");

	internal static Guid ChannelDescription => new Guid("5E05A24C-35A3-4AB6-B68F-41A85D1892F9");

	internal static Guid UserAgentSubstrings => new Guid("BC23A71F-2D3A-4B37-91E9-05FFBBF4BB77");

	internal static Guid ChannelIsActive => new Guid("0C7CD3AA-A457-41B3-A76C-4AC09841A330");

	internal static Guid BrowserTitle => new Guid("FF92F929-D18B-46D4-9879-521378C689EF");

	internal static Guid MetaDescription => new Guid("D83897E5-2430-4DF7-8E5A-9BC06C664992");

	internal static Guid RobotsNoIndex => new Guid("325C00DD-FD91-468B-81CF-5BB9951ABBA1");

	internal static Guid SeoKeywords => new Guid("45AE2169-585C-440B-AA4C-1D5E981FBBE5");

	internal static Guid SBWPageContent1 => new Guid("F7A6DC89-BD88-4878-9976-8A44541DE64B");

	internal static Guid SBWPageContent2 => new Guid("36FB7B32-5BAC-45C1-B925-15B6F4C4ACE9");

	internal static Guid SBWPageContent3 => new Guid("6BC453F1-81C8-468F-9908-290C514F60A6");

	internal static Guid DesignGalleryDisplayOrder => new Guid("2CC33755-5880-44C7-925C-FD41FD76CEFB");

	internal static Guid SBWPackageGuid => new Guid("33E33ECA-7712-4F3D-AB83-6848789FC9B6");

	internal static Guid SBWPackageName => new Guid("08F98A16-CC83-4967-B15F-9C2BCDA87913");

	internal static Guid SBWPackageVersion => new Guid("FAD16CDA-CC0A-46F5-9B0E-463D8DEC3B8F");

	internal static Guid SBWIncludeInPackage => new Guid("533DB7BA-6C37-44D9-9CA5-8729D44F4D74");

	internal static Guid SBWSiteElementDisplayName => new Guid("416E12DA-3DD5-437F-B4D6-2CFDBA73C201");

	internal static Guid SBWSiteElementContents => new Guid("54A7DC93-0C39-4353-AE83-4100E5EC124B");

	internal static Guid VariationsItemGroupId => new Guid("0B249D0C-2E9C-4c5f-A3C4-4ABD6E3FD346");

	public static Guid PointPublishingStoryPageContent => new Guid("D6F4979A-C734-4045-A64C-9918D025E40E");

	private FieldId()
	{
	}
}
