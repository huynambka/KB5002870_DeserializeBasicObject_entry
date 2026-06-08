using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class UserDelegationDeactivatePostEventArgs : PostEventArgs
{
	private UserDelegationInfo _delegation;

	public UserDelegationInfo Delegation => _delegation;

	protected UserDelegationDeactivatePostEventArgs()
	{
	}

	public UserDelegationDeactivatePostEventArgs(UserDelegationInfo delegation)
	{
		_delegation = delegation;
	}
}
