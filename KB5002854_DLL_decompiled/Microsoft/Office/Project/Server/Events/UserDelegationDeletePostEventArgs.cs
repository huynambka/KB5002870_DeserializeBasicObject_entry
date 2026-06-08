using System;
using System.Collections.ObjectModel;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class UserDelegationDeletePostEventArgs : PostEventArgs
{
	private Collection<UserDelegationInfo> _deletedDelegations;

	public Collection<UserDelegationInfo> DeletedDelegations => _deletedDelegations;

	protected UserDelegationDeletePostEventArgs()
	{
	}

	public UserDelegationDeletePostEventArgs(Collection<UserDelegationInfo> deletedDelegations)
	{
		_deletedDelegations = deletedDelegations;
	}
}
