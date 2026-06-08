using System;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SMSettingsEventArgs : EventArgs
{
	private int psize;

	private object userid;

	public int PageSize => psize;

	public object UserId => userid;

	private SMSettingsEventArgs()
	{
	}

	public SMSettingsEventArgs(object userIdentifier, int pageSize)
	{
		userid = userIdentifier;
		psize = pageSize;
	}
}
