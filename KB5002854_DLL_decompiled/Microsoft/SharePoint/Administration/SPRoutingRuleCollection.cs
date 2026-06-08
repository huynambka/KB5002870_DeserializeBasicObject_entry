using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("D64BD847-2FF2-4EFB-85AA-9B15EED68754")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRoutingRuleCollection : SPRequestManagementRuleCollection<SPRoutingRule>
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

	public SPRoutingRuleCollection()
	{
	}

	public SPRoutingRuleCollection(SPRequestManagementSettings parent)
		: base(string.Empty, parent)
	{
	}
}
