using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020014CD RID: 5325
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPLinkCollection : SPBaseCollection
	{
		// Token: 0x0600D801 RID: 55297 RVA: 0x00551C00 File Offset: 0x0054FE00
		internal SPLinkCollection(SPLinkCollectionPair lcp)
		{
			this.m_lcp = lcp;
		}

		// Token: 0x1700422E RID: 16942
		// (get) Token: 0x0600D802 RID: 55298 RVA: 0x00551C0F File Offset: 0x0054FE0F
		internal override bool IsDirty
		{
			get
			{
				return this.m_al == null;
			}
		}

		// Token: 0x1700422F RID: 16943
		public SPLink this[int index]
		{
			get
			{
				if (this.IsDirty)
				{
					this.Undirty();
				}
				return this.m_al[index];
			}
		}

		// Token: 0x17004230 RID: 16944
		// (get) Token: 0x0600D804 RID: 55300 RVA: 0x00551C32 File Offset: 0x0054FE32
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.IsDirty)
				{
					this.Undirty();
				}
				return this.m_al.Length;
			}
		}

		// Token: 0x0600D805 RID: 55301 RVA: 0x00551C4C File Offset: 0x0054FE4C
		internal void SetLinkInfo(SPWeb web, object[,] data, int cRows)
		{
			SPLink[] array = new SPLink[cRows];
			for (int i = 0; i < cRows; i++)
			{
				char c = (char)((int)data[0, i]);
				string text = data[1, i] as string;
				string text2 = data[2, i] as string;
				Guid guid = ((data[3, i] == null) ? Guid.Empty : ((Guid)data[3, i]));
				Guid guid2 = ((data[4, i] == null) ? Guid.Empty : ((Guid)data[4, i]));
				array[i] = new SPLink(web, c, text, text2, guid, guid2);
			}
			this.m_al = array;
		}

		// Token: 0x0600D806 RID: 55302 RVA: 0x00551CF6 File Offset: 0x0054FEF6
		internal void Dirty()
		{
			this.m_al = null;
		}

		// Token: 0x0600D807 RID: 55303 RVA: 0x00551CFF File Offset: 0x0054FEFF
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600D808 RID: 55304 RVA: 0x00551D08 File Offset: 0x0054FF08
		internal override void Undirty()
		{
			this.m_lcp.EnsureLinkInfo();
		}

		// Token: 0x0600D809 RID: 55305 RVA: 0x00551D15 File Offset: 0x0054FF15
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
		public void CopyTo(SPLink[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x04008834 RID: 34868
		private SPLinkCollectionPair m_lcp;

		// Token: 0x04008835 RID: 34869
		private SPLink[] m_al;
	}
}
