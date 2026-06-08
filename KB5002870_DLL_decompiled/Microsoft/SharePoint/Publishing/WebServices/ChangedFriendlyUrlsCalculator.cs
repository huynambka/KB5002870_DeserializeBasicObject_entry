using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Server.Search.Query;

namespace Microsoft.SharePoint.Publishing.WebServices;

internal class ChangedFriendlyUrlsCalculator
{
	private Guid siteId;

	private Guid webId;

	public ChangedFriendlyUrlsCalculator(Guid spSiteId, Guid spWebId)
	{
		siteId = spSiteId;
		webId = spWebId;
	}

	public List<IPageable> GetChangedFriendlyUrls()
	{
		List<IPageable> allFriendlyUrls = FriendlyUrlCrawlerService.GetAllFriendlyUrls(siteId, webId);
		Dictionary<string, bool> existingUrlsBySearch = GetExistingUrlsBySearch();
		foreach (IPageable item in allFriendlyUrls)
		{
			FriendlyUrlWrapper friendlyUrlWrapper = item as FriendlyUrlWrapper;
			if (existingUrlsBySearch.ContainsKey(friendlyUrlWrapper.FriendlyUrlNode.ServerRelativeUrl))
			{
				friendlyUrlWrapper.FriendlyUrlNode.TypeOfChange = ChangeType.Update;
				existingUrlsBySearch[friendlyUrlWrapper.FriendlyUrlNode.ServerRelativeUrl] = true;
			}
			else
			{
				friendlyUrlWrapper.FriendlyUrlNode.TypeOfChange = ChangeType.Add;
			}
		}
		foreach (KeyValuePair<string, bool> item2 in existingUrlsBySearch)
		{
			if (!item2.Value)
			{
				FriendlyUrlWrapper friendlyUrlWrapper2 = new FriendlyUrlWrapper();
				friendlyUrlWrapper2.FriendlyUrlNode = new FriendlyUrl();
				friendlyUrlWrapper2.FriendlyUrlNode.ServerRelativeUrl = item2.Key;
				friendlyUrlWrapper2.FriendlyUrlNode.TypeOfChange = ChangeType.Delete;
				friendlyUrlWrapper2.TermInternalId = 1;
				friendlyUrlWrapper2.TermSetInternalId = 1;
				allFriendlyUrls.Add(friendlyUrlWrapper2);
			}
		}
		return allFriendlyUrls;
	}

	private static KeywordQuery GetSearchQuery(SPWeb web)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		string text = "WebId:" + FriendlyUrlCrawlerService.GetUniqueIdForFriendlyUrl(web.ID);
		KeywordQuery val = new KeywordQuery(web.Site);
		((Query)val).QueryProperties.TrimDuplicates = false;
		((Query)val).QueryText = string.Format(CultureInfo.InvariantCulture, "{0} scope:\"All Sites\" Path:\"{1}\"", new object[2] { text, web.Url });
		((Query)val).ResultTypes = (ResultType)1;
		val.SelectProperties.Clear();
		val.SelectProperties.Add("Path");
		return val;
	}

	public Dictionary<string, bool> GetExistingUrlsBySearch()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		SPSite val = new SPSite(siteId);
		try
		{
			SPWeb val2 = val.OpenWeb(webId);
			try
			{
				KeywordQuery searchQuery = GetSearchQuery(val2);
				ResultTableCollection val3 = ((Query)searchQuery).Execute();
				if (val3.Count > 0)
				{
					ResultTable val4 = val3[(ResultType)1];
					DataRowCollection resultRows = val4.ResultRows;
					if (resultRows != null)
					{
						foreach (DataRow item in resultRows)
						{
							string text = (string)item["Path"];
							if (text != null)
							{
								text = CommonUtilities.GetServerRelativeUrlFromFullUrl(text);
								dictionary[text] = false;
							}
						}
					}
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return dictionary;
	}
}
