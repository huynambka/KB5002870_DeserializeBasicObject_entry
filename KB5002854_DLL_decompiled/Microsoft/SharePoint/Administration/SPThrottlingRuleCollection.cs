using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("AB530795-3B3A-444D-98DF-D1F6E8A823EC")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPThrottlingRuleCollection : SPRequestManagementRuleCollection<SPThrottlingRule>
{
	public new string Name
	{
		get
		{
			return string.Empty;
		}
		internal set
		{
			base.Name = value;
		}
	}

	public SPThrottlingRuleCollection()
	{
	}

	public SPThrottlingRuleCollection(SPRequestManagementSettings parent)
		: base(string.Empty, parent)
	{
	}
}
