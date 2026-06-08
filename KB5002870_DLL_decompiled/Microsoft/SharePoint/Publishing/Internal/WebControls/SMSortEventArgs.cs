using System;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SMSortEventArgs : EventArgs
{
	private string sortexp = string.Empty;

	private SortDirection sortdir;

	public string SortExpression => sortexp;

	public SortDirection SortDirection => sortdir;

	private SMSortEventArgs()
	{
	}

	public SMSortEventArgs(string sortExpression, SortDirection sortDirection)
	{
		sortdir = sortDirection;
		if (sortExpression != null)
		{
			sortexp = sortExpression;
		}
	}
}
