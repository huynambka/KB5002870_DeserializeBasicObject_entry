using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class UserDelegationCreatePreEventArgs : PreEventArgs
{
	private UserDelegationDataSet _ds;

	public UserDelegationDataSet UserDelegationInformation => _ds;

	protected UserDelegationCreatePreEventArgs()
	{
	}

	public UserDelegationCreatePreEventArgs(UserDelegationDataSet ds)
	{
		_ds = ds;
	}
}
