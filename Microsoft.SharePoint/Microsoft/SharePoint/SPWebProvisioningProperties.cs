using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001723 RID: 5923
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWebProvisioningProperties
	{
		// Token: 0x17004B94 RID: 19348
		// (get) Token: 0x0600F506 RID: 62726 RVA: 0x005FC4A6 File Offset: 0x005FA6A6
		// (set) Token: 0x0600F507 RID: 62727 RVA: 0x005FC4AE File Offset: 0x005FA6AE
		public SPWeb Web
		{
			get
			{
				return this.m_web;
			}
			internal set
			{
				this.m_web = value;
			}
		}

		// Token: 0x17004B95 RID: 19349
		// (get) Token: 0x0600F508 RID: 62728 RVA: 0x005FC4B7 File Offset: 0x005FA6B7
		// (set) Token: 0x0600F509 RID: 62729 RVA: 0x005FC4BF File Offset: 0x005FA6BF
		public string Data
		{
			get
			{
				return this.m_sData;
			}
			internal set
			{
				this.m_sData = value;
			}
		}

		// Token: 0x04009825 RID: 38949
		private SPWeb m_web;

		// Token: 0x04009826 RID: 38950
		private string m_sData;
	}
}
