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

namespace Microsoft.SharePoint.Help;

internal class SPQueryProvider : IDisposable
{
	private enum ChildrenType
	{
		Leaf,
		NonLeaf
	}

	internal enum SearchScope
	{
		Narrow,
		Extended
	}

	internal static string[] CustomColumns = new string[2] { "Path", "Title" };

	private SPList m_helpList;

	private SPSite m_siteCollection;

	private SPWeb m_web;

	private uint m_lcid = (uint)CultureInfo.CurrentCulture.LCID;

	private List<SPListItem> m_sortedHelpCollections;

	private Dictionary<string, SPListItem> m_helpCollectionsForLocale;

	private Dictionary<string, SPListItem> m_helpItemsCache;

	public SPQueryProvider(Uri helpList, uint lcid)
	{
		m_siteCollection = new SPSite(SPFarm.Local, helpList, contextSite: true);
		m_web = m_siteCollection.OpenWeb(helpList.AbsoluteUri);
		m_helpList = m_web.GetList(helpList.AbsoluteUri);
		m_lcid = lcid;
		m_helpItemsCache = new Dictionary<string, SPListItem>();
	}

	public SPQueryProvider(SPAssetKey key, uint lcid)
	{
		m_siteCollection = new SPSite(key.SiteId);
		m_web = m_siteCollection.OpenWeb(key.HelpAssetUrl, requireExactUrl: false);
		m_helpList = m_web.GetList(key.HelpAssetUrl);
		m_lcid = lcid;
		m_helpItemsCache = new Dictionary<string, SPListItem>();
	}

	public void Dispose()
	{
		if (m_web != null)
		{
			m_web.Dispose();
			m_web = null;
		}
		if (m_siteCollection != null)
		{
			m_siteCollection.Dispose();
			m_siteCollection = null;
		}
		if (m_helpCollectionsForLocale != null)
		{
			m_helpCollectionsForLocale.Clear();
		}
		if (m_sortedHelpCollections != null)
		{
			m_sortedHelpCollections.Clear();
		}
		if (m_helpItemsCache != null)
		{
			m_helpItemsCache.Clear();
		}
	}

	private List<SPListItem> GetAllHelpCollectionFolders()
	{
		if (m_sortedHelpCollections != null)
		{
			return m_sortedHelpCollections;
		}
		m_sortedHelpCollections = new List<SPListItem>();
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<OrderBy><FieldRef Name=\"Title\" Ascending=\"TRUE\"></FieldRef></OrderBy>";
		sPQuery.RowLimit = 2000u;
		sPQuery.Folder = m_helpList.RootFolder;
		SPListItemCollection items = m_helpList.GetItems(sPQuery);
		SPContentTypeId id = new SPContentTypeId("0x01200096501358E9504b1a98FE7E8AC436060F");
		foreach (SPListItem item in items)
		{
			if (item.ContentTypeId.IsChildOf(id))
			{
				m_sortedHelpCollections.Add(item);
			}
		}
		return m_sortedHelpCollections;
	}

	private static List<string> GetHelpCollectionLocales(SPListItem helpCollection)
	{
		if (helpCollection == null)
		{
			throw new ArgumentNullException("helpCollection");
		}
		string[] separator = new string[1] { ";#" };
		string text = helpCollection["HelpLocaleId"].ToString();
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(text))
		{
			return list;
		}
		list.AddRange(text.Split(separator, StringSplitOptions.RemoveEmptyEntries));
		for (int i = 0; i < list.Count; i++)
		{
			if (!string.IsNullOrEmpty(list[i]))
			{
				list[i] = list[i].Trim();
			}
		}
		return list;
	}

	private Dictionary<string, SPListItem> GetHelpCollectionsForLocale(string[] enabledProductKeys, string[] disabledProductKeys)
	{
		if (m_helpCollectionsForLocale != null)
		{
			return m_helpCollectionsForLocale;
		}
		m_helpCollectionsForLocale = new Dictionary<string, SPListItem>();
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
		List<SPListItem> allHelpCollectionFolders = GetAllHelpCollectionFolders();
		List<SPListItem> list = new List<SPListItem>(2);
		foreach (SPListItem item in allHelpCollectionFolders)
		{
			if (item == null || !ShowForCompatibilityLevel(item) || item["HelpLocaleId"] == null)
			{
				continue;
			}
			List<string> helpCollectionLocales = GetHelpCollectionLocales(item);
			for (int k = 0; k < helpCollectionLocales.Count; k++)
			{
				if (!string.IsNullOrEmpty(helpCollectionLocales[k]))
				{
					helpCollectionLocales[k] = helpCollectionLocales[k].Trim();
				}
			}
			if ((!helpCollectionLocales.Contains(m_lcid.ToString(CultureInfo.InvariantCulture)) && !helpCollectionLocales.Contains(0u.ToString(CultureInfo.InvariantCulture))) || item["HelpCollectionProduct"] == null)
			{
				continue;
			}
			string key = item["HelpCollectionProduct"].ToString();
			if (hashtable2.ContainsKey(key))
			{
				continue;
			}
			bool result = false;
			if (item["HelpCollectionIsOnByDefault"] != null)
			{
				string value = item["HelpCollectionIsOnByDefault"].ToString();
				if (!bool.TryParse(value, out result))
				{
					result = false;
				}
			}
			if (result)
			{
				if (m_helpCollectionsForLocale.ContainsKey(key))
				{
					list.Add(item);
					list.Add(m_helpCollectionsForLocale[key]);
					SPListItem value2 = ResolveCollectionsApplyingToSameProductAndCulture(list);
					m_helpCollectionsForLocale[key] = value2;
					list.Clear();
				}
				else
				{
					m_helpCollectionsForLocale.Add(key, item);
				}
			}
			else if (hashtable.ContainsKey(key))
			{
				if (m_helpCollectionsForLocale.ContainsKey(key))
				{
					list.Add(item);
					list.Add(m_helpCollectionsForLocale[key]);
					SPListItem value3 = ResolveCollectionsApplyingToSameProductAndCulture(list);
					m_helpCollectionsForLocale[key] = value3;
					list.Clear();
				}
				else
				{
					m_helpCollectionsForLocale.Add(key, item);
				}
			}
		}
		return m_helpCollectionsForLocale;
	}

	private static SPListItem ResolveCollectionsApplyingToSameProductAndCulture(List<SPListItem> helpCollectionFolders)
	{
		if (helpCollectionFolders.Count > 2)
		{
			return helpCollectionFolders[0];
		}
		string value = (string)helpCollectionFolders[0]["HelpCollectionId"];
		string value2 = (string)helpCollectionFolders[1]["HelpCollectionId"];
		string text = (string)helpCollectionFolders[0]["HelpCollectionsOverride"];
		string text2 = (string)helpCollectionFolders[1]["HelpCollectionsOverride"];
		if (!string.IsNullOrEmpty(text) && text.Contains(value2))
		{
			return helpCollectionFolders[0];
		}
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(value2) && text.Contains(value2))
		{
			return helpCollectionFolders[0];
		}
		if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(value) && text2.Contains(value))
		{
			return helpCollectionFolders[1];
		}
		int? num = (int?)helpCollectionFolders[0]["HelpCollectionVersion"];
		int? num2 = (int?)helpCollectionFolders[1]["HelpCollectionVersion"];
		if (num.HasValue && num == SPUtility.ContextCompatibilityLevel)
		{
			return helpCollectionFolders[0];
		}
		if (num2.HasValue && num2 == SPUtility.ContextCompatibilityLevel)
		{
			return helpCollectionFolders[1];
		}
		return GetHelpCollectionWithNarrowerLocaleScope(helpCollectionFolders[0], helpCollectionFolders[1]);
	}

	private static SPListItem GetHelpCollectionWithNarrowerLocaleScope(SPListItem firstCollection, SPListItem secondCollection)
	{
		List<string> helpCollectionLocales = GetHelpCollectionLocales(firstCollection);
		List<string> helpCollectionLocales2 = GetHelpCollectionLocales(secondCollection);
		string item = 0u.ToString(CultureInfo.InvariantCulture);
		if (helpCollectionLocales.Contains(item))
		{
			if (helpCollectionLocales2.Contains(item))
			{
				if (helpCollectionLocales.Count < helpCollectionLocales2.Count)
				{
					return firstCollection;
				}
				return secondCollection;
			}
			return secondCollection;
		}
		if (helpCollectionLocales2.Contains(item))
		{
			return firstCollection;
		}
		if (helpCollectionLocales.Count < helpCollectionLocales2.Count)
		{
			return firstCollection;
		}
		return secondCollection;
	}

	public DataTable GetHelpCollectionByKeyword(string[] queryViewFields, string productName, string[] enabledProductKeys, string[] disabledProductKeys)
	{
		DataTable dataTable = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
		Dictionary<string, SPListItem> helpCollectionsForLocale = GetHelpCollectionsForLocale(enabledProductKeys, disabledProductKeys);
		if (helpCollectionsForLocale.Count == 0)
		{
			throw new ArgumentException(SPResource.GetVersionedString15("HelpNoCollectionFoundForLocale", "\n\n"));
		}
		if (!helpCollectionsForLocale.ContainsKey(productName))
		{
			return dataTable;
		}
		SPQueryProviderHelper.AddAssetInfoToTable(helpCollectionsForLocale[productName], queryViewFields, dataTable, m_siteCollection.ID);
		return dataTable;
	}

	public DataTable GetEnabledHelpCollections(string[] queryViewFields, string[] enabledProductKeys, string[] disabledProductKeys)
	{
		DataTable dataTable = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
		Dictionary<string, SPListItem> helpCollectionsForLocale = GetHelpCollectionsForLocale(enabledProductKeys, disabledProductKeys);
		if (helpCollectionsForLocale.Count == 0)
		{
			throw new ArgumentException(SPResource.GetVersionedString15("HelpNoCollectionFoundForLocale", "\n\n"));
		}
		foreach (KeyValuePair<string, SPListItem> item in helpCollectionsForLocale)
		{
			SPQueryProviderHelper.AddAssetInfoToTable(item.Value, queryViewFields, dataTable, m_siteCollection.ID);
		}
		return dataTable;
	}

	public DataTable GetHelpCollectionsForAllProducts(string[] queryViewFields, out string[] optOutCollections)
	{
		optOutCollections = null;
		DataTable dataTable = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
		List<SPListItem> allHelpCollectionFolders = GetAllHelpCollectionFolders();
		Dictionary<string, SPListItem> dictionary = new Dictionary<string, SPListItem>();
		List<SPListItem> list = new List<SPListItem>(2);
		List<string> list2 = new List<string>();
		foreach (SPListItem item in allHelpCollectionFolders)
		{
			if (item == null || !ShowForCompatibilityLevel(item) || item["HelpCollectionProduct"] == null)
			{
				continue;
			}
			string text = item["HelpCollectionProduct"].ToString();
			bool result = false;
			if (item["HelpCollectionIsOnByDefault"] != null)
			{
				string value = item["HelpCollectionIsOnByDefault"].ToString();
				if (!bool.TryParse(value, out result))
				{
					result = false;
				}
			}
			if (result && !list2.Contains(text))
			{
				list2.Add(text);
			}
			if (dictionary.ContainsKey(text))
			{
				if (dictionary[text] == null)
				{
					dictionary[text] = item;
					continue;
				}
				List<string> helpCollectionLocales = GetHelpCollectionLocales(dictionary[text]);
				List<string> helpCollectionLocales2 = GetHelpCollectionLocales(item);
				if (helpCollectionLocales2.Contains(m_lcid.ToString(CultureInfo.InvariantCulture)) || helpCollectionLocales2.Contains(0u.ToString(CultureInfo.InvariantCulture)))
				{
					SPListItem sPListItem;
					if (helpCollectionLocales.Contains(m_lcid.ToString(CultureInfo.InvariantCulture)) || helpCollectionLocales.Contains(0u.ToString(CultureInfo.InvariantCulture)))
					{
						list.Clear();
						list.Add(item);
						list.Add(dictionary[text]);
						sPListItem = ResolveCollectionsApplyingToSameProductAndCulture(list);
					}
					else
					{
						sPListItem = item;
					}
					if (sPListItem != null)
					{
						dictionary[text] = sPListItem;
					}
				}
			}
			else
			{
				dictionary.Add(text, item);
			}
		}
		foreach (SPListItem value2 in dictionary.Values)
		{
			SPQueryProviderHelper.AddAssetInfoToTable(value2, queryViewFields, dataTable, m_siteCollection.ID);
		}
		optOutCollections = list2.ToArray();
		return dataTable;
	}

	private SPListItem GetListItemByUrl(string itemUrl)
	{
		SPListItem value = null;
		if (m_helpItemsCache == null)
		{
			m_helpItemsCache = new Dictionary<string, SPListItem>();
		}
		if (m_helpItemsCache.TryGetValue(itemUrl, out value) && value != null)
		{
			return value;
		}
		value = m_web.GetItem(itemUrl, false, false, false);
		if (m_helpItemsCache.ContainsKey(itemUrl))
		{
			m_helpItemsCache[itemUrl] = value;
		}
		else
		{
			m_helpItemsCache.Add(itemUrl, value);
		}
		return value;
	}

	public DataTable GetTocRootAssets(SPAssetKey key, string[] queryViewFields)
	{
		DataTable dataTable = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
		SPContentTypeId id = new SPContentTypeId("0x01200096501358E9504b1a98FE7E8AC436060F");
		SPListItem listItemByUrl = GetListItemByUrl(key.HelpAssetUrl);
		if (listItemByUrl == null)
		{
			return dataTable;
		}
		if (listItemByUrl.ContentTypeId.IsChildOf(id))
		{
			SPQueryProviderHelper.AddAssetInfoToTable(listItemByUrl, queryViewFields, dataTable, m_siteCollection.ID);
		}
		return dataTable;
	}

	public DataTable GetCollectionResources(SPAssetKey key, string[] queryViewFields)
	{
		DataTable result = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
		SPListItem listItemByUrl = GetListItemByUrl(key.HelpAssetUrl);
		if (listItemByUrl == null)
		{
			return result;
		}
		SPListItem itemHelpCollection = SPQueryProviderHelper.GetItemHelpCollection(listItemByUrl);
		if (itemHelpCollection != null && itemHelpCollection.Folder != null)
		{
			string text = (string)itemHelpCollection["HelpResources"];
			if (string.IsNullOrEmpty(text))
			{
				return result;
			}
			result = GetMultipleAssetsByIdOrUrl(text, queryViewFields, itemHelpCollection.Folder);
		}
		return result;
	}

	public SPAssetKey GetAsset(string assetId)
	{
		return GetAsset(assetId, m_helpList.RootFolder);
	}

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
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = string.Format(CultureInfo.InvariantCulture, "<Where><Eq><FieldRef Name=\"{0}\"/><Value Type=\"Text\">{1}</Value></Eq></Where>", new object[2] { "HelpAssetId", assetId });
		sPQuery.ViewFields = string.Format(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\" Nullable=\"TRUE\"/>", new object[1] { "ID" });
		sPQuery.ViewAttributes = "Scope=\"RecursiveAll\"";
		sPQuery.RowLimit = 2000u;
		sPQuery.Folder = rootFolder;
		SPListItemCollection items = m_helpList.GetItems(sPQuery);
		if (items == null || items.Count == 0)
		{
			sPQuery.Query = string.Format(CultureInfo.InvariantCulture, "<Where><Eq><FieldRef Name=\"FileLeafRef\"/><Value Type=\"Text\">{0}</Value></Eq></Where>", new object[1] { assetId });
			items = m_helpList.GetItems(sPQuery);
		}
		if (items.Count > 0 && string.Compare(rootFolder.Url, m_helpList.RootFolder.Url, StringComparison.OrdinalIgnoreCase) != 0)
		{
			return new SPAssetKey(SPQueryProviderHelper.GetUrl(items[0]), m_siteCollection.ID);
		}
		foreach (SPListItem item in items)
		{
			SPListItem itemHelpCollection = SPQueryProviderHelper.GetItemHelpCollection(item);
			if (itemHelpCollection != null)
			{
				List<string> helpCollectionLocales = GetHelpCollectionLocales(itemHelpCollection);
				if (helpCollectionLocales.Contains(m_lcid.ToString(CultureInfo.InvariantCulture)) || helpCollectionLocales.Contains(0u.ToString(CultureInfo.InvariantCulture)))
				{
					return new SPAssetKey(SPQueryProviderHelper.GetUrl(item), m_siteCollection.ID);
				}
			}
		}
		throw new ArgumentException(SPResource.GetVersionedString15("HelpAssetWithGivenIdNotFound", assetId));
	}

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
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\" Nullable=\"TRUE\"/>", new object[1] { text });
		}
		if (!flag)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\" Nullable=\"TRUE\"/>", new object[1] { "HelpAssetId" });
		}
		return stringBuilder.ToString();
	}

	public DataTable GetAssetsByKeyword(SPAssetKey helpCollectionKey, string keyword, string[] queryViewFields)
	{
		DataTable dataTable = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
		if (string.IsNullOrEmpty(keyword))
		{
			return dataTable;
		}
		SPFolder folder = m_web.GetFolder(helpCollectionKey.HelpAssetUrl);
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = string.Format(CultureInfo.InvariantCulture, "<Where><Contains><FieldRef Name=\"{0}\"/><Value Type=\"Text\">{1}</Value></Contains></Where>", new object[2] { "HelpContextKey", keyword });
		sPQuery.ViewFields = GetViewFieldsString(queryViewFields);
		sPQuery.ViewAttributes = "Scope=\"RecursiveAll\"";
		sPQuery.Folder = folder;
		sPQuery.RowLimit = 2000u;
		SPListItemCollection items = m_helpList.GetItems(sPQuery);
		List<string> list = new List<string>();
		foreach (SPListItem item in items)
		{
			string text = (string)item["HelpAssetId"];
			if (string.IsNullOrEmpty(text) || !list.Contains(text))
			{
				list.Add(text);
				SPQueryProviderHelper.AddAssetInfoToTable(item, queryViewFields, dataTable, m_siteCollection.ID);
			}
		}
		return dataTable;
	}

	internal DataTable GetMultipleAssetsByIdOrUrl(string assetIdentifiers, string[] queryViewFields)
	{
		return GetMultipleAssetsByIdOrUrl(assetIdentifiers, queryViewFields, m_helpList.RootFolder);
	}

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
		string[] separator = new string[1] { ";#" };
		string[] array = assetIdentifiers.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (Uri.IsWellFormedUriString(text, UriKind.Absolute))
			{
				SPListItem sPListItem = null;
				try
				{
					sPListItem = GetListItemByUrl(text);
				}
				catch (FileNotFoundException ex)
				{
					ULS.SendTraceTag(1647469109u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", ex.Message);
				}
				catch (ArgumentException ex2)
				{
					ULS.SendTraceTag(1651782502u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", ex2.Message);
				}
				if (sPListItem != null)
				{
					SPQueryProviderHelper.AddAssetInfoToTable(sPListItem, queryViewFields, dataTable, m_siteCollection.ID);
				}
			}
			else
			{
				SPAssetKey sPAssetKey = null;
				try
				{
					sPAssetKey = GetAsset(text, rootFolder);
				}
				catch (ArgumentException ex3)
				{
					ULS.SendTraceTag(1630629737u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", ex3.Message);
				}
				if (sPAssetKey != null)
				{
					SPQueryProviderHelper.AddAssetInfoToTable(m_web.GetListItem(sPAssetKey.HelpAssetUrl), queryViewFields, dataTable, m_siteCollection.ID);
				}
			}
		}
		return dataTable;
	}

	public string GetAssetFileAsString(SPAssetKey assetKey)
	{
		SPFile file = m_web.GetFile(assetKey.HelpAssetUrl);
		SPContentTypeId contentTypeId = file.Item.ContentTypeId;
		if (contentTypeId.IsChildOf(new SPContentTypeId("0x01010200843A16AAA75E4183BE3B5C15E22CD5F3")) || contentTypeId.IsChildOf(new SPContentTypeId("0x0101002BC33ABE0D8E4c16869C931114180652")))
		{
			return SPUtility.StringFromByteArray(file.OpenBinary());
		}
		throw new ArgumentException(SPResource.GetString("HelpErrorUnknownHelpContentType", new SPContentType(contentTypeId)));
	}

	public byte[] GetAssetFileBytes(SPAssetKey assetKey)
	{
		SPFile file = m_web.GetFile(assetKey.HelpAssetUrl);
		SPContentTypeId contentTypeId = file.Item.ContentTypeId;
		if (contentTypeId.IsChildOf(new SPContentTypeId("0x01010200843A16AAA75E4183BE3B5C15E22CD5F3")) || contentTypeId.IsChildOf(new SPContentTypeId("0x0101002BC33ABE0D8E4c16869C931114180652")))
		{
			return file.OpenBinary();
		}
		throw new ArgumentException(SPResource.GetString("HelpErrorUnknownHelpContentType", new SPContentType(contentTypeId)));
	}

	public DataTable GetAssetMetadata(SPAssetKey assetKey, string[] queryViewFields)
	{
		DataTable dataTable = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
		SPListItem listItemByUrl = GetListItemByUrl(assetKey.HelpAssetUrl);
		if (listItemByUrl == null)
		{
			return dataTable;
		}
		DataRow row = dataTable.NewRow();
		SPQueryProviderHelper.SetColumnsValues(listItemByUrl, queryViewFields, row);
		dataTable.Rows.Add(row);
		return dataTable;
	}

	public DataTable GetNonLeafChildAssets(SPAssetKey assetKey, string[] queryViewFields, ref string startToken, int rowCount)
	{
		return GetChildAssets(assetKey, queryViewFields, ref startToken, rowCount, ChildrenType.NonLeaf);
	}

	public DataTable GetLeafChildAssets(SPAssetKey assetKey, string[] queryViewFields, ref string startToken, int rowCount)
	{
		return GetChildAssets(assetKey, queryViewFields, ref startToken, rowCount, ChildrenType.Leaf);
	}

	private DataTable GetChildAssets(SPAssetKey assetKey, string[] queryViewFields, ref string startToken, int rowCount, ChildrenType type)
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
		SPFolder folder = m_web.GetFolder(assetKey.HelpAssetUrl);
		if (!SPQueryProviderHelper.IsValid(folder))
		{
			return dataTable;
		}
		SPContentTypeCollection contentTypes = m_helpList.ContentTypes;
		string text;
		if (type == ChildrenType.Leaf)
		{
			SPContentTypeId sPContentTypeId = contentTypes.BestMatch(new SPContentTypeId("0x0101002BC33ABE0D8E4c16869C931114180652"));
			text = string.Format(CultureInfo.InvariantCulture, "<Eq><FieldRef Name=\"ContentTypeId\"/><Value Type=\"ContentTypeId\">{0}</Value></Eq>", new object[1] { sPContentTypeId.ToString() });
		}
		else
		{
			SPContentTypeId sPContentTypeId2 = contentTypes.BestMatch(new SPContentTypeId("0x0120008DA1DFDB55E84aa7BE833756C834A9AD"));
			SPContentTypeId sPContentTypeId3 = contentTypes.BestMatch(new SPContentTypeId("0x01200096501358E9504b1a98FE7E8AC436060F"));
			text = string.Format(CultureInfo.InvariantCulture, "<Or><Eq><FieldRef Name=\"ContentTypeId\"/><Value Type=\"ContentTypeId\">{0}</Value></Eq><Eq><FieldRef Name=\"ContentTypeId\"/><Value Type=\"ContentTypeId\">{1}</Value></Eq></Or>", new object[2]
			{
				sPContentTypeId2.ToString(),
				sPContentTypeId3.ToString()
			});
		}
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = string.Format(CultureInfo.InvariantCulture, "<Where>{0}</Where><OrderBy><FieldRef Name=\"{1}\" Nullable=\"TRUE\"/></OrderBy>", new object[2] { text, "HelpItemOrder" });
		sPQuery.Folder = folder;
		sPQuery.RowLimit = (uint)rowCount;
		SPListItemCollection items = m_helpList.GetItems(sPQuery);
		foreach (SPListItem item in items)
		{
			SPQueryProviderHelper.AddAssetInfoToTable(item, queryViewFields, dataTable, m_siteCollection.ID);
		}
		startToken = num.ToString(CultureInfo.InvariantCulture);
		return dataTable;
	}

	public DataTable GetParentAsset(SPAssetKey assetKey, string[] queryViewFields)
	{
		DataTable dataTable = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
		SPListItem listItemByUrl = GetListItemByUrl(assetKey.HelpAssetUrl);
		if (listItemByUrl == null)
		{
			return dataTable;
		}
		SPFolder parentFolder = SPQueryProviderHelper.GetParentFolder(listItemByUrl);
		string rootFolderUrl = m_helpList.RootFolderUrl;
		if (SPQueryProviderHelper.IsValid(parentFolder) && string.Compare(parentFolder.Url, rootFolderUrl, StringComparison.OrdinalIgnoreCase) != 0)
		{
			SPQueryProviderHelper.AddAssetInfoToTable(parentFolder.Item, queryViewFields, dataTable, m_siteCollection.ID);
		}
		return dataTable;
	}

	public DataTable GetBreadcrumbs(SPAssetKey assetKey, string[] queryViewFields)
	{
		DataTable dataTable = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
		SPListItem listItemByUrl = GetListItemByUrl(assetKey.HelpAssetUrl);
		if (listItemByUrl == null)
		{
			return dataTable;
		}
		SPQueryProviderHelper.AddAssetInfoToTable(listItemByUrl, queryViewFields, dataTable, m_siteCollection.ID);
		string parentItemUrl = SPQueryProviderHelper.GetParentItemUrl(assetKey.HelpAssetUrl);
		string rootFolderUrl = m_helpList.RootFolderUrl;
		while (!string.IsNullOrEmpty(parentItemUrl) && string.Compare(parentItemUrl, rootFolderUrl, StringComparison.OrdinalIgnoreCase) != 0)
		{
			SPListItem listItemByUrl2 = GetListItemByUrl(parentItemUrl);
			SPQueryProviderHelper.AddAssetInfoToTable(listItemByUrl2, queryViewFields, dataTable, m_siteCollection.ID);
			parentItemUrl = SPQueryProviderHelper.GetParentItemUrl(parentItemUrl);
		}
		return dataTable;
	}

	public DataTable GetSeeAlsoAssets(SPAssetKey assetKey, string[] queryViewFields)
	{
		DataTable result = SPQueryProviderHelper.CreateResultsDataTable(queryViewFields);
		SPListItem listItemByUrl = GetListItemByUrl(assetKey.HelpAssetUrl);
		if (listItemByUrl == null)
		{
			return result;
		}
		string text = (string)listItemByUrl["HelpSeeAlso"];
		if (!string.IsNullOrEmpty(text))
		{
			SPListItem itemHelpCollection = SPQueryProviderHelper.GetItemHelpCollection(listItemByUrl);
			if (itemHelpCollection != null && itemHelpCollection.Folder != null)
			{
				result = GetMultipleAssetsByIdOrUrl(text, queryViewFields, itemHelpCollection.Folder);
			}
		}
		return result;
	}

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

	public DataTable Search(string queryText, int startRow, int rowLimit, out int resultsCount, string[] enabledProductKeys, string[] disabledProductKeys, SearchScope scope)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		if (m_siteCollection.SearchServiceInstance == null)
		{
			throw new ArgumentException(SPResource.GetVersionedString15("HelpSearchServiceUnavailableException"), (Exception)new SearchServiceNotFoundException());
		}
		Dictionary<string, SPListItem> dictionary = GetHelpCollectionsForLocale(enabledProductKeys, disabledProductKeys);
		if (scope == SearchScope.Narrow && enabledProductKeys != null)
		{
			List<string> list = new List<string>(enabledProductKeys);
			Dictionary<string, SPListItem> dictionary2 = new Dictionary<string, SPListItem>();
			foreach (KeyValuePair<string, SPListItem> item in dictionary)
			{
				if (list.Contains(item.Key))
				{
					dictionary2.Add(item.Key, item.Value);
				}
			}
			dictionary = dictionary2;
		}
		resultsCount = 0;
		ResultTableCollection val = null;
		FullTextSqlQuery val2 = new FullTextSqlQuery(m_siteCollection);
		try
		{
			((Query)val2).QueryText = BuildQueryStatement(queryText, dictionary);
			((Query)val2).ResultTypes = (ResultType)1;
			((Query)val2).StartRow = startRow;
			((Query)val2).RowLimit = rowLimit;
			((Query)val2).TrimDuplicates = true;
			((Query)val2).KeywordInclusion = (KeywordInclusion)0;
			try
			{
				val = ((Query)val2).Execute();
			}
			catch (Exception ex)
			{
				if (ex is AllNoiseQueryException || ex is QueryContainsOnlyExcludedTermsException)
				{
					ULS.SendTraceTag(1718695780u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Verbose, "{0}", ex.Message);
					resultsCount = 0;
					DataTable dataTable = new DataTable();
					dataTable.Locale = CultureInfo.InvariantCulture;
					return dataTable;
				}
				throw;
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		ResultTable val3 = val[(ResultType)1];
		resultsCount = val3.TotalRows;
		return GetDataTableFromResultTable(val3);
	}

	private string BuildQueryStatement(string queryText, Dictionary<string, SPListItem> localeCollections)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "select Path,title from scope() where freetext(DefaultProperties, '{0}', {1}) ", new object[2]
		{
			SPQueryProviderHelper.FilterStringForSQLInjection(queryText),
			CultureInfo.CurrentCulture.LCID
		}));
		if (localeCollections == null || localeCollections.Count == 0)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "and site='{0}' ", new object[1] { SPQueryProviderHelper.EncodePathForSQLQuery(m_helpList.RootFolderUrl) }));
		}
		else
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "and ("));
			bool flag = true;
			foreach (KeyValuePair<string, SPListItem> localeCollection in localeCollections)
			{
				if (!flag)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "or "));
				}
				else
				{
					flag = false;
				}
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "site='{0}' ", new object[1] { SPQueryProviderHelper.EncodePathForSQLQuery(SPUrlUtility.CombineUrl(m_web.Url, localeCollection.Value.Url)) }));
			}
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, ")"));
		}
		return stringBuilder.ToString();
	}

	private DataTable GetDataTableFromResultTable(ResultTable rt)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		SPQueryProviderHelper.AddColumnsToTable(dataTable, new string[1] { SPAssetKey.ColumnName });
		SPQueryProviderHelper.AddColumnsToTable(dataTable, CustomColumns);
		while (rt.Read())
		{
			DataRow dataRow = dataTable.NewRow();
			SPQueryProviderHelper.SetColumnsValues(rt, CustomColumns, dataRow);
			AddAssetKeyValuesToRow((string)dataRow["Path"], dataRow, out var found);
			if (found)
			{
				dataTable.Rows.Add(dataRow);
			}
		}
		return dataTable;
	}

	private void AddAssetKeyValuesToRow(string url, DataRow row, out bool found)
	{
		found = false;
		SPFile file = m_web.GetFile(url);
		if (file.Item != null)
		{
			row[SPAssetKey.ColumnName] = new SPAssetKey(m_web.GetServerRelativeUrlFromUrl(url), m_siteCollection.ID);
			found = true;
		}
	}
}
