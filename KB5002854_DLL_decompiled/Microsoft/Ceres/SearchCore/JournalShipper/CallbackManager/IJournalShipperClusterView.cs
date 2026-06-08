using System.Collections.Generic;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.SearchCore.Services.Clustering;

namespace Microsoft.Ceres.SearchCore.JournalShipper.CallbackManager;

internal interface IJournalShipperClusterView
{
	bool Ready { get; }

	IEnumerable<string> RequiredSynchronizedMembers { get; }

	ClusterReplicationStatus RefreshReplicationStatus();

	bool Promote(string member, ILogMessageBuilder logEntry);
}
