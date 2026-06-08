using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001F08 RID: 7944
	[ServiceContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal interface ISubscriptionSettingsServiceApplication
	{
		// Token: 0x06013AE7 RID: 80615
		[OperationContract]
		[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
		SPSubscriptionSettingsPropertySetResult GetPropertySet(Guid propertySetId, Guid typeId);

		// Token: 0x06013AE8 RID: 80616
		[OperationContract]
		[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
		SPSubscriptionSettingsPropertySetInfo SetPropertySet(SPSubscriptionSettingsPropertySet propertySet);

		// Token: 0x06013AE9 RID: 80617
		[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
		[OperationContract]
		void DeletePropertySet(Guid propertySetId, Guid typeId, long version);

		// Token: 0x06013AEA RID: 80618
		[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
		[OperationContract]
		List<Guid> GetPropertySetIds(Guid typeId);

		// Token: 0x06013AEB RID: 80619
		[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
		[OperationContract]
		void SetMapping(Guid subscriptionId, Guid typeId, Guid propertySetId);

		// Token: 0x06013AEC RID: 80620
		[OperationContract]
		[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
		void DeleteMapping(Guid subscriptionId, Guid typeId);

		// Token: 0x06013AED RID: 80621
		[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
		[OperationContract]
		SPSubscriptionSettingsPropertySetResult GetSubscriptionPropertySet(Guid subscriptionId, Guid typeId);

		// Token: 0x06013AEE RID: 80622
		[OperationContract]
		[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
		SPSubscriptionSettingsPropertySetInfo SetSubscriptionPropertySet(Guid subscriptionId, SPSubscriptionSettingsPropertySet propertySet);

		// Token: 0x06013AEF RID: 80623
		[OperationContract]
		[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
		SPSubscriptionMetadata GetSubscriptionMetadata(Guid subscriptionId);

		// Token: 0x06013AF0 RID: 80624
		[OperationContract]
		[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
		void PutSubscriptionMetadata(SPSubscriptionMetadata metadata);

		// Token: 0x06013AF1 RID: 80625
		[OperationContract]
		[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
		string GetSubscriptionNextAppSiteDomainId(Guid subscriptionId, uint numberOfAppSiteDomainIds);

		// Token: 0x06013AF2 RID: 80626
		[OperationContract]
		[FaultContract(typeof(SPSubscriptionSettingsActionFault))]
		void DeleteSubscriptionMetadata(Guid subscriptionId);
	}
}
