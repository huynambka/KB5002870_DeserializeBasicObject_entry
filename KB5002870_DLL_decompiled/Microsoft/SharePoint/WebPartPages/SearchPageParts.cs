using System;
using System.Collections;
using System.Globalization;
using System.Threading;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages;

internal class SearchPageParts : SearchResultTable
{
	private sealed class PagePartsResult : SearchResult
	{
		private Guid _storageKey = Guid.Empty;

		public Guid StorageKey
		{
			get
			{
				return _storageKey;
			}
			set
			{
				_storageKey = value;
				ID = "spp_" + _storageKey.ToString("D");
			}
		}

		public PagePartsResult(string str, SPWebPartManager spWebPartManager)
		{
			Guid guid = new Guid(str);
			WebPart webPart = null;
			ULS.ShipAssertTag(943285810u, ULSCat.msoulscat_WSS_WebParts, spWebPartManager.SPWebParts != null);
			foreach (WebPart sPWebPart in spWebPartManager.SPWebParts)
			{
				if (sPWebPart.StorageKey == guid)
				{
					webPart = sPWebPart;
					break;
				}
			}
			PagePartsResultCore(spWebPartManager, webPart);
		}

		public PagePartsResult(SPWebPartManager webPartManager, System.Web.UI.WebControls.WebParts.WebPart webPart)
		{
			PagePartsResultCore(webPartManager, webPart);
		}

		private void PagePartsResultCore(SPWebPartManager manager, System.Web.UI.WebControls.WebParts.WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentException("webPart");
			}
			base.Title = webPart.Title;
			base.Description = webPart.Description;
			StorageKey = WSSProps.GetStorageKey(webPart, manager.AttachedProperties);
			_resultType = SearchResultType.PagePart;
			base.PreferredZoneID = manager.GetZoneID(webPart);
			if (webPart is ErrorWebPart)
			{
				base.PartImageLink = Utility.MakeLayoutsRootServerRelative("images/wperror.gif");
				base.Title = WebPartPageResource.GetString("ErrorPagePart");
			}
			else if (!string.IsNullOrEmpty(webPart.CatalogIconImageUrl))
			{
				if (manager != null)
				{
					base.PartImageLink = SPWebPartManager.ReplaceTokens(manager.GetHttpContext(), manager.Web, webPart, webPart.CatalogIconImageUrl);
				}
				else
				{
					base.PartImageLink = webPart.CatalogIconImageUrl;
				}
			}
			base.DisableZoneChooser = !manager.GetEffectiveAllowZoneChange(webPart) || webPart is ErrorWebPart;
		}

		public override string Serialize()
		{
			return StorageKey.ToString();
		}

		public override int CompareTo(object obj)
		{
			int num = base.CompareTo(obj);
			if (num == 0)
			{
				if (!(obj is PagePartsResult pagePartsResult))
				{
					throw new ArgumentException(WebPartPageResource.GetString("InvalidInstanceOfPagePartsResultError"), "obj");
				}
				num = StorageKey.CompareTo(pagePartsResult.StorageKey);
			}
			return num;
		}
	}

	private SPWebPartManager SPWebPartManager => WebPartManager.GetCurrentWebPartManager(Page) as SPWebPartManager;

	public override int BrowseWebParts(int maxResults, int startAt)
	{
		SPWebPartManager sPWebPartManager = SPWebPartManager;
		if (maxResults > 0)
		{
			EnsureChildControls();
			ArrayList arrayList = new ArrayList();
			base.FirstResultIndex = startAt;
			base.Browse = true;
			if (sPWebPartManager.ClosedWebPartCount > 0)
			{
				foreach (System.Web.UI.WebControls.WebParts.WebPart closedWebPart in sPWebPartManager.ClosedWebParts)
				{
					arrayList.Add(new PagePartsResult(sPWebPartManager, closedWebPart));
				}
			}
			arrayList.Sort();
			base.MoreResults = startAt + maxResults < arrayList.Count;
			arrayList = arrayList.GetRange(startAt, Math.Min(maxResults, arrayList.Count - startAt));
			SetResults((SearchResult[])arrayList.ToArray(typeof(SearchResult)));
		}
		return sPWebPartManager.ClosedWebPartCount;
	}

	public override int FindWebParts(string qryString, int maxResults, int startAt)
	{
		SPWebPartManager sPWebPartManager = SPWebPartManager;
		base.Keywords = qryString;
		base.FirstResultIndex = startAt;
		ArrayList arrayList = new ArrayList();
		string[] array = qryString.Split(null);
		CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = array[i].ToUpper(currentUICulture);
		}
		if (sPWebPartManager.ClosedWebPartCount > 0 && sPWebPartManager.WebParts != null)
		{
			foreach (System.Web.UI.WebControls.WebParts.WebPart closedWebPart in sPWebPartManager.ClosedWebParts)
			{
				if (array == null)
				{
					continue;
				}
				string text = closedWebPart.Title.ToUpper(currentUICulture);
				string text2 = closedWebPart.Description.ToUpper(currentUICulture);
				bool flag = false;
				PagePartsResult pagePartsResult = null;
				string[] array2 = array;
				foreach (string text3 in array2)
				{
					if (string.IsNullOrEmpty(text3))
					{
						continue;
					}
					int num = SearchText(text, text3);
					int num2 = SearchText(text2, text3);
					int num3 = num * 12 + num2 * 10;
					if (num3 > 0)
					{
						if (!flag)
						{
							pagePartsResult = new PagePartsResult(sPWebPartManager, closedWebPart);
							pagePartsResult.Score = num3;
							arrayList.Add(pagePartsResult);
							flag = true;
						}
						else
						{
							pagePartsResult.Score += num3;
						}
					}
				}
			}
		}
		int count = arrayList.Count;
		if (maxResults > 0)
		{
			base.MoreResults = startAt + maxResults < arrayList.Count;
			arrayList = arrayList.GetRange(startAt, Math.Min(maxResults, arrayList.Count - startAt));
			EnsureChildControls();
			arrayList.Sort();
			SetResults((SearchResult[])arrayList.ToArray(typeof(SearchResult)));
		}
		return count;
	}

	protected override SearchResult CreateResult(string str)
	{
		return new PagePartsResult(str, SPWebPartManager);
	}

	public override System.Web.UI.WebControls.WebParts.WebPart LoadWebPart(SearchResult result)
	{
		if (!(result is PagePartsResult pagePartsResult))
		{
			throw new ArgumentException("result");
		}
		SPWebPartManager sPWebPartManager = SPWebPartManager;
		foreach (System.Web.UI.WebControls.WebParts.WebPart supersetWebPart in sPWebPartManager.SupersetWebParts)
		{
			if (WSSProps.GetStorageKey(supersetWebPart, sPWebPartManager.AttachedProperties) == pagePartsResult.StorageKey)
			{
				return supersetWebPart;
			}
		}
		if (sPWebPartManager.ClosedWebPartCount > 0)
		{
			foreach (System.Web.UI.WebControls.WebParts.WebPart closedWebPart in sPWebPartManager.ClosedWebParts)
			{
				if (WSSProps.GetStorageKey(closedWebPart, sPWebPartManager.AttachedProperties) == pagePartsResult.StorageKey)
				{
					return closedWebPart;
				}
			}
		}
		return null;
	}

	protected override void LoadResultsFromViewState()
	{
		if (ViewState["sr"] != null)
		{
			if (base.Browse)
			{
				BrowseWebParts(10, base.FirstResultIndex);
			}
			else
			{
				FindWebParts(base.Keywords, 10, base.FirstResultIndex);
			}
		}
	}
}
