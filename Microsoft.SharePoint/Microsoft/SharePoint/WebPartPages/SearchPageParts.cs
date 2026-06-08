using System;
using System.Collections;
using System.Globalization;
using System.Threading;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EC5 RID: 11973
	internal class SearchPageParts : SearchResultTable
	{
		// Token: 0x170095D6 RID: 38358
		// (get) Token: 0x0601CF53 RID: 118611 RVA: 0x009E6B64 File Offset: 0x009E4D64
		private SPWebPartManager SPWebPartManager
		{
			get
			{
				return WebPartManager.GetCurrentWebPartManager(this.Page) as SPWebPartManager;
			}
		}

		// Token: 0x0601CF54 RID: 118612 RVA: 0x009E6B78 File Offset: 0x009E4D78
		public override int BrowseWebParts(int maxResults, int startAt)
		{
			SPWebPartManager spwebPartManager = this.SPWebPartManager;
			if (maxResults > 0)
			{
				this.EnsureChildControls();
				ArrayList arrayList = new ArrayList();
				base.FirstResultIndex = startAt;
				base.Browse = true;
				if (spwebPartManager.ClosedWebPartCount > 0)
				{
					foreach (object obj in spwebPartManager.ClosedWebParts)
					{
						WebPart webPart = (WebPart)obj;
						arrayList.Add(new SearchPageParts.PagePartsResult(spwebPartManager, webPart));
					}
				}
				arrayList.Sort();
				base.MoreResults = startAt + maxResults < arrayList.Count;
				arrayList = arrayList.GetRange(startAt, Math.Min(maxResults, arrayList.Count - startAt));
				base.SetResults((SearchResult[])arrayList.ToArray(typeof(SearchResult)));
			}
			return spwebPartManager.ClosedWebPartCount;
		}

		// Token: 0x0601CF55 RID: 118613 RVA: 0x009E6C5C File Offset: 0x009E4E5C
		public override int FindWebParts(string qryString, int maxResults, int startAt)
		{
			SPWebPartManager spwebPartManager = this.SPWebPartManager;
			base.Keywords = qryString;
			base.FirstResultIndex = startAt;
			ArrayList arrayList = new ArrayList();
			string[] array = qryString.Split(null);
			CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = array[i].ToUpper(currentUICulture);
			}
			if (spwebPartManager.ClosedWebPartCount > 0 && spwebPartManager.WebParts != null)
			{
				foreach (object obj in spwebPartManager.ClosedWebParts)
				{
					WebPart webPart = (WebPart)obj;
					if (array != null)
					{
						string text = webPart.Title.ToUpper(currentUICulture);
						string text2 = webPart.Description.ToUpper(currentUICulture);
						bool flag = false;
						SearchPageParts.PagePartsResult pagePartsResult = null;
						foreach (string text3 in array)
						{
							if (!string.IsNullOrEmpty(text3))
							{
								int num = base.SearchText(text, text3);
								int num2 = base.SearchText(text2, text3);
								int num3 = num * 12 + num2 * 10;
								if (num3 > 0)
								{
									if (!flag)
									{
										pagePartsResult = new SearchPageParts.PagePartsResult(spwebPartManager, webPart);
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
				}
			}
			int count = arrayList.Count;
			if (maxResults > 0)
			{
				base.MoreResults = startAt + maxResults < arrayList.Count;
				arrayList = arrayList.GetRange(startAt, Math.Min(maxResults, arrayList.Count - startAt));
				this.EnsureChildControls();
				arrayList.Sort();
				base.SetResults((SearchResult[])arrayList.ToArray(typeof(SearchResult)));
			}
			return count;
		}

		// Token: 0x0601CF56 RID: 118614 RVA: 0x009E6E2C File Offset: 0x009E502C
		protected override SearchResult CreateResult(string str)
		{
			return new SearchPageParts.PagePartsResult(str, this.SPWebPartManager);
		}

		// Token: 0x0601CF57 RID: 118615 RVA: 0x009E6E3C File Offset: 0x009E503C
		public override WebPart LoadWebPart(SearchResult result)
		{
			SearchPageParts.PagePartsResult pagePartsResult = result as SearchPageParts.PagePartsResult;
			if (pagePartsResult == null)
			{
				throw new ArgumentException("result");
			}
			SPWebPartManager spwebPartManager = this.SPWebPartManager;
			foreach (object obj in spwebPartManager.SupersetWebParts)
			{
				WebPart webPart = (WebPart)obj;
				if (WSSProps.GetStorageKey(webPart, spwebPartManager.AttachedProperties) == pagePartsResult.StorageKey)
				{
					return webPart;
				}
			}
			if (spwebPartManager.ClosedWebPartCount > 0)
			{
				foreach (object obj2 in spwebPartManager.ClosedWebParts)
				{
					WebPart webPart2 = (WebPart)obj2;
					if (WSSProps.GetStorageKey(webPart2, spwebPartManager.AttachedProperties) == pagePartsResult.StorageKey)
					{
						return webPart2;
					}
				}
			}
			return null;
		}

		// Token: 0x0601CF58 RID: 118616 RVA: 0x009E6F48 File Offset: 0x009E5148
		protected override void LoadResultsFromViewState()
		{
			if (this.ViewState["sr"] == null)
			{
				return;
			}
			if (base.Browse)
			{
				this.BrowseWebParts(10, base.FirstResultIndex);
				return;
			}
			this.FindWebParts(base.Keywords, 10, base.FirstResultIndex);
		}

		// Token: 0x02002EC6 RID: 11974
		private sealed class PagePartsResult : SearchResult
		{
			// Token: 0x170095D7 RID: 38359
			// (get) Token: 0x0601CF5A RID: 118618 RVA: 0x009E6F9D File Offset: 0x009E519D
			// (set) Token: 0x0601CF5B RID: 118619 RVA: 0x009E6FA5 File Offset: 0x009E51A5
			public Guid StorageKey
			{
				get
				{
					return this._storageKey;
				}
				set
				{
					this._storageKey = value;
					this.ID = "spp_" + this._storageKey.ToString("D");
				}
			}

			// Token: 0x0601CF5C RID: 118620 RVA: 0x009E6FD0 File Offset: 0x009E51D0
			public PagePartsResult(string str, SPWebPartManager spWebPartManager)
			{
				Guid guid = new Guid(str);
				WebPart webPart = null;
				ULS.ShipAssertTag(943285810U, ULSCat.msoulscat_WSS_WebParts, spWebPartManager.SPWebParts != null);
				foreach (object obj in spWebPartManager.SPWebParts)
				{
					WebPart webPart2 = (WebPart)obj;
					if (webPart2.StorageKey == guid)
					{
						webPart = webPart2;
						break;
					}
				}
				this.PagePartsResultCore(spWebPartManager, webPart);
			}

			// Token: 0x0601CF5D RID: 118621 RVA: 0x009E7078 File Offset: 0x009E5278
			public PagePartsResult(SPWebPartManager webPartManager, WebPart webPart)
			{
				this.PagePartsResultCore(webPartManager, webPart);
			}

			// Token: 0x0601CF5E RID: 118622 RVA: 0x009E7094 File Offset: 0x009E5294
			private void PagePartsResultCore(SPWebPartManager manager, WebPart webPart)
			{
				if (webPart == null)
				{
					throw new ArgumentException("webPart");
				}
				base.Title = webPart.Title;
				base.Description = webPart.Description;
				this.StorageKey = WSSProps.GetStorageKey(webPart, manager.AttachedProperties);
				this._resultType = SearchResultType.PagePart;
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

			// Token: 0x0601CF5F RID: 118623 RVA: 0x009E7170 File Offset: 0x009E5370
			public override string Serialize()
			{
				return this.StorageKey.ToString();
			}

			// Token: 0x0601CF60 RID: 118624 RVA: 0x009E7194 File Offset: 0x009E5394
			public override int CompareTo(object obj)
			{
				int num = base.CompareTo(obj);
				if (num == 0)
				{
					SearchPageParts.PagePartsResult pagePartsResult = obj as SearchPageParts.PagePartsResult;
					if (pagePartsResult == null)
					{
						throw new ArgumentException(WebPartPageResource.GetString("InvalidInstanceOfPagePartsResultError"), "obj");
					}
					num = this.StorageKey.CompareTo(pagePartsResult.StorageKey);
				}
				return num;
			}

			// Token: 0x040181A6 RID: 98726
			private Guid _storageKey = Guid.Empty;
		}
	}
}
