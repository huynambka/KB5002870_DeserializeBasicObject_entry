using System;
using System.Collections;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DF5 RID: 11765
	internal sealed class HashSet
	{
		// Token: 0x0601C862 RID: 116834 RVA: 0x009BE7D2 File Offset: 0x009BC9D2
		public HashSet()
		{
			this._items = new Hashtable();
		}

		// Token: 0x0601C863 RID: 116835 RVA: 0x009BE7E5 File Offset: 0x009BC9E5
		public bool Add(object item)
		{
			if (this._items.ContainsKey(item))
			{
				return true;
			}
			this._items.Add(item, item);
			return false;
		}

		// Token: 0x0601C864 RID: 116836 RVA: 0x009BE805 File Offset: 0x009BCA05
		public bool Contains(object item)
		{
			return this._items.ContainsKey(item);
		}

		// Token: 0x04017C62 RID: 97378
		private Hashtable _items;
	}
}
