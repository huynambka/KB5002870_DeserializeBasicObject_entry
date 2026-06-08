using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class UserDelegationActivatePreEventArgs : PreEventArgs
{
	private UserDelegationInfo _delegation;

	public UserDelegationInfo Delegation => _delegation;

	protected UserDelegationActivatePreEventArgs()
	{
	}

	public UserDelegationActivatePreEventArgs(UserDelegationInfo delegation)
	{
		_delegation = delegation;
	}
}
