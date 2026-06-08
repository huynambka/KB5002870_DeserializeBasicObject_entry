using System;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SMFilterEventArgs : EventArgs
{
	private string fm;

	public string TargetMode => fm;

	private SMFilterEventArgs()
	{
	}

	public SMFilterEventArgs(string targetFilterMode)
	{
		fm = targetFilterMode;
	}
}
