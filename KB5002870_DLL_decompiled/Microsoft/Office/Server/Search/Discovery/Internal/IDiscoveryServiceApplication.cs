using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

[ComVisible(false)]
[ServiceContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IDiscoveryServiceApplication
{
	[OperationContract]
	DiscoveryActionStatus[] InvokeDiscoveryActions(Guid discoveryConsoleId, Guid rawPartitionId, DiscoveryAction[] actions, bool userInitiated);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	DiscoverySource[] ValidateSources(Guid discoveryConsoleId, Guid rawPartitionId, string sourceType, string filter, Dictionary<string, string> federationSettings);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	DiscoverySource[] GetHoldStatus(Guid discoveryConsoleId, Guid rawPartitionId, string sourceType, Guid holdId, Dictionary<string, string> properties);

	[OperationContract]
	DiscoveryAction[] GetDiscoveryActions(Guid rawPartitionId);

	[OperationContract]
	void ReportDiscoveryActionStatus(Guid rawPartitionId, DiscoveryActionStatus[] status);

	[OperationContract]
	DiscoveryActionStatus[] GetAllStatus(Guid rawPartitionId);

	[OperationContract]
	void ClearDiscoveryActions(Guid discoveryConsoleId, Guid rawPartitionId, Guid[] actionIds);

	[OperationContract]
	void ClearOldDiscoveryActions();

	[OperationContract]
	Dictionary<string, long> GetNonIndexableItemStatistics(Guid partitionId, Guid discoveryConsoleId, string[] mailboxes, Dictionary<string, string> federationSettings);
}
