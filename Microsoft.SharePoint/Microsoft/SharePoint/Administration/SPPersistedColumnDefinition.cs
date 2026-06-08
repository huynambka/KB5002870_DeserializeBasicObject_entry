using System;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B9D RID: 2973
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPPersistedColumnDefinition : SPPersistedObject
	{
		// Token: 0x06007E36 RID: 32310 RVA: 0x003988B0 File Offset: 0x00396AB0
		public SPPersistedColumnDefinition(string name, SqlDbType type, int size, int order, int maxValue)
		{
			this.Name = name;
			base.Id = Guid.NewGuid();
			this.m_Type = type;
			this.m_Size = size;
			this.m_Order = order;
			this.m_MaxValue = maxValue;
		}

		// Token: 0x06007E37 RID: 32311 RVA: 0x003988E8 File Offset: 0x00396AE8
		public SPPersistedColumnDefinition()
		{
		}

		// Token: 0x170024C7 RID: 9415
		// (get) Token: 0x06007E38 RID: 32312 RVA: 0x003988F0 File Offset: 0x00396AF0
		// (set) Token: 0x06007E39 RID: 32313 RVA: 0x003988F8 File Offset: 0x00396AF8
		public SqlDbType Type
		{
			get
			{
				return this.m_Type;
			}
			internal set
			{
				this.m_Type = value;
			}
		}

		// Token: 0x170024C8 RID: 9416
		// (get) Token: 0x06007E3A RID: 32314 RVA: 0x00398901 File Offset: 0x00396B01
		// (set) Token: 0x06007E3B RID: 32315 RVA: 0x00398909 File Offset: 0x00396B09
		public int Size
		{
			get
			{
				return this.m_Size;
			}
			internal set
			{
				this.m_Size = value;
			}
		}

		// Token: 0x170024C9 RID: 9417
		// (get) Token: 0x06007E3C RID: 32316 RVA: 0x00398912 File Offset: 0x00396B12
		// (set) Token: 0x06007E3D RID: 32317 RVA: 0x0039891A File Offset: 0x00396B1A
		public int MaxValue
		{
			get
			{
				return this.m_MaxValue;
			}
			internal set
			{
				this.m_MaxValue = value;
			}
		}

		// Token: 0x170024CA RID: 9418
		// (get) Token: 0x06007E3E RID: 32318 RVA: 0x00398923 File Offset: 0x00396B23
		public int Order
		{
			get
			{
				return this.m_Order;
			}
		}

		// Token: 0x04004707 RID: 18183
		[Persisted]
		private SqlDbType m_Type;

		// Token: 0x04004708 RID: 18184
		[Persisted]
		private int m_Size;

		// Token: 0x04004709 RID: 18185
		[Persisted]
		private int m_Order;

		// Token: 0x0400470A RID: 18186
		[Persisted]
		private int m_MaxValue;
	}
}
