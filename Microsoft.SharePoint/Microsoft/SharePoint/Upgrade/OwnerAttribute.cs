using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200303D RID: 12349
	[AttributeUsage(AttributeTargets.Class)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class OwnerAttribute : Attribute
	{
		// Token: 0x170099BB RID: 39355
		// (get) Token: 0x0601DE74 RID: 122484 RVA: 0x00A5201D File Offset: 0x00A5021D
		public string Owner
		{
			get
			{
				return this.m_strOwner;
			}
		}

		// Token: 0x0601DE75 RID: 122485 RVA: 0x00A52025 File Offset: 0x00A50225
		public OwnerAttribute(string owner)
		{
			this.m_strOwner = owner;
		}

		// Token: 0x04019029 RID: 102441
		private string m_strOwner;
	}
}
