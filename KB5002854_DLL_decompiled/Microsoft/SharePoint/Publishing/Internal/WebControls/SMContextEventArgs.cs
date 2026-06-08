using System;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SMContextEventArgs : EventArgs
{
	private string context;

	internal string ViewRelatedContextId
	{
		get
		{
			return context;
		}
		set
		{
			context = value;
		}
	}
}
