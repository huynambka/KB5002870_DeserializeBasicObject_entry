using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability;
using Microsoft.Office.Server.Search.lib.OM.SearchSubscriptionSettings;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.SearchSubscriptionSettings;

[ServiceContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISearchSubscriptionSettingsOperations
{
	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void AddSearchSubscriptionSettings(Guid tenantId, IDictionary<string, object> settings);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void RemoveSearchSubscriptionSettings(Guid tenantId, bool forceRemove = false);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	SearchSubscriptionSettingsConfigurationSettings ExportSearchSubscriptionSettings(SearchObjectOwner owningScope);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void ImportSearchSubscriptionSettings(SearchObjectOwner owningScope, SearchSubscriptionSettingsConfigurationSettings searchSubscriptionSettingsConfigurationSettings);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void DeleteSearchSubscriptionSettings(SearchObjectOwner owningScope);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void InitializeTenant(Guid tenantId, Guid realmId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void UpsertSearchTenantSettings(Guid tenantId, IDictionary<string, object> settings);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void SetSearchTenantActive(Guid tenantId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void SetSearchTenantInactive(Guid tenantId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void SetSearchTenantReadonly(Guid tenantId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void SetSearchTenantReadWrite(Guid tenantId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void RemoveSearchTenantSettingsProperties(Guid tenantId, IEnumerable<string> properties);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void ImportSearchTenantSettings(SearchTenantSettings settings);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	SearchTenantSettings ExportSearchTenantSettings(Guid tenantId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void SetTenantRoutingSettings(Guid tenantId, TenantRoutingSettings tenantRoutingSettings, bool realmIdInsteadOfTenantId = false);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	TenantRoutingSettings GetTenantRoutingSettings(Guid tenantId, bool realmIdInsteadOfTenantId = false);
}
