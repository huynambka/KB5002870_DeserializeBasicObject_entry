using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public sealed class UserDelegationInfo
{
	private Guid _delegateUid;

	private Guid _resUid;

	public Guid DelegateUid => _delegateUid;

	public Guid ResUid => _resUid;

	private UserDelegationInfo()
	{
	}

	public UserDelegationInfo(Guid delegateUid, Guid resUid)
	{
		_delegateUid = delegateUid;
		_resUid = resUid;
	}
}
