using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class UserDelegationUpdatePreEventArgs : PreEventArgs
{
	private UserDelegationDataSet _ds;

	public UserDelegationDataSet UserDelegationInformation => _ds;

	protected UserDelegationUpdatePreEventArgs()
	{
	}

	public UserDelegationUpdatePreEventArgs(UserDelegationDataSet ds)
	{
		_ds = ds;
	}
}
