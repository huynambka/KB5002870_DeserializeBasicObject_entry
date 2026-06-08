using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B1E RID: 2846
	[Guid("AB530795-3B3A-444D-98DF-D1F6E8A823EC")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPThrottlingRuleCollection : SPRequestManagementRuleCollection<SPThrottlingRule>
	{
		// Token: 0x1700238C RID: 9100
		// (get) Token: 0x06007A1B RID: 31259 RVA: 0x003857F9 File Offset: 0x003839F9
		// (set) Token: 0x06007A1C RID: 31260 RVA: 0x00385800 File Offset: 0x00383A00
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

		// Token: 0x06007A1D RID: 31261 RVA: 0x00385809 File Offset: 0x00383A09
		public SPThrottlingRuleCollection()
		{
		}

		// Token: 0x06007A1E RID: 31262 RVA: 0x00385811 File Offset: 0x00383A11
		public SPThrottlingRuleCollection(SPRequestManagementSettings parent)
			: base(string.Empty, parent)
		{
		}
	}
}
