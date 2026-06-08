using System;
using System.Collections.ObjectModel;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class UserDelegationCreatePostEventArgs : PostEventArgs
{
	private Collection<UserDelegationInfo> _createdDelegations;

	public Collection<UserDelegationInfo> CreatedDelegations => _createdDelegations;

	protected UserDelegationCreatePostEventArgs()
	{
	}

	public UserDelegationCreatePostEventArgs(Collection<UserDelegationInfo> createdDelegations)
	{
		_createdDelegations = createdDelegations;
	}
}
