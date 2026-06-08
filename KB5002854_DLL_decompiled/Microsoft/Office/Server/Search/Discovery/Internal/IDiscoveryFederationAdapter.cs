using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Query;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

internal interface IDiscoveryFederationAdapter
{
	DiscoverySource[] ValidateSources(Guid partitionId, string filter, Dictionary<string, string> federationSettings);

	DiscoverySource[] GetHoldStatus(Guid partitionId, Guid holdId, Dictionary<string, string> federationSettings);

	ResultTableCollection ExecuteDiscoveryQuery(string queryText, List<string> properties, List<string> refinements, string sourcesXml, Dictionary<string, string> federationSettings, string queryLanguage);

	DiscoveryActionStatus[] InvokeDiscoveryActions(Guid partitionId, IList<DiscoveryAction> actions, bool userInitiated);

	DiscoveryActionStatus[] GetAllStatus(Guid partitionId, IList<DiscoveryAction> actions);

	void ClearDiscoveryActions(Guid partitionId, IList<Guid> actionIds);

	void ClearOldDiscoveryActions();

	Dictionary<string, long> GetNonIndexableItemStatistics(string[] mailboxes, Dictionary<string, string> federationSettings);
}
