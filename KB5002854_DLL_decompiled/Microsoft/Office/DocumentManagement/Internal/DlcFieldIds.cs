using System;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.Office.DocumentManagement.Internal;

internal class DlcFieldIds : DlcFeatureIds
{
	public static readonly Guid EDiscoveryActionId = new Guid("{8C141558-3E46-4A80-99C2-FFC9343D3997}");

	public static readonly Guid EDiscoveryActionType = new Guid("{9B90EDFF-80D2-4A38-87E8-14FFF7383B17}");

	public static readonly Guid EDiscoveryContainer = new Guid("{A9318FDB-F60F-43C7-9911-6857E7BCCCD9}");

	public static readonly Guid EDiscoveryDisplayId = new Guid("{CD1F5D9D-8A6E-4C54-9AC4-27A8FFA5238C}");

	public static readonly Guid EDiscoveryCustodians = new Guid("{9EACC6A1-9675-49A3-B625-14AECA1A2D32}");

	public static readonly Guid EDiscoveryErrorLog = new Guid("{3289DFA6-7DE2-483E-9550-96CAC01005BC}");

	public static readonly Guid EDiscoveryExportStructure = new Guid("{E70145C2-3C99-4F00-8C96-BDB00747F058}");

	public static readonly Guid EDiscoveryExportStatus = new Guid("{A32575AA-69BF-4C20-B1B0-4980A5B2696B}");

	public static readonly Guid EDiscoveryExternalFederationId = new Guid("{09C73DC9-848D-402D-93E9-87279A165513}");

	public static readonly Guid EDiscoveryFederationId = new Guid("{23776B71-1F77-464C-8FDC-11AAE330F0C8}");

	public static readonly Guid EDiscoveryAuthorId = new Guid("{E639C972-1391-456B-984F-D8CC27F3F379}");

	public static readonly Guid EDiscoveryStartDateId = new Guid("{6917E0A9-D12F-4842-B15B-697578FCBADF}");

	public static readonly Guid EDiscoveryEndDateId = new Guid("{C93F9BB3-79D1-4546-97D3-422185F8E65F}");

	public static readonly Guid EDiscoveryDomainFilterId = new Guid("{94D41036-023A-40AD-B2C1-573BC8000C03}");

	public static readonly Guid EDiscoverySPRefinersId = new Guid("{7363A6F5-B99E-4D71-B3F2-9B8293BDA906}");

	public static readonly Guid EDiscoveryEXRefinersId = new Guid("{49500877-3A9A-4BF9-A4A1-1D8DD4F2708A}");

	public static readonly Guid EDiscoveryHoldId = new Guid("{26A86748-E2BA-40E4-AF4A-1CB304A972AA}");

	public static readonly Guid EDiscoveryItems = new Guid("{C964B640-43D0-4BCA-AEFA-884378AAA7A0}");

	public static readonly Guid EDiscoveryName = new Guid("{FA564E0F-0C70-4AB9-B863-0177E6DDD247}");

	public static readonly Guid EDiscoveryCreatedDate = new Guid("{998B5CFF-4A35-47A7-92F3-3914AA6AA4A2}");

	public static readonly Guid EDiscoveryModifiedDate = new Guid("{28CF69C5-FA48-462A-B5CD-27B6F9D2BD5F}");

	public static readonly Guid EDiscoveryDeduplication = new Guid("{B3A0B886-5605-4B8B-B538-8450EDB8B462}");

	public static readonly Guid EDiscoveryStemming = new Guid("{32304053-5DDD-483A-9B06-7228D84D1766}");

	public static readonly Guid EDiscoveryNonSearchableItems = new Guid("{92F662D0-1FB9-46CB-A03D-338F9DD9F6C4}");

	public static readonly Guid EDiscoveryNotes = new Guid("{F66784C5-D2E7-4F43-8032-D8A406E9C977}");

	public static readonly Guid EDiscoveryPreservationFiltered = new Guid("{AB3162CA-2D9A-49A8-9E78-FEEFEE329BE4}");

	public static readonly Guid EDiscoveryPreservationStatus = new Guid("{1B42307B-43A7-4040-A581-4CDBDD11227D}");

	public static readonly Guid EDiscoveryPreserve = new Guid("{2A91EB10-B686-4175-AD05-B443FCE9BFD7}");

	public static readonly Guid EDiscoveryQuery = new Guid("{A3BDC3A8-B98B-4E68-B1B8-D3AF8C434774}");

	public static readonly Guid EDiscoveryQueryLookup = new Guid("{C80341B6-3ADD-4575-A284-FDF25FB8920B}");

	public static readonly Guid EDiscoveryRightsManagement = new Guid("{C6492C69-DC6D-4CBA-8ADB-2443CCBBD5CE}");

	public static readonly Guid EDiscoveryRawStatus = new Guid("{D42B2135-E1F6-4007-9738-3EBD21488202}");

	public static readonly Guid EDiscoverySourceManagement = new Guid("{4D36D5A9-9DE1-4F20-8EB1-862EA17CBD62}");

	public static readonly Guid EDiscoverySize = new Guid("{E3CCEF67-BC67-44D5-A8F2-85718F389E5C}");

	public static readonly Guid EDiscoverySourceId = new Guid("{07479C2F-4E3E-4431-8AE4-E9591DD769A8}");

	public static readonly Guid EDiscoverySourceLookup = new Guid("{580BD1C1-2326-4C58-AC67-DADF20FD1985}");

	public static readonly Guid EDiscoverySourceGroupLookup = new Guid("{8A298360-1138-4B5D-B360-532EEFAA9965}");

	public static readonly Guid EDiscoverySearchEverythingOptions = new Guid("{8F4B9309-0522-4470-8D28-B9D5F6456EB9}");

	public static readonly Guid EDiscoveryIsMembershipGroup = new Guid("{763C345B-5459-4216-B9CF-95365B899DD4}");

	public static readonly Guid EDiscoverySourceType = new Guid("{7A0D5A7E-E85F-47E1-9A57-86A3C409843D}");

	public static readonly Guid EDiscoveryRawSourceType = new Guid("{1AD790F6-412E-4A2A-85F8-73238DF6BA5D}");

	public static readonly Guid EDiscoveryUser = new Guid("{ED2E74CE-3312-4FD5-B516-336286B07A51}");

	public static readonly Guid EDiscoveryVersions = new Guid("{3C157C9C-0EE8-46F0-A48D-67E016BB6A61}");

	public static readonly Guid PreservationDatePreserved = new Guid("{8604127E-BCE1-4d7e-B175-4BE9E7831555}");

	public static readonly Guid PreservationOriginalMetadata = new Guid("{CD1F9B84-3D34-4820-AF84-8A46C1A6BF05}");

	public static readonly Guid PreservationOriginalListId = new Guid("{653E258D-C9AD-483B-AD21-11BCD7EA4AD1}");

	public static readonly Guid PreservationOriginalUrl = new Guid("{831C7E9F-A675-4756-B79E-F3575B0129BE}");

	public static readonly Guid PreservationVersion = new Guid("{7E858731-10CA-458a-BB20-256C57303B83}");

	public static readonly Guid EDiscoverySiteId = new Guid("{7BCE978E-4FDC-4520-A0FA-0207CDEDC1A2}");

	public static readonly Guid EDiscoveryItemHoldPeriodId = new Guid("{CD837839-DA2B-4B3A-8321-D993F165A944}");

	public static readonly Guid EDiscoveryItemHoldPeriodTypeId = new Guid("{A0F66F6E-E2CC-4D73-9D6F-026CB0BDEE67}");

	public static readonly Guid EDiscoveryItemHoldUseCreatedId = new Guid("{5D49481E-951D-4793-B682-27A26D02D849}");

	public static readonly Guid EDiscoveryWebId = new Guid("{45EE20C3-2455-45E9-AAEB-50D536F6F2BB}");

	public static readonly Guid VideoLengthInSeconds = new Guid("{DE38F937-8578-435e-8CD3-50BE3EA59253}");

	public static readonly Guid VideoFrameWidth = new Guid("{59CD571E-E2D9-485d-BB5D-E70D12F8D0B7}");

	public static readonly Guid VideoFrameHeight = new Guid("{84CD09BD-85A9-461f-86E3-4C3C1738AD6B}");

	public static readonly Guid EDiscoveryLastIndexedTime = new Guid("{19710ffa-3f22-4987-b480-5d4b34b3ff00}");

	public static readonly Guid EDiscoveryItemErrors = new Guid("{1ba12569-c197-4842-919f-7a95d6e077e4}");

	public static readonly Guid EDiscoverySharePointSiteErrors = new Guid("{4e64d81a-6994-490f-9b24-6effaf67f0fb}");

	public static readonly Guid EDiscoveryCrawlErrorPercent = new Guid("{2eba3a22-ee5a-46ee-8371-10e420b1c11f}");
}
