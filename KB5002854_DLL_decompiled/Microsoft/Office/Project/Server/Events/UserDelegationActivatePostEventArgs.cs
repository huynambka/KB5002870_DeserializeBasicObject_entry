using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class UserDelegationActivatePostEventArgs : PostEventArgs
{
	private UserDelegationInfo _delegation;

	public UserDelegationInfo Delegation => _delegation;

	protected UserDelegationActivatePostEventArgs()
	{
	}

	public UserDelegationActivatePostEventArgs(UserDelegationInfo delegation)
	{
		_delegation = delegation;
	}
}
