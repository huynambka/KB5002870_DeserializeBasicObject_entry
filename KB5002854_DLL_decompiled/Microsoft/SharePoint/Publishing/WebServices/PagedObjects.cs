using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.WebServices;

internal class PagedObjects<T> where T : IPageable
{
	private const int DefaultPageSize = 2000;

	private List<IPageable> listToPage;

	private int pageSize;

	internal PagedObjects(List<IPageable> list, int currentPageSize)
	{
		CommonUtilities.ConfirmNotNull(list, "list");
		if (currentPageSize < 1)
		{
			ULS.SendTraceTag(901207u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PagedObjects : Page size {0} is less than 1. Setting page size to default = '{1}'", currentPageSize, 2000);
			pageSize = 2000;
		}
		else
		{
			pageSize = currentPageSize;
		}
		ULS.SendTraceTag(901208u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "Constructing PagedObjects. List size = {0}, pageSize = {1}", list.Count, currentPageSize);
		listToPage = list;
		listToPage.Sort();
	}

	internal List<IPageable> GetNextPage(ref long lastPageId)
	{
		ULS.SendTraceTag(901209u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "GetNextPage : lastPageId = '{0}'.", lastPageId);
		List<IPageable> list = new List<IPageable>(pageSize);
		long num = lastPageId;
		int num2 = 0;
		bool flag = true;
		foreach (IPageable item in listToPage)
		{
			if (item.PagingId > num)
			{
				if (num2 >= pageSize && lastPageId != item.PagingId)
				{
					ULS.SendTraceTag(901210u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "GetNextPage : Page Full now returning '{0}' items on this page.", list.Count);
					flag = false;
					break;
				}
				list.Add(item);
				lastPageId = item.PagingId;
				num2 = checked(num2 + 1);
			}
		}
		if (num2 == 0)
		{
			ULS.SendTraceTag(901211u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GetNextPage : No Items found on this page. lastPageId = '{0}'.", lastPageId);
			list = null;
		}
		if (flag)
		{
			ULS.SendTraceTag(901212u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GetNextPage : Returning last page.'{0}' items on this page'.", list?.Count ?? 0);
			lastPageId = 0L;
		}
		return list;
	}
}
