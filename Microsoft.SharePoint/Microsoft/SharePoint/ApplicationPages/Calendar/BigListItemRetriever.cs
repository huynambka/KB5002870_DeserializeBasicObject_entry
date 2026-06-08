using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D97 RID: 3479
	internal static class BigListItemRetriever
	{
		// Token: 0x060095FB RID: 38395 RVA: 0x00404B58 File Offset: 0x00402D58
		internal static IEnumerable<SPItem> Retrieve(SPList list, SPQuery query)
		{
			try
			{
				IEnumerable<SPItem> enumerable = list.GetItems(query).Cast<SPItem>();
				enumerable.Count<SPItem>();
				return enumerable.Cast<SPItem>();
			}
			catch (SPQueryThrottledException ex)
			{
				ULS.SendTraceTag(1668182836U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to retrieve list items by big list threshold, please reduce list items from the list. {0}", new object[] { ex.Message });
			}
			List<SPItem> list2 = new List<SPItem>();
			long num = (long)((ulong)list.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation);
			long num2 = (long)BigListItemRetriever.RetrieveMaxItemId(list);
			long num3 = 1L;
			long num4 = num;
			while (num3 <= num2)
			{
				IEnumerable<SPItem> enumerable2 = list.GetItems(new SPQuery(query)
				{
					Query = WhereQueryModifier.AppendIDRange(query.Query, num3, num4),
					ItemIdQuery = true
				}).Cast<SPItem>();
				list2.AddRange(enumerable2);
				num3 = num4;
				num4 += num;
				if (query.RowLimit > 0U && query.RowLimit < 2147483647U && (long)list2.Count >= (long)((ulong)query.RowLimit))
				{
					return list2.Take<SPItem>((int)query.RowLimit);
				}
			}
			return list2;
		}

		// Token: 0x060095FC RID: 38396 RVA: 0x00404C78 File Offset: 0x00402E78
		private static int RetrieveMaxItemId(SPList list)
		{
			SPListItemCollection items = list.GetItems(new SPQuery
			{
				Query = "<OrderBy><FieldRef Ascending='FALSE' Name='ID' /></OrderBy>",
				RowLimit = 1U
			});
			if (items.Count == 1)
			{
				return items[0].ID;
			}
			return 0;
		}

		// Token: 0x04005381 RID: 21377
		private const string c_maxItemIdQuery = "<OrderBy><FieldRef Ascending='FALSE' Name='ID' /></OrderBy>";
	}
}
