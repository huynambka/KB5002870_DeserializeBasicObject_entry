using System;
using System.Collections.Generic;
using System.ServiceModel;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[ServiceContract(Namespace = "http://www.microsoft.com/Office/2009/BusinessDataCatalog", Name = "BusinessDataCatalogSharedService")]
internal interface IBdcServiceApplication
{
	[OperationContract]
	Guid GetServiceApplicationId();

	[FaultContract(typeof(AccessDeniedException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	Guid[] GetAllPartitionIds();

	[FaultContract(typeof(AccessDeniedException))]
	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[FaultContract(typeof(PackageFormatExceptionState))]
	[OperationContract(Name = "ReadSlicedXml")]
	void ReadSlicedXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct parentStruct, ref MetadataObjectStruct readStruct, int callerCultureLcid);

	[FaultContract(typeof(AccessDeniedException))]
	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[FaultContract(typeof(PackageFormatExceptionState))]
	[OperationContract(Name = "WriteSlicedXml")]
	string WriteSlicedXml(MetadataObjectStruct metadataObjectStruct, PackageContents packageContents);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	bool HaveRights(MetadataObjectStruct metadataObjectStruct, BdcRights rights, bool fallBack, string settingId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract(Name = "GetAllLocalizedNamesForMetadataObjectStruct")]
	LocalizedNameStruct[] GetAllLocalizedNames(MetadataObjectStruct metadataObjectStruct, string settingId, bool merged);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	LocalizedNameStruct[] GetAllLocalizedNames(uint metadataObjectId, Guid partitionId, string settingId, bool merged);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract(Name = "GetAllPropertiesForMetadataObjectStruct")]
	PropertyStruct[] GetAllProperties(MetadataObjectStruct metadataObjectStruct, string settingId, bool merged);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	PropertyStruct[] GetAllProperties(uint metadataObjectId, Guid partitionId, string settingId, bool merged);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void SaveLocalizedName(MetadataObjectStruct metadataObjectStruct, uint lcid, string name, string settingId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void ClearLocalizedNames(MetadataObjectStruct metadataObjectStruct, string settingId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void RemoveLocalizedName(MetadataObjectStruct metadataObjectStruct, uint lcid, string settingId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void SaveProperty(MetadataObjectStruct metadataObjectStruct, PropertyStruct propertyStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void ClearProperties(MetadataObjectStruct metadataObjectStruct, string settingId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void RemoveProperty(MetadataObjectStruct metadataObjectStruct, string name, string settingId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	AccessControlEntryStruct[] GetAccessControlEntries(MetadataObjectStruct metadataObjectStruct, string settingId, bool fallback);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void SetAccessControlEntries(MetadataObjectStruct metadataObjectStruct, AccessControlEntryStruct[] accessControlEntries, string settingId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract(Name = "MetadataObjectCreate")]
	MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct parentStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void Delete(MetadataObjectStruct metadataObjectStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[FaultContract(typeof(PackageFormatExceptionState))]
	[OperationContract(Name = "MetadataObjectMergeXml")]
	void MergeXml(string xml, out string[] errors, PackageContents packgeContents, MetadataObjectStruct parentStruct, ref MetadataObjectStruct mergedStruct, string settingId, int callerCultureLcid);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[FaultContract(typeof(PackageFormatExceptionState))]
	[OperationContract(Name = "MetadataObjectReadXml")]
	void ReadXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct parentStruct, ref MetadataObjectStruct readStruct, int callerCultureLcid);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[FaultContract(typeof(PackageFormatExceptionState))]
	[OperationContract(Name = "MetadataObjectWriteXml")]
	string WriteXml(MetadataObjectStruct metadataObjectStruct, PackageContents packageContents, string settingId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void CopyAclAcrossChildren(MetadataObjectStruct metadataObjectStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void CopyAclAcrossChildrenForSetting(MetadataObjectStruct metadataObjectStruct, string settingId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void CopyAclToSetting(MetadataObjectStruct metadataObjectStruct, string settingId);

	[FaultContract(typeof(AccessDeniedException))]
	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[FaultContract(typeof(PackageFormatExceptionState))]
	[OperationContract]
	CacheInvalidationRecordStruct[] GetCacheInvalidationRecordsSince(DateTime dateTime);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[FaultContract(typeof(PackageFormatExceptionState))]
	[OperationContract]
	ModelStruct ImportPackage(string xml, out string[] errors, PackageContents packageContents, AdministrationMetadataCatalogStruct adminStruct, string settingId, int callerCultureLcid, bool updateModel);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[FaultContract(typeof(PackageFormatExceptionState))]
	[OperationContract(Name = "ImportPackageWithProgress")]
	ModelStruct ImportPackage(string xml, out string[] errors, PackageContents packageContents, AdministrationMetadataCatalogStruct adminStruct, string settingId, int callerCultureLcid, bool updateModel, Guid jobId);

	[OperationContract]
	double GetImportProgress(Guid jobId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[FaultContract(typeof(PackageFormatExceptionState))]
	[OperationContract]
	string ExportPackage(ModelStruct modelStruct, PackageContents packageContents, string settingId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	ModelStruct GetModelById(uint modelId, bool performErrorCheck, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	ModelStruct[] GetModelsByName(string wildcardedName, int callerCultureLcid, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	ModelStruct GetModelByName(string name, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	ModelStruct[] GetModelsByEntityId(uint entityId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void AddEntityToModel(ModelStruct modelStruct, EntityStruct entityStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void RemoveEntityFromModel(ModelStruct modelStruct, EntityStruct entityStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void DeleteNoCascade(MetadataObjectStruct metadataObjectStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[FaultContract(typeof(PackageFormatExceptionState))]
	[OperationContract(Name = "ModelReadXml")]
	ModelStruct ReadXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct applicationRegistryStruct, int callerCultureLcid, bool updateModel);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	byte[] GetLobSystemProxyAssemblyBytesByLobSystemId(LobSystemStruct lobSystemStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	List<byte[]> GetLobSystemAllAssembliesBytes(LobSystemStruct lobSystemStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	ProxyGenerationResult GetLobSystemDataByLobSystem(LobSystemStruct lobSystemStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void SetLobSystemDataByLobSystemId(uint lobSystemId, ProxyGenerationResult proxyGenerationResult, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	LobSystemStruct[] GetLobSystemsReferencedByEntitiesAssociatedWithModel(uint modelId, LobSystemConstants.LobSystemsInModelQuery queryMode, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	LobSystemStruct GetLobSystemByName(string name, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	LobSystemStruct[] GetLobSystemsLikeName(string searchLikeName, int callerCultureLcid, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	LobSystemStruct GetLobSystemById(uint lobSystemId, bool performErrorCheck, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	int GetEntityCount(uint lobSystemId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	string GetSystemUtilityTypeNameForLobSystem(LobSystemStruct lobSystemStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void GenerateProxyAssemblyForLobSystem(LobSystemStruct lobSystemStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void DeleteProxyAssemblyForLobSystem(LobSystemStruct lobSystemStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	LobSystemInstanceStruct[] GetLobSystemInstancesForLobSystem(uint lobSystemId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	LobSystemInstanceStruct GetLobSystemInstanceById(uint lobSystemInstanceId, bool performErrorCheck, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	DataClassStruct[] GetDataClassesForSystem(uint lobSystemId, bool activeOnly, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	DataClassStruct GetDataClassById(uint dataClassId, bool performErrorCheck, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	EntityStruct[] GetEntitiesReferencedByModelId(uint metadataObjectId, EntityConstants.EntitiesInModelQuery mode, bool activeOnly, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	EntityStruct[] GetEntitiesLikeNameAndNamespace(string wildcardedNamespace, string wildcardedName, int callerCultureLcid, bool activeOnly, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	EntityStruct GetEntityWithNameAndNamespace(string @namespace, string name, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	EntityStruct GetEntityWithNameAndNamespaceAndVersion(string @namespace, string name, Version version, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	EntityStruct[] GetEntitiesForSystem(uint lobSystemId, bool activeOnly, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	EntityStruct[] GetEntitiesForAssociationAndRole(uint associationId, byte role, bool activeOnly, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void SetDefaultActionForEntity(EntityStruct entityStruct, string actionName, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void GetEntityNameAndNamespacesForAssociationAndRole(uint associationId, byte role, out string[] namespaces, out string[] names, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	EntityStruct GetEntityById(uint entityId, bool performErrorCheck, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[FaultContract(typeof(PackageFormatExceptionState))]
	[OperationContract(Name = "EntityCreate")]
	EntityStruct Create(EntityStruct rawValues, LobSystemStruct lobSystemStruct, ModelStruct modelStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[FaultContract(typeof(PackageFormatExceptionState))]
	[OperationContract]
	EntityStruct Activate(EntityStruct entityStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[FaultContract(typeof(PackageFormatExceptionState))]
	[OperationContract]
	EntityStruct Deactivate(EntityStruct entityStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[FaultContract(typeof(PackageFormatExceptionState))]
	[OperationContract]
	ActivationErrorRecordStruct[] BulkSwitchActiveOrValidate(ref EntityStruct[] entityStructs, bool validate, ModelStruct modelStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	ActionStruct GetActionById(uint actionId, bool performErrorCheck, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	ActionStruct[] GetActionsForEntity(uint entityId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	ActionParameterStruct GetActionParameterById(uint actionParameterId, bool performErrorCheck, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	ActionParameterStruct[] GetActionParametersForAction(uint actionId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	IdentifierStruct GetIdentifierById(uint identifierId, bool performErrorCheck, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	IdentifierStruct[] GetIdentifiersForEntity(uint entityId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	MethodStruct GetMethodById(uint methodId, bool performErrorCheck, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	MethodStruct[] GetMethodsForDataClass(uint dataClassId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	bool IsMethodInstantiated(uint methodId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	FilterDescriptorStruct GetFilterDescriptorById(uint filterDescriptorId, bool performErrorCheck, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	FilterDescriptorStruct[] GetFilterDescriptorsForMethod(uint methodId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	MethodInstanceStruct GetMethodInstanceById(uint methodInstanceId, bool performErrorCheck, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	MethodInstanceStruct[] GetMethodInstancesForDataClass(uint dataClassId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	MethodInstanceStruct[] GetMethodInstancesForMethod(uint methodId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	bool CheckPathInMethodInstances(uint dataClassId, string dottedPath, MethodInstanceType type, Guid partitionId, out uint methodInstanceId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	ParameterStruct GetParameterById(uint parameterId, bool performErrorCheck, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	ParameterStruct[] GetParametersForMethod(uint methodId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	bool IsParameterReferencedByMethodInstance(uint parameterId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	string GetTypeReflectorTypeNameForParameter(ParameterStruct parameterStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	TypeDescriptorStruct[] GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor(TypeDescriptorStruct typeDescriptorStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	TypeDescriptorStruct[] GetFieldTypeDescriptorsByMethodInstance(string methodInstanceName, EntityStruct entityStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	TypeDescriptorStruct GetTypeDescriptorById(uint typeDescriptorId, bool performErrorCheck, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	TypeDescriptorStruct GetRootTypeDescriptorForParameter(uint parameterId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	TypeDescriptorStruct[] GetTypeDescriptorsByNameAndLevelForParameter(string name, uint parameterId, int level, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	TypeDescriptorStruct[] GetChildTypeDescriptorsForTypeDescriptor(uint parentTypeDescriptorId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	TypeDescriptorStruct[] GetTypeDescriptorsForFilterDescriptor(uint filterDescriptorId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	DefaultValueStruct[] GetDefaultValuesForTypeDescriptor(uint typeDescriptorId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void SetDefaultValuesForTypeDescriptor(DefaultValueStruct defaultValueStruct, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void DeleteDefaultValueForTypeDescriptor(uint typeDescriptorId, uint methodInstanceId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	uint GetLevelForTypeDescriptor(TypeDescriptorStruct typeDescriptorStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract(Name = "TypeDescriptorCreate")]
	TypeDescriptorStruct Create(TypeDescriptorStruct rawValues, TypeDescriptorStruct parentTypeDescriptorStruct, ParameterStruct parameterStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[FaultContract(typeof(PackageFormatExceptionState))]
	[OperationContract(Name = "TypeDescriptorMergeXml")]
	TypeDescriptorStruct MergeXml(string xml, out string[] errors, PackageContents packgeContents, ParameterStruct parameterStruct, TypeDescriptorStruct parentTypeDescriptorStruct, string settingId, int callerCultureLcid);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[FaultContract(typeof(PackageFormatExceptionState))]
	[OperationContract(Name = "TypeDescriptorReadXml")]
	TypeDescriptorStruct ReadXml(string xml, out string[] errors, PackageContents packageContents, ParameterStruct parameterStruct, TypeDescriptorStruct parentTypeDescriptorStruct, int callerCultureLcid);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	AssociationStruct GetAssociationById(uint associationId, bool performErrorCheck, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	AssociationStruct[] GetAssociationsForEntityAndRole(uint entityId, byte role, bool activeOnly, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	AssociationStruct[] GetAssociationsForDataClass(uint dataClassId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	AssociationStruct[] GetAssociationsForMethod(uint methodId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	AssociationMemberStruct[] GetAssociationMembersInRole(uint associationId, byte role, Guid partitionId);

	[FaultContract(typeof(AccessDeniedException))]
	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(BdcExceptionState))]
	[OperationContract]
	SafetyNetStruct[] GetThrottlingRules();

	[FaultContract(typeof(AccessDeniedException))]
	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(BdcExceptionState))]
	[OperationContract]
	void AddThrottlingRule(SafetyNetStruct safetyNetStruct);

	[FaultContract(typeof(AccessDeniedException))]
	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(BdcExceptionState))]
	[OperationContract]
	void RemoveThrottlingRule(SafetyNetStruct safetyNetStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	AssociationGroupStruct GetAssociationGroupById(uint associationGroupId, bool performErrorCheck, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	AssociationGroupStruct[] GetAssociationGroupsForEntity(uint entityId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	AssociationReferenceStruct[] GetAssociationReferencesForAssociationGroup(uint associationGroupId, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	AssociationGroupStruct AddAssociationReferenceToAssociationGroup(AssociationGroupStruct associationGroupStruct, ref AssociationReferenceStruct associationReferenceStruct);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	void DeleteAssociationReferenceFromAssociationGroup(AssociationReferenceStruct associationReferenceStruct, Guid partitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[FaultContract(typeof(MetadataExceptionState))]
	[OperationContract]
	string GetXmlSchemaForView(MethodInstanceStruct methodInstanceStruct);
}
