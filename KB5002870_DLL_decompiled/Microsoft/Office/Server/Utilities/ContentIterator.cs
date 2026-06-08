using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ContentIterator
{
	public delegate void SiteProcessor(SPSite site);

	public delegate bool SiteProcessorErrorCallout(SPSite site, Exception e);

	public delegate void SitesProcessor(SPSiteCollection sites);

	public delegate void WebProcessor(SPWeb web);

	public delegate bool WebProcessorErrorCallout(SPWeb web, Exception e);

	public delegate void ListProcessor(SPList list);

	public delegate bool ListProcessorErrorCallout(SPList list, Exception e);

	public delegate void ItemsProcessor(SPListItemCollection items);

	public delegate bool ItemsProcessorErrorCallout(SPListItemCollection items, Exception e);

	public delegate void ItemProcessor(SPListItem item);

	public delegate bool ItemProcessorErrorCallout(SPListItem item, Exception e);

	public delegate void FileProcessor(SPFile file);

	public delegate bool FileProcessorErrorCallout(SPFile file, Exception e);

	private const string itemEnumerationOrderByID = "<OrderBy Override='TRUE'><FieldRef Name='ID' /></OrderBy>";

	private const string itemEnumerationOrderByIDDesc = "<OrderBy Override='TRUE' ><FieldRef Name='ID' Ascending='FALSE' /></OrderBy>";

	private const string itemEnumerationOrderByPath = "<OrderBy Override='TRUE'><FieldRef Name='FileDirRef' /><FieldRef Name='FileLeafRef' /></OrderBy>";

	private const string itemEnumerationOrderByNVPField = "<OrderBy UseIndexForOrderBy='TRUE' Override='TRUE' />";

	private const string itemCoreViewFields = "<FieldRef Name=\"ID\" /><FieldRef Name=\"Title\" /><FieldRef Name=\"FileRef\" /><FieldRef Name=\"FileDirRef\" /><FieldRef Name=\"FileLeafRef\" /><FieldRef Name=\"FSObjType\" /><FieldRef Name=\"ContentTypeId\" />";

	private const uint iMAX_ROW_LIMIT = 2147483647u;

	private const uint DefaultMaxItemsPerThrottledOperation = 5000u;

	public const uint MaxItemsPerQuery = 200u;

	public const uint MaxItemsPerQueryWithViewFields = 2000u;

	private static Guid s_guidUseSPResourcePath = new Guid("{5ACBB79A-F741-47D8-A077-BF852FA7D32E}");

	private string m_name;

	private ContentIterator m_ciParent;

	private bool m_cancel;

	private bool m_cancelled;

	private bool m_disableStrictQuerySemantics;

	public static string ItemEnumerationOrderByID => "<OrderBy Override='TRUE'><FieldRef Name='ID' /></OrderBy>";

	public static string ItemEnumerationOrderByIDDesc => "<OrderBy Override='TRUE' ><FieldRef Name='ID' Ascending='FALSE' /></OrderBy>";

	public static string ItemEnumerationOrderByPath => "<OrderBy Override='TRUE'><FieldRef Name='FileDirRef' /><FieldRef Name='FileLeafRef' /></OrderBy>";

	public static string ItemEnumerationOrderByNVPField => "<OrderBy UseIndexForOrderBy='TRUE' Override='TRUE' />";

	public static string ItemCoreViewFields => "<FieldRef Name=\"ID\" /><FieldRef Name=\"Title\" /><FieldRef Name=\"FileRef\" /><FieldRef Name=\"FileDirRef\" /><FieldRef Name=\"FileLeafRef\" /><FieldRef Name=\"FSObjType\" /><FieldRef Name=\"ContentTypeId\" />";

	public static string FolderCoreViewFields => ItemCoreViewFields;

	public bool StrictQuerySemantics
	{
		get
		{
			return !m_disableStrictQuerySemantics;
		}
		set
		{
			m_disableStrictQuerySemantics = !value;
		}
	}

	public string Name => m_name;

	public bool Cancel
	{
		get
		{
			return m_cancel;
		}
		set
		{
			m_cancel = value;
		}
	}

	public bool Cancelled => m_cancelled;

	public ContentIterator()
	{
	}

	public ContentIterator(string name)
		: this(name, null)
	{
	}

	public ContentIterator(ContentIterator ciParent)
		: this(null, ciParent)
	{
	}

	public ContentIterator(string name, ContentIterator ciParent)
	{
		m_name = name;
		m_ciParent = ciParent;
		if (string.IsNullOrEmpty(m_name) && m_ciParent != null)
		{
			m_name = m_ciParent.Name;
		}
	}

	protected string GetMonitoredScopeName(string strScope, string strName)
	{
		if (string.IsNullOrEmpty(strName))
		{
			strName = "(root)";
		}
		return string.Format(CultureInfo.InvariantCulture, "{0} - Processing {1}: {2}", new object[3] { Name, strScope, strName });
	}

	public bool ShouldCancel(IterationGranularity granularity)
	{
		if (!Cancelled)
		{
			m_cancelled = ShouldCancelCore(granularity);
		}
		return Cancelled;
	}

	protected virtual bool ShouldCancelCore(IterationGranularity granularity)
	{
		if (!Cancel)
		{
			if (m_ciParent != null)
			{
				return m_ciParent.ShouldCancel(granularity);
			}
			return false;
		}
		return true;
	}

	protected virtual void ResumeProcessSites(SPSiteCollection sites, out string[] siteNames, out int cSites, out int iSite)
	{
		if (sites == null)
		{
			throw new ArgumentNullException("sites");
		}
		siteNames = sites.Names;
		cSites = ((SPBaseCollection)sites).Count;
		iSite = 0;
	}

	protected virtual void OnProcessedSite(SPSite site, string strSiteName)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (string.IsNullOrEmpty(strSiteName))
		{
			strSiteName = "(root site collection)";
		}
		if (!Cancelled)
		{
			ULS.SendTraceTag(946299952u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "{0} - Processed site: {1}", Name, strSiteName);
		}
		else
		{
			ULS.SendTraceTag(1668969267u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "{0} - Paused processing site: {1}", Name, strSiteName);
		}
	}

	protected virtual void ResumeProcessWebs(string strSiteId, SPWebCollection webs, out string[] webNames, out int cWebs, out int iWeb)
	{
		if (webs == null)
		{
			throw new ArgumentNullException("webs");
		}
		webNames = webs.Names;
		cWebs = ((SPBaseCollection)webs).Count;
		iWeb = 0;
	}

	protected virtual void OnProcessedWeb(string strSiteId, SPWeb web, string strWebName)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (string.IsNullOrEmpty(strWebName))
		{
			strWebName = "(root site)";
		}
		if (!Cancelled)
		{
			ULS.SendTraceTag(946299953u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "{0} - Processed web: {1}", Name, strWebName);
		}
		else
		{
			ULS.SendTraceTag(1668969268u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "{0} - Paused processing web: {1}", Name, strWebName);
		}
	}

	protected virtual void ResumeProcessLists(string strWebId, SPListCollection lists, out string[] listNames, out int cLists, out int iList)
	{
		if (lists == null)
		{
			throw new ArgumentNullException("lists");
		}
		listNames = null;
		cLists = ((SPBaseCollection)lists).Count;
		iList = 0;
	}

	protected virtual void OnProcessedList(string strWebId, SPList list, string strListTitle, string strListName)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (!Cancelled)
		{
			ULS.SendTraceTag(946299954u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "{0} - Processed list: {1}", Name, strListTitle);
		}
		else
		{
			ULS.SendTraceTag(1668969269u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "{0} - Paused processing list: {1}", Name, strListTitle);
		}
	}

	protected virtual void ResumeProcessListItemsBatch(string strListId, out string strPagingInfo)
	{
		strPagingInfo = null;
	}

	protected virtual void OnProcessedListItemsBatch(string strListId, SPListItemCollection items, int batchNo, int batchItemCount)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		if (!Cancelled)
		{
			ULS.SendTraceTag(1664639285u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "{0} - Processed batch #{1} with {2} items", Name, batchNo.ToString(CultureInfo.InvariantCulture), batchItemCount.ToString(CultureInfo.InvariantCulture));
		}
		else
		{
			ULS.SendTraceTag(1668969270u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "{0} - Paused processing batch #{1} with {2} items", Name, batchNo.ToString(CultureInfo.InvariantCulture), batchItemCount.ToString(CultureInfo.InvariantCulture));
		}
	}

	public void ExecuteSitesProcessingDirect(SitesProcessor sitesProcessor)
	{
		if (sitesProcessor == null)
		{
			throw new ArgumentNullException("sitesProcessor");
		}
		foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services)
		{
			SPWebService val = (SPWebService)(object)((item is SPWebService) ? item : null);
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)val.WebApplications)
				{
					sitesProcessor(item2.Sites);
					if (ShouldCancel(IterationGranularity.WebApplication))
					{
						break;
					}
				}
			}
			if (ShouldCancel(IterationGranularity.Service))
			{
				break;
			}
		}
	}

	public void ProcessSites(SPSiteCollection sites, SiteProcessor siteProcessor, SiteProcessorErrorCallout errorCallout)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		if (sites == null)
		{
			throw new ArgumentNullException("sites");
		}
		if (siteProcessor == null)
		{
			throw new ArgumentNullException("siteProcessor");
		}
		ResumeProcessSites(sites, out var siteNames, out var cSites, out var i);
		for (; i < cSites; i = checked(i + 1))
		{
			SPSite val = sites[i];
			try
			{
				SPMonitoredScope val2 = new SPMonitoredScope(GetMonitoredScopeName("site", siteNames[i]));
				try
				{
					siteProcessor(val);
					OnProcessedSite(val, siteNames[i]);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			catch (Exception e)
			{
				if (errorCallout == null || errorCallout(val, e))
				{
					throw;
				}
			}
			finally
			{
				val.Close();
			}
			if (ShouldCancel(IterationGranularity.SiteCollection))
			{
				break;
			}
		}
	}

	public void ProcessSite(SPSite site, WebProcessor webProcessor, WebProcessorErrorCallout errorCallout)
	{
		ProcessSite(site, fSetThreadCulture: true, webProcessor, errorCallout);
	}

	public void ProcessSite(SPSite site, bool fSetThreadCulture, WebProcessor webProcessor, WebProcessorErrorCallout errorCallout)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (site.AllWebs == null)
		{
			throw new ArgumentNullException("site.AllWebs");
		}
		if (webProcessor == null)
		{
			throw new ArgumentNullException("webProcessor");
		}
		SPWebCollection allWebs = site.AllWebs;
		string strSiteId = site.ID.ToString("B");
		ResumeProcessWebs(strSiteId, allWebs, out var webNames, out var cWebs, out var i);
		for (; i < cWebs; i = checked(i + 1))
		{
			SPWeb web = allWebs[i];
			try
			{
				SPMonitoredScope val = new SPMonitoredScope(GetMonitoredScopeName("web", webNames[i]));
				try
				{
					if (fSetThreadCulture)
					{
						CultureUtility.RunWithWebCulture(web, delegate
						{
							webProcessor(web);
						});
					}
					else
					{
						webProcessor(web);
					}
					OnProcessedWeb(strSiteId, web, webNames[i]);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (Exception e)
			{
				if (errorCallout == null || errorCallout(web, e))
				{
					throw;
				}
			}
			finally
			{
				web.Close();
			}
			if (ShouldCancel(IterationGranularity.Web))
			{
				break;
			}
		}
	}

	public void ProcessLists(SPListCollection lists, ListProcessor listProcessor, ListProcessorErrorCallout errorCallout)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		if (lists == null)
		{
			throw new ArgumentNullException("lists");
		}
		if (listProcessor == null)
		{
			throw new ArgumentNullException("listProcessor");
		}
		string strWebId = lists.Web.ID.ToString("B");
		ResumeProcessLists(strWebId, lists, out var listNames, out var cLists, out var i);
		for (; i < cLists; i = checked(i + 1))
		{
			string text = ((listNames != null) ? listNames[i] : null);
			SPList val = ((!string.IsNullOrEmpty(text)) ? lists[new Guid(text)] : lists[i]);
			try
			{
				string title = val.Title;
				SPMonitoredScope val2 = new SPMonitoredScope(GetMonitoredScopeName("list", title));
				try
				{
					listProcessor(val);
					OnProcessedList(strWebId, val, title, text);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			catch (Exception e)
			{
				if (errorCallout == null || errorCallout(val, e))
				{
					throw;
				}
			}
			if (ShouldCancel(IterationGranularity.List))
			{
				break;
			}
		}
	}

	public void ProcessListItems(SPList list, string strQuery, bool fRecursive, ItemsProcessor itemsProcessor, ItemsProcessorErrorCallout errorCallout)
	{
		ProcessListItems(list, strQuery, 0u, fRecursive, itemsProcessor, errorCallout);
	}

	public void ProcessListItems(SPList list, string strQuery, uint rowLimit, bool fRecursive, ItemsProcessor itemsProcessor, ItemsProcessorErrorCallout errorCallout)
	{
		ProcessListItems(list, strQuery, rowLimit, fRecursive, null, itemsProcessor, errorCallout);
	}

	public void ProcessListItems(SPList list, string strQuery, uint rowLimit, bool fRecursive, SPFolder folder, ItemsProcessor itemsProcessor, ItemsProcessorErrorCallout errorCallout)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (itemsProcessor == null)
		{
			throw new ArgumentNullException("itemsProcessor");
		}
		SPQuery val = new SPQuery();
		if (!string.IsNullOrEmpty(strQuery))
		{
			val.Query = strQuery;
		}
		val.RowLimit = rowLimit;
		if (folder != null)
		{
			val.Folder = folder;
		}
		if (fRecursive)
		{
			val.ViewAttributes = "Scope=\"RecursiveAll\"";
		}
		ProcessListItems(list, val, itemsProcessor, errorCallout);
	}

	public void ProcessListItems(SPList list, SPQuery query, ItemProcessor itemProcessor, ItemProcessorErrorCallout errorCallout)
	{
		ProcessListItems(list, query, fIterateInReverseOrder: false, itemProcessor, errorCallout);
	}

	public void ProcessListItems(SPList list, SPQuery query, bool fIterateInReverseOrder, ItemProcessor itemProcessor, ItemProcessorErrorCallout errorCallout)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		if (itemProcessor == null)
		{
			throw new ArgumentNullException("itemProcessor");
		}
		ProcessListItems(list, query, delegate(SPListItemCollection items)
		{
			ProcessItems(items, fIncludeFolderItems: false, fIterateInReverseOrder, itemProcessor, errorCallout);
		}, null);
	}

	public void ProcessListItems(SPList list, SPQuery query, ItemsProcessor itemsProcessor, ItemsProcessorErrorCallout errorCallout)
	{
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected O, but got Unknown
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		if (itemsProcessor == null)
		{
			throw new ArgumentNullException("itemsProcessor");
		}
		if (!list.HasExternalDataSource && list.ItemCount == 0)
		{
			return;
		}
		if (list.HasExternalDataSource && query.RowLimit == 0)
		{
			ULS.SendTraceTag(1651403824u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "RowLimit set for list with external data source...setting RowLimit for query: {0}", query.Query);
			query.RowLimit = 2147483647u;
		}
		else if (query.RowLimit == 0 || query.RowLimit == int.MaxValue)
		{
			ULS.SendTraceTag(1630696554u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "RowLimit unset...using default RowLimit for query: {0}", query.Query);
			query.RowLimit = (string.IsNullOrEmpty(query.ViewFields) ? 200u : 2000u);
		}
		if (!list.HasExternalDataSource && StrictQuerySemantics)
		{
			query.QueryThrottleMode = (SPQueryThrottleOption)2;
		}
		string strListId = list.ID.ToString("B");
		string title = list.Title;
		ResumeProcessListItemsBatch(strListId, out var strPagingInfo);
		if (!string.IsNullOrEmpty(strPagingInfo))
		{
			query.ListItemCollectionPosition = new SPListItemCollectionPosition(strPagingInfo);
		}
		int num = 0;
		do
		{
			SPListItemCollection items = list.GetItems(query);
			int count = ((SPBaseCollection)items).Count;
			num = checked(num + 1);
			try
			{
				string strName = string.Format(CultureInfo.InvariantCulture, "#{0} with {1} items from list {2}", new object[3] { num, count, title });
				SPMonitoredScope val = new SPMonitoredScope(GetMonitoredScopeName("batch", strName));
				try
				{
					itemsProcessor(items);
					OnProcessedListItemsBatch(strListId, items, num, count);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (Exception e)
			{
				if (errorCallout == null || errorCallout(items, e))
				{
					throw;
				}
			}
			if (ShouldCancel(IterationGranularity.Item))
			{
				break;
			}
			query.ListItemCollectionPosition = items.ListItemCollectionPosition;
		}
		while (query.ListItemCollectionPosition != null);
	}

	public void ProcessListItems(SPList list, ItemProcessor itemProcessor, ItemProcessorErrorCallout errorCallout)
	{
		ProcessListItems(list, fIterateInReverseOrder: false, itemProcessor, errorCallout);
	}

	public void ProcessListItems(SPList list, bool fIterateInReverseOrder, ItemProcessor itemProcessor, ItemProcessorErrorCallout errorCallout)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (itemProcessor == null)
		{
			throw new ArgumentNullException("itemProcessor");
		}
		string strQuery = ((!list.HasExternalDataSource) ? ItemEnumerationOrderByID : null);
		ProcessListItems(list, strQuery, fRecursive: true, delegate(SPListItemCollection items)
		{
			ProcessItems(items, fIncludeFolderItems: false, fIterateInReverseOrder, itemProcessor, errorCallout);
		}, (SPListItemCollection items, Exception e) => true);
	}

	public void ProcessItems(SPListItemCollection items, ItemProcessor itemProcessor, ItemProcessorErrorCallout errorCallout)
	{
		ProcessItems(items, fIncludeFolderItems: false, itemProcessor, errorCallout);
	}

	public void ProcessItems(SPListItemCollection items, bool fIncludeFolderItems, ItemProcessor itemProcessor, ItemProcessorErrorCallout errorCallout)
	{
		ProcessItems(items, fIncludeFolderItems, fIterateInReverseOrder: false, itemProcessor, errorCallout);
	}

	public void ProcessItems(SPListItemCollection items, bool fIncludeFolderItems, bool fIterateInReverseOrder, ItemProcessor itemProcessor, ItemProcessorErrorCallout errorCallout)
	{
		ProcessItems(items, fIncludeFolderItems, fIterateInReverseOrder, null, itemProcessor, errorCallout);
	}

	internal void ProcessItems(SPListItemCollection items, bool fIncludeFolderItems, bool fIterateInReverseOrder, MonitoredScopeWrapper monitoredScopeWrapper, ItemProcessor itemProcessor, ItemProcessorErrorCallout errorCallout)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		if (itemProcessor == null)
		{
			throw new ArgumentNullException("itemProcessor");
		}
		checked
		{
			if (fIterateInReverseOrder)
			{
				for (int num = ((SPBaseCollection)items).Count - 1; num >= 0; num--)
				{
					ProcessItem(items[num], fIncludeFolderItems, monitoredScopeWrapper, itemProcessor, errorCallout);
					if (ShouldCancel(IterationGranularity.Item))
					{
						break;
					}
				}
				return;
			}
			for (int i = 0; i < ((SPBaseCollection)items).Count; i++)
			{
				ProcessItem(items[i], fIncludeFolderItems, monitoredScopeWrapper, itemProcessor, errorCallout);
				if (ShouldCancel(IterationGranularity.Item))
				{
					break;
				}
			}
		}
	}

	public void ProcessFiles(SPListItemCollection items, bool fIterateInReverseOrder, FileProcessor fileProcessor, FileProcessorErrorCallout errorCallout)
	{
		ProcessFiles(items, fIterateInReverseOrder, fileProcessor, errorCallout);
	}

	public void ProcessFiles(SPListItemCollection items, FileProcessor fileProcessor, FileProcessorErrorCallout errorCallout)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		if (fileProcessor == null)
		{
			throw new ArgumentNullException("fileProcessor");
		}
		ProcessItems(items, delegate(SPListItem item)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			if ((int)item.FileSystemObjectType == 0)
			{
				fileProcessor(item.File);
			}
		}, (SPListItem item, Exception e) => errorCallout == null || errorCallout(item.File, e));
	}

	private static void ProcessItem(SPListItem item, bool fIncludeFolderItems, MonitoredScopeWrapper monitoredScopeWrapper, ItemProcessor itemProcessor, ItemProcessorErrorCallout errorCallout)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (itemProcessor == null)
		{
			throw new ArgumentNullException("itemProcessor");
		}
		if (!fIncludeFolderItems && (int)item.FileSystemObjectType == 1)
		{
			return;
		}
		try
		{
			if (monitoredScopeWrapper != null)
			{
				ULS.SendTraceTag(1633776177u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "Running {0} for item {1}", monitoredScopeWrapper.ScopeName, item.Url);
				monitoredScopeWrapper.RunWithMonitoredScope(delegate
				{
					itemProcessor(item);
				});
			}
			else
			{
				itemProcessor(item);
			}
		}
		catch (Exception e)
		{
			if (errorCallout == null || errorCallout(item, e))
			{
				throw;
			}
		}
	}

	protected void ProcessFile(SPFile file, FileProcessor fileProcessor, FileProcessorErrorCallout errorCallout)
	{
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		if (fileProcessor == null)
		{
			throw new ArgumentNullException("fileProcessor");
		}
		try
		{
			fileProcessor(file);
		}
		catch (Exception e)
		{
			if (errorCallout == null || errorCallout(file, e))
			{
				throw;
			}
		}
	}

	private static string ItemsOfContentTypeOrChildQueryNoOrderBy(string strContentTypeId)
	{
		return "<Where><BeginsWith><FieldRef Name='ContentTypeId'/><Value Type='ContentTypeId'>" + strContentTypeId + "</Value></BeginsWith></Where>";
	}

	private static string ItemsOfContentTypeIdQueryNoOrderBy(string strContentTypeId)
	{
		return "<Where><Eq><FieldRef Name='ContentTypeId'/><Value Type='ContentTypeId'>" + strContentTypeId + "</Value></Eq></Where>";
	}

	private static string ItemsOfContentTypeQueryNoOrderBy(string strContentTypeName)
	{
		return "<Where><Eq><FieldRef Name='ContentType'/><Value Type='Text'>" + strContentTypeName + "</Value></Eq></Where>";
	}

	public static string ItemsOfContentTypeIdQuery(string strContentTypeId)
	{
		return ItemsOfContentTypeIdQueryNoOrderBy(strContentTypeId) + "<OrderBy UseIndexForOrderBy='TRUE' Override='TRUE' />";
	}

	public static string ItemsOfContentTypeOrChildQuery(string strContentTypeId)
	{
		return ItemsOfContentTypeOrChildQueryNoOrderBy(strContentTypeId) + "<OrderBy UseIndexForOrderBy='TRUE' Override='TRUE' />";
	}

	public static string ItemsOfContentTypeIdQueryInFolder(string strContentTypeId)
	{
		return ItemsOfContentTypeIdQueryNoOrderBy(strContentTypeId) + ItemEnumerationOrderByPath;
	}

	public static string ItemsOfContentTypeOrChildQueryInFolder(string strContentTypeId)
	{
		return ItemsOfContentTypeOrChildQueryNoOrderBy(strContentTypeId) + ItemEnumerationOrderByPath;
	}

	public static string ItemsOfContentTypeQuery(string strContentTypeName)
	{
		return ItemsOfContentTypeQueryNoOrderBy(strContentTypeName) + ItemEnumerationOrderByNVPField;
	}

	public static string ItemsOfContentTypeQueryInFolder(string strContentTypeName)
	{
		return ItemsOfContentTypeQueryNoOrderBy(strContentTypeName) + ItemEnumerationOrderByPath;
	}

	public static bool ListHasItemsOfContentTypeId(SPList list, string strContentTypeId, SPFolder folder, bool fRecursive)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (string.IsNullOrEmpty(strContentTypeId))
		{
			throw new ArgumentNullException("strContentTypeId");
		}
		if (list.HasExternalDataSource)
		{
			throw new NotSupportedException();
		}
		string queryText = ((folder != null) ? ItemsOfContentTypeIdQueryInFolder(strContentTypeId) : ItemsOfContentTypeIdQuery(strContentTypeId));
		return ListHasItemsOfContentTypeCore(list, queryText, folder, fRecursive);
	}

	public static bool ListHasItemsOfContentTypeOrChild(SPList list, string strContentTypeId, SPFolder folder, bool fRecursive)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (string.IsNullOrEmpty(strContentTypeId))
		{
			throw new ArgumentNullException("strContentTypeId");
		}
		if (list.HasExternalDataSource)
		{
			throw new NotSupportedException();
		}
		string queryText = ((folder != null) ? ItemsOfContentTypeOrChildQueryInFolder(strContentTypeId) : ItemsOfContentTypeOrChildQuery(strContentTypeId));
		return ListHasItemsOfContentTypeCore(list, queryText, folder, fRecursive);
	}

	public static bool ListHasItemsOfContentType(SPList list, string strContentTypeName, SPFolder folder, bool fRecursive)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (string.IsNullOrEmpty(strContentTypeName))
		{
			throw new ArgumentNullException("strContentTypeName");
		}
		if (list.HasExternalDataSource)
		{
			throw new NotSupportedException();
		}
		string queryText = ((folder != null) ? ItemsOfContentTypeQueryInFolder(strContentTypeName) : ItemsOfContentTypeQuery(strContentTypeName));
		return ListHasItemsOfContentTypeCore(list, queryText, folder, fRecursive);
	}

	private static bool ListHasItemsOfContentTypeCore(SPList list, string queryText, SPFolder folder, bool fRecursive)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.Folder = folder;
		val.RowLimit = 1u;
		val.Query = queryText;
		if (fRecursive)
		{
			val.ViewAttributes = "Scope=\"RecursiveAll\"";
		}
		val.ViewFields = "<FieldRef Name=\"ID\"/>";
		val.ViewFieldsOnly = true;
		val.QueryThrottleMode = (SPQueryThrottleOption)2;
		SPListItemCollection items = list.GetItems(val);
		if (items != null)
		{
			return ((SPBaseCollection)items).Count > 0;
		}
		return false;
	}

	public static bool ListHasIndexedContentType(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (list.HasExternalDataSource)
		{
			throw new NotSupportedException();
		}
		SPField field;
		return ListHasIndexedField(list, SPBuiltInFieldId.ContentTypeId, out field);
	}

	private static bool ListHasIndexedField(SPList list, Guid fieldId, out SPField field)
	{
		field = list.Fields[fieldId];
		if (field == null)
		{
			throw new ArgumentException("list");
		}
		return field.Indexed;
	}

	public static bool? EnsureContentTypeIndexed(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		return EnsureFieldIndexed(list, SPBuiltInFieldId.ContentTypeId);
	}

	public static bool? EnsureFieldIndexed(SPList list, Guid fieldId)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		return EnsureFieldIndexedEx(list, fieldId, deferIndexCreation: false);
	}

	public static bool? EnsureFieldIndexedEx(SPList list, Guid fieldId, bool deferIndexCreation)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		return EnsureFieldIndexedEx(list, list.Fields[fieldId], deferIndexCreation);
	}

	public static bool? EnsureFieldIndexedEx(SPList list, string fieldName, bool deferIndexCreation)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		return EnsureFieldIndexedEx(list, list.Fields.GetField(fieldName), deferIndexCreation);
	}

	public static bool? EnsureFieldIndexedEx(SPList list, SPField field, bool deferIndexCreation)
	{
		//IL_00ee: Expected O, but got Unknown
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (list.HasExternalDataSource)
		{
			throw new NotSupportedException();
		}
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		if (field.Indexed)
		{
			return null;
		}
		if (deferIndexCreation && (double)list.ItemCount < 0.8 * (double)list.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation)
		{
			return false;
		}
		string internalName = field.InternalName;
		string title = list.Title;
		try
		{
			ULS.SendTraceTag(1651863608u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "EnsureFieldIndexed: Marking {0} field as indexed for list {1}", internalName, title);
			field.Indexed = true;
			field.Update();
			ULS.SendTraceTag(1651863609u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "EnsureFieldIndexed: Marked {0} field as indexed for list {1}", internalName, title);
			return true;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(1651863856u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Monitorable, "EnsureFieldIndexed: Unable to index {0} field - SPException ({1}): {2}", internalName, title, ex2.ErrorCode, ((Exception)(object)ex2).Message);
		}
		catch (ArgumentException ex3)
		{
			ULS.SendTraceTag(1651863857u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Monitorable, "EnsureFieldIndexed: Unable to index {0} field for list {1}: {2}", internalName, title, ex3.Message);
		}
		return false;
	}

	public static bool? EnsureContentTypeIndexedIfLargeList(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		return EnsureFieldIndexedEx(list, SPBuiltInFieldId.ContentTypeId, deferIndexCreation: true);
	}

	public static bool UseLargeListQuerySemantics(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (!list.HasExternalDataSource)
		{
			return list.ItemCount > Math.Min(5000u, list.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation);
		}
		return false;
	}

	public void ProcessItemsInFolder(SPList list, SPFolder folder, bool fRecursive, bool fIncludeFolderItems, bool fIterateInReverseOrder, ItemProcessor itemProcessor, ItemProcessorErrorCallout errorCallout)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (folder == null)
		{
			throw new ArgumentNullException("folder");
		}
		if (itemProcessor == null)
		{
			throw new ArgumentNullException("itemProcessor");
		}
		if (folder.ParentWeb == null)
		{
			throw new ArgumentNullException("folder.ParentWeb");
		}
		if (folder.ParentWeb.Lists == null)
		{
			throw new ArgumentNullException("folder.ParentWeb.Lists");
		}
		if (folder.ItemCount != 0)
		{
			string strQuery = ((!list.HasExternalDataSource) ? ItemEnumerationOrderByPath : null);
			ProcessListItems(list, strQuery, 0u, fRecursive, folder, delegate(SPListItemCollection items)
			{
				ProcessItems(items, fIncludeFolderItems, fIterateInReverseOrder, itemProcessor, errorCallout);
			}, null);
		}
	}

	public void ProcessItemsInFolder(SPList list, SPFolder folder, bool fRecursive, bool fIncludeFolderItems, ItemProcessor itemProcessor, ItemProcessorErrorCallout errorCallout)
	{
		ProcessItemsInFolder(list, folder, fRecursive, fIncludeFolderItems, fIterateInReverseOrder: false, itemProcessor, errorCallout);
	}

	public void ProcessFilesInFolder(SPFolder folder, bool fRecursive, FileProcessor fileProcessor, FileProcessorErrorCallout errorCallout)
	{
		if (folder == null)
		{
			throw new ArgumentNullException("folder");
		}
		SPList list = folder.ParentWeb.Lists[folder.ParentListId];
		ProcessFilesInFolder(list, folder, fRecursive, fileProcessor, errorCallout);
	}

	public void ProcessFilesInFolder(SPList list, SPFolder folder, bool fRecursive, FileProcessor fileProcessor, FileProcessorErrorCallout errorCallout)
	{
		if (folder == null)
		{
			throw new ArgumentNullException("folder");
		}
		if (fileProcessor == null)
		{
			throw new ArgumentNullException("fileProcessor");
		}
		if (folder.ParentWeb == null)
		{
			throw new ArgumentNullException("folder.ParentWeb");
		}
		if (folder.ParentWeb.Lists == null)
		{
			throw new ArgumentNullException("folder.ParentWeb.Lists");
		}
		ProcessItemsInFolder(list, folder, fRecursive, fIncludeFolderItems: false, delegate(SPListItem item)
		{
			fileProcessor(item.File);
		}, (SPListItem item, Exception e) => errorCallout == null || errorCallout(item.File, e));
	}

	public static SPListItem GetAnyListItemInList(SPList list)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		SPQuery val = new SPQuery();
		val.RowLimit = 1u;
		if (!list.HasExternalDataSource)
		{
			val.Query = ItemEnumerationOrderByID;
		}
		SPListItemCollection items = list.GetItems(val);
		if (items != null && ((SPBaseCollection)items).Count > 0)
		{
			return items[0];
		}
		return null;
	}

	[PoundPercentUnsafe("Use GetFileInFolder(SPFolder folder, SPResourcePath filePath) instead", "37849ab3-cb4c-41d7-9972-fc8caa3318bf")]
	public static SPFile GetFileInFolder(SPFolder folder, string fileUrl)
	{
		if (string.IsNullOrEmpty(fileUrl))
		{
			throw new ArgumentNullException("fileUrl");
		}
		SPResourcePath fileNamePath = SPResourcePath.FromLegacyUrl(fileUrl);
		return GetFileInFolder(folder, fileNamePath);
	}

	public static SPFile GetFileInFolder(SPFolder folder, SPResourcePath fileNamePath)
	{
		//IL_009c: Expected O, but got Unknown
		SPFile result = null;
		if (folder == null)
		{
			throw new ArgumentNullException("folder");
		}
		if (folder.ParentWeb == null)
		{
			throw new ArgumentNullException("folder.ParentWeb");
		}
		if (SPResourcePath.IsNullOrEmpty(fileNamePath))
		{
			throw new ArgumentNullException("fileNamePath");
		}
		object obj = null;
		try
		{
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "ContentIterator.GetFileInFolderKillSwitchId"))
			{
				SPResourcePath val = SPUrlUtility.CombineUrl(folder.ServerRelativePath, fileNamePath);
				obj = folder.ParentWeb.GetObject(val);
			}
			else
			{
				string text = SPUrlUtility.CombineUrl(folder.ServerRelativeUrl, fileNamePath.DecodedUrl);
				obj = folder.ParentWeb.GetObject(text);
			}
		}
		catch (FileNotFoundException innerException)
		{
			throw new ArgumentOutOfRangeException("fileNamePath", innerException);
		}
		catch (SPException ex)
		{
			SPException innerException2 = ex;
			throw new ArgumentOutOfRangeException("fileNamePath", (Exception)(object)innerException2);
		}
		if (obj == null)
		{
			throw new ArgumentOutOfRangeException("fileNamePath");
		}
		SPFile val2 = (SPFile)((obj is SPFile) ? obj : null);
		SPListItem val3 = (SPListItem)((obj is SPListItem) ? obj : null);
		if (val2 == null && val3 == null)
		{
			throw new ArgumentOutOfRangeException("fileNamePath");
		}
		if (obj != null && val3 != null)
		{
			result = val3.File;
		}
		else if (obj != null && val2 != null)
		{
			result = val2;
		}
		return result;
	}
}
