using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033D7 RID: 13271
	internal class ChangeBatchTelemetryItems
	{
		// Token: 0x0601F077 RID: 127095 RVA: 0x00AAF71C File Offset: 0x00AAD91C
		public ChangeBatchTelemetryItems()
		{
			this.ChangeBatchItems = new List<ChangeBatchTelemetryItem>();
		}

		// Token: 0x0601F078 RID: 127096 RVA: 0x00AAF72F File Offset: 0x00AAD92F
		public void AddItem(ChangeBatchTelemetryItem Item)
		{
			this.ChangeBatchItems.Add(Item);
		}

		// Token: 0x0601F079 RID: 127097 RVA: 0x00AAF8C4 File Offset: 0x00AADAC4
		public IEnumerable<ChangeBatchTelemetryItem> GetNextItem()
		{
			foreach (ChangeBatchTelemetryItem Item in this.ChangeBatchItems)
			{
				yield return Item;
			}
			yield break;
		}

		// Token: 0x1700A003 RID: 40963
		// (get) Token: 0x0601F07A RID: 127098 RVA: 0x00AAF8E1 File Offset: 0x00AADAE1
		public int Count
		{
			get
			{
				return this.ChangeBatchItems.Count;
			}
		}

		// Token: 0x0401999A RID: 104858
		private List<ChangeBatchTelemetryItem> ChangeBatchItems;
	}
}
