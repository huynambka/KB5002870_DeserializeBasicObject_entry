using System;
using System.Collections;
using System.Web.UI;

namespace Microsoft.SharePoint.Navigation
{
	// Token: 0x02001D2F RID: 7471
	internal class SPHierarchyNodeCollection : ArrayList, IHierarchicalEnumerable, IEnumerable
	{
		// Token: 0x060127C3 RID: 75715 RVA: 0x007182F2 File Offset: 0x007164F2
		public void CopyTo(SPHierarchyNode[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x060127C4 RID: 75716 RVA: 0x007182FC File Offset: 0x007164FC
		public int Add(SPHierarchyNode node)
		{
			return ((IList)this).Add(node);
		}

		// Token: 0x060127C5 RID: 75717 RVA: 0x00718305 File Offset: 0x00716505
		public bool Contains(SPHierarchyNode value)
		{
			return ((IList)this).Contains(value);
		}

		// Token: 0x060127C6 RID: 75718 RVA: 0x0071830E File Offset: 0x0071650E
		public void Insert(int index, SPHierarchyNode value)
		{
			((IList)this).Insert(index, value);
		}

		// Token: 0x060127C7 RID: 75719 RVA: 0x00718318 File Offset: 0x00716518
		public void Remove(SPHierarchyNode value)
		{
			((IList)this).Remove(value);
		}

		// Token: 0x060127C8 RID: 75720 RVA: 0x00718321 File Offset: 0x00716521
		public int IndexOf(SPHierarchyNode value)
		{
			return ((IList)this).IndexOf(value);
		}

		// Token: 0x170059C2 RID: 22978
		public SPHierarchyNode this[int index]
		{
			get
			{
				return (SPHierarchyNode)((IList)this)[index];
			}
			set
			{
				((IList)this)[index] = value;
			}
		}

		// Token: 0x060127CB RID: 75723 RVA: 0x00718342 File Offset: 0x00716542
		public IHierarchyData GetHierarchyData(object enumeratedItem)
		{
			return enumeratedItem as IHierarchyData;
		}
	}
}
