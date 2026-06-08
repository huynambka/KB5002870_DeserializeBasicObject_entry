using System;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SMRefreshEventArgs : EventArgs
{
	private string refreshNodeId;

	internal string RefreshNodeId
	{
		get
		{
			return refreshNodeId;
		}
		set
		{
			refreshNodeId = value;
		}
	}
}
