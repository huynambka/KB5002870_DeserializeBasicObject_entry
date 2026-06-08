using System;
using System.Collections.Generic;
using Microsoft.Ceres.SearchCore.Services.Clustering;

namespace Microsoft.Ceres.SearchCore.JournalShipper.CallbackManager;

internal interface ISyncStateNotifier
{
	void ReportLaggingMembers(IEnumerable<string> missing, string reason, TimeSpan timeWaited);

	void RequestPromotion(string member);

	void Update(ClusterReplicationStatus state);
}
