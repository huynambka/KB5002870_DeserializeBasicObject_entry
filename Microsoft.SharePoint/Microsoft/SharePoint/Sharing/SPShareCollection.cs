using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001EAB RID: 7851
	internal class SPShareCollection : ICollection<SPShare>, IEnumerable<SPShare>, IEnumerable
	{
		// Token: 0x06013701 RID: 79617 RVA: 0x0077C6C8 File Offset: 0x0077A8C8
		public SPShareCollection()
		{
			this.shareCollection = new List<SPShare>();
		}

		// Token: 0x06013702 RID: 79618 RVA: 0x0077C6DB File Offset: 0x0077A8DB
		internal SPShareCollection(IEnumerable<SPShare> sharesList)
		{
			this.shareCollection = new List<SPShare>(sharesList);
		}

		// Token: 0x06013703 RID: 79619 RVA: 0x0077C6EF File Offset: 0x0077A8EF
		void ICollection<SPShare>.Add(SPShare item)
		{
			this.shareCollection.Add(item);
		}

		// Token: 0x06013704 RID: 79620 RVA: 0x0077C6FD File Offset: 0x0077A8FD
		void ICollection<SPShare>.Clear()
		{
			this.shareCollection.Clear();
		}

		// Token: 0x06013705 RID: 79621 RVA: 0x0077C70A File Offset: 0x0077A90A
		bool ICollection<SPShare>.Contains(SPShare item)
		{
			return this.shareCollection.Contains(item);
		}

		// Token: 0x06013706 RID: 79622 RVA: 0x0077C718 File Offset: 0x0077A918
		void ICollection<SPShare>.CopyTo(SPShare[] array, int arrayIndex)
		{
			this.shareCollection.CopyTo(array, arrayIndex);
		}

		// Token: 0x06013707 RID: 79623 RVA: 0x0077C727 File Offset: 0x0077A927
		bool ICollection<SPShare>.Remove(SPShare item)
		{
			return this.shareCollection.Remove(item);
		}

		// Token: 0x06013708 RID: 79624 RVA: 0x0077C735 File Offset: 0x0077A935
		IEnumerator<SPShare> IEnumerable<SPShare>.GetEnumerator()
		{
			return this.shareCollection.GetEnumerator();
		}

		// Token: 0x06013709 RID: 79625 RVA: 0x0077C747 File Offset: 0x0077A947
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.shareCollection.GetEnumerator();
		}

		// Token: 0x17005E67 RID: 24167
		// (get) Token: 0x0601370A RID: 79626 RVA: 0x0077C759 File Offset: 0x0077A959
		int ICollection<SPShare>.Count
		{
			get
			{
				return this.shareCollection.Count;
			}
		}

		// Token: 0x17005E68 RID: 24168
		// (get) Token: 0x0601370B RID: 79627 RVA: 0x0077C766 File Offset: 0x0077A966
		bool ICollection<SPShare>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0601370C RID: 79628 RVA: 0x0077C769 File Offset: 0x0077A969
		private IEnumerator GetEnumerator()
		{
			return this.shareCollection.GetEnumerator();
		}

		// Token: 0x0601370D RID: 79629 RVA: 0x0077C77B File Offset: 0x0077A97B
		public void Add(SPShare item)
		{
			this.shareCollection.Add(item);
		}

		// Token: 0x0601370E RID: 79630 RVA: 0x0077C789 File Offset: 0x0077A989
		public void Clear()
		{
			this.shareCollection.Clear();
		}

		// Token: 0x0601370F RID: 79631 RVA: 0x0077C796 File Offset: 0x0077A996
		public bool Contains(SPShare item)
		{
			return this.shareCollection.Contains(item);
		}

		// Token: 0x06013710 RID: 79632 RVA: 0x0077C7A4 File Offset: 0x0077A9A4
		public void CopyTo(SPShare[] array, int arrayIndex)
		{
			this.shareCollection.CopyTo(array, arrayIndex);
		}

		// Token: 0x06013711 RID: 79633 RVA: 0x0077C7B3 File Offset: 0x0077A9B3
		public bool Remove(SPShare item)
		{
			return this.shareCollection.Remove(item);
		}

		// Token: 0x17005E69 RID: 24169
		// (get) Token: 0x06013712 RID: 79634 RVA: 0x0077C7C1 File Offset: 0x0077A9C1
		public int Count
		{
			get
			{
				return this.shareCollection.Count;
			}
		}

		// Token: 0x17005E6A RID: 24170
		// (get) Token: 0x06013713 RID: 79635 RVA: 0x0077C7CE File Offset: 0x0077A9CE
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06013714 RID: 79636 RVA: 0x0077C7EC File Offset: 0x0077A9EC
		public bool ContainsShareId(Guid shareId)
		{
			return this.shareCollection.Exists((SPShare share) => share.Id == shareId);
		}

		// Token: 0x06013715 RID: 79637 RVA: 0x0077C838 File Offset: 0x0077AA38
		public SPShare FindShareById(Guid shareId)
		{
			return this.shareCollection.Find((SPShare share) => share.Id == shareId);
		}

		// Token: 0x06013716 RID: 79638 RVA: 0x0077C884 File Offset: 0x0077AA84
		public bool RemoveShareById(Guid shareId)
		{
			SPShare spshare = this.shareCollection.Find((SPShare share) => share.Id == shareId);
			return this.shareCollection.Remove(spshare);
		}

		// Token: 0x0400CACB RID: 51915
		private List<SPShare> shareCollection;
	}
}
