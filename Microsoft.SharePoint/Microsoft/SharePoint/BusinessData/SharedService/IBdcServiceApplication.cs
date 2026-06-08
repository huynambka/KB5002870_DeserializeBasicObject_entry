using System;
using System.Collections.Generic;
using System.ServiceModel;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003755 RID: 14165
	[ServiceContract(Namespace = "http://www.microsoft.com/Office/2009/BusinessDataCatalog", Name = "BusinessDataCatalogSharedService")]
	internal interface IBdcServiceApplication
	{
		// Token: 0x06020C6F RID: 134255
		[OperationContract]
		Guid GetServiceApplicationId();

		// Token: 0x06020C70 RID: 134256
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(AccessDeniedException))]
		[FaultContract(typeof(BdcExceptionState))]
		[OperationContract]
		[FaultContract(typeof(InvalidOperationException))]
		Guid[] GetAllPartitionIds();

		// Token: 0x06020C71 RID: 134257
		[FaultContract(typeof(PackageFormatExceptionState))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(AccessDeniedException))]
		[FaultContract(typeof(ArgumentException))]
		[OperationContract(Name = "ReadSlicedXml")]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		void ReadSlicedXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct parentStruct, ref MetadataObjectStruct readStruct, int callerCultureLcid);

		// Token: 0x06020C72 RID: 134258
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(AccessDeniedException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(PackageFormatExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[OperationContract(Name = "WriteSlicedXml")]
		string WriteSlicedXml(MetadataObjectStruct metadataObjectStruct, PackageContents packageContents);

		// Token: 0x06020C73 RID: 134259
		[FaultContract(typeof(InvalidOperationException))]
		[OperationContract]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		bool HaveRights(MetadataObjectStruct metadataObjectStruct, BdcRights rights, bool fallBack, string settingId);

		// Token: 0x06020C74 RID: 134260
		[FaultContract(typeof(MetadataExceptionState))]
		[OperationContract(Name = "GetAllLocalizedNamesForMetadataObjectStruct")]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		LocalizedNameStruct[] GetAllLocalizedNames(MetadataObjectStruct metadataObjectStruct, string settingId, bool merged);

		// Token: 0x06020C75 RID: 134261
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[OperationContract]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		LocalizedNameStruct[] GetAllLocalizedNames(uint metadataObjectId, Guid partitionId, string settingId, bool merged);

		// Token: 0x06020C76 RID: 134262
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract(Name = "GetAllPropertiesForMetadataObjectStruct")]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		PropertyStruct[] GetAllProperties(MetadataObjectStruct metadataObjectStruct, string settingId, bool merged);

		// Token: 0x06020C77 RID: 134263
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[OperationContract]
		[FaultContract(typeof(ArgumentNullException))]
		PropertyStruct[] GetAllProperties(uint metadataObjectId, Guid partitionId, string settingId, bool merged);

		// Token: 0x06020C78 RID: 134264
		[OperationContract]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		void SaveLocalizedName(MetadataObjectStruct metadataObjectStruct, uint lcid, string name, string settingId);

		// Token: 0x06020C79 RID: 134265
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(ArgumentException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		void ClearLocalizedNames(MetadataObjectStruct metadataObjectStruct, string settingId);

		// Token: 0x06020C7A RID: 134266
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[OperationContract]
		void RemoveLocalizedName(MetadataObjectStruct metadataObjectStruct, uint lcid, string settingId);

		// Token: 0x06020C7B RID: 134267
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[OperationContract]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		void SaveProperty(MetadataObjectStruct metadataObjectStruct, PropertyStruct propertyStruct);

		// Token: 0x06020C7C RID: 134268
		[OperationContract]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(ArgumentNullException))]
		void ClearProperties(MetadataObjectStruct metadataObjectStruct, string settingId);

		// Token: 0x06020C7D RID: 134269
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(ArgumentNullException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(ArgumentException))]
		void RemoveProperty(MetadataObjectStruct metadataObjectStruct, string name, string settingId);

		// Token: 0x06020C7E RID: 134270
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[OperationContract]
		AccessControlEntryStruct[] GetAccessControlEntries(MetadataObjectStruct metadataObjectStruct, string settingId, bool fallback);

		// Token: 0x06020C7F RID: 134271
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(ArgumentNullException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		void SetAccessControlEntries(MetadataObjectStruct metadataObjectStruct, AccessControlEntryStruct[] accessControlEntries, string settingId);

		// Token: 0x06020C80 RID: 134272
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(ArgumentException))]
		[OperationContract(Name = "MetadataObjectCreate")]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(BdcExceptionState))]
		MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct parentStruct);

		// Token: 0x06020C81 RID: 134273
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(MetadataExceptionState))]
		[OperationContract]
		[FaultContract(typeof(ArgumentNullException))]
		MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct);

		// Token: 0x06020C82 RID: 134274
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		void Delete(MetadataObjectStruct metadataObjectStruct);

		// Token: 0x06020C83 RID: 134275
		[FaultContract(typeof(BdcExceptionState))]
		[OperationContract(Name = "MetadataObjectMergeXml")]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(PackageFormatExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		void MergeXml(string xml, out string[] errors, PackageContents packgeContents, MetadataObjectStruct parentStruct, ref MetadataObjectStruct mergedStruct, string settingId, int callerCultureLcid);

		// Token: 0x06020C84 RID: 134276
		[FaultContract(typeof(PackageFormatExceptionState))]
		[OperationContract(Name = "MetadataObjectReadXml")]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		void ReadXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct parentStruct, ref MetadataObjectStruct readStruct, int callerCultureLcid);

		// Token: 0x06020C85 RID: 134277
		[OperationContract(Name = "MetadataObjectWriteXml")]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(PackageFormatExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		string WriteXml(MetadataObjectStruct metadataObjectStruct, PackageContents packageContents, string settingId);

		// Token: 0x06020C86 RID: 134278
		[FaultContract(typeof(MetadataExceptionState))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		void CopyAclAcrossChildren(MetadataObjectStruct metadataObjectStruct);

		// Token: 0x06020C87 RID: 134279
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		void CopyAclAcrossChildrenForSetting(MetadataObjectStruct metadataObjectStruct, string settingId);

		// Token: 0x06020C88 RID: 134280
		[OperationContract]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		void CopyAclToSetting(MetadataObjectStruct metadataObjectStruct, string settingId);

		// Token: 0x06020C89 RID: 134281
		[FaultContract(typeof(AccessDeniedException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(PackageFormatExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		CacheInvalidationRecordStruct[] GetCacheInvalidationRecordsSince(DateTime dateTime);

		// Token: 0x06020C8A RID: 134282
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(PackageFormatExceptionState))]
		[FaultContract(typeof(BdcExceptionState))]
		ModelStruct ImportPackage(string xml, out string[] errors, PackageContents packageContents, AdministrationMetadataCatalogStruct adminStruct, string settingId, int callerCultureLcid, bool updateModel);

		// Token: 0x06020C8B RID: 134283
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(ArgumentNullException))]
		[OperationContract(Name = "ImportPackageWithProgress")]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(PackageFormatExceptionState))]
		[FaultContract(typeof(BdcExceptionState))]
		ModelStruct ImportPackage(string xml, out string[] errors, PackageContents packageContents, AdministrationMetadataCatalogStruct adminStruct, string settingId, int callerCultureLcid, bool updateModel, Guid jobId);

		// Token: 0x06020C8C RID: 134284
		[OperationContract]
		double GetImportProgress(Guid jobId, Guid partitionId);

		// Token: 0x06020C8D RID: 134285
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(PackageFormatExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[OperationContract]
		[FaultContract(typeof(MetadataExceptionState))]
		string ExportPackage(ModelStruct modelStruct, PackageContents packageContents, string settingId);

		// Token: 0x06020C8E RID: 134286
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		ModelStruct GetModelById(uint modelId, bool performErrorCheck, Guid partitionId);

		// Token: 0x06020C8F RID: 134287
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[OperationContract]
		ModelStruct[] GetModelsByName(string wildcardedName, int callerCultureLcid, Guid partitionId);

		// Token: 0x06020C90 RID: 134288
		[FaultContract(typeof(MetadataExceptionState))]
		[OperationContract]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		ModelStruct GetModelByName(string name, Guid partitionId);

		// Token: 0x06020C91 RID: 134289
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[OperationContract]
		ModelStruct[] GetModelsByEntityId(uint entityId, Guid partitionId);

		// Token: 0x06020C92 RID: 134290
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[OperationContract]
		[FaultContract(typeof(ArgumentNullException))]
		void AddEntityToModel(ModelStruct modelStruct, EntityStruct entityStruct);

		// Token: 0x06020C93 RID: 134291
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		void RemoveEntityFromModel(ModelStruct modelStruct, EntityStruct entityStruct);

		// Token: 0x06020C94 RID: 134292
		[FaultContract(typeof(MetadataExceptionState))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		void DeleteNoCascade(MetadataObjectStruct metadataObjectStruct);

		// Token: 0x06020C95 RID: 134293
		[FaultContract(typeof(MetadataExceptionState))]
		[OperationContract(Name = "ModelReadXml")]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(PackageFormatExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		ModelStruct ReadXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct applicationRegistryStruct, int callerCultureLcid, bool updateModel);

		// Token: 0x06020C96 RID: 134294
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		byte[] GetLobSystemProxyAssemblyBytesByLobSystemId(LobSystemStruct lobSystemStruct);

		// Token: 0x06020C97 RID: 134295
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		List<byte[]> GetLobSystemAllAssembliesBytes(LobSystemStruct lobSystemStruct);

		// Token: 0x06020C98 RID: 134296
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		ProxyGenerationResult GetLobSystemDataByLobSystem(LobSystemStruct lobSystemStruct);

		// Token: 0x06020C99 RID: 134297
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		void SetLobSystemDataByLobSystemId(uint lobSystemId, ProxyGenerationResult proxyGenerationResult, Guid partitionId);

		// Token: 0x06020C9A RID: 134298
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		LobSystemStruct[] GetLobSystemsReferencedByEntitiesAssociatedWithModel(uint modelId, LobSystemConstants.LobSystemsInModelQuery queryMode, Guid partitionId);

		// Token: 0x06020C9B RID: 134299
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		LobSystemStruct GetLobSystemByName(string name, Guid partitionId);

		// Token: 0x06020C9C RID: 134300
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		LobSystemStruct[] GetLobSystemsLikeName(string searchLikeName, int callerCultureLcid, Guid partitionId);

		// Token: 0x06020C9D RID: 134301
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		LobSystemStruct GetLobSystemById(uint lobSystemId, bool performErrorCheck, Guid partitionId);

		// Token: 0x06020C9E RID: 134302
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		int GetEntityCount(uint lobSystemId, Guid partitionId);

		// Token: 0x06020C9F RID: 134303
		[FaultContract(typeof(InvalidOperationException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		string GetSystemUtilityTypeNameForLobSystem(LobSystemStruct lobSystemStruct);

		// Token: 0x06020CA0 RID: 134304
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		void GenerateProxyAssemblyForLobSystem(LobSystemStruct lobSystemStruct);

		// Token: 0x06020CA1 RID: 134305
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		void DeleteProxyAssemblyForLobSystem(LobSystemStruct lobSystemStruct);

		// Token: 0x06020CA2 RID: 134306
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		LobSystemInstanceStruct[] GetLobSystemInstancesForLobSystem(uint lobSystemId, Guid partitionId);

		// Token: 0x06020CA3 RID: 134307
		[OperationContract]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		LobSystemInstanceStruct GetLobSystemInstanceById(uint lobSystemInstanceId, bool performErrorCheck, Guid partitionId);

		// Token: 0x06020CA4 RID: 134308
		[OperationContract]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentNullException))]
		DataClassStruct[] GetDataClassesForSystem(uint lobSystemId, bool activeOnly, Guid partitionId);

		// Token: 0x06020CA5 RID: 134309
		[OperationContract]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		DataClassStruct GetDataClassById(uint dataClassId, bool performErrorCheck, Guid partitionId);

		// Token: 0x06020CA6 RID: 134310
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		EntityStruct[] GetEntitiesReferencedByModelId(uint metadataObjectId, EntityConstants.EntitiesInModelQuery mode, bool activeOnly, Guid partitionId);

		// Token: 0x06020CA7 RID: 134311
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[OperationContract]
		EntityStruct[] GetEntitiesLikeNameAndNamespace(string wildcardedNamespace, string wildcardedName, int callerCultureLcid, bool activeOnly, Guid partitionId);

		// Token: 0x06020CA8 RID: 134312
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(ArgumentNullException))]
		[OperationContract]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		EntityStruct GetEntityWithNameAndNamespace(string @namespace, string name, Guid partitionId);

		// Token: 0x06020CA9 RID: 134313
		[OperationContract]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		EntityStruct GetEntityWithNameAndNamespaceAndVersion(string @namespace, string name, Version version, Guid partitionId);

		// Token: 0x06020CAA RID: 134314
		[FaultContract(typeof(MetadataExceptionState))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		EntityStruct[] GetEntitiesForSystem(uint lobSystemId, bool activeOnly, Guid partitionId);

		// Token: 0x06020CAB RID: 134315
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[OperationContract]
		EntityStruct[] GetEntitiesForAssociationAndRole(uint associationId, byte role, bool activeOnly, Guid partitionId);

		// Token: 0x06020CAC RID: 134316
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[OperationContract]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		void SetDefaultActionForEntity(EntityStruct entityStruct, string actionName, Guid partitionId);

		// Token: 0x06020CAD RID: 134317
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		void GetEntityNameAndNamespacesForAssociationAndRole(uint associationId, byte role, out string[] namespaces, out string[] names, Guid partitionId);

		// Token: 0x06020CAE RID: 134318
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		EntityStruct GetEntityById(uint entityId, bool performErrorCheck, Guid partitionId);

		// Token: 0x06020CAF RID: 134319
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract(Name = "EntityCreate")]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(PackageFormatExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(BdcExceptionState))]
		EntityStruct Create(EntityStruct rawValues, LobSystemStruct lobSystemStruct, ModelStruct modelStruct);

		// Token: 0x06020CB0 RID: 134320
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(PackageFormatExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[OperationContract]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		EntityStruct Activate(EntityStruct entityStruct);

		// Token: 0x06020CB1 RID: 134321
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(PackageFormatExceptionState))]
		[FaultContract(typeof(ArgumentNullException))]
		EntityStruct Deactivate(EntityStruct entityStruct);

		// Token: 0x06020CB2 RID: 134322
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(PackageFormatExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		ActivationErrorRecordStruct[] BulkSwitchActiveOrValidate(ref EntityStruct[] entityStructs, bool validate, ModelStruct modelStruct);

		// Token: 0x06020CB3 RID: 134323
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		ActionStruct GetActionById(uint actionId, bool performErrorCheck, Guid partitionId);

		// Token: 0x06020CB4 RID: 134324
		[FaultContract(typeof(InvalidOperationException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		ActionStruct[] GetActionsForEntity(uint entityId, Guid partitionId);

		// Token: 0x06020CB5 RID: 134325
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		ActionParameterStruct GetActionParameterById(uint actionParameterId, bool performErrorCheck, Guid partitionId);

		// Token: 0x06020CB6 RID: 134326
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		ActionParameterStruct[] GetActionParametersForAction(uint actionId, Guid partitionId);

		// Token: 0x06020CB7 RID: 134327
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		IdentifierStruct GetIdentifierById(uint identifierId, bool performErrorCheck, Guid partitionId);

		// Token: 0x06020CB8 RID: 134328
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		IdentifierStruct[] GetIdentifiersForEntity(uint entityId, Guid partitionId);

		// Token: 0x06020CB9 RID: 134329
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		MethodStruct GetMethodById(uint methodId, bool performErrorCheck, Guid partitionId);

		// Token: 0x06020CBA RID: 134330
		[FaultContract(typeof(InvalidOperationException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		MethodStruct[] GetMethodsForDataClass(uint dataClassId, Guid partitionId);

		// Token: 0x06020CBB RID: 134331
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		bool IsMethodInstantiated(uint methodId, Guid partitionId);

		// Token: 0x06020CBC RID: 134332
		[FaultContract(typeof(BdcExceptionState))]
		[OperationContract]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		FilterDescriptorStruct GetFilterDescriptorById(uint filterDescriptorId, bool performErrorCheck, Guid partitionId);

		// Token: 0x06020CBD RID: 134333
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		FilterDescriptorStruct[] GetFilterDescriptorsForMethod(uint methodId, Guid partitionId);

		// Token: 0x06020CBE RID: 134334
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[OperationContract]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		MethodInstanceStruct GetMethodInstanceById(uint methodInstanceId, bool performErrorCheck, Guid partitionId);

		// Token: 0x06020CBF RID: 134335
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[OperationContract]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		MethodInstanceStruct[] GetMethodInstancesForDataClass(uint dataClassId, Guid partitionId);

		// Token: 0x06020CC0 RID: 134336
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		MethodInstanceStruct[] GetMethodInstancesForMethod(uint methodId, Guid partitionId);

		// Token: 0x06020CC1 RID: 134337
		[FaultContract(typeof(BdcExceptionState))]
		[OperationContract]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		bool CheckPathInMethodInstances(uint dataClassId, string dottedPath, MethodInstanceType type, Guid partitionId, out uint methodInstanceId);

		// Token: 0x06020CC2 RID: 134338
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[OperationContract]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		ParameterStruct GetParameterById(uint parameterId, bool performErrorCheck, Guid partitionId);

		// Token: 0x06020CC3 RID: 134339
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		ParameterStruct[] GetParametersForMethod(uint methodId, Guid partitionId);

		// Token: 0x06020CC4 RID: 134340
		[OperationContract]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		bool IsParameterReferencedByMethodInstance(uint parameterId, Guid partitionId);

		// Token: 0x06020CC5 RID: 134341
		[FaultContract(typeof(InvalidOperationException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		string GetTypeReflectorTypeNameForParameter(ParameterStruct parameterStruct);

		// Token: 0x06020CC6 RID: 134342
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		TypeDescriptorStruct[] GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor(TypeDescriptorStruct typeDescriptorStruct);

		// Token: 0x06020CC7 RID: 134343
		[FaultContract(typeof(InvalidOperationException))]
		[OperationContract]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(MetadataExceptionState))]
		TypeDescriptorStruct[] GetFieldTypeDescriptorsByMethodInstance(string methodInstanceName, EntityStruct entityStruct);

		// Token: 0x06020CC8 RID: 134344
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[OperationContract]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		TypeDescriptorStruct GetTypeDescriptorById(uint typeDescriptorId, bool performErrorCheck, Guid partitionId);

		// Token: 0x06020CC9 RID: 134345
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		TypeDescriptorStruct GetRootTypeDescriptorForParameter(uint parameterId, Guid partitionId);

		// Token: 0x06020CCA RID: 134346
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		TypeDescriptorStruct[] GetTypeDescriptorsByNameAndLevelForParameter(string name, uint parameterId, int level, Guid partitionId);

		// Token: 0x06020CCB RID: 134347
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		TypeDescriptorStruct[] GetChildTypeDescriptorsForTypeDescriptor(uint parentTypeDescriptorId, Guid partitionId);

		// Token: 0x06020CCC RID: 134348
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		TypeDescriptorStruct[] GetTypeDescriptorsForFilterDescriptor(uint filterDescriptorId, Guid partitionId);

		// Token: 0x06020CCD RID: 134349
		[FaultContract(typeof(BdcExceptionState))]
		[OperationContract]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(InvalidOperationException))]
		DefaultValueStruct[] GetDefaultValuesForTypeDescriptor(uint typeDescriptorId, Guid partitionId);

		// Token: 0x06020CCE RID: 134350
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		void SetDefaultValuesForTypeDescriptor(DefaultValueStruct defaultValueStruct, Guid partitionId);

		// Token: 0x06020CCF RID: 134351
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		void DeleteDefaultValueForTypeDescriptor(uint typeDescriptorId, uint methodInstanceId, Guid partitionId);

		// Token: 0x06020CD0 RID: 134352
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		uint GetLevelForTypeDescriptor(TypeDescriptorStruct typeDescriptorStruct);

		// Token: 0x06020CD1 RID: 134353
		[FaultContract(typeof(MetadataExceptionState))]
		[OperationContract(Name = "TypeDescriptorCreate")]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		TypeDescriptorStruct Create(TypeDescriptorStruct rawValues, TypeDescriptorStruct parentTypeDescriptorStruct, ParameterStruct parameterStruct);

		// Token: 0x06020CD2 RID: 134354
		[OperationContract(Name = "TypeDescriptorMergeXml")]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(PackageFormatExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		TypeDescriptorStruct MergeXml(string xml, out string[] errors, PackageContents packgeContents, ParameterStruct parameterStruct, TypeDescriptorStruct parentTypeDescriptorStruct, string settingId, int callerCultureLcid);

		// Token: 0x06020CD3 RID: 134355
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(ArgumentNullException))]
		[OperationContract(Name = "TypeDescriptorReadXml")]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(PackageFormatExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		TypeDescriptorStruct ReadXml(string xml, out string[] errors, PackageContents packageContents, ParameterStruct parameterStruct, TypeDescriptorStruct parentTypeDescriptorStruct, int callerCultureLcid);

		// Token: 0x06020CD4 RID: 134356
		[OperationContract]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		AssociationStruct GetAssociationById(uint associationId, bool performErrorCheck, Guid partitionId);

		// Token: 0x06020CD5 RID: 134357
		[OperationContract]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		AssociationStruct[] GetAssociationsForEntityAndRole(uint entityId, byte role, bool activeOnly, Guid partitionId);

		// Token: 0x06020CD6 RID: 134358
		[OperationContract]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		AssociationStruct[] GetAssociationsForDataClass(uint dataClassId, Guid partitionId);

		// Token: 0x06020CD7 RID: 134359
		[OperationContract]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		AssociationStruct[] GetAssociationsForMethod(uint methodId, Guid partitionId);

		// Token: 0x06020CD8 RID: 134360
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[OperationContract]
		AssociationMemberStruct[] GetAssociationMembersInRole(uint associationId, byte role, Guid partitionId);

		// Token: 0x06020CD9 RID: 134361
		[FaultContract(typeof(AccessDeniedException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		SafetyNetStruct[] GetThrottlingRules();

		// Token: 0x06020CDA RID: 134362
		[OperationContract]
		[FaultContract(typeof(AccessDeniedException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		void AddThrottlingRule(SafetyNetStruct safetyNetStruct);

		// Token: 0x06020CDB RID: 134363
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(AccessDeniedException))]
		[FaultContract(typeof(ArgumentException))]
		[OperationContract]
		void RemoveThrottlingRule(SafetyNetStruct safetyNetStruct);

		// Token: 0x06020CDC RID: 134364
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentNullException))]
		AssociationGroupStruct GetAssociationGroupById(uint associationGroupId, bool performErrorCheck, Guid partitionId);

		// Token: 0x06020CDD RID: 134365
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		AssociationGroupStruct[] GetAssociationGroupsForEntity(uint entityId, Guid partitionId);

		// Token: 0x06020CDE RID: 134366
		[FaultContract(typeof(ArgumentNullException))]
		[OperationContract]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		AssociationReferenceStruct[] GetAssociationReferencesForAssociationGroup(uint associationGroupId, Guid partitionId);

		// Token: 0x06020CDF RID: 134367
		[FaultContract(typeof(BdcExceptionState))]
		[OperationContract]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(ArgumentNullException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(MetadataExceptionState))]
		AssociationGroupStruct AddAssociationReferenceToAssociationGroup(AssociationGroupStruct associationGroupStruct, ref AssociationReferenceStruct associationReferenceStruct);

		// Token: 0x06020CE0 RID: 134368
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(ArgumentNullException))]
		[OperationContract]
		[FaultContract(typeof(BdcExceptionState))]
		[FaultContract(typeof(ArgumentException))]
		void DeleteAssociationReferenceFromAssociationGroup(AssociationReferenceStruct associationReferenceStruct, Guid partitionId);

		// Token: 0x06020CE1 RID: 134369
		[FaultContract(typeof(BdcExceptionState))]
		[OperationContract]
		[FaultContract(typeof(MetadataExceptionState))]
		[FaultContract(typeof(InvalidOperationException))]
		[FaultContract(typeof(ArgumentException))]
		[FaultContract(typeof(ArgumentOutOfRangeException))]
		[FaultContract(typeof(ArgumentNullException))]
		string GetXmlSchemaForView(MethodInstanceStruct methodInstanceStruct);
	}
}
