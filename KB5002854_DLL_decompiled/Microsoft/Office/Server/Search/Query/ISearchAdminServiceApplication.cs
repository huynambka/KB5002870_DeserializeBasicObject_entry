using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.EmailDigest;
using Microsoft.Office.Server.Search.ContentPush;
using Microsoft.SharePoint.DocumentPreview;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[ServiceContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISearchAdminServiceApplication
{
	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	DataTable GetListCrawlInfo(Guid tenantId, string listUrl);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	DataTable GetCrawledUrls(Guid? tenantId, bool getCountOnly, long maxRows, string queryString, bool isLike, int contentSourceID, int errorLevel, int errorID, DateTime startDateTime, DateTime endDateTime);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	DataTable GetCrawledUrlsEx(Guid? tenantId, bool getCountOnly, long maxRows, string queryString, bool isLike, int contentSourceID, int errorLevel, int errorID, DateTime startDateTime, DateTime endDateTime, int logLevel, int isDeleted, bool orderByLastRepositoryModifiedTime, bool appOnlyRequest);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	List<string> RemoveDocumentsFromSearchResults(Guid tenantID, List<string> urlsToRemove);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	List<string> CheckURLsToRemove(Guid tenantID, List<string> urlsToRemove);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	Dictionary<int, string> GetDocIDsToRemove(Guid tenantID, List<string> urlsToRemove);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	List<int> CheckIfItemsRemoved(Guid tenantID, List<int> itemsToRemove);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void UpdateCrawlLogPrincipal(Guid tenantId, List<string> newUsers, List<string> deletedUsers);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	List<string> GetCrawlLogPrincipal(Guid tenantId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	List<int> GetSharePointContentSources();

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	List<Uri> GetCtsEndpointAddresses();

	[OperationContract(IsOneWay = true)]
	void SubmitDocumentPreviewMetadata(Guid tenantId, Guid documentId, long searchDocumentId, PreviewMetadataInfo previewMetadataInfo);

	[OperationContract(IsOneWay = true)]
	void SubmitDocumentPreviewMetadataEx(Guid tenantId, Guid documentId, Guid webId, Guid siteId, Guid listId, string crawlUrl, long searchDocumentId, PreviewMetadataInfo previewMetadataInfo);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	IEnumerable<byte[]> ValidContentEncryptionCertificates(Guid tenantId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	List<string> GetEmailDigestRecipients(Guid? tenantId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void UpdateEmailDigestSentTime(List<string> updatedPeople, Guid? tenantId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	List<ViralNotificationRecipient> GetViralNotificationRecipients(Guid? tenantId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void UpdateViralNotificationSentTime(List<string> updatedPeople, Guid? tenantId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void PreparePushTenant(PushTenantInformation tenantInfo);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void OnboardCloudHybridSearchTenant(HybridOnboardingInformation onboardingInfo);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	PushTenantServiceInfo GetPushServiceInfo(Guid siteSubscriptionId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	PushTenantInformation GetPushTenantInfo(Guid siteSubscriptionId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	HybridOnboardingInformation GetHybridOnboardingInformation(Guid siteSubscriptionId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	ArrayList GetScsEndPointInfo();

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	long DeleteAllHybridContentForTenant(Guid tenantId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	HybridTenantInformation RefeedAllHybridContentForTenants(List<Guid> siteSubscriptionIds);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	List<RefeedTenantInformation> GetTenantsWithHybridContent(Guid? siteSubscriptionId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	long GetHybridRefeedStatus(long taskId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void SaveCustomSensitiveTypeDefinition(Guid tenantId, string definition);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void DeleteCustomSensitiveTypeDefinition(Guid tenantId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	TenantClassificationConfiguration GetTenantClassificationConfiguration(Guid tenantId, Guid siteSubscriptionId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void UpdateTenantClassification(TenantClassificationConfiguration classificationConfig);
}
