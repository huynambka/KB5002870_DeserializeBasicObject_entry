using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class FeatureIds
{
	public static readonly Guid PublishingResources = new Guid("AEBC918D-B20F-4a11-A1DB-9ED84D79C87E");

	public static readonly Guid PublishingPrerequisites = new Guid("A392DA98-270B-4e85-9769-04C0FDE267AA");

	public static readonly Guid PublishingLayouts = new Guid("D3F51BE2-38A8-4e44-BA84-940D35BE1566");

	public static readonly Guid PublishingB2TRSiteFilesUpgrade = new Guid("FD3DD145-E35E-4871-9A6D-BF17F28A1C19");

	public static readonly Guid PublishingB2TRHop2SiteFilesUpgrade = new Guid("24D7018D-BF48-4813-A28D-DBF3DBA173B1");

	public static readonly Guid Publishing = new Guid("22A9EF51-737B-4ff2-9346-694633FE4416");

	public static readonly Guid ProductCatalogResources = new Guid("409D2FEB-3AFB-4642-9462-F7F426A0F3E9");

	public static readonly Guid PublishingTimerJobs = new Guid("20477D83-8BDB-414e-964B-080637F7D99B");

	public static readonly Guid ViewFormPagesLockDown = new Guid("7C637B23-06C4-472d-9A9A-7C175762C5C4");

	public static readonly Guid Navigation = new Guid("89E0306D-453B-4ec5-8D68-42067CDBF98E");

	public static readonly Guid NavigationProperties = new Guid("541F5F57-C847-4e16-B59A-B31E90E6F9EA");

	public static readonly Guid LeftNavigation = new Guid("541F5F57-C847-4e16-B59A-B31E90E6F9EA");

	public static readonly Guid SpellChecking = new Guid("612D671E-F53D-4701-96DA-C3A4EE00FDC5");

	public static readonly Guid EnhancedHtmlEditing = new Guid("81EBC0D6-8FB2-4e3f-B2F8-062640037398");

	public static readonly Guid SearchEngineOptimization = new Guid("17415B1D-5339-42F9-A10B-3FEF756B84D1");

	public static readonly Guid XmlSitemap = new Guid("77FC9E13-E99A-4BD3-9438-A3F69670ED97");

	public static readonly Guid Deployment = new Guid("CA2543E6-29A1-40C1-BBA9-BD8510A4C17B");

	public static readonly Guid TenantAdminDeploymentLinks = new Guid("99F380B4-E1AA-4db0-92A4-32B15E35B317");

	public static readonly Guid AssetLibrary = new Guid("4BCCCD62-DCAF-46dc-A7D4-E38277EF33F4");

	public static readonly Guid VideoAndRichMedia = new Guid("6E1E5426-2EBD-4871-8027-C5CA86371EAD");

	public static readonly Guid MediaWebPart = new Guid("5B79B49A-2DA6-4161-95BD-7375C1995EF9");

	public static readonly Guid HtmlDesign = new Guid("A4C654E4-A8DA-4db3-897C-A386048F7157");

	public static readonly Guid PublishingMobile = new Guid("57CC6207-AEBF-426E-9ECE-45946EA82E4A");

	public static readonly Guid OfficePublishingSite = new Guid("F6924D36-2FA8-4f0b-B16D-06B7250180FA");

	public static readonly Guid OfficePublishingWeb = new Guid("94C94CA6-B32F-4da9-A9E3-1F3D343D7ECB");

	public static readonly Guid EnhancedTheming = new Guid("068BC832-4951-11DC-8314-0800200C9A66");

	public static readonly Guid OfficeServerBaseSite = new Guid("B21B090C-C796-4b0f-AC0F-7EF1659C20AE");

	public static readonly Guid OfficeServerBaseWeb = new Guid("99FE402E-89A0-45aa-9163-85342E865DC8");

	public static readonly Guid V2VPublishedLinks = new Guid("F63B7696-9AFC-4e51-9DFD-3111015E9A60");

	public static readonly Guid Holds = new Guid("9E56487C-795A-4077-9425-54A1ECB84282");

	public static readonly Guid Routing = new Guid("7AD5272A-2694-4349-953E-EA5EF290E97C");

	public static readonly Guid RoutingResources = new Guid("0C8A9A47-22A9-4798-82F1-00E62A96006E");

	public static readonly Guid RollupPages = new Guid("DFFAAE84-60EE-413A-9600-1CF431CF0560");

	public static readonly Guid SmallBusinessWebsite = new Guid("48C33D5D-ACFF-4400-A684-351C2BEDA865");

	public static readonly Guid SmallBusinessWebsiteSecondPhase = new Guid("1F91DF10-8A7A-4F5A-A01A-6F49E625D3B6");

	public static readonly Guid PublicPublishingPortal = new Guid("6ADA39F3-7E2C-455E-96A8-1EC7CC761D02");

	public static readonly Guid MetadataNavigationAndFiltering = new Guid("7201D6A4-A5D3-49A1-8C19-19C4BAC6E668");

	public static readonly Guid SearchDrivenContent = new Guid("592CCB4A-9304-49AB-AAB1-66638198BB58");

	public static readonly Guid CrossSitePublishing = new Guid("151D22D9-95A8-4904-A0A3-22E4DB85D1E0");

	public static readonly Guid SiteServicesAddins = new Guid("B21C5A20-095F-4DE2-8935-5EFDE5110AB3");

	public static readonly Guid ContentDeploymentSource = new Guid("CD1A49B0-C067-4FDD-ADFE-69E6F5022C1A");

	public static readonly Guid SearchTaxonomyRefinementWebParts = new Guid("67AE7D04-6731-42dd-ABE1-BA2A5EAA3B48");

	public static readonly Guid SearchTaxonomyRefinementWebPartsHtml = new Guid("8C34F59F-8DFB-4a39-9A08-7497237E3DC4");

	public static readonly Guid SearchCenterFiles = new Guid("6077B605-67B9-4937-AEB6-1D41E8F5AF3B");

	public static readonly Guid EnterpriseWikiSecondPhase = new Guid("3F6680BA-94DB-4C92-A5B6-7D5C66F467A7");

	public static readonly Guid VideoPortalTemplates = new Guid("06A858C5-9F25-4891-8B7A-5AF408CFEE5A");

	public static readonly Guid PointPublishingPersonalSite = new Guid("1A337C2C-F2C0-4C81-B66A-11AE9A48BF20");

	public static readonly Guid PointPublishingTopicSite = new Guid("A4426C43-C58B-419C-A5BB-883A10D0BE7F");

	public static readonly Guid PointPublishingHub = new Guid("F8064795-884C-4AC8-B551-D87592CEEAC9");

	public static readonly Guid MUIWeb = new Guid("9EABD738-48B1-4A40-A109-AA75458ED7EA");

	public static readonly Guid SitePages = new Guid("B6917CB1-93A0-4B97-A84D-7CF49975D4EC");

	public static readonly Guid SitePageResources = new Guid("FF77AC56-88D0-4147-B865-E84F5F03FC42");

	private FeatureIds()
	{
	}
}
