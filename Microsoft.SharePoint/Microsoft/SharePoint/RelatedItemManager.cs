using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Permissions;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DE6 RID: 7654
	[ClientCallableType(ServerTypeId = "23AF17DB-2585-4D17-82A7-AA9E3FBA099D")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class RelatedItemManager
	{
		// Token: 0x06012E74 RID: 77428 RVA: 0x00745620 File Offset: 0x00743820
		[ClientCallableMethod(OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
		internal static RelatedItem[] GetRelatedItems(string SourceListName, int SourceItemID)
		{
			RelatedItem[] topNRelatedItems;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.UseRemoteAPIs))
			{
				topNRelatedItems = RelatedItemManager.GetTopNRelatedItems(SourceListName, SourceItemID, 9);
			}
			return topNRelatedItems;
		}

		// Token: 0x06012E75 RID: 77429 RVA: 0x00745664 File Offset: 0x00743864
		[ClientCallableMethod(OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
		internal static RelatedItem[] GetPageOneRelatedItems(string SourceListName, int SourceItemID)
		{
			RelatedItem[] topNRelatedItems;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.UseRemoteAPIs))
			{
				topNRelatedItems = RelatedItemManager.GetTopNRelatedItems(SourceListName, SourceItemID, 4);
			}
			return topNRelatedItems;
		}

		// Token: 0x06012E76 RID: 77430 RVA: 0x007456A8 File Offset: 0x007438A8
		internal static RelatedItem[] GetPageOneRelatedItems(SPListItem listItem)
		{
			return RelatedItemManager.GetTopNRelatedItems(listItem, 4);
		}

		// Token: 0x06012E77 RID: 77431 RVA: 0x007456B4 File Offset: 0x007438B4
		[ClientCallableMethod]
		internal static void AddSingleLink(string SourceListName, int SourceItemID, string SourceWebUrl, string TargetListName, int TargetItemID, string TargetWebUrl, bool TryAddReverseLink)
		{
			bool flag = false;
			bool flag2 = false;
			SPWeb spweb = null;
			SPWeb spweb2 = null;
			try
			{
				if (SourceWebUrl == null || SourceWebUrl == SPContext.Current.Web.Url)
				{
					spweb = SPContext.Current.Web;
				}
				else
				{
					if (SourceWebUrl.Contains("//") && !SourceWebUrl.EndsWith("//", StringComparison.Ordinal))
					{
						SourceWebUrl = SPUtilityInternal.GetServerRelUrlFromFullUrl(SourceWebUrl);
					}
					spweb = RelatedItemManager.TryGetWeb(SourceWebUrl, false);
					flag = true;
				}
				if (spweb == null)
				{
					throw RelatedItemManager.GetClientServiceException(SPResource.GetString("RelatedItems_ItemNotFound", new object[0]));
				}
				if (TargetWebUrl == null || TargetWebUrl == SPContext.Current.Web.Url)
				{
					spweb2 = SPContext.Current.Web;
				}
				else
				{
					if (TargetWebUrl.Contains("//") && !TargetWebUrl.EndsWith("//", StringComparison.Ordinal))
					{
						TargetWebUrl = SPUtilityInternal.GetServerRelUrlFromFullUrl(TargetWebUrl);
					}
					spweb2 = RelatedItemManager.TryGetWeb(TargetWebUrl, false);
					flag2 = true;
				}
				if (spweb2 == null)
				{
					throw RelatedItemManager.GetClientServiceException(SPResource.GetString("RelatedItems_ItemNotFound", new object[0]));
				}
				SPListItem splistItem = RelatedItemManager.TryGetListItem(spweb, SourceListName, SourceItemID);
				if (splistItem == null)
				{
					throw RelatedItemManager.GetClientServiceException(SPResource.GetString("RelatedItems_ItemNotFound", new object[0]));
				}
				SPListItem splistItem2 = RelatedItemManager.TryGetListItem(spweb2, TargetListName, TargetItemID);
				if (splistItem2 == null)
				{
					throw RelatedItemManager.GetClientServiceException(SPResource.GetString("RelatedItems_ItemNotFound", new object[0]));
				}
				RelatedItemManager.AddSingleLink(splistItem, splistItem2);
				if (TryAddReverseLink)
				{
					RelatedItemManager.TryAddSingleLink(splistItem2, splistItem);
				}
			}
			finally
			{
				if (flag && spweb != null)
				{
					spweb.Dispose();
				}
				if (flag2 && spweb2 != null)
				{
					spweb2.Dispose();
				}
			}
		}

		// Token: 0x06012E78 RID: 77432 RVA: 0x00745840 File Offset: 0x00743A40
		private static void TryAddSingleLink(SPListItem item, SPListItem targetItem)
		{
			try
			{
				RelatedItemManager.AddSingleLink(item, targetItem);
			}
			catch (ClientServiceException)
			{
			}
		}

		// Token: 0x06012E79 RID: 77433 RVA: 0x00745888 File Offset: 0x00743A88
		private static void AddSingleLink(SPListItem item, SPListItem targetItem)
		{
			if (item.ParentList.ID == targetItem.ParentList.ID && item.ID == targetItem.ID && item.Web.ID == targetItem.Web.ID)
			{
				throw RelatedItemManager.GetClientServiceException(SPResource.GetString("RelatedItems_SelfLinkNotAllowed", new object[0]));
			}
			if (!item.Fields.Contains(RelatedItemManager.FieldID))
			{
				throw RelatedItemManager.GetClientServiceException(SPResource.GetString("RelatedItems_FieldNotFound", new object[0]));
			}
			string text = item[RelatedItemManager.FieldID] as string;
			List<SerializedRelatedItem> list = RelatedItemManager.DeserializeRelatedItems(text);
			if (list.Any<SerializedRelatedItem>((SerializedRelatedItem x) => RelatedItemManager.RelatedLinkIsMatch(x, targetItem, item)))
			{
				throw RelatedItemManager.GetClientServiceException(SPResource.GetString("RelatedItems_DuplicateItem", new object[0]), HttpStatusCode.Created);
			}
			if (list.Count >= 9)
			{
				RelatedItemManager.CleanRelatedLinks(list, item);
				if (list.Count >= 9)
				{
					throw RelatedItemManager.GetClientServiceException(SPResource.GetString("RelatedItems_MaxItemsReached", new object[0]));
				}
			}
			list.Insert(0, new SerializedRelatedItem
			{
				ItemId = targetItem.ID,
				ListId = ((item.ParentList.ID == targetItem.ParentList.ID) ? null : targetItem.ParentList.ID.ToString()),
				WebId = ((item.ParentList.ID == targetItem.ParentList.ID) ? null : targetItem.Web.ID.ToString())
			});
			item[RelatedItemManager.FieldID] = new JavaScriptSerializer().Serialize(list);
			item.Update();
		}

		// Token: 0x06012E7A RID: 77434 RVA: 0x00745AB8 File Offset: 0x00743CB8
		private static bool RelatedLinkIsMatch(SerializedRelatedItem x, SPListItem targetItem, SPListItem item)
		{
			return x.ItemId == targetItem.ID && ((x.ListId == null && item.ParentList.ID == targetItem.ParentList.ID) || x.ListId == targetItem.ParentList.ID.ToString() || (x.ListId != null && x.ListId.Equals(targetItem.ParentList.Title, StringComparison.CurrentCulture))) && ((x.WebId == null && targetItem.Web.ID == item.Web.ID) || x.WebId == targetItem.Web.ID.ToString() || x.WebId == targetItem.Web.ServerRelativeUrl);
		}

		// Token: 0x06012E7B RID: 77435 RVA: 0x00745BA8 File Offset: 0x00743DA8
		private static void CleanRelatedLinks(List<SerializedRelatedItem> relatedLinks, SPListItem sourceItem)
		{
			List<SerializedRelatedItem> list = new List<SerializedRelatedItem>();
			int i = 0;
			int count = relatedLinks.Count;
			while (i < count)
			{
				SerializedRelatedItem serializedRelatedItem = relatedLinks[i];
				SPWeb spweb = null;
				bool flag = false;
				try
				{
					if (serializedRelatedItem.WebId == null || serializedRelatedItem.WebId == SPContext.Current.Web.ID.ToString() || serializedRelatedItem.WebId == SPContext.Current.Web.ServerRelativeUrl)
					{
						spweb = SPContext.Current.Web;
					}
					else
					{
						spweb = RelatedItemManager.TryGetWeb(serializedRelatedItem.WebId, false);
						flag = true;
					}
					if (spweb == null)
					{
						list.Add(serializedRelatedItem);
					}
					else if (RelatedItemManager.GetListItemForLink(spweb, serializedRelatedItem, sourceItem) == null)
					{
						list.Add(serializedRelatedItem);
					}
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(1881937U, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Medium, "Failed to resolve the list item. Adding to remove list: {0}", new object[] { ex.Message });
					list.Add(serializedRelatedItem);
				}
				finally
				{
					if (flag && spweb != null)
					{
						spweb.Dispose();
					}
				}
				i++;
			}
			if (list.Count > 0)
			{
				foreach (SerializedRelatedItem serializedRelatedItem2 in list)
				{
					relatedLinks.Remove(serializedRelatedItem2);
				}
			}
		}

		// Token: 0x06012E7C RID: 77436 RVA: 0x00745D24 File Offset: 0x00743F24
		private static SPListItem GetListItemForLink(SPWeb web, SerializedRelatedItem link, SPListItem sourceItem)
		{
			SPListItem splistItem = null;
			SPList splist;
			Guid guid;
			if (link.ListId == null)
			{
				splist = sourceItem.ParentList;
			}
			else if (Guid.TryParse(link.ListId, out guid))
			{
				splist = web.Lists.GetListById(guid, false);
			}
			else
			{
				splist = web.Lists.GetListByName(link.ListId, false);
			}
			if (splist != null)
			{
				splistItem = splist.GetItemByIdSelectedFields(link.ItemId, new string[] { "ID", "Title", "FileRef" });
			}
			return splistItem;
		}

		// Token: 0x06012E7D RID: 77437 RVA: 0x00745DA8 File Offset: 0x00743FA8
		[ClientCallableMethod]
		internal static void AddSingleLinkToUrl(string SourceListName, int SourceItemID, string TargetItemUrl, bool TryAddReverseLink)
		{
			SPWeb spweb = null;
			try
			{
				TargetItemUrl = RelatedItemManager.NormalizeListItemUrl(TargetItemUrl);
				spweb = RelatedItemManager.TryGetWeb(SPUtilityInternal.GetServerRelUrlFromFullUrl(TargetItemUrl), false);
				if (spweb == null)
				{
					throw RelatedItemManager.GetClientServiceException(SPResource.GetString("RelatedItems_ItemNotFound", new object[0]));
				}
				SPListItem splistItem = RelatedItemManager.TryGetListItem(spweb, TargetItemUrl);
				if (splistItem == null)
				{
					throw RelatedItemManager.GetClientServiceException(SPResource.GetString("RelatedItems_ItemNotFound", new object[0]));
				}
				SPListItem splistItem2 = RelatedItemManager.TryGetListItem(SPContext.Current.Web, SourceListName, SourceItemID);
				if (splistItem2 == null)
				{
					throw RelatedItemManager.GetClientServiceException(SPResource.GetString("RelatedItems_ItemNotFound", new object[0]));
				}
				RelatedItemManager.AddSingleLink(splistItem2, splistItem);
				if (TryAddReverseLink)
				{
					RelatedItemManager.TryAddSingleLink(splistItem, splistItem2);
				}
			}
			finally
			{
				if (spweb != null)
				{
					spweb.Dispose();
				}
			}
		}

		// Token: 0x06012E7E RID: 77438 RVA: 0x00745E60 File Offset: 0x00744060
		[ClientCallableMethod]
		internal static void AddSingleLinkFromUrl(string SourceItemUrl, string TargetListName, int TargetItemID, bool TryAddReverseLink)
		{
			SPWeb spweb = null;
			try
			{
				SourceItemUrl = RelatedItemManager.NormalizeListItemUrl(SourceItemUrl);
				spweb = RelatedItemManager.TryGetWeb(SPUtilityInternal.GetServerRelUrlFromFullUrl(SourceItemUrl), false);
				if (spweb == null)
				{
					throw RelatedItemManager.GetClientServiceException(SPResource.GetString("RelatedItems_ItemNotFound", new object[0]));
				}
				SPListItem splistItem = RelatedItemManager.TryGetListItem(spweb, SourceItemUrl);
				if (splistItem == null)
				{
					throw RelatedItemManager.GetClientServiceException(SPResource.GetString("RelatedItems_ItemNotFound", new object[0]));
				}
				SPListItem splistItem2 = RelatedItemManager.TryGetListItem(SPContext.Current.Web, TargetListName, TargetItemID);
				if (splistItem2 == null)
				{
					throw RelatedItemManager.GetClientServiceException(SPResource.GetString("RelatedItems_ItemNotFound", new object[0]));
				}
				RelatedItemManager.AddSingleLink(splistItem, splistItem2);
				if (TryAddReverseLink)
				{
					RelatedItemManager.TryAddSingleLink(splistItem2, splistItem);
				}
			}
			finally
			{
				if (spweb != null)
				{
					spweb.Dispose();
				}
			}
		}

		// Token: 0x06012E7F RID: 77439 RVA: 0x00745F18 File Offset: 0x00744118
		private static ClientServiceException GetClientServiceException(string message, HttpStatusCode statusCode)
		{
			ClientServiceException clientServiceException = RelatedItemManager.GetClientServiceException(message);
			clientServiceException.ErrorInformation.HttpStatusCode = new HttpStatusCode?(statusCode);
			return clientServiceException;
		}

		// Token: 0x06012E80 RID: 77440 RVA: 0x00745F40 File Offset: 0x00744140
		private static ClientServiceException GetClientServiceException(string message)
		{
			return new ClientServiceException(message)
			{
				ErrorInformation = new ErrorInformation(),
				ErrorInformation = 
				{
					ErrorValue = message,
					Message = message
				}
			};
		}

		// Token: 0x06012E81 RID: 77441 RVA: 0x00745F78 File Offset: 0x00744178
		[ClientCallableMethod]
		internal static void DeleteSingleLink(string SourceListName, int SourceItemID, string SourceWebUrl, string TargetListName, int TargetItemID, string TargetWebUrl, bool TryDeleteReverseLink)
		{
			bool flag = false;
			bool flag2 = false;
			SPWeb spweb = null;
			SPWeb spweb2 = null;
			try
			{
				if (SourceWebUrl == null || SourceWebUrl == SPContext.Current.Web.ServerRelativeUrl)
				{
					spweb = SPContext.Current.Web;
				}
				else
				{
					spweb = RelatedItemManager.TryGetWeb(SourceWebUrl, false);
					flag = true;
				}
				if (spweb == null)
				{
					throw RelatedItemManager.GetClientServiceException(SPResource.GetString("RelatedItemsRemove_ItemNotFound", new object[0]));
				}
				if (TargetWebUrl == null || TargetWebUrl == SPContext.Current.Web.ServerRelativeUrl)
				{
					spweb2 = SPContext.Current.Web;
				}
				else
				{
					spweb2 = RelatedItemManager.TryGetWeb(TargetWebUrl, false);
					flag2 = true;
				}
				if (TargetListName == null)
				{
					TargetListName = SourceListName;
				}
				else if (SourceListName == null)
				{
					SourceListName = TargetListName;
				}
				if (spweb2 == null)
				{
					throw RelatedItemManager.GetClientServiceException(SPResource.GetString("RelatedItemsRemove_ItemNotFound", new object[0]));
				}
				SPListItem splistItem = RelatedItemManager.TryGetListItem(spweb, SourceListName, SourceItemID);
				if (splistItem == null)
				{
					throw RelatedItemManager.GetClientServiceException(SPResource.GetString("RelatedItemsRemove_ItemNotFound", new object[0]));
				}
				SPListItem splistItem2 = RelatedItemManager.TryGetListItem(spweb2, TargetListName, TargetItemID);
				if (splistItem2 == null)
				{
					throw RelatedItemManager.GetClientServiceException(SPResource.GetString("RelatedItemsRemove_ItemNotFound", new object[0]));
				}
				RelatedItemManager.DeleteSingleLink(splistItem, splistItem2);
				if (TryDeleteReverseLink)
				{
					RelatedItemManager.TryDeleteSingleLink(splistItem2, splistItem);
				}
			}
			finally
			{
				if (flag && spweb != null)
				{
					spweb.Dispose();
				}
				if (flag2 && spweb2 != null)
				{
					spweb2.Dispose();
				}
			}
		}

		// Token: 0x06012E82 RID: 77442 RVA: 0x007460C8 File Offset: 0x007442C8
		private static void TryDeleteSingleLink(SPListItem item, SPListItem targetItem)
		{
			try
			{
				RelatedItemManager.DeleteSingleLink(item, targetItem);
			}
			catch (ClientServiceException)
			{
			}
		}

		// Token: 0x06012E83 RID: 77443 RVA: 0x00746110 File Offset: 0x00744310
		private static void DeleteSingleLink(SPListItem item, SPListItem targetItem)
		{
			if (!item.Fields.Contains(RelatedItemManager.FieldID))
			{
				throw RelatedItemManager.GetClientServiceException(SPResource.GetString("RelatedItemsRemove_FieldNotFound", new object[0]));
			}
			string text = item[RelatedItemManager.FieldID] as string;
			List<SerializedRelatedItem> list = RelatedItemManager.DeserializeRelatedItems(text);
			int count = list.Count;
			list.RemoveAll((SerializedRelatedItem x) => RelatedItemManager.RelatedLinkIsMatch(x, targetItem, item));
			if (list.Count < count)
			{
				if (list.Count == 0)
				{
					item[RelatedItemManager.FieldID] = null;
				}
				else
				{
					item[RelatedItemManager.FieldID] = new JavaScriptSerializer().Serialize(list);
				}
				item.Update();
			}
		}

		// Token: 0x06012E84 RID: 77444 RVA: 0x007461E0 File Offset: 0x007443E0
		private static SPListItem TryGetListItem(SPWeb web, string listId, int itemid)
		{
			Guid guid;
			SPList splist;
			if (Guid.TryParse(listId, out guid))
			{
				splist = web.Lists.GetListById(guid, false);
			}
			else
			{
				splist = web.Lists.GetListByName(listId, false);
			}
			if (splist != null)
			{
				return splist.GetItemByIdSelectedFields(itemid, new string[] { "ID", "RelatedItems" });
			}
			return null;
		}

		// Token: 0x06012E85 RID: 77445 RVA: 0x0074623C File Offset: 0x0074443C
		private static SPWeb TryGetWeb(string webIdString, bool requireExactUrl = false)
		{
			try
			{
				if (SPContext.Current != null && SPContext.Current.Site != null)
				{
					Guid guid;
					SPWeb spweb;
					if (Guid.TryParse(webIdString, out guid))
					{
						spweb = SPContext.Current.Site.OpenWeb(guid);
					}
					else
					{
						spweb = SPContext.Current.Site.OpenWeb(webIdString, requireExactUrl);
					}
					if (spweb != null && spweb.ServerRelativeUrl != null)
					{
						return spweb;
					}
				}
			}
			catch (ArgumentException)
			{
			}
			catch (FileNotFoundException)
			{
			}
			return null;
		}

		// Token: 0x06012E86 RID: 77446 RVA: 0x007462C4 File Offset: 0x007444C4
		private static string NormalizeListItemUrl(string listitemUrl)
		{
			listitemUrl = DeltaPage.ConvertMDSURLtoRegularURL(listitemUrl);
			if (SPContext.Current != null && SPContext.Current.Site != null)
			{
				SPSite site = SPContext.Current.Site;
				string text = site.ServerRelativeUrl;
				if (!text.EndsWith("/", StringComparison.Ordinal))
				{
					text += "/";
				}
				if (listitemUrl.StartsWith(site.ServerRelativeUrl, StringComparison.Ordinal))
				{
					string text2 = site.Url;
					if (!text2.EndsWith("/", StringComparison.Ordinal))
					{
						text2 += "/";
					}
					listitemUrl = text2 + listitemUrl.Substring(text.Length);
				}
			}
			return listitemUrl;
		}

		// Token: 0x06012E87 RID: 77447 RVA: 0x00746360 File Offset: 0x00744560
		private static SPListItem TryGetListItem(SPWeb web, string listitemUrl)
		{
			try
			{
				SPListItem listItem = web.GetListItem(listitemUrl);
				if (listItem != null)
				{
					return listItem;
				}
			}
			catch (ArgumentNullException ex)
			{
				ULS.SendTraceTag(1671254U, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "Argument null exception while fetching list item from item url: {0}", new object[] { ex.Message });
			}
			catch (DirectoryNotFoundException ex2)
			{
				ULS.SendTraceTag(1671255U, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "Directory not found exception while fetching list item from item url: {0}", new object[] { ex2.Message });
			}
			catch (FileNotFoundException ex3)
			{
				ULS.SendTraceTag(1671256U, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "File not found exception while fetching list item from item url: {0}", new object[] { ex3.Message });
			}
			Uri uri = new Uri(listitemUrl);
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
			try
			{
				SPList splist = web.GetList(listitemUrl);
				if (splist != null)
				{
					string text = nameValueCollection["ID"];
					int num;
					if (!string.IsNullOrEmpty(text) && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
					{
						return splist.GetItemByIdSelectedFields(num, new string[] { "ID", "RelatedItems" });
					}
				}
			}
			catch (ArgumentException ex4)
			{
				ULS.SendTraceTag(1671257U, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "Argument exception while fetching list item from Form url: {0}", new object[] { ex4.Message });
			}
			catch (UriFormatException ex5)
			{
				ULS.SendTraceTag(1671258U, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "URI format exception while fetching list item from Form url: {0}", new object[] { ex5.Message });
			}
			catch (DirectoryNotFoundException ex6)
			{
				ULS.SendTraceTag(1671259U, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "Directory not found exception while fetching list item from Form url: {0}", new object[] { ex6.Message });
			}
			catch (FileNotFoundException ex7)
			{
				ULS.SendTraceTag(1671260U, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "File not found exception while fetching list item from Form url: {0}", new object[] { ex7.Message });
			}
			try
			{
				string text = nameValueCollection["ID"];
				string text2 = nameValueCollection["ListId"];
				Guid guid;
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2) && Guid.TryParse(text2, out guid))
				{
					SPList splist = web.Lists[guid];
					int num2;
					if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2))
					{
						return splist.GetItemByIdSelectedFields(num2, new string[] { "ID", "RelatedItems" });
					}
				}
			}
			catch (ArgumentException ex8)
			{
				ULS.SendTraceTag(1869003U, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "Argument exception while fetching list item from Form url: {0}", new object[] { ex8.Message });
			}
			catch (UriFormatException ex9)
			{
				ULS.SendTraceTag(1869004U, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "URI format exception while fetching list item from Form url: {0}", new object[] { ex9.Message });
			}
			catch (DirectoryNotFoundException ex10)
			{
				ULS.SendTraceTag(1869005U, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "Directory not found exception while fetching list item from Form url: {0}", new object[] { ex10.Message });
			}
			catch (FileNotFoundException ex11)
			{
				ULS.SendTraceTag(1869006U, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "File not found exception while fetching list item from Form url: {0}", new object[] { ex11.Message });
			}
			return null;
		}

		// Token: 0x06012E88 RID: 77448 RVA: 0x0074671C File Offset: 0x0074491C
		private static string GenerateTitleLink(SPListItem item)
		{
			return SPUtility.ConcatUrls(SPUtility.GetWebLayoutsFolder(item.Web), string.Format(CultureInfo.InvariantCulture, "listform.aspx?PageType={0}&ListId={1}&ID={2}&ContentTypeID={3}", new object[]
			{
				4,
				item.ParentList.ID,
				item.ID,
				item.ContentTypeId.ToString()
			}));
		}

		// Token: 0x06012E89 RID: 77449 RVA: 0x00746794 File Offset: 0x00744994
		internal static List<SerializedRelatedItem> DeserializeRelatedItems(string relatedLinksJson)
		{
			List<SerializedRelatedItem> list = new List<SerializedRelatedItem>();
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			if (!string.IsNullOrEmpty(relatedLinksJson))
			{
				try
				{
					list = javaScriptSerializer.Deserialize<List<SerializedRelatedItem>>(relatedLinksJson);
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(1602270U, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Medium, "Unable to deserialize related items links: {0}", new object[] { ex.Message });
				}
				catch (InvalidOperationException ex2)
				{
					ULS.SendTraceTag(2172884U, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Medium, "Unable to deserialize related items links: {0}", new object[] { ex2.Message });
				}
			}
			return list;
		}

		// Token: 0x06012E8A RID: 77450 RVA: 0x00746838 File Offset: 0x00744A38
		internal static string SerializeRelatedItems(List<SerializedRelatedItem> relatedItems)
		{
			if (relatedItems != null && relatedItems.Count > 0)
			{
				return new JavaScriptSerializer().Serialize(relatedItems);
			}
			return null;
		}

		// Token: 0x06012E8B RID: 77451 RVA: 0x00746854 File Offset: 0x00744A54
		private static RelatedItem[] GetTopNRelatedItems(string SourceListName, int SourceItemID, int N)
		{
			SPListItem splistItem = RelatedItemManager.TryGetListItem(SPContext.Current.Web, SourceListName, SourceItemID);
			return RelatedItemManager.GetTopNRelatedItems(splistItem, N);
		}

		// Token: 0x06012E8C RID: 77452 RVA: 0x0074687C File Offset: 0x00744A7C
		private static RelatedItem[] GetTopNRelatedItems(SPListItem item, int N)
		{
			if (item == null)
			{
				throw new ArgumentException(SPResource.GetString("RelatedItems_ItemNotFound", new object[0]));
			}
			if (!item.Fields.Contains(RelatedItemManager.FieldID))
			{
				throw new SPException(SPResource.GetString("RelatedItems_FieldNotFound", new object[0]));
			}
			if (item[RelatedItemManager.FieldID] == null)
			{
				return new RelatedItem[0];
			}
			string text = item[RelatedItemManager.FieldID] as string;
			List<SerializedRelatedItem> list = RelatedItemManager.DeserializeRelatedItems(text);
			List<RelatedItem> list2 = new List<RelatedItem>();
			Dictionary<string, SPWeb> dictionary = new Dictionary<string, SPWeb>();
			try
			{
				int num = 0;
				int num2 = 0;
				int count = list.Count;
				while (num < count && num2 < N)
				{
					SerializedRelatedItem serializedRelatedItem = list[num];
					SPWeb spweb = null;
					try
					{
						if (serializedRelatedItem.WebId == null || serializedRelatedItem.WebId == SPContext.Current.Web.ID.ToString() || serializedRelatedItem.WebId == SPContext.Current.Web.ServerRelativeUrl)
						{
							spweb = SPContext.Current.Web;
						}
						else if (!dictionary.TryGetValue(serializedRelatedItem.WebId, out spweb))
						{
							spweb = RelatedItemManager.TryGetWeb(serializedRelatedItem.WebId, true);
							dictionary[serializedRelatedItem.WebId] = spweb;
						}
						if (spweb != null)
						{
							SPListItem listItemForLink = RelatedItemManager.GetListItemForLink(spweb, serializedRelatedItem, item);
							if (listItemForLink != null)
							{
								RelatedItem relatedItem = new RelatedItem();
								relatedItem.ItemId = serializedRelatedItem.ItemId;
								relatedItem.ListId = serializedRelatedItem.ListId;
								relatedItem.WebId = serializedRelatedItem.WebId;
								if (listItemForLink.File != null)
								{
									relatedItem.Url = listItemForLink.File.ServerRelativeUrl;
									relatedItem.IconUrl = listItemForLink.File.IconUrl;
								}
								else if (listItemForLink.Folder != null)
								{
									relatedItem.Url = listItemForLink.Folder.ServerRelativeUrl;
								}
								else
								{
									relatedItem.Url = RelatedItemManager.GenerateTitleLink(listItemForLink);
								}
								try
								{
									relatedItem.Title = listItemForLink.Title;
								}
								catch (SPException ex)
								{
									ULS.SendTraceTag(1602271U, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Medium, "Failed to retrieve title of list item. {0}", new object[] { ex.Message });
								}
								catch (ArgumentException ex2)
								{
									ULS.SendTraceTag(1602272U, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Medium, "Failed to retrieve title of list item. {0}", new object[] { ex2.Message });
								}
								if (string.IsNullOrEmpty(relatedItem.Title))
								{
									if (listItemForLink.File != null)
									{
										if (!string.IsNullOrEmpty(listItemForLink.File.Name))
										{
											relatedItem.Title = listItemForLink.File.Name;
										}
										else
										{
											relatedItem.Title = SPResource.GetString("RelatedItems_NoTitle", new object[0]);
										}
									}
									else if (listItemForLink.Folder != null)
									{
										if (!string.IsNullOrEmpty(listItemForLink.Folder.Name))
										{
											relatedItem.Title = listItemForLink.Folder.Name;
										}
										else
										{
											relatedItem.Title = SPResource.GetString("RelatedItems_NoTitle", new object[0]);
										}
									}
								}
								list2.Add(relatedItem);
								num2++;
							}
						}
					}
					catch (ArgumentException ex3)
					{
						ULS.SendTraceTag(1602273U, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Medium, "Failed to resolve the list item. {0}", new object[] { ex3.Message });
					}
					num++;
				}
			}
			finally
			{
				foreach (SPWeb spweb2 in dictionary.Values)
				{
					if (spweb2 != null)
					{
						spweb2.Dispose();
					}
				}
			}
			return list2.ToArray();
		}

		// Token: 0x0400C63F RID: 50751
		internal const StringComparison ListNameComparisonMethod = StringComparison.CurrentCulture;

		// Token: 0x0400C640 RID: 50752
		internal const int MAX_RI_ITEMS = 9;

		// Token: 0x0400C641 RID: 50753
		internal const int PAGE_SIZE = 4;

		// Token: 0x0400C642 RID: 50754
		internal const string IdQueryField = "ID";

		// Token: 0x0400C643 RID: 50755
		internal const string ListIdQueryField = "ListId";

		// Token: 0x0400C644 RID: 50756
		internal static readonly Guid FieldID = SPBuiltInFieldId.RelatedItems;
	}
}
