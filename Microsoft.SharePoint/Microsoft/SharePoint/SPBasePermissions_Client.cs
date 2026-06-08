using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020012AD RID: 4781
	[ClientCallableType(Name = "BasePermissions", ServerTypeId = "{db780e5a-6bc6-41ad-8e64-9dfa761afb6d}", ValueObject = true, SampleUrl = "{apiroot}/web/lists({listid})/effectivebasepermissions")]
	internal class SPBasePermissions_Client
	{
		// Token: 0x0600BD3B RID: 48443 RVA: 0x004C9D1A File Offset: 0x004C7F1A
		public SPBasePermissions_Client()
		{
		}

		// Token: 0x0600BD3C RID: 48444 RVA: 0x004C9D22 File Offset: 0x004C7F22
		public SPBasePermissions_Client(ulong perm)
		{
			this.Init(perm);
		}

		// Token: 0x0600BD3D RID: 48445 RVA: 0x004C9D31 File Offset: 0x004C7F31
		public SPBasePermissions_Client(SPBasePermissions perm)
		{
			this.Init((ulong)perm);
		}

		// Token: 0x0600BD3E RID: 48446 RVA: 0x004C9D40 File Offset: 0x004C7F40
		private void Init(ulong perm)
		{
			ulong num = perm >> 32;
			ulong num2 = perm & (ulong)(-1);
			this.m_high = (uint)num;
			this.m_low = (uint)num2;
			this.m_perm = (SPBasePermissions)perm;
		}

		// Token: 0x1700388D RID: 14477
		// (get) Token: 0x0600BD3F RID: 48447 RVA: 0x004C9D72 File Offset: 0x004C7F72
		// (set) Token: 0x0600BD40 RID: 48448 RVA: 0x004C9D7C File Offset: 0x004C7F7C
		[ClientCallable(Internal = true)]
		public uint High
		{
			get
			{
				return this.m_high;
			}
			set
			{
				this.m_high = value;
				ulong num = ((ulong)this.m_high << 32) | (ulong)this.m_low;
				this.m_perm = (SPBasePermissions)num;
			}
		}

		// Token: 0x1700388E RID: 14478
		// (get) Token: 0x0600BD41 RID: 48449 RVA: 0x004C9DAA File Offset: 0x004C7FAA
		// (set) Token: 0x0600BD42 RID: 48450 RVA: 0x004C9DB4 File Offset: 0x004C7FB4
		[ClientCallable(Internal = true)]
		public uint Low
		{
			get
			{
				return this.m_low;
			}
			set
			{
				this.m_low = value;
				ulong num = ((ulong)this.m_high << 32) | (ulong)this.m_low;
				this.m_perm = (SPBasePermissions)num;
			}
		}

		// Token: 0x1700388F RID: 14479
		// (get) Token: 0x0600BD43 RID: 48451 RVA: 0x004C9DE2 File Offset: 0x004C7FE2
		public SPBasePermissions BasePermissions
		{
			get
			{
				return this.m_perm;
			}
		}

		// Token: 0x04006F75 RID: 28533
		private SPBasePermissions m_perm;

		// Token: 0x04006F76 RID: 28534
		private uint m_high;

		// Token: 0x04006F77 RID: 28535
		private uint m_low;
	}
}
