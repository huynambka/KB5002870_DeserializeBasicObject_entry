using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ServiceContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface ISubscriptionSettingsServiceApplication
{
	[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
	[OperationContract]
	SPSubscriptionSettingsPropertySetResult GetPropertySet(Guid propertySetId, Guid typeId);

	[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
	[OperationContract]
	SPSubscriptionSettingsPropertySetInfo SetPropertySet(SPSubscriptionSettingsPropertySet propertySet);

	[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
	[OperationContract]
	void DeletePropertySet(Guid propertySetId, Guid typeId, long version);

	[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
	[OperationContract]
	List<Guid> GetPropertySetIds(Guid typeId);

	[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
	[OperationContract]
	void SetMapping(Guid subscriptionId, Guid typeId, Guid propertySetId);

	[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
	[OperationContract]
	void DeleteMapping(Guid subscriptionId, Guid typeId);

	[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
	[OperationContract]
	SPSubscriptionSettingsPropertySetResult GetSubscriptionPropertySet(Guid subscriptionId, Guid typeId);

	[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
	[OperationContract]
	SPSubscriptionSettingsPropertySetInfo SetSubscriptionPropertySet(Guid subscriptionId, SPSubscriptionSettingsPropertySet propertySet);

	[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
	[OperationContract]
	SPSubscriptionMetadata GetSubscriptionMetadata(Guid subscriptionId);

	[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
	[OperationContract]
	void PutSubscriptionMetadata(SPSubscriptionMetadata metadata);

	[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
	[OperationContract]
	string GetSubscriptionNextAppSiteDomainId(Guid subscriptionId, uint numberOfAppSiteDomainIds);

	[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
	[OperationContract]
	void DeleteSubscriptionMetadata(Guid subscriptionId);
}
