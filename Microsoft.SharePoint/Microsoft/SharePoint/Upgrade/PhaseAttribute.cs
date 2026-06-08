using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200303F RID: 12351
	[AttributeUsage(AttributeTargets.Class)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class PhaseAttribute : Attribute
	{
		// Token: 0x170099BD RID: 39357
		// (get) Token: 0x0601DE78 RID: 122488 RVA: 0x00A5204B File Offset: 0x00A5024B
		public int Phase
		{
			get
			{
				return this.m_nPhase;
			}
		}

		// Token: 0x0601DE79 RID: 122489 RVA: 0x00A52053 File Offset: 0x00A50253
		public PhaseAttribute(int phase)
		{
			this.m_nPhase = phase;
		}

		// Token: 0x0401902B RID: 102443
		private int m_nPhase;
	}
}
