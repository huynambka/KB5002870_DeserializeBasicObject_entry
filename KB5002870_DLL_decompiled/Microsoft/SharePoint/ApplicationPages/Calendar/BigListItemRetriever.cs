using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal static class BigListItemRetriever
{
	private const string c_maxItemIdQuery = "<OrderBy><FieldRef Ascending='FALSE' Name='ID' /></OrderBy>";

	internal static IEnumerable<SPItem> Retrieve(SPList list, SPQuery query)
	{
		try
		{
			IEnumerable<SPItem> source = list.GetItems(query).Cast<SPItem>();
			source.Count();
			return source.Cast<SPItem>();
		}
		catch (SPQueryThrottledException ex)
		{
			ULS.SendTraceTag(1668182836u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to retrieve list items by big list threshold, please reduce list items from the list. {0}", ex.Message);
		}
		List<SPItem> list2 = new List<SPItem>();
		long num = list.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation;
		long num2 = RetrieveMaxItemId(list);
		long num3 = 1L;
		long num4 = num;
		while (num3 <= num2)
		{
			SPQuery sPQuery = new SPQuery(query);
			sPQuery.Query = WhereQueryModifier.AppendIDRange(query.Query, num3, num4);
			sPQuery.ItemIdQuery = true;
			IEnumerable<SPItem> collection = list.GetItems(sPQuery).Cast<SPItem>();
			list2.AddRange(collection);
			num3 = num4;
			num4 += num;
			if (query.RowLimit != 0 && query.RowLimit < int.MaxValue && list2.Count >= query.RowLimit)
			{
				return list2.Take((int)query.RowLimit);
			}
		}
		return list2;
	}

	private static int RetrieveMaxItemId(SPList list)
	{
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<OrderBy><FieldRef Ascending='FALSE' Name='ID' /></OrderBy>";
		sPQuery.RowLimit = 1u;
		SPListItemCollection items = list.GetItems(sPQuery);
		if (items.Count == 1)
		{
			return items[0].ID;
		}
		return 0;
	}
}
