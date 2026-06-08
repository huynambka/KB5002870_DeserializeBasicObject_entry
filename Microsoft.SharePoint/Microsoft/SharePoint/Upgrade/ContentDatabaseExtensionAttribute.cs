using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003044 RID: 12356
	[AttributeUsage(AttributeTargets.Class)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ContentDatabaseExtensionAttribute : Attribute
	{
		// Token: 0x170099C8 RID: 39368
		// (get) Token: 0x0601DE92 RID: 122514 RVA: 0x00A52211 File Offset: 0x00A50411
		public Type ContentDatabaseExtensionType
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x0601DE93 RID: 122515 RVA: 0x00A52219 File Offset: 0x00A50419
		public ContentDatabaseExtensionAttribute(Type type)
		{
			this.m_type = type;
		}

		// Token: 0x04019035 RID: 102453
		private Type m_type;
	}
}
