using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.DocumentManagement.Internal;

internal class Crawler : TimerJobUtility
{
	protected string m_siteUrl;

	protected string m_webUrl;

	protected string m_listName;

	protected string m_itemName;

	protected long m_cSkipped;

	protected long m_cAssigned;

	protected long m_cFailed;

	protected long m_cCheckedOut;

	protected bool m_fOverwriteExisting;

	private ScopedDocIdWorkItemPayload m_scopedRequest;

	public Crawler(SPJobState jobState)
		: base("'Document ID Assignment' Timer Job", jobState)
	{
	}

	public void ProcessSingleWorkItem(SPWorkItem workItem, WorkItemTimerJobState timerJobState)
	{
		ULS.SendTraceTag(1668182329u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID: Crawler/ProcessSingleWorkItem");
		bool flag = SPKillSwitch.IsActivated(DocIdWorkitem.ScopedDocIdWorkItemKillSwitchId, "05/18/2017", "Scoped DocId WorkItem Killswitch");
		try
		{
			DocIdWorkitem docIdWorkitem;
			using (StringReader textReader = new StringReader(workItem.TextPayload))
			{
				XmlSerializer xmlSerializer = (flag ? new XmlSerializer(typeof(DocIdWorkitem)) : new XmlSerializer(typeof(DocIdWorkitem), new Type[1] { typeof(ScopedDocIdWorkItemPayload) }));
				docIdWorkitem = xmlSerializer.Deserialize(textReader) as DocIdWorkitem;
			}
			m_siteUrl = timerJobState.Site.Url;
			m_fOverwriteExisting = docIdWorkitem.fOverwriteExisting;
			m_scopedRequest = ((!flag && docIdWorkitem.ExtraInfo != null && docIdWorkitem.ExtraInfo.Length == 1) ? (docIdWorkitem.ExtraInfo[0] as ScopedDocIdWorkItemPayload) : null);
			if (m_scopedRequest != null)
			{
				_ = m_scopedRequest.ListItemId;
				ULS.SendTraceTag(573068289u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "DocIdWorkItem AssignDocIdsToFolderItems WebId: {0} ListItemId: {1}", m_scopedRequest.WebId, m_scopedRequest.ListItemId);
				try
				{
					SPWeb web = timerJobState.Site.OpenWeb(m_scopedRequest.WebId);
					try
					{
						if (!web.IncludeStorageMetrics)
						{
							web.IncludeStorageMetrics = true;
						}
						SPFolder folder = web.GetFolder(m_scopedRequest.ListItemId);
						int itemsFailed = 0;
						int itemsProcessed = 0;
						int itemsAssigned = 0;
						ProcessItemsInFolder(folder.Item.ParentList, folder, fRecursive: true, fIncludeFolderItems: true, delegate(SPListItem item)
						{
							if (DocIdHandler.AssignDocIdsToFolderItems(item))
							{
								itemsAssigned++;
							}
							itemsProcessed++;
						}, delegate(SPListItem item, Exception ex3)
						{
							itemsFailed++;
							if (itemsFailed == 1)
							{
								ULS.SendTraceTag(573068288u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "DocIdWorkItem AssignDocIdsToFolderItems exception processing item: site {0}, web {1}, list {2}, item {3}: {4}", m_siteUrl, web.Url, item.ParentList.Title, item.Path, ex3);
							}
							return false;
						});
						ULS.SendTraceTag(573068259u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "DocIdWorkItem AssignDocIdsToFolderItems total items processed: {0} assigned: {1} failed: {2}", itemsProcessed, itemsAssigned, itemsFailed);
						return;
					}
					finally
					{
						if (web != null)
						{
							((IDisposable)web).Dispose();
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(573068258u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Unexpected, "Failed to process scoped Document ID assignment for web: {0} folder: {1}, detail error: {2}", m_scopedRequest.WebId, m_scopedRequest.ListItemId, ex.Message);
					throw;
				}
			}
			ULS.SendTraceTag(1668182576u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID: Crawler/ProcessSingleWorkItem: site={0}, OverwriteExisting={1}", m_siteUrl, m_fOverwriteExisting);
			ProcessSite(timerJobState.Site, delegate(SPSite site)
			{
				ProcessSite(site, ProcessSingleWeb, delegate(SPWeb val, Exception ex3)
				{
					ULS.SendTraceTag(913011575u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID assignment job exception processing site {0}, web {1}: {2}", m_siteUrl, m_webUrl, ex3);
					return false;
				});
			});
			long result = 0L;
			string text = ((StringDictionary)(object)timerJobState.Site.RootWeb.Properties)["docid_diwi_lf"];
			if (!string.IsNullOrEmpty(text))
			{
				long.TryParse(text, out result);
			}
			if (docIdWorkitem.Cookie > result)
			{
				((StringDictionary)(object)timerJobState.Site.RootWeb.Properties)["docid_diwi_lf"] = docIdWorkitem.Cookie.ToString(CultureInfo.InvariantCulture);
				timerJobState.Site.RootWeb.Properties.Update();
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(913011576u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID assignment job exception at site {0}: {1}", m_siteUrl, ex2);
		}
		ULS.SendTraceTag(913011578u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID assignment job finished for site collection at {0}: {1} assigned, {2} skipped, {3} checked out, {4} failed.", m_siteUrl, m_cAssigned, m_cSkipped, m_cCheckedOut, m_cFailed);
		if (m_cFailed != 0)
		{
			ULS.SendTraceTag(913011760u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID assignment job finished for site collection at {0} with {1} errors.", m_siteUrl, m_cFailed);
		}
	}

	protected void ProcessSingleWeb(SPWeb web)
	{
		m_webUrl = web.Url;
		if (m_scopedRequest != null && (SPKillSwitch.IsActivated(DocIdWorkitem.ScopedDocIdWorkItemKillSwitchId, "05/18/2017", "Scoped DocId WorkItem Killswitch") || !object.Equals(m_scopedRequest.WebId, web.ID)))
		{
			return;
		}
		ProcessLists(web.Lists, delegate(SPList list)
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Invalid comparison between Unknown and I4
			m_listName = list.Title;
			if ((m_scopedRequest == null || (!SPKillSwitch.IsActivated(DocIdWorkitem.ScopedDocIdWorkItemKillSwitchId, "05/18/2017", "Scoped DocId WorkItem Killswitch") && object.Equals(m_scopedRequest.ListId, list.ID))) && (int)list.BaseType == 1)
			{
				string strQuery = ((!list.HasExternalDataSource) ? ContentIterator.ItemEnumerationOrderByID : null);
				ProcessListItems(list, strQuery, fRecursive: true, delegate(SPListItemCollection items)
				{
					ProcessItems(items, fIncludeFolderItems: true, fIterateInReverseOrder: false, ProcessSingleItem, delegate(SPListItem item, Exception ex)
					{
						m_cFailed++;
						if (m_cFailed == 1)
						{
							ULS.SendTraceTag(913011573u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID assignment job exception processing site {0}, web {1}, list {2}, item {3}: {4}", m_siteUrl, m_webUrl, m_listName, m_itemName, ex);
						}
						return false;
					});
				}, (SPListItemCollection items, Exception e) => true);
			}
		}, delegate(SPList list, Exception ex)
		{
			ULS.SendTraceTag(913011574u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID assignment job exception processing site {0}, web {1}, list {2}: {3}", m_siteUrl, m_webUrl, m_listName, ex);
			return false;
		});
	}

	protected void ProcessSingleItem(SPListItem item)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Invalid comparison between Unknown and I4
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected O, but got Unknown
		m_itemName = item.Name;
		SPContentTypeId contentTypeId = item.ContentTypeId;
		bool flag = false;
		bool flag2 = false;
		if (m_scopedRequest == null)
		{
			flag2 = ((SPContentTypeId)(ref contentTypeId)).IsChildOf(SPBuiltInContentTypeId.Document) || (flag = ((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.DocumentSet));
		}
		else
		{
			flag2 = !SPKillSwitch.IsActivated(DocIdWorkitem.ScopedDocIdWorkItemKillSwitchId, "05/18/2017", "Scoped DocId WorkItem Killswitch") && (contentTypeId == m_scopedRequest.SPContentTypeId || ((SPContentTypeId)(ref contentTypeId)).IsChildOf(m_scopedRequest.SPContentTypeId));
			flag = flag2 && ((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.DocumentSet);
		}
		if (!flag2)
		{
			return;
		}
		bool flag3 = CommonUtilities.IsRecord(item);
		if (!flag)
		{
			SPFile file = item.File;
			if (!flag3 && file != null && ((int)file.CheckOutType == 0 || (int)file.CheckOutType == 1))
			{
				m_cCheckedOut++;
				return;
			}
		}
		bool flag4 = m_fOverwriteExisting;
		if (!flag4)
		{
			string value = (string)((SPItem)item)["_dlc_DocId"];
			flag4 = string.IsNullOrEmpty(value);
		}
		if (flag4)
		{
			if (flag3)
			{
				CommonUtilities.BypassLocks(item, (BypassLockedItemDelegateMethod)delegate(SPListItem argItem)
				{
					DocumentId.AssignDocId(argItem);
				});
			}
			else
			{
				DocumentId.AssignDocId(item);
			}
			m_cAssigned++;
		}
		else
		{
			m_cSkipped++;
		}
	}
}
