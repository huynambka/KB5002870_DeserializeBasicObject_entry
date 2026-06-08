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

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "23AF17DB-2585-4D17-82A7-AA9E3FBA099D")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class RelatedItemManager
{
	internal const StringComparison ListNameComparisonMethod = StringComparison.CurrentCulture;

	internal const int MAX_RI_ITEMS = 9;

	internal const int PAGE_SIZE = 4;

	internal const string IdQueryField = "ID";

	internal const string ListIdQueryField = "ListId";

	internal static readonly Guid FieldID = SPBuiltInFieldId.RelatedItems;

	[ClientCallableMethod(OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
	internal static RelatedItem[] GetRelatedItems(string SourceListName, int SourceItemID)
	{
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.UseRemoteAPIs))
		{
			return GetTopNRelatedItems(SourceListName, SourceItemID, 9);
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
	internal static RelatedItem[] GetPageOneRelatedItems(string SourceListName, int SourceItemID)
	{
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.UseRemoteAPIs))
		{
			return GetTopNRelatedItems(SourceListName, SourceItemID, 4);
		}
	}

	internal static RelatedItem[] GetPageOneRelatedItems(SPListItem listItem)
	{
		return GetTopNRelatedItems(listItem, 4);
	}

	[ClientCallableMethod]
	internal static void AddSingleLink(string SourceListName, int SourceItemID, string SourceWebUrl, string TargetListName, int TargetItemID, string TargetWebUrl, bool TryAddReverseLink)
	{
		bool flag = false;
		bool flag2 = false;
		SPWeb sPWeb = null;
		SPWeb sPWeb2 = null;
		try
		{
			if (SourceWebUrl == null || SourceWebUrl == SPContext.Current.Web.Url)
			{
				sPWeb = SPContext.Current.Web;
			}
			else
			{
				if (SourceWebUrl.Contains("//") && !SourceWebUrl.EndsWith("//", StringComparison.Ordinal))
				{
					SourceWebUrl = SPUtilityInternal.GetServerRelUrlFromFullUrl(SourceWebUrl);
				}
				sPWeb = TryGetWeb(SourceWebUrl);
				flag = true;
			}
			if (sPWeb == null)
			{
				throw GetClientServiceException(SPResource.GetString("RelatedItems_ItemNotFound"));
			}
			if (TargetWebUrl == null || TargetWebUrl == SPContext.Current.Web.Url)
			{
				sPWeb2 = SPContext.Current.Web;
			}
			else
			{
				if (TargetWebUrl.Contains("//") && !TargetWebUrl.EndsWith("//", StringComparison.Ordinal))
				{
					TargetWebUrl = SPUtilityInternal.GetServerRelUrlFromFullUrl(TargetWebUrl);
				}
				sPWeb2 = TryGetWeb(TargetWebUrl);
				flag2 = true;
			}
			if (sPWeb2 == null)
			{
				throw GetClientServiceException(SPResource.GetString("RelatedItems_ItemNotFound"));
			}
			SPListItem sPListItem = TryGetListItem(sPWeb, SourceListName, SourceItemID);
			if (sPListItem == null)
			{
				throw GetClientServiceException(SPResource.GetString("RelatedItems_ItemNotFound"));
			}
			SPListItem sPListItem2 = TryGetListItem(sPWeb2, TargetListName, TargetItemID);
			if (sPListItem2 == null)
			{
				throw GetClientServiceException(SPResource.GetString("RelatedItems_ItemNotFound"));
			}
			AddSingleLink(sPListItem, sPListItem2);
			if (TryAddReverseLink)
			{
				TryAddSingleLink(sPListItem2, sPListItem);
			}
		}
		finally
		{
			if (flag)
			{
				sPWeb?.Dispose();
			}
			if (flag2)
			{
				sPWeb2?.Dispose();
			}
		}
	}

	private static void TryAddSingleLink(SPListItem item, SPListItem targetItem)
	{
		try
		{
			AddSingleLink(item, targetItem);
		}
		catch (ClientServiceException)
		{
		}
	}

	private static void AddSingleLink(SPListItem item, SPListItem targetItem)
	{
		if (item.ParentList.ID == targetItem.ParentList.ID && item.ID == targetItem.ID && item.Web.ID == targetItem.Web.ID)
		{
			throw GetClientServiceException(SPResource.GetString("RelatedItems_SelfLinkNotAllowed"));
		}
		if (!item.Fields.Contains(FieldID))
		{
			throw GetClientServiceException(SPResource.GetString("RelatedItems_FieldNotFound"));
		}
		string relatedLinksJson = item[FieldID] as string;
		List<SerializedRelatedItem> list = DeserializeRelatedItems(relatedLinksJson);
		if (list.Any((SerializedRelatedItem x) => RelatedLinkIsMatch(x, targetItem, item)))
		{
			throw GetClientServiceException(SPResource.GetString("RelatedItems_DuplicateItem"), HttpStatusCode.Created);
		}
		if (list.Count >= 9)
		{
			CleanRelatedLinks(list, item);
			if (list.Count >= 9)
			{
				throw GetClientServiceException(SPResource.GetString("RelatedItems_MaxItemsReached"));
			}
		}
		list.Insert(0, new SerializedRelatedItem
		{
			ItemId = targetItem.ID,
			ListId = ((item.ParentList.ID == targetItem.ParentList.ID) ? null : targetItem.ParentList.ID.ToString()),
			WebId = ((item.ParentList.ID == targetItem.ParentList.ID) ? null : targetItem.Web.ID.ToString())
		});
		item[FieldID] = new JavaScriptSerializer().Serialize(list);
		item.Update();
	}

	private static bool RelatedLinkIsMatch(SerializedRelatedItem x, SPListItem targetItem, SPListItem item)
	{
		if (x.ItemId == targetItem.ID && ((x.ListId == null && item.ParentList.ID == targetItem.ParentList.ID) || x.ListId == targetItem.ParentList.ID.ToString() || (x.ListId != null && x.ListId.Equals(targetItem.ParentList.Title, StringComparison.CurrentCulture))))
		{
			if ((x.WebId != null || !(targetItem.Web.ID == item.Web.ID)) && !(x.WebId == targetItem.Web.ID.ToString()))
			{
				return x.WebId == targetItem.Web.ServerRelativeUrl;
			}
			return true;
		}
		return false;
	}

	private static void CleanRelatedLinks(List<SerializedRelatedItem> relatedLinks, SPListItem sourceItem)
	{
		List<SerializedRelatedItem> list = new List<SerializedRelatedItem>();
		int i = 0;
		for (int count = relatedLinks.Count; i < count; i++)
		{
			SerializedRelatedItem serializedRelatedItem = relatedLinks[i];
			SPWeb sPWeb = null;
			bool flag = false;
			try
			{
				if (serializedRelatedItem.WebId == null || serializedRelatedItem.WebId == SPContext.Current.Web.ID.ToString() || serializedRelatedItem.WebId == SPContext.Current.Web.ServerRelativeUrl)
				{
					sPWeb = SPContext.Current.Web;
				}
				else
				{
					sPWeb = TryGetWeb(serializedRelatedItem.WebId);
					flag = true;
				}
				if (sPWeb == null)
				{
					list.Add(serializedRelatedItem);
					continue;
				}
				SPListItem listItemForLink = GetListItemForLink(sPWeb, serializedRelatedItem, sourceItem);
				if (listItemForLink == null)
				{
					list.Add(serializedRelatedItem);
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1881937u, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Medium, "Failed to resolve the list item. Adding to remove list: {0}", ex.Message);
				list.Add(serializedRelatedItem);
			}
			finally
			{
				if (flag)
				{
					sPWeb?.Dispose();
				}
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		foreach (SerializedRelatedItem item in list)
		{
			relatedLinks.Remove(item);
		}
	}

	private static SPListItem GetListItemForLink(SPWeb web, SerializedRelatedItem link, SPListItem sourceItem)
	{
		SPListItem result = null;
		Guid result2;
		SPList sPList = ((link.ListId == null) ? sourceItem.ParentList : ((!Guid.TryParse(link.ListId, out result2)) ? web.Lists.GetListByName(link.ListId, bThrowException: false) : web.Lists.GetListById(result2, bThrowException: false)));
		if (sPList != null)
		{
			result = sPList.GetItemByIdSelectedFields(link.ItemId, "ID", "Title", "FileRef");
		}
		return result;
	}

	[ClientCallableMethod]
	internal static void AddSingleLinkToUrl(string SourceListName, int SourceItemID, string TargetItemUrl, bool TryAddReverseLink)
	{
		SPWeb sPWeb = null;
		try
		{
			TargetItemUrl = NormalizeListItemUrl(TargetItemUrl);
			sPWeb = TryGetWeb(SPUtilityInternal.GetServerRelUrlFromFullUrl(TargetItemUrl));
			if (sPWeb == null)
			{
				throw GetClientServiceException(SPResource.GetString("RelatedItems_ItemNotFound"));
			}
			SPListItem sPListItem = TryGetListItem(sPWeb, TargetItemUrl);
			if (sPListItem == null)
			{
				throw GetClientServiceException(SPResource.GetString("RelatedItems_ItemNotFound"));
			}
			SPListItem sPListItem2 = TryGetListItem(SPContext.Current.Web, SourceListName, SourceItemID);
			if (sPListItem2 == null)
			{
				throw GetClientServiceException(SPResource.GetString("RelatedItems_ItemNotFound"));
			}
			AddSingleLink(sPListItem2, sPListItem);
			if (TryAddReverseLink)
			{
				TryAddSingleLink(sPListItem, sPListItem2);
			}
		}
		finally
		{
			sPWeb?.Dispose();
		}
	}

	[ClientCallableMethod]
	internal static void AddSingleLinkFromUrl(string SourceItemUrl, string TargetListName, int TargetItemID, bool TryAddReverseLink)
	{
		SPWeb sPWeb = null;
		try
		{
			SourceItemUrl = NormalizeListItemUrl(SourceItemUrl);
			sPWeb = TryGetWeb(SPUtilityInternal.GetServerRelUrlFromFullUrl(SourceItemUrl));
			if (sPWeb == null)
			{
				throw GetClientServiceException(SPResource.GetString("RelatedItems_ItemNotFound"));
			}
			SPListItem sPListItem = TryGetListItem(sPWeb, SourceItemUrl);
			if (sPListItem == null)
			{
				throw GetClientServiceException(SPResource.GetString("RelatedItems_ItemNotFound"));
			}
			SPListItem sPListItem2 = TryGetListItem(SPContext.Current.Web, TargetListName, TargetItemID);
			if (sPListItem2 == null)
			{
				throw GetClientServiceException(SPResource.GetString("RelatedItems_ItemNotFound"));
			}
			AddSingleLink(sPListItem, sPListItem2);
			if (TryAddReverseLink)
			{
				TryAddSingleLink(sPListItem2, sPListItem);
			}
		}
		finally
		{
			sPWeb?.Dispose();
		}
	}

	private static ClientServiceException GetClientServiceException(string message, HttpStatusCode statusCode)
	{
		ClientServiceException clientServiceException = GetClientServiceException(message);
		clientServiceException.ErrorInformation.HttpStatusCode = statusCode;
		return clientServiceException;
	}

	private static ClientServiceException GetClientServiceException(string message)
	{
		ClientServiceException ex = new ClientServiceException(message);
		ex.ErrorInformation = new ErrorInformation();
		ex.ErrorInformation.ErrorValue = message;
		ex.ErrorInformation.Message = message;
		return ex;
	}

	[ClientCallableMethod]
	internal static void DeleteSingleLink(string SourceListName, int SourceItemID, string SourceWebUrl, string TargetListName, int TargetItemID, string TargetWebUrl, bool TryDeleteReverseLink)
	{
		bool flag = false;
		bool flag2 = false;
		SPWeb sPWeb = null;
		SPWeb sPWeb2 = null;
		try
		{
			if (SourceWebUrl == null || SourceWebUrl == SPContext.Current.Web.ServerRelativeUrl)
			{
				sPWeb = SPContext.Current.Web;
			}
			else
			{
				sPWeb = TryGetWeb(SourceWebUrl);
				flag = true;
			}
			if (sPWeb == null)
			{
				throw GetClientServiceException(SPResource.GetString("RelatedItemsRemove_ItemNotFound"));
			}
			if (TargetWebUrl == null || TargetWebUrl == SPContext.Current.Web.ServerRelativeUrl)
			{
				sPWeb2 = SPContext.Current.Web;
			}
			else
			{
				sPWeb2 = TryGetWeb(TargetWebUrl);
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
			if (sPWeb2 == null)
			{
				throw GetClientServiceException(SPResource.GetString("RelatedItemsRemove_ItemNotFound"));
			}
			SPListItem sPListItem = TryGetListItem(sPWeb, SourceListName, SourceItemID);
			if (sPListItem == null)
			{
				throw GetClientServiceException(SPResource.GetString("RelatedItemsRemove_ItemNotFound"));
			}
			SPListItem sPListItem2 = TryGetListItem(sPWeb2, TargetListName, TargetItemID);
			if (sPListItem2 == null)
			{
				throw GetClientServiceException(SPResource.GetString("RelatedItemsRemove_ItemNotFound"));
			}
			DeleteSingleLink(sPListItem, sPListItem2);
			if (TryDeleteReverseLink)
			{
				TryDeleteSingleLink(sPListItem2, sPListItem);
			}
		}
		finally
		{
			if (flag)
			{
				sPWeb?.Dispose();
			}
			if (flag2)
			{
				sPWeb2?.Dispose();
			}
		}
	}

	private static void TryDeleteSingleLink(SPListItem item, SPListItem targetItem)
	{
		try
		{
			DeleteSingleLink(item, targetItem);
		}
		catch (ClientServiceException)
		{
		}
	}

	private static void DeleteSingleLink(SPListItem item, SPListItem targetItem)
	{
		if (!item.Fields.Contains(FieldID))
		{
			throw GetClientServiceException(SPResource.GetString("RelatedItemsRemove_FieldNotFound"));
		}
		string relatedLinksJson = item[FieldID] as string;
		List<SerializedRelatedItem> list = DeserializeRelatedItems(relatedLinksJson);
		int count = list.Count;
		list.RemoveAll((SerializedRelatedItem x) => RelatedLinkIsMatch(x, targetItem, item));
		if (list.Count < count)
		{
			if (list.Count == 0)
			{
				item[FieldID] = null;
			}
			else
			{
				item[FieldID] = new JavaScriptSerializer().Serialize(list);
			}
			item.Update();
		}
	}

	private static SPListItem TryGetListItem(SPWeb web, string listId, int itemid)
	{
		SPList sPList = null;
		Guid result;
		return ((!Guid.TryParse(listId, out result)) ? web.Lists.GetListByName(listId, bThrowException: false) : web.Lists.GetListById(result, bThrowException: false))?.GetItemByIdSelectedFields(itemid, "ID", "RelatedItems");
	}

	private static SPWeb TryGetWeb(string webIdString, bool requireExactUrl = false)
	{
		try
		{
			if (SPContext.Current != null && SPContext.Current.Site != null)
			{
				Guid result;
				SPWeb sPWeb = ((!Guid.TryParse(webIdString, out result)) ? SPContext.Current.Site.OpenWeb(webIdString, requireExactUrl) : SPContext.Current.Site.OpenWeb(result));
				if (sPWeb != null && sPWeb.ServerRelativeUrl != null)
				{
					return sPWeb;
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
			ULS.SendTraceTag(1671254u, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "Argument null exception while fetching list item from item url: {0}", ex.Message);
		}
		catch (DirectoryNotFoundException ex2)
		{
			ULS.SendTraceTag(1671255u, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "Directory not found exception while fetching list item from item url: {0}", ex2.Message);
		}
		catch (FileNotFoundException ex3)
		{
			ULS.SendTraceTag(1671256u, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "File not found exception while fetching list item from item url: {0}", ex3.Message);
		}
		Uri uri = new Uri(listitemUrl);
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
		try
		{
			SPList list = web.GetList(listitemUrl);
			if (list != null)
			{
				string text = nameValueCollection["ID"];
				if (!string.IsNullOrEmpty(text) && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
				{
					return list.GetItemByIdSelectedFields(result, "ID", "RelatedItems");
				}
			}
		}
		catch (ArgumentException ex4)
		{
			ULS.SendTraceTag(1671257u, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "Argument exception while fetching list item from Form url: {0}", ex4.Message);
		}
		catch (UriFormatException ex5)
		{
			ULS.SendTraceTag(1671258u, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "URI format exception while fetching list item from Form url: {0}", ex5.Message);
		}
		catch (DirectoryNotFoundException ex6)
		{
			ULS.SendTraceTag(1671259u, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "Directory not found exception while fetching list item from Form url: {0}", ex6.Message);
		}
		catch (FileNotFoundException ex7)
		{
			ULS.SendTraceTag(1671260u, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "File not found exception while fetching list item from Form url: {0}", ex7.Message);
		}
		try
		{
			string text = nameValueCollection["ID"];
			string text2 = nameValueCollection["ListId"];
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2) && Guid.TryParse(text2, out var result2))
			{
				SPList list = web.Lists[result2];
				if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result3))
				{
					return list.GetItemByIdSelectedFields(result3, "ID", "RelatedItems");
				}
			}
		}
		catch (ArgumentException ex8)
		{
			ULS.SendTraceTag(1869003u, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "Argument exception while fetching list item from Form url: {0}", ex8.Message);
		}
		catch (UriFormatException ex9)
		{
			ULS.SendTraceTag(1869004u, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "URI format exception while fetching list item from Form url: {0}", ex9.Message);
		}
		catch (DirectoryNotFoundException ex10)
		{
			ULS.SendTraceTag(1869005u, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "Directory not found exception while fetching list item from Form url: {0}", ex10.Message);
		}
		catch (FileNotFoundException ex11)
		{
			ULS.SendTraceTag(1869006u, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Verbose, "File not found exception while fetching list item from Form url: {0}", ex11.Message);
		}
		return null;
	}

	private static string GenerateTitleLink(SPListItem item)
	{
		return SPUtility.ConcatUrls(SPUtility.GetWebLayoutsFolder(item.Web), string.Format(CultureInfo.InvariantCulture, "listform.aspx?PageType={0}&ListId={1}&ID={2}&ContentTypeID={3}", 4, item.ParentList.ID, item.ID, item.ContentTypeId.ToString()));
	}

	internal static List<SerializedRelatedItem> DeserializeRelatedItems(string relatedLinksJson)
	{
		List<SerializedRelatedItem> result = new List<SerializedRelatedItem>();
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		if (!string.IsNullOrEmpty(relatedLinksJson))
		{
			try
			{
				result = javaScriptSerializer.Deserialize<List<SerializedRelatedItem>>(relatedLinksJson);
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1602270u, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Medium, "Unable to deserialize related items links: {0}", ex.Message);
			}
			catch (InvalidOperationException ex2)
			{
				ULS.SendTraceTag(2172884u, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Medium, "Unable to deserialize related items links: {0}", ex2.Message);
			}
		}
		return result;
	}

	internal static string SerializeRelatedItems(List<SerializedRelatedItem> relatedItems)
	{
		if (relatedItems != null && relatedItems.Count > 0)
		{
			return new JavaScriptSerializer().Serialize(relatedItems);
		}
		return null;
	}

	private static RelatedItem[] GetTopNRelatedItems(string SourceListName, int SourceItemID, int N)
	{
		SPListItem item = TryGetListItem(SPContext.Current.Web, SourceListName, SourceItemID);
		return GetTopNRelatedItems(item, N);
	}

	private static RelatedItem[] GetTopNRelatedItems(SPListItem item, int N)
	{
		if (item == null)
		{
			throw new ArgumentException(SPResource.GetString("RelatedItems_ItemNotFound"));
		}
		if (!item.Fields.Contains(FieldID))
		{
			throw new SPException(SPResource.GetString("RelatedItems_FieldNotFound"));
		}
		if (item[FieldID] == null)
		{
			return new RelatedItem[0];
		}
		string relatedLinksJson = item[FieldID] as string;
		List<SerializedRelatedItem> list = DeserializeRelatedItems(relatedLinksJson);
		List<RelatedItem> list2 = new List<RelatedItem>();
		Dictionary<string, SPWeb> dictionary = new Dictionary<string, SPWeb>();
		try
		{
			int i = 0;
			int num = 0;
			for (int count = list.Count; i < count; i++)
			{
				if (num >= N)
				{
					break;
				}
				SerializedRelatedItem serializedRelatedItem = list[i];
				SPWeb value = null;
				try
				{
					if (serializedRelatedItem.WebId == null || serializedRelatedItem.WebId == SPContext.Current.Web.ID.ToString() || serializedRelatedItem.WebId == SPContext.Current.Web.ServerRelativeUrl)
					{
						value = SPContext.Current.Web;
					}
					else if (!dictionary.TryGetValue(serializedRelatedItem.WebId, out value))
					{
						value = TryGetWeb(serializedRelatedItem.WebId, requireExactUrl: true);
						dictionary[serializedRelatedItem.WebId] = value;
					}
					if (value == null)
					{
						continue;
					}
					SPListItem listItemForLink = GetListItemForLink(value, serializedRelatedItem, item);
					if (listItemForLink == null)
					{
						continue;
					}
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
						relatedItem.Url = GenerateTitleLink(listItemForLink);
					}
					try
					{
						relatedItem.Title = listItemForLink.Title;
					}
					catch (SPException ex)
					{
						ULS.SendTraceTag(1602271u, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Medium, "Failed to retrieve title of list item. {0}", ex.Message);
					}
					catch (ArgumentException ex2)
					{
						ULS.SendTraceTag(1602272u, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Medium, "Failed to retrieve title of list item. {0}", ex2.Message);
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
								relatedItem.Title = SPResource.GetString("RelatedItems_NoTitle");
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
								relatedItem.Title = SPResource.GetString("RelatedItems_NoTitle");
							}
						}
					}
					list2.Add(relatedItem);
					num++;
				}
				catch (ArgumentException ex3)
				{
					ULS.SendTraceTag(1602273u, ULSCat.msoulscat_WSS_RelatedItems, ULSTraceLevel.Medium, "Failed to resolve the list item. {0}", ex3.Message);
				}
			}
		}
		finally
		{
			foreach (SPWeb value2 in dictionary.Values)
			{
				value2?.Dispose();
			}
		}
		return list2.ToArray();
	}
}
