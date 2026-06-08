using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Search.Query;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Help
{
	// Token: 0x02001AED RID: 6893
	internal class SPQueryProvider : IDisposable
	{
		// Token: 0x06011285 RID: 70277 RVA: 0x006A72AC File Offset: 0x006A54AC
		public SPQueryProvider(Uri helpList, uint lcid)
		{
			this.m_siteCollection = new SPSite(SPFarm.Local, helpList, true);
			this.m_web = this.m_siteCollection.OpenWeb(helpList.AbsoluteUri);
			this.m_helpList = this.m_web.GetList(helpList.AbsoluteUri);
			this.m_lcid = lcid;
			this.m_helpItemsCache = new Dictionary<string, SPListItem>();
		}

		// Token: 0x06011286 RID: 70278 RVA: 0x006A7324 File Offset: 0x006A5524
		public SPQueryProvider(SPAssetKey key, uint lcid)
		{
			this.m_siteCollection = new SPSite(key.SiteId);
			this.m_web = this.m_siteCollection.OpenWeb(key.HelpAssetUrl, false);
			this.m_helpList = this.m_web.GetList(key.HelpAssetUrl);
			this.m_lcid = lcid;
			this.m_helpItemsCache = new Dictionary<string, SPListItem>();
		}

		// Token: 0x06011287 RID: 70279 RVA: 0x006A739C File Offset: 0x006A559C
		public void Dispose()
		{
			if (this.m_web != null)
			{
				this.m_web.Dispose();
				this.m_web = null;
			}
			if (this.m_siteCollection != null)
			{
				this.m_siteCollection.Dispose();
				this.m_siteCollection = null;
			}
			if (this.m_helpCollectionsForLocale != null)
			{
				this.m_helpCollectionsForLocale.Clear();
			}
			if (this.m_sortedHelpCollections != null)
			{
				this.m_sortedHelpCollections.Clear();
			}
			if (this.m_helpItemsCache != null)
			{
				this.m_helpItemsCache.Clear();
			}
		}

		// Token: 0x06011288 RID: 70280 RVA: 0x006A7418 File Offset: 0x006A5618
		private List<SPListItem> GetAllHelpCollectionFolders()
		{
			if (this.m_sortedHelpCollections != null)
			{
				return this.m_sortedHelpCollections;
			}
			this.m_sortedHelpCollections = new List<SPListItem>();
			SPQuery spquery = new SPQuery();
			spquery.Query = "<OrderBy><FieldRef Name=\"Title\" Ascending=\"TRUE\"></FieldRef></OrderBy>";
			spquery.RowLimit = 2000U;
			spquery.Folder = this.m_helpList.RootFolder;
			SPListItemCollection items = this.m_helpList.GetItems(spquery);
			SPContentTypeId spcontentTypeId = new SPContentTypeId("0x01200096501358E9504b1a98FE7E8AC436060F");
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				if (splistItem.ContentTypeId.IsChildOf(spcontentTypeId))
				{
					this.m_sortedHelpCollections.Add(splistItem);
				}
			}
			return this.m_sortedHelpCollections;
		}

		// Token: 0x06011289 RID: 70281 RVA: 0x006A74F0 File Offset: 0x006A56F0
		private static List<string> GetHelpCollectionLocales(SPListItem helpCollection)
		{
			if (helpCollection == null)
			{
				throw new ArgumentNullException("helpCollection");
			}
			string[] array = new string[] { ";#" };
			string text = helpCollection["HelpLocaleId"].ToString();
			List<string> list = new List<string>();
			if (string.IsNullOrEmpty(text))
			{
				return list;
			}
			list.AddRange(text.Split(array, StringSplitOptions.RemoveEmptyEntries));
			for (int i = 0; i < list.Count; i++)
			{
				if (!string.IsNullOrEmpty(list[i]))
				{
					list[i] = list[i].Trim();
				}
			}
			return list;
		}

		// Token: 0x0601128A RID: 70282 RVA: 0x006A7584 File Offset: 0x006A5784
		private Dictionary<string, SPListItem> GetHelpCollectionsForLocale(string[] enabledProductKeys, string[] disabledProductKeys)
		{
			if (this.m_helpCollectionsForLocale != null)
			{
				return this.m_helpCollectionsForLocale;
			}
			this.m_helpCollectionsForLocale = new Dictionary<string, SPListItem>();
			Hashtable hashtable = new Hashtable();
			if (enabledProductKeys != null)
			{
				foreach (string text in enabledProductKeys)
				{
					if (!string.IsNullOrEmpty(text))
					{
						hashtable.Add(text, null);
					}
				}
			}
			Hashtable hashtable2 = new Hashtable();
			if (disabledProductKeys != null)
			{
				foreach (string text2 in disabledProductKeys)
				{
					if (!string.IsNullOrEmpty(text2))
					{
						hashtable2.Add(text2, null);
					}
				}
			}
			List<SPListItem> allHelpCollectionFolders = this.GetAllHelpCollectionFolders();
			List<SPListItem> list = new List<SPListItem>(2);
			foreach (SPListItem splistItem in allHelpCollectionFolders)
			{
				if (splistItem != null && SPQueryProvider.ShowForCompatibilityLevel(splistItem) && splistItem["HelpLocaleId"] != null)
				{
					List<string> helpCollectionLocales = SPQueryProvider.GetHelpCollectionLocales(splistItem);
					for (int k = 0; k < helpCollectionLocales.Count; k++)
					{
						if (!string.IsNullOrEmpty(helpCollectionLocales[k]))
						{
							helpCollectionLocales[k] = helpCollectionLocales[k].Trim();
						}
					}
					if ((helpCollectionLocales.Contains(this.m_lcid.ToString(CultureInfo.InvariantCulture)) || helpCollectionLocales.Contains(0U.ToString(CultureInfo.InvariantCulture))) && splistItem["HelpCollectionProduct"] != null)
					{
						string text3 = splistItem["HelpCollectionProduct"].ToString();
						if (!hashtable2.ContainsKey(text3))
						{
							bool flag = false;
							if (splistItem["HelpCollectionIsOnByDefault"] != null)
							{
								string text4 = splistItem["HelpCollectionIsOnByDefault"].ToString();
								if (!bool.TryParse(text4, out flag))
								{
									flag = false;
								}
							}
							if (flag)
							{
								if (this.m_helpCollectionsForLocale.ContainsKey(text3))
								{
									list.Add(splistItem);
									list.Add(this.m_helpCollectionsForLocale[text3]);
									SPListItem splistItem2 = SPQueryProvider.ResolveCollectionsApplyingToSameProductAndCulture(list);
									this.m_helpCollectionsForLocale[text3] = splistItem2;
									list.Clear();
								}
								else
								{
									this.m_helpCollectionsForLocale.Add(text3, splistItem);
								}
							}
							else if (hashtable.ContainsKey(text3))
							{
								if (this.m_helpCollectionsForLocale.ContainsKey(text3))
								{
									list.Add(splistItem);
									list.Add(this.m_helpCollectionsForLocale[text3]);
									SPListItem splistItem3 = SPQueryProvider.ResolveCollectionsApplyingToSameProductAndCulture(list);
									this.m_helpCollectionsForLocale[text3] = splistItem3;
									list.Clear();
								}
								else
								{
									this.m_helpCollectionsForLocale.Add(text3, splistItem);
								}
							}
						}
					}
				}
			}
			return this.m_helpCollectionsForLocale;
		}

		// Token: 0x0601128B RID: 70283 RVA: 0x006A7844 File Offset: 0x006A5A44
		private static SPListItem ResolveCollectionsApplyingToSameProductAndCulture(List<SPListItem> helpCollectionFolders)
		{
			if (helpCollectionFolders.Count > 2)
			{
				return helpCollectionFolders[0];
			}
			string text = (string)helpCollectionFolders[0]["HelpCollectionId"];
			string text2 = (string)helpCollectionFolders[1]["HelpCollectionId"];
			string text3 = (string)helpCollectionFolders[0]["HelpCollectionsOverride"];
			string text4 = (string)helpCollectionFolders[1]["HelpCollectionsOverride"];
			if (!string.IsNullOrEmpty(text3) && text3.Contains(text2))
			{
				return helpCollectionFolders[0];
			}
			if (!string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text2) && text3.Contains(text2))
			{
				return helpCollectionFolders[0];
			}
			if (!string.IsNullOrEmpty(text4) && !string.IsNullOrEmpty(text) && text4.Contains(text))
			{
				return helpCollectionFolders[1];
			}
			int? num = (int?)helpCollectionFolders[0]["HelpCollectionVersion"];
			int? num2 = (int?)helpCollectionFolders[1]["HelpCollectionVersion"];
			if (num != null && num == SPUtility.ContextCompatibilityLevel)
			{
				return helpCollectionFolders[0];
			}
			if (num2 != null && num2 == SPUtility.ContextCompatibilityLevel)
			{
				return helpCollectionFolders[1];
			}
			return SPQueryProvider.GetHelpCollectionWithNarrowerLocaleScope(helpCollectionFolders[0], helpCollectionFolders[1]);
		}

		// Token: 0x0601128C RID: 70284 RVA: 0x006A79C4 File Offset: 0x006A5BC4
		private static SPListItem GetHelpCollectionWithNarrowerLocaleScope(SPListItem firstCollection, SPListItem secondCollection)
		{
			List<string> helpCollectionLocales = SPQueryProvider.GetHelpCollectionLocales(firstCollection);
			List<string> helpCollectionLocales2 = SPQueryProvider.GetHelpCollectionLocales(secondCollection);
			string text = 0U.ToString(CultureInfo.InvariantCulture);
			if (helpCollectionLocales.Contains(text))
			{
				if (!helpCollectionLocales2.Contains(text))
				{
					return secondCollection;
				}
				if (helpCollectionLocales.Count < helpCollectionLocales2.Count)
				{
					return firstCollection;
				}
				return secondCollection;
			}
			else
			{
				if (helpCollectionLocales2.Contains(text))
				{
					return firstCollection;
				}
				if (helpCollectionLocales.Count < helpCollectionLocales2.Count)
				{
					return firstCollection;
				}
				return secondCollection;
			}
		}

		// Token: 0x0601128D RID: 70285 RVA: 0x006A7A30 File Offset: 0x006A5C30
		public DataTable GetHelpCollectionByKeyword(string[] queryViewFields, string productName, string[] enabledProductKeys, string[] disabledProductKeys)
		{
			DataTable dataTable = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
			Dictionary<string, SPListItem> helpCollectionsForLocale = this.GetHelpCollectionsForLocale(enabledProductKeys, disabledProductKeys);
			if (helpCollectionsForLocale.Count == 0)
			{
				throw new ArgumentException(SPResource.GetVersionedString15("HelpNoCollectionFoundForLocale", new object[] { "\n\n" }));
			}
			if (!helpCollectionsForLocale.ContainsKey(productName))
			{
				return dataTable;
			}
			SPQueryProviderHelper.AddAssetInfoToTable(helpCollectionsForLocale[productName], queryViewFields, dataTable, this.m_siteCollection.ID);
			return dataTable;
		}

		// Token: 0x0601128E RID: 70286 RVA: 0x006A7A9C File Offset: 0x006A5C9C
		public DataTable GetEnabledHelpCollections(string[] queryViewFields, string[] enabledProductKeys, string[] disabledProductKeys)
		{
			DataTable dataTable = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
			Dictionary<string, SPListItem> helpCollectionsForLocale = this.GetHelpCollectionsForLocale(enabledProductKeys, disabledProductKeys);
			if (helpCollectionsForLocale.Count == 0)
			{
				throw new ArgumentException(SPResource.GetVersionedString15("HelpNoCollectionFoundForLocale", new object[] { "\n\n" }));
			}
			foreach (KeyValuePair<string, SPListItem> keyValuePair in helpCollectionsForLocale)
			{
				SPQueryProviderHelper.AddAssetInfoToTable(keyValuePair.Value, queryViewFields, dataTable, this.m_siteCollection.ID);
			}
			return dataTable;
		}

		// Token: 0x0601128F RID: 70287 RVA: 0x006A7B38 File Offset: 0x006A5D38
		public DataTable GetHelpCollectionsForAllProducts(string[] queryViewFields, out string[] optOutCollections)
		{
			optOutCollections = null;
			DataTable dataTable = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
			List<SPListItem> allHelpCollectionFolders = this.GetAllHelpCollectionFolders();
			Dictionary<string, SPListItem> dictionary = new Dictionary<string, SPListItem>();
			List<SPListItem> list = new List<SPListItem>(2);
			List<string> list2 = new List<string>();
			foreach (SPListItem splistItem in allHelpCollectionFolders)
			{
				if (splistItem != null && SPQueryProvider.ShowForCompatibilityLevel(splistItem) && splistItem["HelpCollectionProduct"] != null)
				{
					string text = splistItem["HelpCollectionProduct"].ToString();
					bool flag = false;
					if (splistItem["HelpCollectionIsOnByDefault"] != null)
					{
						string text2 = splistItem["HelpCollectionIsOnByDefault"].ToString();
						if (!bool.TryParse(text2, out flag))
						{
							flag = false;
						}
					}
					if (flag && !list2.Contains(text))
					{
						list2.Add(text);
					}
					if (dictionary.ContainsKey(text))
					{
						if (dictionary[text] == null)
						{
							dictionary[text] = splistItem;
						}
						else
						{
							List<string> helpCollectionLocales = SPQueryProvider.GetHelpCollectionLocales(dictionary[text]);
							List<string> helpCollectionLocales2 = SPQueryProvider.GetHelpCollectionLocales(splistItem);
							if (helpCollectionLocales2.Contains(this.m_lcid.ToString(CultureInfo.InvariantCulture)) || helpCollectionLocales2.Contains(0U.ToString(CultureInfo.InvariantCulture)))
							{
								SPListItem splistItem2;
								if (helpCollectionLocales.Contains(this.m_lcid.ToString(CultureInfo.InvariantCulture)) || helpCollectionLocales.Contains(0U.ToString(CultureInfo.InvariantCulture)))
								{
									list.Clear();
									list.Add(splistItem);
									list.Add(dictionary[text]);
									splistItem2 = SPQueryProvider.ResolveCollectionsApplyingToSameProductAndCulture(list);
								}
								else
								{
									splistItem2 = splistItem;
								}
								if (splistItem2 != null)
								{
									dictionary[text] = splistItem2;
								}
							}
						}
					}
					else
					{
						dictionary.Add(text, splistItem);
					}
				}
			}
			foreach (SPListItem splistItem3 in dictionary.Values)
			{
				SPQueryProviderHelper.AddAssetInfoToTable(splistItem3, queryViewFields, dataTable, this.m_siteCollection.ID);
			}
			optOutCollections = list2.ToArray();
			return dataTable;
		}

		// Token: 0x06011290 RID: 70288 RVA: 0x006A7D84 File Offset: 0x006A5F84
		private SPListItem GetListItemByUrl(string itemUrl)
		{
			SPListItem splistItem = null;
			if (this.m_helpItemsCache == null)
			{
				this.m_helpItemsCache = new Dictionary<string, SPListItem>();
			}
			if (this.m_helpItemsCache.TryGetValue(itemUrl, out splistItem) && splistItem != null)
			{
				return splistItem;
			}
			splistItem = this.m_web.GetItem(itemUrl, false, false, false, new string[0]);
			if (this.m_helpItemsCache.ContainsKey(itemUrl))
			{
				this.m_helpItemsCache[itemUrl] = splistItem;
			}
			else
			{
				this.m_helpItemsCache.Add(itemUrl, splistItem);
			}
			return splistItem;
		}

		// Token: 0x06011291 RID: 70289 RVA: 0x006A7DFC File Offset: 0x006A5FFC
		public DataTable GetTocRootAssets(SPAssetKey key, string[] queryViewFields)
		{
			DataTable dataTable = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
			SPContentTypeId spcontentTypeId = new SPContentTypeId("0x01200096501358E9504b1a98FE7E8AC436060F");
			SPListItem listItemByUrl = this.GetListItemByUrl(key.HelpAssetUrl);
			if (listItemByUrl == null)
			{
				return dataTable;
			}
			if (listItemByUrl.ContentTypeId.IsChildOf(spcontentTypeId))
			{
				SPQueryProviderHelper.AddAssetInfoToTable(listItemByUrl, queryViewFields, dataTable, this.m_siteCollection.ID);
			}
			return dataTable;
		}

		// Token: 0x06011292 RID: 70290 RVA: 0x006A7E54 File Offset: 0x006A6054
		public DataTable GetCollectionResources(SPAssetKey key, string[] queryViewFields)
		{
			DataTable dataTable = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
			SPListItem listItemByUrl = this.GetListItemByUrl(key.HelpAssetUrl);
			if (listItemByUrl == null)
			{
				return dataTable;
			}
			SPListItem itemHelpCollection = SPQueryProviderHelper.GetItemHelpCollection(listItemByUrl);
			if (itemHelpCollection != null && itemHelpCollection.Folder != null)
			{
				string text = (string)itemHelpCollection["HelpResources"];
				if (string.IsNullOrEmpty(text))
				{
					return dataTable;
				}
				dataTable = this.GetMultipleAssetsByIdOrUrl(text, queryViewFields, itemHelpCollection.Folder);
			}
			return dataTable;
		}

		// Token: 0x06011293 RID: 70291 RVA: 0x006A7EB7 File Offset: 0x006A60B7
		public SPAssetKey GetAsset(string assetId)
		{
			return this.GetAsset(assetId, this.m_helpList.RootFolder);
		}

		// Token: 0x06011294 RID: 70292 RVA: 0x006A7ECC File Offset: 0x006A60CC
		public SPAssetKey GetAsset(string assetId, SPFolder rootFolder)
		{
			if (rootFolder == null)
			{
				throw new ArgumentNullException("rootFolder");
			}
			if (string.IsNullOrEmpty(assetId))
			{
				throw new ArgumentNullException("assetId");
			}
			SPQuery spquery = new SPQuery();
			spquery.Query = string.Format(CultureInfo.InvariantCulture, "<Where><Eq><FieldRef Name=\"{0}\"/><Value Type=\"Text\">{1}</Value></Eq></Where>", new object[] { "HelpAssetId", assetId });
			spquery.ViewFields = string.Format(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\" Nullable=\"TRUE\"/>", new object[] { "ID" });
			spquery.ViewAttributes = "Scope=\"RecursiveAll\"";
			spquery.RowLimit = 2000U;
			spquery.Folder = rootFolder;
			SPListItemCollection splistItemCollection = this.m_helpList.GetItems(spquery);
			if (splistItemCollection == null || splistItemCollection.Count == 0)
			{
				spquery.Query = string.Format(CultureInfo.InvariantCulture, "<Where><Eq><FieldRef Name=\"FileLeafRef\"/><Value Type=\"Text\">{0}</Value></Eq></Where>", new object[] { assetId });
				splistItemCollection = this.m_helpList.GetItems(spquery);
			}
			if (splistItemCollection.Count > 0 && string.Compare(rootFolder.Url, this.m_helpList.RootFolder.Url, StringComparison.OrdinalIgnoreCase) != 0)
			{
				return new SPAssetKey(SPQueryProviderHelper.GetUrl(splistItemCollection[0]), this.m_siteCollection.ID);
			}
			foreach (object obj in splistItemCollection)
			{
				SPListItem splistItem = (SPListItem)obj;
				SPListItem itemHelpCollection = SPQueryProviderHelper.GetItemHelpCollection(splistItem);
				if (itemHelpCollection != null)
				{
					List<string> helpCollectionLocales = SPQueryProvider.GetHelpCollectionLocales(itemHelpCollection);
					if (helpCollectionLocales.Contains(this.m_lcid.ToString(CultureInfo.InvariantCulture)) || helpCollectionLocales.Contains(0U.ToString(CultureInfo.InvariantCulture)))
					{
						return new SPAssetKey(SPQueryProviderHelper.GetUrl(splistItem), this.m_siteCollection.ID);
					}
				}
			}
			throw new ArgumentException(SPResource.GetVersionedString15("HelpAssetWithGivenIdNotFound", new object[] { assetId }));
		}

		// Token: 0x06011295 RID: 70293 RVA: 0x006A80C4 File Offset: 0x006A62C4
		private static string GetViewFieldsString(string[] queryViewFields)
		{
			bool flag = false;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in queryViewFields)
			{
				if (!flag && string.Compare(text, "HelpAssetId", StringComparison.OrdinalIgnoreCase) == 0)
				{
					flag = true;
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\" Nullable=\"TRUE\"/>", new object[] { text });
			}
			if (!flag)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\" Nullable=\"TRUE\"/>", new object[] { "HelpAssetId" });
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06011296 RID: 70294 RVA: 0x006A8154 File Offset: 0x006A6354
		public DataTable GetAssetsByKeyword(SPAssetKey helpCollectionKey, string keyword, string[] queryViewFields)
		{
			DataTable dataTable = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
			if (string.IsNullOrEmpty(keyword))
			{
				return dataTable;
			}
			SPFolder folder = this.m_web.GetFolder(helpCollectionKey.HelpAssetUrl);
			SPQuery spquery = new SPQuery();
			spquery.Query = string.Format(CultureInfo.InvariantCulture, "<Where><Contains><FieldRef Name=\"{0}\"/><Value Type=\"Text\">{1}</Value></Contains></Where>", new object[] { "HelpContextKey", keyword });
			spquery.ViewFields = SPQueryProvider.GetViewFieldsString(queryViewFields);
			spquery.ViewAttributes = "Scope=\"RecursiveAll\"";
			spquery.Folder = folder;
			spquery.RowLimit = 2000U;
			SPListItemCollection items = this.m_helpList.GetItems(spquery);
			List<string> list = new List<string>();
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				string text = (string)splistItem["HelpAssetId"];
				if (string.IsNullOrEmpty(text) || !list.Contains(text))
				{
					list.Add(text);
					SPQueryProviderHelper.AddAssetInfoToTable(splistItem, queryViewFields, dataTable, this.m_siteCollection.ID);
				}
			}
			return dataTable;
		}

		// Token: 0x06011297 RID: 70295 RVA: 0x006A8284 File Offset: 0x006A6484
		internal DataTable GetMultipleAssetsByIdOrUrl(string assetIdentifiers, string[] queryViewFields)
		{
			return this.GetMultipleAssetsByIdOrUrl(assetIdentifiers, queryViewFields, this.m_helpList.RootFolder);
		}

		// Token: 0x06011298 RID: 70296 RVA: 0x006A829C File Offset: 0x006A649C
		internal DataTable GetMultipleAssetsByIdOrUrl(string assetIdentifiers, string[] queryViewFields, SPFolder rootFolder)
		{
			if (rootFolder == null)
			{
				throw new ArgumentNullException("rootFolder");
			}
			DataTable dataTable = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
			if (string.IsNullOrEmpty(assetIdentifiers))
			{
				return dataTable;
			}
			string[] array = new string[] { ";#" };
			string[] array2 = assetIdentifiers.Split(array, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array2)
			{
				if (Uri.IsWellFormedUriString(text, UriKind.Absolute))
				{
					SPListItem splistItem = null;
					try
					{
						splistItem = this.GetListItemByUrl(text);
					}
					catch (FileNotFoundException ex)
					{
						ULS.SendTraceTag(1647469109U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
					}
					catch (ArgumentException ex2)
					{
						ULS.SendTraceTag(1651782502U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", new object[] { ex2.Message });
					}
					if (splistItem != null)
					{
						SPQueryProviderHelper.AddAssetInfoToTable(splistItem, queryViewFields, dataTable, this.m_siteCollection.ID);
					}
				}
				else
				{
					SPAssetKey spassetKey = null;
					try
					{
						spassetKey = this.GetAsset(text, rootFolder);
					}
					catch (ArgumentException ex3)
					{
						ULS.SendTraceTag(1630629737U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", new object[] { ex3.Message });
					}
					if (spassetKey != null)
					{
						SPQueryProviderHelper.AddAssetInfoToTable(this.m_web.GetListItem(spassetKey.HelpAssetUrl), queryViewFields, dataTable, this.m_siteCollection.ID);
					}
				}
			}
			return dataTable;
		}

		// Token: 0x06011299 RID: 70297 RVA: 0x006A8428 File Offset: 0x006A6628
		public string GetAssetFileAsString(SPAssetKey assetKey)
		{
			SPFile file = this.m_web.GetFile(assetKey.HelpAssetUrl);
			SPContentTypeId contentTypeId = file.Item.ContentTypeId;
			if (contentTypeId.IsChildOf(new SPContentTypeId("0x01010200843A16AAA75E4183BE3B5C15E22CD5F3")) || contentTypeId.IsChildOf(new SPContentTypeId("0x0101002BC33ABE0D8E4c16869C931114180652")))
			{
				return SPUtility.StringFromByteArray(file.OpenBinary());
			}
			throw new ArgumentException(SPResource.GetString("HelpErrorUnknownHelpContentType", new object[]
			{
				new SPContentType(contentTypeId)
			}));
		}

		// Token: 0x0601129A RID: 70298 RVA: 0x006A84A8 File Offset: 0x006A66A8
		public byte[] GetAssetFileBytes(SPAssetKey assetKey)
		{
			SPFile file = this.m_web.GetFile(assetKey.HelpAssetUrl);
			SPContentTypeId contentTypeId = file.Item.ContentTypeId;
			if (contentTypeId.IsChildOf(new SPContentTypeId("0x01010200843A16AAA75E4183BE3B5C15E22CD5F3")) || contentTypeId.IsChildOf(new SPContentTypeId("0x0101002BC33ABE0D8E4c16869C931114180652")))
			{
				return file.OpenBinary();
			}
			throw new ArgumentException(SPResource.GetString("HelpErrorUnknownHelpContentType", new object[]
			{
				new SPContentType(contentTypeId)
			}));
		}

		// Token: 0x0601129B RID: 70299 RVA: 0x006A8520 File Offset: 0x006A6720
		public DataTable GetAssetMetadata(SPAssetKey assetKey, string[] queryViewFields)
		{
			DataTable dataTable = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
			SPListItem listItemByUrl = this.GetListItemByUrl(assetKey.HelpAssetUrl);
			if (listItemByUrl == null)
			{
				return dataTable;
			}
			DataRow dataRow = dataTable.NewRow();
			SPQueryProviderHelper.SetColumnsValues(listItemByUrl, queryViewFields, dataRow);
			dataTable.Rows.Add(dataRow);
			return dataTable;
		}

		// Token: 0x0601129C RID: 70300 RVA: 0x006A8562 File Offset: 0x006A6762
		public DataTable GetNonLeafChildAssets(SPAssetKey assetKey, string[] queryViewFields, ref string startToken, int rowCount)
		{
			return this.GetChildAssets(assetKey, queryViewFields, ref startToken, rowCount, SPQueryProvider.ChildrenType.NonLeaf);
		}

		// Token: 0x0601129D RID: 70301 RVA: 0x006A8570 File Offset: 0x006A6770
		public DataTable GetLeafChildAssets(SPAssetKey assetKey, string[] queryViewFields, ref string startToken, int rowCount)
		{
			return this.GetChildAssets(assetKey, queryViewFields, ref startToken, rowCount, SPQueryProvider.ChildrenType.Leaf);
		}

		// Token: 0x0601129E RID: 70302 RVA: 0x006A8580 File Offset: 0x006A6780
		private DataTable GetChildAssets(SPAssetKey assetKey, string[] queryViewFields, ref string startToken, int rowCount, SPQueryProvider.ChildrenType type)
		{
			int num = 0;
			if (string.Compare(startToken, string.Empty, StringComparison.OrdinalIgnoreCase) != 0)
			{
				num = int.Parse(startToken, CultureInfo.InvariantCulture);
			}
			if (rowCount < 0 || (long)rowCount > 100L)
			{
				rowCount = 100;
			}
			DataTable dataTable = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
			SPFolder folder = this.m_web.GetFolder(assetKey.HelpAssetUrl);
			if (!SPQueryProviderHelper.IsValid(folder))
			{
				return dataTable;
			}
			SPContentTypeCollection contentTypes = this.m_helpList.ContentTypes;
			string text;
			if (type == SPQueryProvider.ChildrenType.Leaf)
			{
				SPContentTypeId spcontentTypeId = contentTypes.BestMatch(new SPContentTypeId("0x0101002BC33ABE0D8E4c16869C931114180652"));
				text = string.Format(CultureInfo.InvariantCulture, "<Eq><FieldRef Name=\"ContentTypeId\"/><Value Type=\"ContentTypeId\">{0}</Value></Eq>", new object[] { spcontentTypeId.ToString() });
			}
			else
			{
				SPContentTypeId spcontentTypeId2 = contentTypes.BestMatch(new SPContentTypeId("0x0120008DA1DFDB55E84aa7BE833756C834A9AD"));
				SPContentTypeId spcontentTypeId3 = contentTypes.BestMatch(new SPContentTypeId("0x01200096501358E9504b1a98FE7E8AC436060F"));
				text = string.Format(CultureInfo.InvariantCulture, "<Or><Eq><FieldRef Name=\"ContentTypeId\"/><Value Type=\"ContentTypeId\">{0}</Value></Eq><Eq><FieldRef Name=\"ContentTypeId\"/><Value Type=\"ContentTypeId\">{1}</Value></Eq></Or>", new object[]
				{
					spcontentTypeId2.ToString(),
					spcontentTypeId3.ToString()
				});
			}
			SPQuery spquery = new SPQuery();
			spquery.Query = string.Format(CultureInfo.InvariantCulture, "<Where>{0}</Where><OrderBy><FieldRef Name=\"{1}\" Nullable=\"TRUE\"/></OrderBy>", new object[] { text, "HelpItemOrder" });
			spquery.Folder = folder;
			spquery.RowLimit = (uint)rowCount;
			SPListItemCollection items = this.m_helpList.GetItems(spquery);
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				SPQueryProviderHelper.AddAssetInfoToTable(splistItem, queryViewFields, dataTable, this.m_siteCollection.ID);
			}
			startToken = num.ToString(CultureInfo.InvariantCulture);
			return dataTable;
		}

		// Token: 0x0601129F RID: 70303 RVA: 0x006A8754 File Offset: 0x006A6954
		public DataTable GetParentAsset(SPAssetKey assetKey, string[] queryViewFields)
		{
			DataTable dataTable = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
			SPListItem listItemByUrl = this.GetListItemByUrl(assetKey.HelpAssetUrl);
			if (listItemByUrl == null)
			{
				return dataTable;
			}
			SPFolder parentFolder = SPQueryProviderHelper.GetParentFolder(listItemByUrl);
			string rootFolderUrl = this.m_helpList.RootFolderUrl;
			if (SPQueryProviderHelper.IsValid(parentFolder) && string.Compare(parentFolder.Url, rootFolderUrl, StringComparison.OrdinalIgnoreCase) != 0)
			{
				SPQueryProviderHelper.AddAssetInfoToTable(parentFolder.Item, queryViewFields, dataTable, this.m_siteCollection.ID);
			}
			return dataTable;
		}

		// Token: 0x060112A0 RID: 70304 RVA: 0x006A87C0 File Offset: 0x006A69C0
		public DataTable GetBreadcrumbs(SPAssetKey assetKey, string[] queryViewFields)
		{
			DataTable dataTable = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
			SPListItem listItemByUrl = this.GetListItemByUrl(assetKey.HelpAssetUrl);
			if (listItemByUrl == null)
			{
				return dataTable;
			}
			SPQueryProviderHelper.AddAssetInfoToTable(listItemByUrl, queryViewFields, dataTable, this.m_siteCollection.ID);
			string text = SPQueryProviderHelper.GetParentItemUrl(assetKey.HelpAssetUrl);
			string rootFolderUrl = this.m_helpList.RootFolderUrl;
			while (!string.IsNullOrEmpty(text) && string.Compare(text, rootFolderUrl, StringComparison.OrdinalIgnoreCase) != 0)
			{
				SPListItem listItemByUrl2 = this.GetListItemByUrl(text);
				SPQueryProviderHelper.AddAssetInfoToTable(listItemByUrl2, queryViewFields, dataTable, this.m_siteCollection.ID);
				text = SPQueryProviderHelper.GetParentItemUrl(text);
			}
			return dataTable;
		}

		// Token: 0x060112A1 RID: 70305 RVA: 0x006A884C File Offset: 0x006A6A4C
		public DataTable GetSeeAlsoAssets(SPAssetKey assetKey, string[] queryViewFields)
		{
			DataTable dataTable = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
			SPListItem listItemByUrl = this.GetListItemByUrl(assetKey.HelpAssetUrl);
			if (listItemByUrl == null)
			{
				return dataTable;
			}
			string text = (string)listItemByUrl["HelpSeeAlso"];
			if (!string.IsNullOrEmpty(text))
			{
				SPListItem itemHelpCollection = SPQueryProviderHelper.GetItemHelpCollection(listItemByUrl);
				if (itemHelpCollection != null && itemHelpCollection.Folder != null)
				{
					dataTable = this.GetMultipleAssetsByIdOrUrl(text, queryViewFields, itemHelpCollection.Folder);
				}
			}
			return dataTable;
		}

		// Token: 0x060112A2 RID: 70306 RVA: 0x006A88B0 File Offset: 0x006A6AB0
		private static bool ShowForCompatibilityLevel(SPListItem collection)
		{
			if (collection == null)
			{
				return false;
			}
			object obj;
			try
			{
				obj = collection["HelpCollectionVersion"];
			}
			catch (ArgumentException)
			{
				return true;
			}
			if (obj == null)
			{
				return true;
			}
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				if ((int)obj != SPUtility.ContextCompatibilityLevel)
				{
					return false;
				}
			}
			else if ((int)obj >= 15)
			{
				return false;
			}
			return true;
		}

		// Token: 0x060112A3 RID: 70307 RVA: 0x006A8910 File Offset: 0x006A6B10
		public DataTable Search(string queryText, int startRow, int rowLimit, out int resultsCount, string[] enabledProductKeys, string[] disabledProductKeys, SPQueryProvider.SearchScope scope)
		{
			if (this.m_siteCollection.SearchServiceInstance == null)
			{
				throw new ArgumentException(SPResource.GetVersionedString15("HelpSearchServiceUnavailableException", new object[0]), new SearchServiceNotFoundException());
			}
			Dictionary<string, SPListItem> dictionary = this.GetHelpCollectionsForLocale(enabledProductKeys, disabledProductKeys);
			if (scope == SPQueryProvider.SearchScope.Narrow && enabledProductKeys != null)
			{
				List<string> list = new List<string>(enabledProductKeys);
				Dictionary<string, SPListItem> dictionary2 = new Dictionary<string, SPListItem>();
				foreach (KeyValuePair<string, SPListItem> keyValuePair in dictionary)
				{
					if (list.Contains(keyValuePair.Key))
					{
						dictionary2.Add(keyValuePair.Key, keyValuePair.Value);
					}
				}
				dictionary = dictionary2;
			}
			resultsCount = 0;
			ResultTableCollection resultTableCollection = null;
			using (FullTextSqlQuery fullTextSqlQuery = new FullTextSqlQuery(this.m_siteCollection))
			{
				fullTextSqlQuery.QueryText = this.BuildQueryStatement(queryText, dictionary);
				fullTextSqlQuery.ResultTypes = ResultType.RelevantResults;
				fullTextSqlQuery.StartRow = startRow;
				fullTextSqlQuery.RowLimit = rowLimit;
				fullTextSqlQuery.TrimDuplicates = true;
				fullTextSqlQuery.KeywordInclusion = KeywordInclusion.AllKeywords;
				try
				{
					resultTableCollection = fullTextSqlQuery.Execute();
				}
				catch (Exception ex)
				{
					if (ex is AllNoiseQueryException || ex is QueryContainsOnlyExcludedTermsException)
					{
						ULS.SendTraceTag(1718695780U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Verbose, "{0}", new object[] { ex.Message });
						resultsCount = 0;
						return new DataTable
						{
							Locale = CultureInfo.InvariantCulture
						};
					}
					throw;
				}
			}
			ResultTable resultTable = resultTableCollection[ResultType.RelevantResults];
			resultsCount = resultTable.TotalRows;
			return this.GetDataTableFromResultTable(resultTable);
		}

		// Token: 0x060112A4 RID: 70308 RVA: 0x006A8AC8 File Offset: 0x006A6CC8
		private string BuildQueryStatement(string queryText, Dictionary<string, SPListItem> localeCollections)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "select Path,title from scope() where freetext(DefaultProperties, '{0}', {1}) ", new object[]
			{
				SPQueryProviderHelper.FilterStringForSQLInjection(queryText),
				CultureInfo.CurrentCulture.LCID
			}));
			if (localeCollections == null || localeCollections.Count == 0)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "and site='{0}' ", new object[] { SPQueryProviderHelper.EncodePathForSQLQuery(this.m_helpList.RootFolderUrl) }));
			}
			else
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "and (", new object[0]));
				bool flag = true;
				foreach (KeyValuePair<string, SPListItem> keyValuePair in localeCollections)
				{
					if (!flag)
					{
						stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "or ", new object[0]));
					}
					else
					{
						flag = false;
					}
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "site='{0}' ", new object[] { SPQueryProviderHelper.EncodePathForSQLQuery(SPUrlUtility.CombineUrl(this.m_web.Url, keyValuePair.Value.Url)) }));
				}
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, ")", new object[0]));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060112A5 RID: 70309 RVA: 0x006A8C3C File Offset: 0x006A6E3C
		private DataTable GetDataTableFromResultTable(ResultTable rt)
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			SPQueryProviderHelper.AddColumnsToTable(dataTable, new string[] { SPAssetKey.ColumnName });
			SPQueryProviderHelper.AddColumnsToTable(dataTable, SPQueryProvider.CustomColumns);
			while (rt.Read())
			{
				DataRow dataRow = dataTable.NewRow();
				SPQueryProviderHelper.SetColumnsValues(rt, SPQueryProvider.CustomColumns, dataRow);
				bool flag;
				this.AddAssetKeyValuesToRow((string)dataRow["Path"], dataRow, out flag);
				if (flag)
				{
					dataTable.Rows.Add(dataRow);
				}
			}
			return dataTable;
		}

		// Token: 0x060112A6 RID: 70310 RVA: 0x006A8CC4 File Offset: 0x006A6EC4
		private void AddAssetKeyValuesToRow(string url, DataRow row, out bool found)
		{
			found = false;
			SPFile file = this.m_web.GetFile(url);
			if (file.Item == null)
			{
				return;
			}
			row[SPAssetKey.ColumnName] = new SPAssetKey(this.m_web.GetServerRelativeUrlFromUrl(url), this.m_siteCollection.ID);
			found = true;
		}

		// Token: 0x0400B668 RID: 46696
		internal static string[] CustomColumns = new string[] { "Path", "Title" };

		// Token: 0x0400B669 RID: 46697
		private SPList m_helpList;

		// Token: 0x0400B66A RID: 46698
		private SPSite m_siteCollection;

		// Token: 0x0400B66B RID: 46699
		private SPWeb m_web;

		// Token: 0x0400B66C RID: 46700
		private uint m_lcid = (uint)CultureInfo.CurrentCulture.LCID;

		// Token: 0x0400B66D RID: 46701
		private List<SPListItem> m_sortedHelpCollections;

		// Token: 0x0400B66E RID: 46702
		private Dictionary<string, SPListItem> m_helpCollectionsForLocale;

		// Token: 0x0400B66F RID: 46703
		private Dictionary<string, SPListItem> m_helpItemsCache;

		// Token: 0x02001AEE RID: 6894
		private enum ChildrenType
		{
			// Token: 0x0400B671 RID: 46705
			Leaf,
			// Token: 0x0400B672 RID: 46706
			NonLeaf
		}

		// Token: 0x02001AEF RID: 6895
		internal enum SearchScope
		{
			// Token: 0x0400B674 RID: 46708
			Narrow,
			// Token: 0x0400B675 RID: 46709
			Extended
		}
	}
}
