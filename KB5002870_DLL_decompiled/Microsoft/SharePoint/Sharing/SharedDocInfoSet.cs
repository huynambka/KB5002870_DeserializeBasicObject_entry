using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(ServerTypeId = "{3AED49F2-5B02-4F61-AFC7-CFB212CA8FCF}", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionChildItemType = typeof(SharedDocumentInfo), RESTfulQueryResultMethodName = "GetSharedDocResult", IsBeta = true)]
internal sealed class SharedDocInfoSet : IEnumerable<SharedDocumentInfo>, IEnumerable
{
	private const int cMaxLimitFromRest = 1000;

	private SPList m_list;

	private string m_nextPageSkipToken;

	private List<SharedDocumentInfo> m_sharedItems;

	internal SharedDocInfoSet(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		m_list = list;
		m_sharedItems = new List<SharedDocumentInfo>();
		BuildSharedDocInfoSet();
	}

	public IEnumerator<SharedDocumentInfo> GetEnumerator()
	{
		if (m_sharedItems != null)
		{
			return m_sharedItems.GetEnumerator();
		}
		return Enumerable.Empty<SharedDocumentInfo>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private void BuildSharedDocInfoSet()
	{
		if (!m_list.Fields.ContainsField("PrincipalCount"))
		{
			ULS.SendTraceTag(22688598u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SharedDocInfoSet.BuildSharedDocInfoSet() stops to get shared items since the list has no field 'PrincipalCount' in Site: {0}, Web: {1}, List: {2}.", m_list.ParentWeb.Site.SiteId.ToString("D"), m_list.ParentWeb.ID.ToString("D"), m_list.ID.ToString("D"));
			return;
		}
		string format = "<Value Type='Integer'>{0}</Value>";
		int? num = null;
		string lastScopeUrl = null;
		RESTfulOperationContext current = RESTfulOperationContext.Current;
		if (current != null && current.Query != null)
		{
			num = current.Query.QueryableExpression.Take;
			lastScopeUrl = current.Query.QueryableExpression.SkipToken;
		}
		int num2 = ((num.HasValue && num.Value < 1000) ? num.Value : 1000);
		int num3 = num2 * 10 / 100;
		int num4 = num2 + ((num3 < 10) ? 10 : num3);
		Collection<SPListItemInfo> itemsWithUniquePermissionsPaged = m_list.GetItemsWithUniquePermissionsPaged(num4, folderOnly: false, lastScopeUrl);
		if (itemsWithUniquePermissionsPaged.Count > 0)
		{
			int num5 = 0;
			while (num5 < itemsWithUniquePermissionsPaged.Count)
			{
				StringBuilder stringBuilder = new StringBuilder();
				int num6 = 0;
				while (num5 < itemsWithUniquePermissionsPaged.Count && num6 < 60)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, format, new object[1] { itemsWithUniquePermissionsPaged[num5].Id });
					num5++;
					num6++;
				}
				SPQuery sPQuery = new SPQuery();
				sPQuery.ViewFields = string.Empty;
				sPQuery.ViewAttributes = "Scope ='RecursiveAll'";
				sPQuery.QueryOpt = SPQuery.SPQueryOpt.ManyItemIds;
				sPQuery.ExpandUserField = true;
				sPQuery.Query = "<Where><In><FieldRef Name='ID' /><Values>" + stringBuilder.ToString() + "</Values></In></Where><OrderBy Override='TRUE'><FieldRef Name='ServerUrl' /></OrderBy>";
				SPListItemCollection items = m_list.GetItems(sPQuery);
				foreach (SPListItem item2 in items)
				{
					int num7 = Convert.ToInt32(item2.GetValue("PrincipalCount", bThrowException: false));
					if (num7 > 0)
					{
						if (!SPSharingUtility.IsOneNoteClassNotebookSectionGroup(item2))
						{
							SharedDocumentInfo item = new SharedDocumentInfo(item2);
							m_sharedItems.Add(item);
						}
						else
						{
							ULS.SendTraceTag(24127049u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SharedDocInfoSet.BuildSharedDocInfoSet: Hiding OneNote Section Group. Item ID: {0}", item2.UniqueId);
						}
					}
				}
				if (m_sharedItems.Count >= num2)
				{
					break;
				}
			}
		}
		int count = m_sharedItems.Count;
		if (count > num2)
		{
			m_sharedItems.RemoveRange(num2, count - num2);
		}
		if (current != null && current.ProxyContext != null)
		{
			if (m_sharedItems.Count == num2)
			{
				m_nextPageSkipToken = m_sharedItems[m_sharedItems.Count - 1].UrlPath.TrimStart('/');
			}
			else if (itemsWithUniquePermissionsPaged.Count == num4)
			{
				m_nextPageSkipToken = itemsWithUniquePermissionsPaged[itemsWithUniquePermissionsPaged.Count - 1].Url;
			}
		}
	}

	internal RESTfulQueryResult<SharedDocumentInfo> GetSharedDocResult(RESTfulQuery query)
	{
		RESTfulQueryResult<SharedDocumentInfo> rESTfulQueryResult = new RESTfulQueryResult<SharedDocumentInfo>(m_sharedItems);
		rESTfulQueryResult.NextPageSkipToken = m_nextPageSkipToken;
		return rESTfulQueryResult;
	}
}
