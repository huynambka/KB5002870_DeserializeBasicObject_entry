using System;
using System.IO;
using System.ServiceModel;
using System.ServiceModel.Web;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[ServiceContract]
[ServiceKnownType(typeof(AssociationConfiguration))]
[ServiceKnownType(typeof(BindingConfiguration))]
[ServiceKnownType(typeof(PolicyConfiguration))]
[ServiceKnownType(typeof(RuleConfiguration))]
[ServiceKnownType(typeof(TenantCookieCollection))]
[ServiceKnownType(typeof(UnifiedPolicyStatus))]
public interface IPolicySyncWebservice
{
	[FaultContract(typeof(PolicySyncPermanentFault))]
	[FaultContract(typeof(PolicySyncTransientFault))]
	[OperationContract]
	[WebInvoke(Method = "POST", UriTemplate = "/GetChanges")]
	PolicyChangeBatch GetChanges(GetChangesRequest request);

	[FaultContract(typeof(PolicySyncPermanentFault))]
	[FaultContract(typeof(PolicySyncTransientFault))]
	[OperationContract]
	[WebInvoke(Method = "POST", UriTemplate = "/GetChangesByPolicyIds")]
	PolicyIdsChangeBatch GetChangesByPolicyIds(GetChangesByPolicyIdsRequest request);

	[FaultContract(typeof(PolicySyncPermanentFault))]
	[FaultContract(typeof(PolicySyncTransientFault))]
	[OperationContract]
	[WebInvoke(Method = "POST", UriTemplate = "/GetObject?tenantId={tenantId}&objectType={objectType}&objectId={objectId}&includeDeletedObjects={includeDeletedObjects}", BodyStyle = WebMessageBodyStyle.Wrapped)]
	PolicyConfigurationBase GetObject(SyncCallerContext callerContext, Guid tenantId, ConfigurationObjectType objectType, Guid objectId, bool includeDeletedObjects);

	[FaultContract(typeof(PolicySyncPermanentFault))]
	[FaultContract(typeof(PolicySyncTransientFault))]
	[OperationContract]
	[WebInvoke(Method = "POST", UriTemplate = "/PublishStatus")]
	void PublishStatus(PublishStatusRequest request);

	[FaultContract(typeof(PolicySyncPermanentFault))]
	[FaultContract(typeof(PolicySyncTransientFault))]
	[OperationContract]
	[WebInvoke(Method = "POST", UriTemplate = "/PublishMonitoringStatus")]
	void PublishMonitoringStatus(PublishMonitoringStatusRequest request);

	[FaultContract(typeof(PolicySyncPermanentFault))]
	[FaultContract(typeof(PolicySyncTransientFault))]
	[OperationContract]
	[WebInvoke(Method = "GET", UriTemplate = "/SyncFile?tenantId={tenantId}&syncFileType={syncFileType}&fileId={fileId}")]
	Stream GetSyncFile(string tenantId, string syncFileType, string fileId);

	[FaultContract(typeof(PolicySyncPermanentFault))]
	[FaultContract(typeof(PolicySyncTransientFault))]
	[OperationContract]
	[WebInvoke(Method = "GET", UriTemplate = "/TestConnection")]
	string TestConnection();

	[FaultContract(typeof(PolicySyncPermanentFault))]
	[FaultContract(typeof(PolicySyncTransientFault))]
	[OperationContract]
	[WebInvoke(Method = "GET", UriTemplate = "/TestOAuthConnection")]
	string TestOAuthConnection();
}
