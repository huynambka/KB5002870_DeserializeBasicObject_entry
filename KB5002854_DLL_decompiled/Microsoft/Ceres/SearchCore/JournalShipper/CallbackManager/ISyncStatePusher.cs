using Microsoft.Ceres.SearchCore.Admin.Clustering;

namespace Microsoft.Ceres.SearchCore.JournalShipper.CallbackManager;

internal interface ISyncStatePusher
{
	void Push(MemberSynchronizationData data);
}
