using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F14 RID: 12052
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MenuItemCollection : CollectionBase
	{
		// Token: 0x0601D23A RID: 119354 RVA: 0x009F8425 File Offset: 0x009F6625
		internal MenuItemCollection()
		{
		}

		// Token: 0x17009695 RID: 38549
		public MenuItem this[int index]
		{
			get
			{
				return (MenuItem)base.List[index];
			}
		}

		// Token: 0x0601D23C RID: 119356 RVA: 0x009F8440 File Offset: 0x009F6640
		public void Add(MenuItem menuItem)
		{
			base.List.Add(menuItem);
		}

		// Token: 0x0601D23D RID: 119357 RVA: 0x009F8450 File Offset: 0x009F6650
		public void AddRange(MenuItem[] menuItemsToAdd)
		{
			if (menuItemsToAdd == null)
			{
				throw new ArgumentNullException();
			}
			foreach (MenuItem menuItem in menuItemsToAdd)
			{
				base.List.Add(menuItem);
			}
		}

		// Token: 0x0601D23E RID: 119358 RVA: 0x009F8487 File Offset: 0x009F6687
		public bool Contains(MenuItem menuItem)
		{
			return base.List.Contains(menuItem);
		}

		// Token: 0x0601D23F RID: 119359 RVA: 0x009F8495 File Offset: 0x009F6695
		public int IndexOf(MenuItem menuItem)
		{
			return base.List.IndexOf(menuItem);
		}

		// Token: 0x0601D240 RID: 119360 RVA: 0x009F84A3 File Offset: 0x009F66A3
		public void Remove(MenuItem menuItem)
		{
			base.List.Remove(menuItem);
		}

		// Token: 0x0601D241 RID: 119361 RVA: 0x009F84B4 File Offset: 0x009F66B4
		public void Replace(MenuItem oldMenuItem, MenuItem newMenuItem)
		{
			int num = this.IndexOf(oldMenuItem);
			if (num != -1)
			{
				this.Insert(num, newMenuItem);
				base.List.Remove(oldMenuItem);
				return;
			}
			this.Add(newMenuItem);
		}

		// Token: 0x0601D242 RID: 119362 RVA: 0x009F84EC File Offset: 0x009F66EC
		public MenuItem ItemFromID(string menuItemID)
		{
			foreach (object obj in base.List)
			{
				MenuItem menuItem = (MenuItem)obj;
				if (menuItem.MenuID == menuItemID)
				{
					return menuItem;
				}
				if (menuItem.IsParent)
				{
					MenuItem menuItem2 = menuItem.MenuItems.ItemFromID(menuItemID);
					if (menuItem2 != null)
					{
						return menuItem2;
					}
				}
			}
			return null;
		}

		// Token: 0x0601D243 RID: 119363 RVA: 0x009F8574 File Offset: 0x009F6774
		public void CopyTo(MenuItem[] array, int index)
		{
			base.InnerList.CopyTo(0, array, index, base.InnerList.Count);
		}

		// Token: 0x0601D244 RID: 119364 RVA: 0x009F858F File Offset: 0x009F678F
		public new IEnumerator GetEnumerator()
		{
			return base.GetEnumerator();
		}

		// Token: 0x0601D245 RID: 119365 RVA: 0x009F8597 File Offset: 0x009F6797
		public void Insert(int index, MenuItem value)
		{
			base.InnerList.Insert(index, value);
		}
	}
}
