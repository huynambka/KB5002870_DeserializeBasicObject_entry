using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E43 RID: 7747
	[ClientCallableType(ServerTypeId = "{3AED49F2-5B02-4F61-AFC7-CFB212CA8FCF}", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionChildItemType = typeof(SharedDocumentInfo), RESTfulQueryResultMethodName = "GetSharedDocResult", IsBeta = true)]
	internal sealed class SharedDocInfoSet : IEnumerable<SharedDocumentInfo>, IEnumerable
	{
		// Token: 0x060131EF RID: 78319 RVA: 0x0075CEC8 File Offset: 0x0075B0C8
		internal SharedDocInfoSet(SPList list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			this.m_list = list;
			this.m_sharedItems = new List<SharedDocumentInfo>();
			this.BuildSharedDocInfoSet();
		}

		// Token: 0x060131F0 RID: 78320 RVA: 0x0075CEF6 File Offset: 0x0075B0F6
		public IEnumerator<SharedDocumentInfo> GetEnumerator()
		{
			if (this.m_sharedItems != null)
			{
				return this.m_sharedItems.GetEnumerator();
			}
			return Enumerable.Empty<SharedDocumentInfo>().GetEnumerator();
		}

		// Token: 0x060131F1 RID: 78321 RVA: 0x0075CF1B File Offset: 0x0075B11B
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060131F2 RID: 78322 RVA: 0x0075CF24 File Offset: 0x0075B124
		private void BuildSharedDocInfoSet()
		{
			if (!this.m_list.Fields.ContainsField("PrincipalCount"))
			{
				ULS.SendTraceTag(22688598U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SharedDocInfoSet.BuildSharedDocInfoSet() stops to get shared items since the list has no field 'PrincipalCount' in Site: {0}, Web: {1}, List: {2}.", new object[]
				{
					this.m_list.ParentWeb.Site.SiteId.ToString("D"),
					this.m_list.ParentWeb.ID.ToString("D"),
					this.m_list.ID.ToString("D")
				});
				return;
			}
			string text = "<Value Type='Integer'>{0}</Value>";
			int? num = null;
			string text2 = null;
			RESTfulOperationContext restfulOperationContext = RESTfulOperationContext.Current;
			if (restfulOperationContext != null && restfulOperationContext.Query != null)
			{
				num = restfulOperationContext.Query.QueryableExpression.Take;
				text2 = restfulOperationContext.Query.QueryableExpression.SkipToken;
			}
			int num2 = ((num != null && num.Value < 1000) ? num.Value : 1000);
			int num3 = num2 * 10 / 100;
			int num4 = num2 + ((num3 < 10) ? 10 : num3);
			Collection<SPListItemInfo> itemsWithUniquePermissionsPaged = this.m_list.GetItemsWithUniquePermissionsPaged(num4, false, text2);
			if (itemsWithUniquePermissionsPaged.Count > 0)
			{
				int i = 0;
				while (i < itemsWithUniquePermissionsPaged.Count)
				{
					StringBuilder stringBuilder = new StringBuilder();
					int num5 = 0;
					while (i < itemsWithUniquePermissionsPaged.Count && num5 < 60)
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, text, new object[] { itemsWithUniquePermissionsPaged[i].Id });
						i++;
						num5++;
					}
					SPQuery spquery = new SPQuery();
					spquery.ViewFields = string.Empty;
					spquery.ViewAttributes = "Scope ='RecursiveAll'";
					spquery.QueryOpt = SPQuery.SPQueryOpt.ManyItemIds;
					spquery.ExpandUserField = true;
					spquery.Query = "<Where><In><FieldRef Name='ID' /><Values>" + stringBuilder.ToString() + "</Values></In></Where><OrderBy Override='TRUE'><FieldRef Name='ServerUrl' /></OrderBy>";
					SPListItemCollection items = this.m_list.GetItems(spquery);
					foreach (object obj in items)
					{
						SPListItem splistItem = (SPListItem)obj;
						int num6 = Convert.ToInt32(splistItem.GetValue("PrincipalCount", false));
						if (num6 > 0)
						{
							if (!SPSharingUtility.IsOneNoteClassNotebookSectionGroup(splistItem))
							{
								SharedDocumentInfo sharedDocumentInfo = new SharedDocumentInfo(splistItem);
								this.m_sharedItems.Add(sharedDocumentInfo);
							}
							else
							{
								ULS.SendTraceTag(24127049U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SharedDocInfoSet.BuildSharedDocInfoSet: Hiding OneNote Section Group. Item ID: {0}", new object[] { splistItem.UniqueId });
							}
						}
					}
					if (this.m_sharedItems.Count >= num2)
					{
						break;
					}
				}
			}
			int count = this.m_sharedItems.Count;
			if (count > num2)
			{
				this.m_sharedItems.RemoveRange(num2, count - num2);
			}
			if (restfulOperationContext != null && restfulOperationContext.ProxyContext != null)
			{
				if (this.m_sharedItems.Count == num2)
				{
					this.m_nextPageSkipToken = this.m_sharedItems[this.m_sharedItems.Count - 1].UrlPath.TrimStart(new char[] { '/' });
					return;
				}
				if (itemsWithUniquePermissionsPaged.Count == num4)
				{
					this.m_nextPageSkipToken = itemsWithUniquePermissionsPaged[itemsWithUniquePermissionsPaged.Count - 1].Url;
				}
			}
		}

		// Token: 0x060131F3 RID: 78323 RVA: 0x0075D2A4 File Offset: 0x0075B4A4
		internal RESTfulQueryResult<SharedDocumentInfo> GetSharedDocResult(RESTfulQuery query)
		{
			return new RESTfulQueryResult<SharedDocumentInfo>(this.m_sharedItems)
			{
				NextPageSkipToken = this.m_nextPageSkipToken
			};
		}

		// Token: 0x0400C822 RID: 51234
		private const int cMaxLimitFromRest = 1000;

		// Token: 0x0400C823 RID: 51235
		private SPList m_list;

		// Token: 0x0400C824 RID: 51236
		private string m_nextPageSkipToken;

		// Token: 0x0400C825 RID: 51237
		private List<SharedDocumentInfo> m_sharedItems;
	}
}
