using System;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SMGoToEventArgs : EventArgs
{
	public enum Direction
	{
		Unknown,
		Parent,
		Ascend,
		Descend
	}

	private string smtnodeidentity;

	private Direction direction;

	private string targetUrl;

	public string NodeIdentity => smtnodeidentity;

	public string Target => smtnodeidentity;

	public Direction Hint
	{
		get
		{
			return direction;
		}
		set
		{
			direction = value;
		}
	}

	public string TargetUrl
	{
		get
		{
			return targetUrl;
		}
		set
		{
			targetUrl = value;
		}
	}

	private SMGoToEventArgs()
	{
	}

	public SMGoToEventArgs(string nodeIdentity)
	{
		smtnodeidentity = nodeIdentity;
	}
}
