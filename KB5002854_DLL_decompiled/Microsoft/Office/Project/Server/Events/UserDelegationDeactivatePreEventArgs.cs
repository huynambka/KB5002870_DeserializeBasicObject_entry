using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class UserDelegationDeactivatePreEventArgs : PreEventArgs
{
	private UserDelegationInfo _delegation;

	public UserDelegationInfo Delegation => _delegation;

	protected UserDelegationDeactivatePreEventArgs()
	{
	}

	public UserDelegationDeactivatePreEventArgs(UserDelegationInfo delegation)
	{
		_delegation = delegation;
	}
}
