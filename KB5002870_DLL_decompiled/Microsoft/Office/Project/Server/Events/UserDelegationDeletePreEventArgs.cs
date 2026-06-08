using System;
using System.Collections.ObjectModel;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class UserDelegationDeletePreEventArgs : PreEventArgs
{
	private Collection<UserDelegationInfo> _deletedDelegations;

	public Collection<UserDelegationInfo> DeletedDelegations => _deletedDelegations;

	protected UserDelegationDeletePreEventArgs()
	{
	}

	public UserDelegationDeletePreEventArgs(Collection<UserDelegationInfo> deletedDelegations)
	{
		_deletedDelegations = deletedDelegations;
	}
}
