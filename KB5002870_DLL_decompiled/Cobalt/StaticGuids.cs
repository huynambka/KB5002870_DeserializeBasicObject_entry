using System;
using Cobalt.Base;

namespace Cobalt;

public static class StaticGuids
{
	public static readonly ExtendedGuid OneNoteEncryptionKeyRootId = new ExtendedGuid(new ArrayGuid(new Guid("4a3717f8-1c14-49e7-9526-81d942de1741"), cacheToString: true), 3u);

	public static readonly ExtendedGuid DefaultRootId = new ExtendedGuid(new ArrayGuid(new Guid("84defab9-aaa3-4a0d-a3a8-520c77ac7073"), cacheToString: true), 2u);

	public static readonly ExtendedGuid GenericFdaRootCell1 = new ExtendedGuid(new ArrayGuid(new Guid("84defab9-aaa3-4a0d-a3a8-520c77ac7073"), cacheToString: true), 1u);

	public static readonly ExtendedGuid GenericFdaRootCell2 = new ExtendedGuid(new ArrayGuid(new Guid("6f2a4665-42c8-46c7-bab4-e28fdce1e32b"), cacheToString: true), 1u);

	public static readonly ExtendedGuid PluggableFdaRootCell1 = new ExtendedGuid(new ArrayGuid(new Guid("A652A697-1FAD-4F90-870A-9D742F6D653F"), cacheToString: true), 1u);

	public static readonly ExtendedGuid PluggableFdaRootCell2 = new ExtendedGuid(new ArrayGuid(new Guid("A14040F6-5A1A-4A76-9513-A4B4A1AC8746"), cacheToString: true), 1u);

	public static readonly ExtendedGuid SingleExtendedGuidKey = new ExtendedGuid(new ArrayGuid(new Guid("5B4B94D3-4762-4F15-BCFE-BFD5AFF778BA"), cacheToString: true), 1u);

	public static readonly ArrayGuid MasterBlobSignatureGuid = new ArrayGuid(new Guid("E98A1E23-D304-4130-8C8B-1C0553032468"), cacheToString: true);

	public static readonly ArrayGuid StreamStorageMasterBlobSignatureGuid = new ArrayGuid(new Guid("52D267B9-7161-4431-B8B2-A36DE9FBA4F6"), cacheToString: true);

	public static readonly ExtendedGuid TelemetryKnowledgeExtendedGuid = new ExtendedGuid(new ArrayGuid(new Guid("d0f2b81c-4A2B-4dfe-53a7-f4c0f2aa7ec1"), cacheToString: true), 1u);

	public static readonly ExtendedGuid EditorsTableWaterlineExtendedGuid = new ExtendedGuid(new ArrayGuid(new Guid("a1042299-0d5b-4229-919d-d2857a2abee0"), cacheToString: true), 1u);

	public static readonly ExtendedGuid LineageGenerationKnowledgeXorGuid = new ExtendedGuid(new ArrayGuid(new Guid("FC59EAC5-6D85-417a-88C5-CF9B6C2FF939")), 1u);

	public static readonly ArrayGuid RevisionPinRootGuid = new ArrayGuid(new Guid("75C1EE25-966B-4321-AC51-6C13D5D959A3"));

	public static readonly ArrayGuid PluggableSchemaId = new ArrayGuid(new Guid("5748C45C-E45D-45E1-9552-A2499D92C589"));

	public static readonly ExtendedGuid OpcFdaRootCell1 = new ExtendedGuid(new ArrayGuid(new Guid("53f3f7da-330b-491d-8500-95bd56c6b3e1"), cacheToString: true), 1u);

	public static readonly ExtendedGuid OpcFdaRootCell2 = new ExtendedGuid(new ArrayGuid(new Guid("a91ce6ae-f59d-4afe-a4fa-69179e7f8b3b"), cacheToString: true), 1u);

	public static readonly ArrayGuid MultiSessionUpdateNodeSignature = new ArrayGuid(new Guid("82C9BBAF-030B-4C83-A40B-DFEF0D3C59BA"));

	public static readonly ExtendedGuid GenericKeyExtendedGuid2Component = new ExtendedGuid(new ArrayGuid(new Guid("83DB75A8-9B7C-458C-A0BC-19CB2F84AAE3"), cacheToString: true), 1u);

	public static readonly ExtendedGuid AdditionalStorageIndexId = new ExtendedGuid(new ArrayGuid(new Guid("{BE80F49F-0CA1-4CB4-AB9E-4DC95999B224}"), cacheToString: true), 1u);

	public static readonly ArrayGuid PackagingFileFormatId = new ArrayGuid(new Guid("638DE92F-A6D4-4bc1-9A36-B3FC2511A5B7"), cacheToString: true);

	public static readonly ArrayGuid PackagingFileFormatType = new ArrayGuid(new Guid("7B5C52E4-D88C-4DA7-AEB1-5378D02996D3"), cacheToString: true);

	public static readonly ArrayGuid O14CompatibleOneNoteTocHeaderGuid = new ArrayGuid(new Guid("43FF2FA1-EFD9-4C76-9EE2-10EA5722765F"), cacheToString: true);

	public static readonly ArrayGuid FakeTocFileVersionGuid = new ArrayGuid(new Guid("F9996637-F0D5-4f1e-8A6D-6CFAA28EBA2C"), cacheToString: true);
}
