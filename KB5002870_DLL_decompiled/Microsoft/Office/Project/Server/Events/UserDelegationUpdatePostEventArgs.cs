using System;
using System.Collections.ObjectModel;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class UserDelegationUpdatePostEventArgs : PostEventArgs
{
	private Collection<UserDelegationInfo> _updatedDelegations;

	public Collection<UserDelegationInfo> UpdatedDelegations => _updatedDelegations;

	protected UserDelegationUpdatePostEventArgs()
	{
	}

	public UserDelegationUpdatePostEventArgs(Collection<UserDelegationInfo> updatedDelegations)
	{
		_updatedDelegations = updatedDelegations;
	}
}
