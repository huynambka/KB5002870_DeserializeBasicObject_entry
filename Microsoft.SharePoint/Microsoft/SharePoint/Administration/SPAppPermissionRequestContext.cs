using System;
using System.Security.Permissions;
using System.Xml.Linq;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000732 RID: 1842
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAppPermissionRequestContext
	{
		// Token: 0x060047E8 RID: 18408 RVA: 0x00235B65 File Offset: 0x00233D65
		internal SPAppPermissionRequestContext()
		{
		}

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x060047E9 RID: 18409 RVA: 0x00235B70 File Offset: 0x00233D70
		// (remove) Token: 0x060047EA RID: 18410 RVA: 0x00235BA8 File Offset: 0x00233DA8
		public event EventHandler<SPAppPermissionRequestEventArgs> PermissionGranting;

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x060047EB RID: 18411 RVA: 0x00235BE0 File Offset: 0x00233DE0
		// (remove) Token: 0x060047EC RID: 18412 RVA: 0x00235C18 File Offset: 0x00233E18
		public event EventHandler<SPAppPermissionRequestEventArgs> PermissionGrant;

		// Token: 0x060047ED RID: 18413 RVA: 0x00235C4D File Offset: 0x00233E4D
		internal void OnPermissionGranting(SPAppPermissionRequestEventArgs args)
		{
			if (this.PermissionGranting != null)
			{
				this.PermissionGranting(this, args);
			}
		}

		// Token: 0x060047EE RID: 18414 RVA: 0x00235C64 File Offset: 0x00233E64
		internal void OnPermissionGrant(SPAppPermissionRequestEventArgs args)
		{
			if (this.PermissionGrant != null)
			{
				this.PermissionGrant(this, args);
			}
		}

		// Token: 0x060047EF RID: 18415 RVA: 0x00235C7B File Offset: 0x00233E7B
		public byte[] GetTenantScopedPermissions()
		{
			return this.m_tenantScopedPermissions;
		}

		// Token: 0x060047F0 RID: 18416 RVA: 0x00235C83 File Offset: 0x00233E83
		public void SetTenantScopedPermissions(byte[] value)
		{
			this.m_tenantScopedPermissions = value;
		}

		// Token: 0x170013AE RID: 5038
		// (get) Token: 0x060047F1 RID: 18417 RVA: 0x00235C8C File Offset: 0x00233E8C
		// (set) Token: 0x060047F2 RID: 18418 RVA: 0x00235C94 File Offset: 0x00233E94
		public string AppId { get; internal set; }

		// Token: 0x170013AF RID: 5039
		// (get) Token: 0x060047F3 RID: 18419 RVA: 0x00235C9D File Offset: 0x00233E9D
		// (set) Token: 0x060047F4 RID: 18420 RVA: 0x00235CA5 File Offset: 0x00233EA5
		public SPAppPrincipal AppPrincipal { get; internal set; }

		// Token: 0x170013B0 RID: 5040
		// (get) Token: 0x060047F5 RID: 18421 RVA: 0x00235CAE File Offset: 0x00233EAE
		// (set) Token: 0x060047F6 RID: 18422 RVA: 0x00235CB6 File Offset: 0x00233EB6
		public XElement PermissionRequestXml { get; internal set; }

		// Token: 0x170013B1 RID: 5041
		// (get) Token: 0x060047F7 RID: 18423 RVA: 0x00235CBF File Offset: 0x00233EBF
		// (set) Token: 0x060047F8 RID: 18424 RVA: 0x00235CC7 File Offset: 0x00233EC7
		public string PermissionScopeString { get; internal set; }

		// Token: 0x170013B2 RID: 5042
		// (get) Token: 0x060047F9 RID: 18425 RVA: 0x00235CD0 File Offset: 0x00233ED0
		// (set) Token: 0x060047FA RID: 18426 RVA: 0x00235CD8 File Offset: 0x00233ED8
		internal bool IsImplicitFlow { get; set; }

		// Token: 0x04002D00 RID: 11520
		private byte[] m_tenantScopedPermissions;
	}
}
