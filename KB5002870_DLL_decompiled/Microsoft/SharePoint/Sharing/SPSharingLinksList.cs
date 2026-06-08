using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Sharing;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPSharingLinksList
{
	internal static class FieldIds
	{
		internal static Guid SharingDocId = new Guid("BAD902C4-275D-4172-B4E6-370A2810C402");

		internal static Guid CurrentLink = new Guid("20C72202-7B6C-4F5C-B6A3-50467C01A7F0");

		internal static Guid AvailableLinks = new Guid("3108F235-B58A-458E-A66E-DB48DC530067");
	}

	internal delegate void GetLinksListCallback(SPSharingLinksList sharingLinksList);

	private const int MaxOperationFailureRetries = 1;

	internal const string _VTI_SHARINGLINKS_LISTID = "_VTI_SHARINGLINKSLISTID";

	private static readonly Guid DirtyListsCollectionOnCreateListCollisionKillswitchId = new Guid("05E7E134-BDBA-4D90-9F68-E49ABA3725DC");

	private static readonly Guid GetListByTypeWhenNotLookingUpByIdKillswitchId = new Guid("C5AA947D-CCDA-46E7-B62E-18CC6C0CFAD5");

	private readonly SPWeb webForList;

	private readonly SPList sharingLinksList;

	internal SPSharingLinksList(SPWeb web, bool createIfAbsent)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		webForList = web;
		bool incompatibleListWithSameNameExists = false;
		bool flag = false;
		if (!TryGetListCore(webForList, useAllLookupMethods: false, out sharingLinksList, out incompatibleListWithSameNameExists))
		{
			flag = createIfAbsent;
		}
		if (flag)
		{
			ULS.SendTraceTag(20231572u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "SPSharingLinksList::SPSharingLinksList (constructor) - Create sharing links list start.");
			int num = 0;
			while (num++ <= 1 && sharingLinksList == null)
			{
				try
				{
					sharingLinksList = CreateList(incompatibleListWithSameNameExists);
					ULS.SendTraceTag(20231573u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "SPSharingLinksList::SPSharingLinksList (constructor) - Create sharing links list success.");
				}
				catch
				{
					ULS.SendTraceTag(20231574u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "SPSharingLinksList::SPSharingLinksList (constructor) - Create sharing links list failure, retrying.");
					if (!SPKillSwitch.IsActivated(DirtyListsCollectionOnCreateListCollisionKillswitchId, "4/17/2018", "Sharing_DirtyListsCollectionOnCreateListCollision"))
					{
						webForList.Lists.SetListsStateAsDirty();
					}
					TryGetListCore(webForList, useAllLookupMethods: true, out sharingLinksList, out incompatibleListWithSameNameExists);
				}
			}
		}
		if (sharingLinksList == null)
		{
			ArgumentException ex = new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "SharingLinksListNotCreated"));
			ULS.SendTraceTag(8201746u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinksList::SPSharingLinksList (constructor) - Did not find the sharing links list. Exception: {0}", ex);
			throw ex;
		}
	}

	internal static Guid GetSharingLinksListId(SPWeb web)
	{
		Guid result = Guid.Empty;
		if (web != null && web.AllProperties != null && web.AllProperties.ContainsKey("_VTI_SHARINGLINKSLISTID"))
		{
			string text = (string)web.AllProperties["_VTI_SHARINGLINKSLISTID"];
			string[] array = text.Split(',');
			if (array != null && array.Length > 1)
			{
				if (!Guid.TryParse(array[0], out result))
				{
					result = Guid.Empty;
					ULS.SendTraceTag(8201747u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinksList::GetSharingLinksListId - Failed to parse sharing links list Id {0} at location {1}", array[0], web.Url);
				}
			}
			else
			{
				ULS.SendTraceTag(8201748u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinksList::GetSharingLinksListId - Failed to parse sharing links list Id out of the ListId web property: {0}, location: {1}", text, web.Url);
			}
		}
		else
		{
			ULS.SendTraceTag(8201749u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinksList::GetSharingLinksListId - Did not find the sharing links list Id in the web property bag at location {0}", web.Url);
		}
		return result;
	}

	internal static void SetupSharingLinksIdsInPropertyBag(SPWeb web, SPList list)
	{
		if (web != null && list != null)
		{
			web.AllProperties.Add("_VTI_SHARINGLINKSLISTID", list.ID.ToString() + "," + list.Title);
		}
		else
		{
			ULS.SendTraceTag(8201750u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinksList::SetupSharingLinksIdsInPropertyBag - Null web or list object");
		}
	}

	internal static void CleanSharingLinksIdsInPropertyBag(SPWeb web)
	{
		if (web != null && web.AllProperties.ContainsKey("_VTI_SHARINGLINKSLISTID"))
		{
			web.AllProperties.Remove("_VTI_SHARINGLINKSLISTID");
		}
		else
		{
			ULS.SendTraceTag(8201751u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinksList::SetupSharingLinksIdsInPropertyBag - Null web or no sharing links list Id present in the web property bag");
		}
	}

	private SPList CreateList(bool appendGuidToListName)
	{
		SPList sPList = null;
		string text = SPResource.GetString(CultureInfo.CurrentCulture, "SharingLinksList_ListName");
		text = (appendGuidToListName ? (text + Guid.NewGuid().ToString("N")) : text);
		Guid uniqueID = webForList.Lists.Add(text, SPResource.GetString(CultureInfo.CurrentCulture, "SharingLinksList_ListDescription"), SPListTemplateType.SharingLinks);
		sPList = webForList.Lists[uniqueID];
		CleanSharingLinksIdsInPropertyBag(webForList);
		SetupSharingLinksIdsInPropertyBag(webForList, sPList);
		SetListProperties(sPList);
		SetupListPermissions(sPList);
		AddIndicesToList(sPList);
		sPList.Update();
		webForList.Update();
		return sPList;
	}

	private void SetupListPermissions(SPList list)
	{
		SPSharingPermissionsHelper.EnsureUniquePermissions(list, copyRoleAssignments: false);
	}

	private void SetListProperties(SPList list)
	{
		list.Hidden = true;
		list.ReadSecurity = 1;
		list.WriteSecurity = 1;
		list.RequestAccessEnabled = false;
		list.EnableAttachments = false;
		list.ExcludeFromOfflineClient = true;
		list.EnableSyndication = false;
		list.NoCrawl = true;
		list.RestrictUserUpdates = true;
		list.DisableGridEditing = true;
	}

	private void AddIndicesToList(SPList list)
	{
		try
		{
			SPFieldIndexCollection fieldIndexes = list.FieldIndexes;
			SPField sPField = list.Fields[FieldIds.SharingDocId];
			if (sPField != null)
			{
				fieldIndexes.Add(sPField);
				sPField.EnforceUniqueValues = true;
				sPField.Update(pushChangesToLists: true);
			}
			else
			{
				ULS.SendTraceTag(8201752u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinksList.AddIndicesToList() - Did not find the 'SharingDocId' field in the sharing links list {0}.", list.ID);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8201753u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinksList.AddIndicesToList() - Failed to update the index or field with 'SharingDocId'. Exception: {0}", ex);
		}
	}

	internal static void GetSharingLinksList(SPWeb web, bool createIfAbsent, GetLinksListCallback linksListCallback)
	{
		if (web == null)
		{
			ULS.SendTraceTag(8201754u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksList::GetSharingLinksList - No SPWeb object provided.");
			return;
		}
		bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
		try
		{
			web.AllowUnsafeUpdates = true;
			SPSecurity.RunWithSystemSiteAndWeb(web, delegate(SPSite systemSite, SPWeb systemWeb)
			{
				SPSharingLinksList sPSharingLinksList = null;
				try
				{
					sPSharingLinksList = new SPSharingLinksList(systemWeb, createIfAbsent);
					if (sPSharingLinksList == null)
					{
						ULS.SendTraceTag(8201755u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinksList::GetSharingLinksList - Failed to open the sharing links list. Web URL: {0}", systemWeb.Url);
					}
				}
				catch (Exception)
				{
					ULS.SendTraceTag(8201756u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinksList::GetSharingLinksList - List has not yet been created. Web URL: {0}", systemWeb.Url);
				}
				linksListCallback(sPSharingLinksList);
			});
		}
		finally
		{
			web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	internal static bool TryGetList(SPWeb web, out SPList sharingLinksList)
	{
		bool incompatibleListWithSameNameExists;
		bool flag = TryGetListCore(web, useAllLookupMethods: false, out sharingLinksList, out incompatibleListWithSameNameExists);
		ULS.SendTraceTag(8201757u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSharingLinksList.TryGetList(): TryGetListCore return value: {0}, IncompatibleListWithSameNameExists: {1}", flag, incompatibleListWithSameNameExists);
		return flag;
	}

	internal static bool TryGetListCore(SPWeb web, bool useAllLookupMethods, out SPList sharingLinksList, out bool incompatibleListWithSameNameExists)
	{
		SPList templist = null;
		sharingLinksList = null;
		incompatibleListWithSameNameExists = false;
		if (web != null)
		{
			Guid sharingLinksListId = GetSharingLinksListId(web);
			if (sharingLinksListId != Guid.Empty && web.Lists != null)
			{
				try
				{
					templist = web.Lists.GetListById(sharingLinksListId, bThrowException: true);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(8201758u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Did not find the sharing links list. Exception: {0}", ex);
				}
			}
			if (templist == null && web.Lists != null)
			{
				bool flag = SPKillSwitch.IsActivated(GetListByTypeWhenNotLookingUpByIdKillswitchId, "4/17/2018", "Sharing_GetListByTypeWhenNotLookingUpById");
				if (!flag)
				{
					try
					{
						SPListCollection listsOfTemplate = web.GetListsOfTemplate(SPListTemplateType.SharingLinks);
						if (listsOfTemplate != null && listsOfTemplate.Count > 0)
						{
							if (listsOfTemplate.Count > 1)
							{
								ULS.SendTraceTag(36845396u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Multiple sharing links lists found by template type.");
							}
							else
							{
								templist = listsOfTemplate[0];
							}
						}
						else
						{
							ULS.SendTraceTag(36845397u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Did not find any sharing links lists by template type.");
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(36845398u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Did not find the sharing links list by template type. Exception: {0}", ex2);
					}
				}
				if (flag || (useAllLookupMethods && templist == null))
				{
					string text = SPResource.GetString(CultureInfo.CurrentCulture, "SharingLinksList_ListName");
					if (!string.IsNullOrEmpty(text))
					{
						try
						{
							templist = web.Lists[text];
						}
						catch (Exception ex3)
						{
							ULS.SendTraceTag(8201759u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Did not find the sharing links list. Exception: {0}", ex3);
						}
					}
				}
				if (templist != null && templist.BaseTemplate == SPListTemplateType.SharingLinks)
				{
					bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
					try
					{
						web.AllowUnsafeUpdates = true;
						SPSecurity.RunWithSystemSiteAndWeb(web, delegate(SPSite systemSite, SPWeb systemWeb)
						{
							ULS.SendTraceTag(20714825u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Updating the sharing links list ID in the SPWeb.AllProperties.");
							CleanSharingLinksIdsInPropertyBag(systemWeb);
							if (templist != null)
							{
								SetupSharingLinksIdsInPropertyBag(systemWeb, templist);
							}
							systemWeb.Update();
						});
					}
					finally
					{
						web.AllowUnsafeUpdates = allowUnsafeUpdates;
					}
				}
			}
		}
		if (templist != null)
		{
			if (templist.BaseTemplate == SPListTemplateType.SharingLinks)
			{
				sharingLinksList = templist;
			}
			else
			{
				incompatibleListWithSameNameExists = true;
			}
		}
		return sharingLinksList != null;
	}

	internal bool EnableSharingLink(Guid sharedObjectId, InternalSharingLinkInfo linkToEnable)
	{
		if (linkToEnable == null)
		{
			return false;
		}
		bool flag = false;
		SPListItem sharingLinkListItem = null;
		bool flag2 = false;
		int num = 0;
		while (num++ <= 1 && !flag)
		{
			flag2 = TryGetSharingLinksItem(sharedObjectId, out sharingLinkListItem);
			if (!flag2)
			{
				break;
			}
			List<InternalSharingLinkInfo> list = GetAvailableSharingLinks(sharingLinkListItem);
			InternalSharingLinkInfo matchingInternalSharingLinkInfo = GetMatchingInternalSharingLinkInfo(list, linkToEnable);
			linkToEnable.IsActive = true;
			linkToEnable.ShareIdIsRecorded = true;
			if (matchingInternalSharingLinkInfo == null)
			{
				if (list == null)
				{
					list = new List<InternalSharingLinkInfo>();
				}
				linkToEnable.ExpirationModifiedDate = DateTime.UtcNow;
				list.Add(linkToEnable);
			}
			else
			{
				list[list.IndexOf(matchingInternalSharingLinkInfo)] = linkToEnable;
			}
			flag = SetSharingLinksItem(sharingLinkListItem, sharedObjectId, list);
		}
		if (!flag2)
		{
			List<InternalSharingLinkInfo> list2 = new List<InternalSharingLinkInfo>();
			linkToEnable.ExpirationModifiedDate = DateTime.UtcNow;
			linkToEnable.IsActive = true;
			linkToEnable.ShareIdIsRecorded = true;
			list2.Add(linkToEnable);
			flag = AddSharingLinksItem(sharedObjectId, list2);
		}
		if (!flag)
		{
			ULS.SendTraceTag(19727394u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Failed to mark the sharing link as deleted in the sharing links list. ObjectId: {0}, LinkKind: {1}, ExpirationDateTime: {2}", sharedObjectId.ToString(), linkToEnable.LinkKind.ToString(), linkToEnable.ExpirationDateTime.HasValue ? linkToEnable.ExpirationDateTime.ToString() : "N/A");
		}
		return flag;
	}

	internal bool DeleteSharingLink(Guid sharedObjectId, InternalSharingLinkInfo linkToDelete)
	{
		if (linkToDelete == null)
		{
			return false;
		}
		bool flag = false;
		SPListItem sharingLinkListItem = null;
		bool flag2 = false;
		int num = 0;
		while (num++ <= 1 && !flag)
		{
			flag2 = TryGetSharingLinksItem(sharedObjectId, out sharingLinkListItem);
			if (!flag2)
			{
				break;
			}
			List<InternalSharingLinkInfo> list = GetAvailableSharingLinks(sharingLinkListItem);
			InternalSharingLinkInfo matchingInternalSharingLinkInfo = GetMatchingInternalSharingLinkInfo(list, linkToDelete);
			linkToDelete.IsActive = false;
			linkToDelete.IsDeleted = true;
			linkToDelete.ShareIdIsRecorded = true;
			if (matchingInternalSharingLinkInfo != null)
			{
				list[list.IndexOf(matchingInternalSharingLinkInfo)] = linkToDelete;
			}
			else
			{
				if (list == null)
				{
					list = new List<InternalSharingLinkInfo>();
				}
				list.Add(linkToDelete);
			}
			flag = SetSharingLinksItem(sharingLinkListItem, sharedObjectId, list);
		}
		if (!flag2)
		{
			List<InternalSharingLinkInfo> list2 = new List<InternalSharingLinkInfo>();
			list2.Add(linkToDelete);
			flag = AddSharingLinksItem(sharedObjectId, list2);
		}
		if (!flag)
		{
			ULS.SendTraceTag(19523017u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Failed to mark the sharing link as deleted in the sharing links list. ObjectId: {0}, ShareId: {1}, LinkKind: {2}, ExpirationDateTime: {3}", sharedObjectId.ToString(), linkToDelete.ShareId, linkToDelete.LinkKind.ToString(), linkToDelete.ExpirationDateTime.HasValue ? linkToDelete.ExpirationDateTime.ToString() : "N/A");
		}
		return flag;
	}

	internal bool UpdateSharingLink(Guid sharedObjectId, InternalSharingLinkInfo linkToUpdate)
	{
		bool flag = false;
		bool flag2 = false;
		int num = 0;
		while (num++ <= 1 && !flag)
		{
			flag2 = TryGetSharingLinksItem(sharedObjectId, out var sharingLinkListItem);
			if (!flag2)
			{
				break;
			}
			List<InternalSharingLinkInfo> availableSharingLinks = GetAvailableSharingLinks(sharingLinkListItem);
			InternalSharingLinkInfo internalSharingLinkInfo = null;
			if (availableSharingLinks != null)
			{
				foreach (InternalSharingLinkInfo item in availableSharingLinks)
				{
					if (item.LinkKind == linkToUpdate.LinkKind && item.ShareId == linkToUpdate.ShareId)
					{
						internalSharingLinkInfo = item;
						break;
					}
				}
			}
			if (internalSharingLinkInfo != null)
			{
				linkToUpdate.ShareIdIsRecorded = true;
				availableSharingLinks[availableSharingLinks.IndexOf(internalSharingLinkInfo)] = linkToUpdate;
				flag = SetSharingLinksItem(sharingLinkListItem, sharedObjectId, availableSharingLinks);
			}
		}
		if (!flag2)
		{
			List<InternalSharingLinkInfo> list = new List<InternalSharingLinkInfo>();
			list.Add(linkToUpdate);
			flag = AddSharingLinksItem(sharedObjectId, list);
		}
		if (!flag)
		{
			ULS.SendTraceTag(19523018u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Failed to update a sharing link in the sharing links list. ObjectId: {0}, ShareId: {1}, LinkKind: {2}, ExpirationDateTime: {3}", sharedObjectId.ToString(), linkToUpdate.ShareId, linkToUpdate.LinkKind.ToString(), linkToUpdate.ExpirationDateTime.HasValue ? linkToUpdate.ExpirationDateTime.ToString() : "N/A");
		}
		return flag;
	}

	internal bool SetSharingLinksItem(SPListItem sharingLinkListItem, Guid sharedObjectId, List<InternalSharingLinkInfo> sharingLinks)
	{
		bool flag = false;
		if (sharingLinkListItem != null)
		{
			flag = SetFieldValuesForSharingLinksItem(sharingLinkListItem, sharedObjectId, sharingLinks);
			try
			{
				if (flag)
				{
					sharingLinkListItem.SystemUpdate();
				}
				else
				{
					ULS.SendTraceTag(19727395u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Failed while trying to commit changes for a sharing link entry in the sharing links list. DocId: {0}, SharingLinks: {1}", sharedObjectId.ToString(), (sharingLinks != null) ? sharingLinks.ToArray().ToString() : "N/A");
				}
			}
			catch (SPException ex)
			{
				flag = false;
				ULS.SendTraceTag(19727424u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Exception while trying to commit changes for a sharing link entry in the sharing links list. DocId: {0}, SharingLinks: {1}. Exception: {2}", sharedObjectId.ToString(), (sharingLinks != null) ? sharingLinks.ToArray().ToString() : "N/A", ex);
			}
		}
		return flag;
	}

	internal bool TryGetSharingLinksItem(Guid sharedObjectId, out SPListItem sharingLinkListItem)
	{
		sharingLinkListItem = null;
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<Where><Eq><FieldRef Name=\"SharingDocId\"></FieldRef><Value Type=\"Guid\">" + sharedObjectId.ToString("B") + "</Value></Eq></Where>";
		sPQuery.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
		sPQuery.DatesInUtc = true;
		SPListItemCollection items = sharingLinksList.GetItems(sPQuery);
		if (items.Count == 0)
		{
			return false;
		}
		sharingLinkListItem = items[0];
		return true;
	}

	internal bool TryGetSharingLinksItems(List<Guid> sharedObjectIds, out SPListItemCollection sharingLinkListItems)
	{
		if (sharedObjectIds == null)
		{
			throw new ArgumentNullException("sharedObjectIds");
		}
		SPQuery sPQuery = new SPQuery();
		StringBuilder stringBuilder = new StringBuilder();
		using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, new XmlWriterSettings
		{
			ConformanceLevel = ConformanceLevel.Fragment
		}))
		{
			xmlWriter.WriteStartElement("Where");
			xmlWriter.WriteStartElement("In");
			xmlWriter.WriteStartElement("FieldRef");
			xmlWriter.WriteAttributeString("Name", "SharingDocId");
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("Values");
			foreach (Guid sharedObjectId in sharedObjectIds)
			{
				xmlWriter.WriteStartElement("Value");
				xmlWriter.WriteAttributeString("Type", "Guid");
				xmlWriter.WriteValue(sharedObjectId.ToString("B"));
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
		}
		sPQuery.Query = stringBuilder.ToString();
		sPQuery.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
		sPQuery.DatesInUtc = true;
		sharingLinkListItems = sharingLinksList.GetItems(sPQuery);
		ULS.SendTraceTag(23208131u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "TryGetSharingLinksItems found {0} sharingLinksList items for sharedObjectIds: {1}", sharingLinkListItems.Count, sharedObjectIds.ToString());
		if (sharingLinkListItems.Count == 0)
		{
			return false;
		}
		return true;
	}

	internal Guid GetSharedDocumentId(SPListItem sharingLinkListItem)
	{
		if (sharingLinkListItem == null)
		{
			throw new ArgumentNullException("sharingLinkListItem");
		}
		object obj = sharingLinkListItem[FieldIds.SharingDocId];
		if (!Guid.TryParse((string)obj, out var result))
		{
			return Guid.Empty;
		}
		return result;
	}

	internal List<InternalSharingLinkInfo> GetAvailableSharingLinks(SPListItem sharingLinkListItem)
	{
		if (sharingLinkListItem == null)
		{
			return null;
		}
		object obj = sharingLinkListItem[FieldIds.AvailableLinks];
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		javaScriptSerializer.RegisterConverters(new JavaScriptConverter[2]
		{
			new InternalSharingLinkInfoConverter(),
			new InviteeConverter()
		});
		if (obj == null)
		{
			return null;
		}
		return javaScriptSerializer.Deserialize<List<InternalSharingLinkInfo>>((string)obj);
	}

	internal List<InternalSharingLinkInfo> FilterAvailableSharingLinks(List<InternalSharingLinkInfo> linkInfos, SharingLinkKind kind)
	{
		return linkInfos?.FindAll((InternalSharingLinkInfo linkInfo) => linkInfo.LinkKind == kind);
	}

	internal List<InternalSharingLinkInfo> FilterAvailableSharingLinksByGroupId(List<InternalSharingLinkInfo> linkInfos, List<int> sharingGroupIds)
	{
		return linkInfos?.FindAll((InternalSharingLinkInfo linkInfo) => sharingGroupIds.Contains(linkInfo.GroupId));
	}

	private static InternalSharingLinkInfo GetMatchingInternalSharingLinkInfo(List<InternalSharingLinkInfo> linkInfos, InternalSharingLinkInfo linkToFind)
	{
		InternalSharingLinkInfo result = null;
		if (linkInfos != null)
		{
			foreach (InternalSharingLinkInfo linkInfo in linkInfos)
			{
				if (!linkInfo.ShareIdIsRecorded)
				{
					linkInfo.ShareIdIsRecorded = true;
				}
				if ((linkInfo.LinkKind == linkToFind.LinkKind && linkInfo.LinkKind != SharingLinkKind.Direct && linkInfo.LinkKind != SharingLinkKind.Flexible) || linkInfo.ShareId == linkToFind.ShareId)
				{
					result = linkInfo;
				}
			}
		}
		return result;
	}

	private bool AddSharingLinksItem(Guid sharedObjectId, List<InternalSharingLinkInfo> sharingLinks)
	{
		if (sharedObjectId == Guid.Empty)
		{
			return false;
		}
		SPListItem sPListItem = null;
		try
		{
			ULS.SendTraceTag(19727425u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Adding a sharing link entry for document {0}", sharedObjectId.ToString());
			sPListItem = sharingLinksList.Items.Add();
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(19727426u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Exception while trying to add a sharing link entry in the sharing links list. {0}", ex);
		}
		if (sPListItem == null)
		{
			ULS.SendTraceTag(19727427u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "The sharing links list is null or the item wasn't added. {0}", webForList.Url);
			return false;
		}
		if (!SetFieldValuesForSharingLinksItem(sPListItem, sharedObjectId, sharingLinks))
		{
			ULS.SendTraceTag(19727428u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Failed to set field values for a sharing link entry in the sharing links list. DocId: {0}, Links: {1}", sharedObjectId.ToString(), (sharingLinks != null) ? sharingLinks.ToArray().ToString() : "N/A");
			return false;
		}
		try
		{
			sPListItem.SystemUpdate();
		}
		catch (SPException ex2)
		{
			ULS.SendTraceTag(19727429u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Exception while trying to commit changes for a sharing link entry in the sharing links list. {0}", ex2);
			return false;
		}
		return true;
	}

	private bool SetFieldValuesForSharingLinksItem(SPListItem sharingLinkListItem, Guid sharedObjectId, List<InternalSharingLinkInfo> sharingLinks)
	{
		string text = string.Empty;
		try
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			javaScriptSerializer.RegisterConverters(new JavaScriptConverter[2]
			{
				new InternalSharingLinkInfoConverter(),
				new InviteeConverter()
			});
			text = javaScriptSerializer.Serialize(sharingLinks);
			if (sharingLinkListItem[FieldIds.SharingDocId] == null)
			{
				sharingLinkListItem[FieldIds.SharingDocId] = sharedObjectId;
			}
			sharingLinkListItem[FieldIds.CurrentLink] = 0;
			if (sharingLinks != null)
			{
				sharingLinkListItem[FieldIds.AvailableLinks] = text;
			}
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(19727430u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Exception while trying to set fields a sharing link entry in the sharing links list SharingDocId: {0}, AvailableLinks: {1} : {2}", sharedObjectId, text, ex);
			return false;
		}
		return true;
	}
}
