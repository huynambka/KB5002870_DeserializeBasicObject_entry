using System;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.BusinessData.Offlining;

public interface ISubscription : IMetadataObject, IMetadataStruct
{
	bool Enabled { get; set; }

	TimeSpan ExpireAfter { get; set; }

	DateTime LastRefreshed { get; }

	RefreshStatus RefreshStatus { get; }

	ILobSystemInstance LobSystemInstance { get; }

	ISubscriptionQueryCollection Queries { get; }

	ISubscriptionAssociationCollection Associations { get; }

	IList<Identity> Identities { get; }

	IView View { get; }

	Version EntityVersion { get; }

	void Update();

	void RequestRefresh();

	void RequestRefresh(bool priority);

	void CancelHighPriorityRefresh();

	ISubscriptionRefreshStatus GetStatus();

	IProgressSummary GetQueryProgressSummary();

	IProgressSummary GetMemberProgressSummary();

	IProgressSummary GetAssociationProgressSummary();

	IEnumerator<IEntityInstance> GetMembers();

	IEnumerator<ICacheChangeInfo> GetChangedMembers(long token);

	int GetMemberCount();

	void AddTemporaryMember(Identity id);

	IEntityInstanceEnumerator FindMembersFiltered(IFilterCollection filterCollection, string finderName, bool allowPartialData);
}
