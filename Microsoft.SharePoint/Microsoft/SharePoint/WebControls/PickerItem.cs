using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023DF RID: 9183
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class PickerItem
	{
		// Token: 0x060168F9 RID: 92409 RVA: 0x008A0EB5 File Offset: 0x0089F0B5
		internal PickerItem()
		{
		}

		// Token: 0x060168FA RID: 92410 RVA: 0x008A0EBD File Offset: 0x0089F0BD
		internal PickerItem(int order, string id, string name, string descriptionHtml, string group)
		{
			this.m_order = order;
			this.m_id = id;
			this.m_name = name;
			this.m_descriptionHtml = descriptionHtml;
			this.m_group = group;
		}

		// Token: 0x17006C27 RID: 27687
		// (get) Token: 0x060168FB RID: 92411 RVA: 0x008A0EEA File Offset: 0x0089F0EA
		public int Order
		{
			get
			{
				return this.m_order;
			}
		}

		// Token: 0x17006C28 RID: 27688
		// (get) Token: 0x060168FC RID: 92412 RVA: 0x008A0EF2 File Offset: 0x0089F0F2
		public string Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x17006C29 RID: 27689
		// (get) Token: 0x060168FD RID: 92413 RVA: 0x008A0EFA File Offset: 0x0089F0FA
		public string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x17006C2A RID: 27690
		// (get) Token: 0x060168FE RID: 92414 RVA: 0x008A0F02 File Offset: 0x0089F102
		public string DescriptionHtml
		{
			get
			{
				return this.m_descriptionHtml;
			}
		}

		// Token: 0x17006C2B RID: 27691
		// (get) Token: 0x060168FF RID: 92415 RVA: 0x008A0F0A File Offset: 0x0089F10A
		public string Group
		{
			get
			{
				return this.m_group;
			}
		}

		// Token: 0x0400E6BA RID: 59066
		private int m_order;

		// Token: 0x0400E6BB RID: 59067
		private string m_id;

		// Token: 0x0400E6BC RID: 59068
		private string m_name;

		// Token: 0x0400E6BD RID: 59069
		private string m_descriptionHtml;

		// Token: 0x0400E6BE RID: 59070
		private string m_group;
	}
}
