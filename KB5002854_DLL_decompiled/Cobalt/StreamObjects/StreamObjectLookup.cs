using System;
using Cobalt.StreamObjects.AbortStreamUpdateRequest;
using Cobalt.StreamObjects.AllocateExtendedGuidRangeRequest;
using Cobalt.StreamObjects.BinaryProtocol;
using Cobalt.StreamObjects.BinaryProtocol.UserAgentSerialization;
using Cobalt.StreamObjects.BinarySerialization.BinaryErrorSerializer;
using Cobalt.StreamObjects.BinarySerialization.BinaryKnowledgeSerializer;
using Cobalt.StreamObjects.BinarySerialization.BinaryLegacyFilterSerialization;
using Cobalt.StreamObjects.BinarySerialization.CollabVectorClockSerialization;
using Cobalt.StreamObjects.BinarySerialization.DataElementCollectionSerialization;
using Cobalt.StreamObjects.BinarySerialization.DataElementSerialization;
using Cobalt.StreamObjects.CommitStreamUpdateRequest;
using Cobalt.StreamObjects.ConfigurationRequest;
using Cobalt.StreamObjects.CreateStreamUpdateSessionRequest;
using Cobalt.StreamObjects.EnumerateStreamsRequest;
using Cobalt.StreamObjects.GenericFdaGraph.IntermediateNode;
using Cobalt.StreamObjects.GetCollabVectorClockRequest;
using Cobalt.StreamObjects.GetPriorPerformanceTraceRequest;
using Cobalt.StreamObjects.GetStreamDataRequest;
using Cobalt.StreamObjects.GetStreamDiffGramRequest;
using Cobalt.StreamObjects.GetStreamInfoRequest;
using Cobalt.StreamObjects.GetStreamManifestRequest;
using Cobalt.StreamObjects.GetStreamUpdateStatusRequest;
using Cobalt.StreamObjects.PackagingFda.Package;
using Cobalt.StreamObjects.Property;
using Cobalt.StreamObjects.PutChangesRequest;
using Cobalt.StreamObjects.PutDiagnosticStorageDumpRequest;
using Cobalt.StreamObjects.QueryChangesRequest;
using Cobalt.StreamObjects.QueryDiagnosticInfoRequest;
using Cobalt.StreamObjects.QueryDiagnosticStorageDumpRequest;
using Cobalt.StreamObjects.QueryExpectedAccessRequest;
using Cobalt.StreamObjects.QueryTotalDataElementSizeRequest;
using Cobalt.StreamObjects.RemoveStreamsRequest;
using Cobalt.StreamObjects.SetMultipleStreamsDataRequest;
using Cobalt.StreamObjects.SetStreamDataRequest;
using Cobalt.StreamObjects.StreamFragmentUpdateRequest;

namespace Cobalt.StreamObjects;

public static class StreamObjectLookup
{
	public static Type LookupStreamObjectType(uint typeId)
	{
		return typeId switch
		{
			93u => typeof(UserAgentSO), 
			85u => typeof(UserAgentGuidSO), 
			79u => typeof(UserAgentBuildNumberSO), 
			139u => typeof(UserAgentClientAndPlatformSO), 
			64u => typeof(TopLevelRequestSO), 
			98u => typeof(TopLevelResponseSO), 
			66u => typeof(SubRequestSO), 
			131u => typeof(PartitionIdSO), 
			132u => typeof(ExtendedGuidRangeReservationUsageSO), 
			130u => typeof(TransferredExtendedGuidRangeSO), 
			141u => typeof(CellRequestBatchOptionsSO), 
			65u => typeof(SubResponseSO), 
			126u => typeof(ResponseDataElementMappingsSO), 
			127u => typeof(ResponseDataElementMappingEntrySO), 
			136u => typeof(HashingRequestSO), 
			142u => typeof(FileHashSO), 
			162u => typeof(CollabVectorClockSO), 
			163u => typeof(ClockDataSO), 
			1u => typeof(DataElementSO), 
			6u => typeof(DataElementHashSO), 
			17u => typeof(RootStorageManifestMappingSO), 
			14u => typeof(CellMappingSO), 
			13u => typeof(RevisionMappingSO), 
			12u => typeof(StorageManifestSchemaSO), 
			7u => typeof(StorageManifestRootCellSO), 
			11u => typeof(CellManifestCurrentRevisionSO), 
			26u => typeof(RevisionManifestIdsSO), 
			10u => typeof(RevisionManifestRootObjectSO), 
			25u => typeof(RevisionManifestObjectGroupSO), 
			29u => typeof(ObjectGroupDeclarationsSO), 
			30u => typeof(ObjectGroupDataSO), 
			24u => typeof(ObjectGroupObjectDeclareSO), 
			5u => typeof(ObjectGroupObjectOdbDeclareSO), 
			22u => typeof(ObjectGroupObjectDataSO), 
			3u => typeof(ObjectGroupObjectExcludedDataSO), 
			28u => typeof(ObjectGroupObjectOdbDataSO), 
			120u => typeof(ObjectGroupObjectMetaDataSO), 
			121u => typeof(ObjectGroupMetadataSO), 
			2u => typeof(ObjectDataBlobSO), 
			125u => typeof(ObjectDataBlobExcludedSO), 
			106u => typeof(DataElementFragmentSO), 
			21u => typeof(DataElementCollectionSO), 
			71u => typeof(QueryChangesFilterSO), 
			104u => typeof(QueryChangesFilterFlagsSO), 
			87u => typeof(FilterArgDataElementTypeSO), 
			92u => typeof(FilterArgCellIdSO), 
			84u => typeof(FilterArgDataElementIdsSO), 
			143u => typeof(FilterArgIndexEntryKeyTypeSO), 
			96u => typeof(FilterArgIndexHierarchySO), 
			80u => typeof(FilterArgCustomFilterSO), 
			77u => typeof(ErrorSO), 
			102u => typeof(CellErrorSO), 
			75u => typeof(CsiErrorSO), 
			73u => typeof(Win32ErrorSO), 
			82u => typeof(HResultErrorSO), 
			100u => typeof(ErrorSupplementalFilenameSO), 
			78u => typeof(ErrorSupplementalMessageSO), 
			16u => typeof(KnowledgeSO), 
			68u => typeof(ContainedKnowledgeSO), 
			20u => typeof(SerialNumberKnowledgeSO), 
			23u => typeof(SerialNumberKnowledgeEntrySO), 
			15u => typeof(SerialNumberKnowledgeRangeEntrySO), 
			41u => typeof(WaterlineKnowledgeSO), 
			4u => typeof(WaterlineKnowledgeEntrySO), 
			107u => typeof(FragmentKnowledgeSO), 
			108u => typeof(FragmentKnowledgeEntrySO), 
			45u => typeof(OpaqueKnowledgeSO), 
			46u => typeof(OpaqueKnowledgeEntrySO), 
			140u => typeof(VersionTokenKnowledgeSO), 
			122u => typeof(PackagingSO), 
			81u => typeof(QueryChangesRequestSO), 
			89u => typeof(QueryChangesDataConstraintsSO), 
			91u => typeof(QueryChangesRequestDeprecatedArgsSO), 
			48u => typeof(QueryChangesRequestVersioningSO), 
			95u => typeof(QueryChangesResponseSO), 
			101u => typeof(QueryDataElementsRequestSO), 
			90u => typeof(PutChangesRequestSO), 
			134u => typeof(PutChangesRequestAdditionalFlagsSO), 
			133u => typeof(PutChangesLockIdSO), 
			135u => typeof(PutChangesResponseSO), 
			69u => typeof(PutChangesResponseSerialNumberReassignAllSO), 
			83u => typeof(PutChangesResponseSerialNumberReassignSO), 
			138u => typeof(DiagnosticRequestOptionInputSO), 
			137u => typeof(DiagnosticRequestOptionOutputSO), 
			67u => typeof(QueryExpectedAccessOnReadResponseSO), 
			70u => typeof(QueryExpectedAccessOnWriteResponseSO), 
			164u => typeof(QueryExpectedAccessOnReviewWriteResponseSO), 
			124u => typeof(QueryTotalDataElementSizeResponseSO), 
			128u => typeof(AllocateExtendedGuidRangeRequestSO), 
			129u => typeof(AllocateExtendedGuidRangeResponseSO), 
			49u => typeof(GetStreamDataRequestSO), 
			50u => typeof(GetStreamDataResponseSO), 
			146u => typeof(GetStreamManifestRequestSO), 
			147u => typeof(GetStreamManifestResponseSO), 
			148u => typeof(GetStreamDiffGramRequestSO), 
			149u => typeof(GetStreamDiffGramResponseSO), 
			59u => typeof(SetStreamDataRequestSO), 
			60u => typeof(SetStreamDataResponseSO), 
			150u => typeof(SetMultipleStreamsDataRequestSO), 
			151u => typeof(StreamPathDataSO), 
			152u => typeof(SetMultipleStreamsDataResponseSO), 
			144u => typeof(EnumerateStreamsRequestSO), 
			145u => typeof(EnumerateStreamsResponseSO), 
			153u => typeof(GetStreamInfoRequestSO), 
			154u => typeof(GetStreamInfoResponseSO), 
			155u => typeof(StreamInfoSO), 
			156u => typeof(RemoveStreamsRequestSO), 
			157u => typeof(RemoveStreamsResponseSO), 
			57u => typeof(CreateStreamUpdateSessionRequestSO), 
			58u => typeof(CreateStreamUpdateSessionResponseSO), 
			51u => typeof(StreamFragmentUpdateRequestSO), 
			52u => typeof(StreamFragmentUpdateResponseSO), 
			53u => typeof(CommitStreamUpdateRequestSO), 
			54u => typeof(CommitStreamUpdateResponseSO), 
			55u => typeof(AbortStreamUpdateRequestSO), 
			56u => typeof(AbortStreamUpdateResponseSO), 
			61u => typeof(GetStreamUpdateStatusRequestSO), 
			62u => typeof(GetStreamUpdateStatusResponseSO), 
			114u => typeof(QueryDiagnosticStorageDumpRequestSO), 
			115u => typeof(QueryDiagnosticStorageDumpResponseSO), 
			116u => typeof(PutDiagnosticStorageDumpRequestSO), 
			117u => typeof(QueryDiagnosticStorageInfoRequestSO), 
			118u => typeof(QueryDiagnosticStorageInfoResponseSO), 
			158u => typeof(GetPriorPerformanceTraceRequestSO), 
			159u => typeof(GetPriorPerformanceTraceResponseSO), 
			160u => typeof(GetCollabVectorClockRequestSO), 
			161u => typeof(GetCollabVectorClockResponseSO), 
			123u => typeof(ConfigurationRequestFlagsSO), 
			165u => typeof(ContentPropertySO), 
			166u => typeof(PropertyValueSO), 
			167u => typeof(UInt64PropertyValueSO), 
			168u => typeof(Int64PropertyValueSO), 
			169u => typeof(StringPropertyValueSO), 
			170u => typeof(BinaryPropertyValueSO), 
			171u => typeof(BoolPropertyValueSO), 
			172u => typeof(DateTimePropertyValueSO), 
			173u => typeof(GuidPropertyValueSO), 
			174u => typeof(ExtendedGuidPropertyValueSO), 
			31u => typeof(StreamChunkLeafDataTypeSO), 
			32u => typeof(StreamChunkIntermediateTypeSO), 
			33u => typeof(StreamChunkSignatureSO), 
			34u => typeof(StreamChunkSizeSO), 
			47u => typeof(StreamChunkLeafDataHashSO), 
			_ => null, 
		};
	}
}
