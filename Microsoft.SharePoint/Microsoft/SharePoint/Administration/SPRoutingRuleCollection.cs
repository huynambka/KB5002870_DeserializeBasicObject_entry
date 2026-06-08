using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B13 RID: 2835
	[Guid("D64BD847-2FF2-4EFB-85AA-9B15EED68754")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRoutingRuleCollection : SPRequestManagementRuleCollection<SPRoutingRule>
	{
		// Token: 0x17002383 RID: 9091
		// (get) Token: 0x060079E9 RID: 31209 RVA: 0x00384F0B File Offset: 0x0038310B
		// (set) Token: 0x060079EA RID: 31210 RVA: 0x00384F12 File Offset: 0x00383112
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

		// Token: 0x060079EB RID: 31211 RVA: 0x00384F1B File Offset: 0x0038311B
		public SPRoutingRuleCollection()
		{
		}

		// Token: 0x060079EC RID: 31212 RVA: 0x00384F23 File Offset: 0x00383123
		public SPRoutingRuleCollection(SPRequestManagementSettings parent)
			: base(string.Empty, parent)
		{
		}
	}
}
