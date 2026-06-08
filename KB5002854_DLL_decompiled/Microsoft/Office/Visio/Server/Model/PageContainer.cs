using System;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class PageContainer : Container<Page>
{
	internal PageContainer()
	{
	}

	internal PageContainer(PageContainer source)
		: base((Container<Page>)source)
	{
	}

	internal static void Clone(Document document, Document documentClone)
	{
		PageContainer pages = document.Pages;
		PageContainer pages2 = documentClone.Pages;
		checked
		{
			for (int i = 0; i < pages.Count; i++)
			{
				pages2.Add(Page.Clone(pages[i], documentClone));
			}
			for (int j = 0; j < pages.Count; j++)
			{
				Page item = pages[j].BackgroundPage;
				if (item != null)
				{
					if (!pages2.IdTable.TryGetItem(item.ID, out item))
					{
						throw new InvalidOperationException();
					}
					pages2[j].BackgroundPage = item;
				}
			}
		}
	}

	internal static PageContainer CloneAssociatedPages(Document document, Document documentClone, Page page)
	{
		Dictionary<long, Page> dictionary = new Dictionary<long, Page>();
		Page value;
		do
		{
			value = Page.Clone(page, documentClone);
			dictionary.Add(page.ID, value);
			page = page.BackgroundPage;
		}
		while (page != null);
		PageContainer pages = document.Pages;
		PageContainer pages2 = documentClone.Pages;
		for (int i = 0; i < pages.Count; i = checked(i + 1))
		{
			page = pages[i];
			if (dictionary.TryGetValue(page.ID, out value))
			{
				pages2.Add(value);
				page = page.BackgroundPage;
				if (page != null)
				{
					if (!dictionary.TryGetValue(page.ID, out page))
					{
						throw new InvalidOperationException();
					}
					value.BackgroundPage = page;
				}
			}
			else
			{
				pages2.Add(page);
			}
		}
		return pages2;
	}
}
