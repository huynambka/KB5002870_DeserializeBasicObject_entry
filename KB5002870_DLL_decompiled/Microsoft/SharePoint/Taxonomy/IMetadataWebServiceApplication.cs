using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.ContentTypeSync;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[ServiceContract(Namespace = "http://schemas.microsoft.com/sharepoint/taxonomy/soap/")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface IMetadataWebServiceApplication : IDataAccessReadWrite, IDataAccessReadOnly
{
	[OperationContract]
	void DeleteServiceSettings(Guid rawPartitionId);

	[OperationContract]
	string GetServiceSettings(Guid rawPartitionId);

	[OperationContract]
	string GetServiceApplicationSettings();

	[OperationContract]
	void SetServiceSettings(Guid rawPartitionId, string settingsXml, bool unpublishAllPackages);

	[OperationContract]
	void SetSearchNotified(Guid rawPartitionId, bool isSearchNotified);

	[OperationContract]
	void SetTaxonomyReplicationParameters(Guid rawPartitionId, TaxonomyReplicationParameters taxonomyReplicationParameters);

	[OperationContract]
	void InitiateCacheFlush();

	[OperationContract]
	void PublishPackage(byte[] content);

	[OperationContract]
	void UnpublishPackage(Guid rawPartitionId, string packageId, Guid packageType);

	[OperationContract]
	Stream DownloadPackage(Guid rawPartitionId, string packageId, Guid packageType);

	[OperationContract]
	Stream GetUpdateInformation(Guid rawPartitionId, DateTime lastUpdateTime);

	[OperationContract]
	Stream GetApplicationLog(Guid rawPartitionId);

	[OperationContract]
	void ClearApplicationLog(Guid rawPartitionId, DateTime endTime);

	[OperationContract]
	void UploadStatus(Guid rawPartitionId, string siteUrl, string objectName, SyndicationStatus status, string message);

	[OperationContract]
	string GetServiceApplicationName();

	[OperationContract]
	bool GetIsServiceApplicationPartitioned();

	[OperationContract]
	bool GetIsServiceDataMapEnabled();

	[OperationContract]
	void ExportPartitionData(Guid rawPartitionId, string filePath);

	[OperationContract(Name = "ExportPartitionData2")]
	void ExportPartitionData(Guid rawPartitionId, string filePath, bool noCompression);

	[OperationContract]
	void ImportPartitionData(Guid rawPartitionId, string filePath, bool overwriteExistingData);

	[OperationContract(Name = "ImportPartitionData2")]
	void ImportPartitionData(Guid rawPartitionId, string filePath, bool overwriteExistingData, bool noCompression);

	[OperationContract]
	void ImportPartitionDataToDatabase(Guid contentDatabaseId, Guid rawPartitionId, string filePath, bool overwriteExistingData, bool noCompression);

	[OperationContract]
	void ClearPartitionData(Guid rawPartitionId);

	[OperationContract]
	void ClearPartitionDataForDatabase(Guid contentDatabaseId, Guid rawPartitionId);

	[OperationContract]
	List<Guid?> GetMappedDatabasesForPartitions(List<Guid> rawPartitionIds);

	[OperationContract]
	Guid GetMappedDatabaseForPartition(Guid rawPartitionId);

	[OperationContract]
	List<Guid> GetAllMappedDatabases();
}
