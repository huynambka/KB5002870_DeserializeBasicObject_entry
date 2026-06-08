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

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001ECF RID: 7887
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPSharingLinksList
	{
		// Token: 0x06013884 RID: 80004 RVA: 0x0078CC20 File Offset: 0x0078AE20
		internal SPSharingLinksList(SPWeb web, bool createIfAbsent)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			this.webForList = web;
			bool flag = false;
			bool flag2 = false;
			if (!SPSharingLinksList.TryGetListCore(this.webForList, false, out this.sharingLinksList, out flag))
			{
				flag2 = createIfAbsent;
			}
			if (flag2)
			{
				ULS.SendTraceTag(20231572U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "SPSharingLinksList::SPSharingLinksList (constructor) - Create sharing links list start.");
				int num = 0;
				while (num++ <= 1 && this.sharingLinksList == null)
				{
					try
					{
						this.sharingLinksList = this.CreateList(flag);
						ULS.SendTraceTag(20231573U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "SPSharingLinksList::SPSharingLinksList (constructor) - Create sharing links list success.");
					}
					catch
					{
						ULS.SendTraceTag(20231574U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "SPSharingLinksList::SPSharingLinksList (constructor) - Create sharing links list failure, retrying.");
						if (!SPKillSwitch.IsActivated(SPSharingLinksList.DirtyListsCollectionOnCreateListCollisionKillswitchId, "4/17/2018", "Sharing_DirtyListsCollectionOnCreateListCollision"))
						{
							this.webForList.Lists.SetListsStateAsDirty();
						}
						SPSharingLinksList.TryGetListCore(this.webForList, true, out this.sharingLinksList, out flag);
					}
				}
			}
			if (this.sharingLinksList == null)
			{
				ArgumentException ex = new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "SharingLinksListNotCreated", new object[0]));
				ULS.SendTraceTag(8201746U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinksList::SPSharingLinksList (constructor) - Did not find the sharing links list. Exception: {0}", new object[] { ex });
				throw ex;
			}
		}

		// Token: 0x06013885 RID: 80005 RVA: 0x0078CD6C File Offset: 0x0078AF6C
		internal static Guid GetSharingLinksListId(SPWeb web)
		{
			Guid guid = Guid.Empty;
			if (web != null && web.AllProperties != null && web.AllProperties.ContainsKey("_VTI_SHARINGLINKSLISTID"))
			{
				string text = (string)web.AllProperties["_VTI_SHARINGLINKSLISTID"];
				string[] array = text.Split(new char[] { ',' });
				if (array != null && array.Length > 1)
				{
					if (!Guid.TryParse(array[0], out guid))
					{
						guid = Guid.Empty;
						ULS.SendTraceTag(8201747U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinksList::GetSharingLinksListId - Failed to parse sharing links list Id {0} at location {1}", new object[]
						{
							array[0],
							web.Url
						});
					}
				}
				else
				{
					ULS.SendTraceTag(8201748U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinksList::GetSharingLinksListId - Failed to parse sharing links list Id out of the ListId web property: {0}, location: {1}", new object[] { text, web.Url });
				}
			}
			else
			{
				ULS.SendTraceTag(8201749U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinksList::GetSharingLinksListId - Did not find the sharing links list Id in the web property bag at location {0}", new object[] { web.Url });
			}
			return guid;
		}

		// Token: 0x06013886 RID: 80006 RVA: 0x0078CE7C File Offset: 0x0078B07C
		internal static void SetupSharingLinksIdsInPropertyBag(SPWeb web, SPList list)
		{
			if (web != null && list != null)
			{
				web.AllProperties.Add("_VTI_SHARINGLINKSLISTID", list.ID.ToString() + "," + list.Title);
				return;
			}
			ULS.SendTraceTag(8201750U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinksList::SetupSharingLinksIdsInPropertyBag - Null web or list object");
		}

		// Token: 0x06013887 RID: 80007 RVA: 0x0078CEDA File Offset: 0x0078B0DA
		internal static void CleanSharingLinksIdsInPropertyBag(SPWeb web)
		{
			if (web != null && web.AllProperties.ContainsKey("_VTI_SHARINGLINKSLISTID"))
			{
				web.AllProperties.Remove("_VTI_SHARINGLINKSLISTID");
				return;
			}
			ULS.SendTraceTag(8201751U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinksList::SetupSharingLinksIdsInPropertyBag - Null web or no sharing links list Id present in the web property bag");
		}

		// Token: 0x06013888 RID: 80008 RVA: 0x0078CF18 File Offset: 0x0078B118
		private SPList CreateList(bool appendGuidToListName)
		{
			string text = SPResource.GetString(CultureInfo.CurrentCulture, "SharingLinksList_ListName", new object[0]);
			text = (appendGuidToListName ? (text + Guid.NewGuid().ToString("N")) : text);
			Guid guid = this.webForList.Lists.Add(text, SPResource.GetString(CultureInfo.CurrentCulture, "SharingLinksList_ListDescription", new object[0]), SPListTemplateType.SharingLinks);
			SPList splist = this.webForList.Lists[guid];
			SPSharingLinksList.CleanSharingLinksIdsInPropertyBag(this.webForList);
			SPSharingLinksList.SetupSharingLinksIdsInPropertyBag(this.webForList, splist);
			this.SetListProperties(splist);
			this.SetupListPermissions(splist);
			this.AddIndicesToList(splist);
			splist.Update();
			this.webForList.Update();
			return splist;
		}

		// Token: 0x06013889 RID: 80009 RVA: 0x0078CFD8 File Offset: 0x0078B1D8
		private void SetupListPermissions(SPList list)
		{
			SPSharingPermissionsHelper.EnsureUniquePermissions(list, false);
		}

		// Token: 0x0601388A RID: 80010 RVA: 0x0078CFE4 File Offset: 0x0078B1E4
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

		// Token: 0x0601388B RID: 80011 RVA: 0x0078D038 File Offset: 0x0078B238
		private void AddIndicesToList(SPList list)
		{
			try
			{
				SPFieldIndexCollection fieldIndexes = list.FieldIndexes;
				SPField spfield = list.Fields[SPSharingLinksList.FieldIds.SharingDocId];
				if (spfield != null)
				{
					fieldIndexes.Add(spfield);
					spfield.EnforceUniqueValues = true;
					spfield.Update(true);
				}
				else
				{
					ULS.SendTraceTag(8201752U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinksList.AddIndicesToList() - Did not find the 'SharingDocId' field in the sharing links list {0}.", new object[] { list.ID });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8201753U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinksList.AddIndicesToList() - Failed to update the index or field with 'SharingDocId'. Exception: {0}", new object[] { ex });
			}
		}

		// Token: 0x0601388C RID: 80012 RVA: 0x0078D178 File Offset: 0x0078B378
		internal static void GetSharingLinksList(SPWeb web, bool createIfAbsent, SPSharingLinksList.GetLinksListCallback linksListCallback)
		{
			if (web == null)
			{
				ULS.SendTraceTag(8201754U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksList::GetSharingLinksList - No SPWeb object provided.");
				return;
			}
			bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
			try
			{
				web.AllowUnsafeUpdates = true;
				SPSecurity.RunWithSystemSiteAndWeb(web, delegate(SPSite systemSite, SPWeb systemWeb)
				{
					SPSharingLinksList spsharingLinksList = null;
					try
					{
						spsharingLinksList = new SPSharingLinksList(systemWeb, createIfAbsent);
						if (spsharingLinksList == null)
						{
							ULS.SendTraceTag(8201755U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinksList::GetSharingLinksList - Failed to open the sharing links list. Web URL: {0}", new object[] { systemWeb.Url });
						}
					}
					catch (Exception)
					{
						ULS.SendTraceTag(8201756U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinksList::GetSharingLinksList - List has not yet been created. Web URL: {0}", new object[] { systemWeb.Url });
					}
					linksListCallback(spsharingLinksList);
				});
			}
			finally
			{
				web.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}

		// Token: 0x0601388D RID: 80013 RVA: 0x0078D1F4 File Offset: 0x0078B3F4
		internal static bool TryGetList(SPWeb web, out SPList sharingLinksList)
		{
			bool flag2;
			bool flag = SPSharingLinksList.TryGetListCore(web, false, out sharingLinksList, out flag2);
			ULS.SendTraceTag(8201757U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSharingLinksList.TryGetList(): TryGetListCore return value: {0}, IncompatibleListWithSameNameExists: {1}", new object[] { flag, flag2 });
			return flag;
		}

		// Token: 0x0601388E RID: 80014 RVA: 0x0078D280 File Offset: 0x0078B480
		internal static bool TryGetListCore(SPWeb web, bool useAllLookupMethods, out SPList sharingLinksList, out bool incompatibleListWithSameNameExists)
		{
			SPList templist = null;
			sharingLinksList = null;
			incompatibleListWithSameNameExists = false;
			if (web != null)
			{
				Guid sharingLinksListId = SPSharingLinksList.GetSharingLinksListId(web);
				if (sharingLinksListId != Guid.Empty && web.Lists != null)
				{
					try
					{
						templist = web.Lists.GetListById(sharingLinksListId, true);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(8201758U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Did not find the sharing links list. Exception: {0}", new object[] { ex });
					}
				}
				if (templist == null && web.Lists != null)
				{
					bool flag = SPKillSwitch.IsActivated(SPSharingLinksList.GetListByTypeWhenNotLookingUpByIdKillswitchId, "4/17/2018", "Sharing_GetListByTypeWhenNotLookingUpById");
					if (!flag)
					{
						try
						{
							SPListCollection listsOfTemplate = web.GetListsOfTemplate(SPListTemplateType.SharingLinks);
							if (listsOfTemplate != null && listsOfTemplate.Count > 0)
							{
								if (listsOfTemplate.Count > 1)
								{
									ULS.SendTraceTag(36845396U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Multiple sharing links lists found by template type.");
								}
								else
								{
									templist = listsOfTemplate[0];
								}
							}
							else
							{
								ULS.SendTraceTag(36845397U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Did not find any sharing links lists by template type.");
							}
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(36845398U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Did not find the sharing links list by template type. Exception: {0}", new object[] { ex2 });
						}
					}
					if (flag || (useAllLookupMethods && templist == null))
					{
						string @string = SPResource.GetString(CultureInfo.CurrentCulture, "SharingLinksList_ListName", new object[0]);
						if (!string.IsNullOrEmpty(@string))
						{
							try
							{
								templist = web.Lists[@string];
							}
							catch (Exception ex3)
							{
								ULS.SendTraceTag(8201759U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Did not find the sharing links list. Exception: {0}", new object[] { ex3 });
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
								ULS.SendTraceTag(20714825U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Updating the sharing links list ID in the SPWeb.AllProperties.");
								SPSharingLinksList.CleanSharingLinksIdsInPropertyBag(systemWeb);
								if (templist != null)
								{
									SPSharingLinksList.SetupSharingLinksIdsInPropertyBag(systemWeb, templist);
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

		// Token: 0x0601388F RID: 80015 RVA: 0x0078D4E8 File Offset: 0x0078B6E8
		internal bool EnableSharingLink(Guid sharedObjectId, InternalSharingLinkInfo linkToEnable)
		{
			if (linkToEnable == null)
			{
				return false;
			}
			bool flag = false;
			SPListItem splistItem = null;
			bool flag2 = false;
			int num = 0;
			while (num++ <= 1 && !flag)
			{
				flag2 = this.TryGetSharingLinksItem(sharedObjectId, out splistItem);
				if (!flag2)
				{
					break;
				}
				List<InternalSharingLinkInfo> list = this.GetAvailableSharingLinks(splistItem);
				InternalSharingLinkInfo matchingInternalSharingLinkInfo = SPSharingLinksList.GetMatchingInternalSharingLinkInfo(list, linkToEnable);
				linkToEnable.IsActive = true;
				linkToEnable.ShareIdIsRecorded = true;
				if (matchingInternalSharingLinkInfo == null)
				{
					if (list == null)
					{
						list = new List<InternalSharingLinkInfo>();
					}
					linkToEnable.ExpirationModifiedDate = new DateTime?(DateTime.UtcNow);
					list.Add(linkToEnable);
				}
				else
				{
					list[list.IndexOf(matchingInternalSharingLinkInfo)] = linkToEnable;
				}
				flag = this.SetSharingLinksItem(splistItem, sharedObjectId, list);
			}
			if (!flag2)
			{
				List<InternalSharingLinkInfo> list2 = new List<InternalSharingLinkInfo>();
				linkToEnable.ExpirationModifiedDate = new DateTime?(DateTime.UtcNow);
				linkToEnable.IsActive = true;
				linkToEnable.ShareIdIsRecorded = true;
				list2.Add(linkToEnable);
				flag = this.AddSharingLinksItem(sharedObjectId, list2);
			}
			if (!flag)
			{
				ULS.SendTraceTag(19727394U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Failed to mark the sharing link as deleted in the sharing links list. ObjectId: {0}, LinkKind: {1}, ExpirationDateTime: {2}", new object[]
				{
					sharedObjectId.ToString(),
					linkToEnable.LinkKind.ToString(),
					(linkToEnable.ExpirationDateTime != null) ? linkToEnable.ExpirationDateTime.ToString() : "N/A"
				});
			}
			return flag;
		}

		// Token: 0x06013890 RID: 80016 RVA: 0x0078D638 File Offset: 0x0078B838
		internal bool DeleteSharingLink(Guid sharedObjectId, InternalSharingLinkInfo linkToDelete)
		{
			if (linkToDelete == null)
			{
				return false;
			}
			bool flag = false;
			SPListItem splistItem = null;
			bool flag2 = false;
			int num = 0;
			while (num++ <= 1 && !flag)
			{
				flag2 = this.TryGetSharingLinksItem(sharedObjectId, out splistItem);
				if (!flag2)
				{
					break;
				}
				List<InternalSharingLinkInfo> list = this.GetAvailableSharingLinks(splistItem);
				InternalSharingLinkInfo matchingInternalSharingLinkInfo = SPSharingLinksList.GetMatchingInternalSharingLinkInfo(list, linkToDelete);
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
				flag = this.SetSharingLinksItem(splistItem, sharedObjectId, list);
			}
			if (!flag2)
			{
				List<InternalSharingLinkInfo> list2 = new List<InternalSharingLinkInfo>();
				list2.Add(linkToDelete);
				flag = this.AddSharingLinksItem(sharedObjectId, list2);
			}
			if (!flag)
			{
				ULS.SendTraceTag(19523017U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Failed to mark the sharing link as deleted in the sharing links list. ObjectId: {0}, ShareId: {1}, LinkKind: {2}, ExpirationDateTime: {3}", new object[]
				{
					sharedObjectId.ToString(),
					linkToDelete.ShareId,
					linkToDelete.LinkKind.ToString(),
					(linkToDelete.ExpirationDateTime != null) ? linkToDelete.ExpirationDateTime.ToString() : "N/A"
				});
			}
			return flag;
		}

		// Token: 0x06013891 RID: 80017 RVA: 0x0078D774 File Offset: 0x0078B974
		internal bool UpdateSharingLink(Guid sharedObjectId, InternalSharingLinkInfo linkToUpdate)
		{
			bool flag = false;
			bool flag2 = false;
			int num = 0;
			while (num++ <= 1 && !flag)
			{
				SPListItem splistItem;
				flag2 = this.TryGetSharingLinksItem(sharedObjectId, out splistItem);
				if (!flag2)
				{
					break;
				}
				List<InternalSharingLinkInfo> availableSharingLinks = this.GetAvailableSharingLinks(splistItem);
				InternalSharingLinkInfo internalSharingLinkInfo = null;
				if (availableSharingLinks != null)
				{
					foreach (InternalSharingLinkInfo internalSharingLinkInfo2 in availableSharingLinks)
					{
						if (internalSharingLinkInfo2.LinkKind == linkToUpdate.LinkKind && internalSharingLinkInfo2.ShareId == linkToUpdate.ShareId)
						{
							internalSharingLinkInfo = internalSharingLinkInfo2;
							break;
						}
					}
				}
				if (internalSharingLinkInfo != null)
				{
					linkToUpdate.ShareIdIsRecorded = true;
					availableSharingLinks[availableSharingLinks.IndexOf(internalSharingLinkInfo)] = linkToUpdate;
					flag = this.SetSharingLinksItem(splistItem, sharedObjectId, availableSharingLinks);
				}
			}
			if (!flag2)
			{
				List<InternalSharingLinkInfo> list = new List<InternalSharingLinkInfo>();
				list.Add(linkToUpdate);
				flag = this.AddSharingLinksItem(sharedObjectId, list);
			}
			if (!flag)
			{
				ULS.SendTraceTag(19523018U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Failed to update a sharing link in the sharing links list. ObjectId: {0}, ShareId: {1}, LinkKind: {2}, ExpirationDateTime: {3}", new object[]
				{
					sharedObjectId.ToString(),
					linkToUpdate.ShareId,
					linkToUpdate.LinkKind.ToString(),
					(linkToUpdate.ExpirationDateTime != null) ? linkToUpdate.ExpirationDateTime.ToString() : "N/A"
				});
			}
			return flag;
		}

		// Token: 0x06013892 RID: 80018 RVA: 0x0078D8F0 File Offset: 0x0078BAF0
		internal bool SetSharingLinksItem(SPListItem sharingLinkListItem, Guid sharedObjectId, List<InternalSharingLinkInfo> sharingLinks)
		{
			bool flag = false;
			if (sharingLinkListItem != null)
			{
				flag = this.SetFieldValuesForSharingLinksItem(sharingLinkListItem, sharedObjectId, sharingLinks);
				try
				{
					if (flag)
					{
						sharingLinkListItem.SystemUpdate();
					}
					else
					{
						ULS.SendTraceTag(19727395U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Failed while trying to commit changes for a sharing link entry in the sharing links list. DocId: {0}, SharingLinks: {1}", new object[]
						{
							sharedObjectId.ToString(),
							(sharingLinks != null) ? sharingLinks.ToArray().ToString() : "N/A"
						});
					}
				}
				catch (SPException ex)
				{
					flag = false;
					ULS.SendTraceTag(19727424U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Exception while trying to commit changes for a sharing link entry in the sharing links list. DocId: {0}, SharingLinks: {1}. Exception: {2}", new object[]
					{
						sharedObjectId.ToString(),
						(sharingLinks != null) ? sharingLinks.ToArray().ToString() : "N/A",
						ex
					});
				}
			}
			return flag;
		}

		// Token: 0x06013893 RID: 80019 RVA: 0x0078D9C4 File Offset: 0x0078BBC4
		internal bool TryGetSharingLinksItem(Guid sharedObjectId, out SPListItem sharingLinkListItem)
		{
			sharingLinkListItem = null;
			SPQuery spquery = new SPQuery();
			spquery.Query = "<Where><Eq><FieldRef Name=\"SharingDocId\"></FieldRef><Value Type=\"Guid\">" + sharedObjectId.ToString("B") + "</Value></Eq></Where>";
			spquery.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
			spquery.DatesInUtc = true;
			SPListItemCollection items = this.sharingLinksList.GetItems(spquery);
			if (items.Count == 0)
			{
				return false;
			}
			sharingLinkListItem = items[0];
			return true;
		}

		// Token: 0x06013894 RID: 80020 RVA: 0x0078DA30 File Offset: 0x0078BC30
		internal bool TryGetSharingLinksItems(List<Guid> sharedObjectIds, out SPListItemCollection sharingLinkListItems)
		{
			if (sharedObjectIds == null)
			{
				throw new ArgumentNullException("sharedObjectIds");
			}
			SPQuery spquery = new SPQuery();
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
				foreach (Guid guid in sharedObjectIds)
				{
					xmlWriter.WriteStartElement("Value");
					xmlWriter.WriteAttributeString("Type", "Guid");
					xmlWriter.WriteValue(guid.ToString("B"));
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
				xmlWriter.Flush();
			}
			spquery.Query = stringBuilder.ToString();
			spquery.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
			spquery.DatesInUtc = true;
			sharingLinkListItems = this.sharingLinksList.GetItems(spquery);
			ULS.SendTraceTag(23208131U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "TryGetSharingLinksItems found {0} sharingLinksList items for sharedObjectIds: {1}", new object[]
			{
				sharingLinkListItems.Count,
				sharedObjectIds.ToString()
			});
			return sharingLinkListItems.Count != 0;
		}

		// Token: 0x06013895 RID: 80021 RVA: 0x0078DBC4 File Offset: 0x0078BDC4
		internal Guid GetSharedDocumentId(SPListItem sharingLinkListItem)
		{
			if (sharingLinkListItem == null)
			{
				throw new ArgumentNullException("sharingLinkListItem");
			}
			object obj = sharingLinkListItem[SPSharingLinksList.FieldIds.SharingDocId];
			Guid guid;
			if (!Guid.TryParse((string)obj, out guid))
			{
				return Guid.Empty;
			}
			return guid;
		}

		// Token: 0x06013896 RID: 80022 RVA: 0x0078DC04 File Offset: 0x0078BE04
		internal List<InternalSharingLinkInfo> GetAvailableSharingLinks(SPListItem sharingLinkListItem)
		{
			if (sharingLinkListItem == null)
			{
				return null;
			}
			object obj = sharingLinkListItem[SPSharingLinksList.FieldIds.AvailableLinks];
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			javaScriptSerializer.RegisterConverters(new JavaScriptConverter[]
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

		// Token: 0x06013897 RID: 80023 RVA: 0x0078DC70 File Offset: 0x0078BE70
		internal List<InternalSharingLinkInfo> FilterAvailableSharingLinks(List<InternalSharingLinkInfo> linkInfos, SharingLinkKind kind)
		{
			if (linkInfos == null)
			{
				return null;
			}
			return linkInfos.FindAll((InternalSharingLinkInfo linkInfo) => linkInfo.LinkKind == kind);
		}

		// Token: 0x06013898 RID: 80024 RVA: 0x0078DCBC File Offset: 0x0078BEBC
		internal List<InternalSharingLinkInfo> FilterAvailableSharingLinksByGroupId(List<InternalSharingLinkInfo> linkInfos, List<int> sharingGroupIds)
		{
			if (linkInfos == null)
			{
				return null;
			}
			return linkInfos.FindAll((InternalSharingLinkInfo linkInfo) => sharingGroupIds.Contains(linkInfo.GroupId));
		}

		// Token: 0x06013899 RID: 80025 RVA: 0x0078DCF0 File Offset: 0x0078BEF0
		private static InternalSharingLinkInfo GetMatchingInternalSharingLinkInfo(List<InternalSharingLinkInfo> linkInfos, InternalSharingLinkInfo linkToFind)
		{
			InternalSharingLinkInfo internalSharingLinkInfo = null;
			if (linkInfos != null)
			{
				foreach (InternalSharingLinkInfo internalSharingLinkInfo2 in linkInfos)
				{
					if (!internalSharingLinkInfo2.ShareIdIsRecorded)
					{
						internalSharingLinkInfo2.ShareIdIsRecorded = true;
					}
					if ((internalSharingLinkInfo2.LinkKind == linkToFind.LinkKind && internalSharingLinkInfo2.LinkKind != SharingLinkKind.Direct && internalSharingLinkInfo2.LinkKind != SharingLinkKind.Flexible) || internalSharingLinkInfo2.ShareId == linkToFind.ShareId)
					{
						internalSharingLinkInfo = internalSharingLinkInfo2;
					}
				}
			}
			return internalSharingLinkInfo;
		}

		// Token: 0x0601389A RID: 80026 RVA: 0x0078DD84 File Offset: 0x0078BF84
		private bool AddSharingLinksItem(Guid sharedObjectId, List<InternalSharingLinkInfo> sharingLinks)
		{
			if (sharedObjectId == Guid.Empty)
			{
				return false;
			}
			SPListItem splistItem = null;
			try
			{
				ULS.SendTraceTag(19727425U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Adding a sharing link entry for document {0}", new object[] { sharedObjectId.ToString() });
				splistItem = this.sharingLinksList.Items.Add();
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(19727426U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Exception while trying to add a sharing link entry in the sharing links list. {0}", new object[] { ex });
			}
			if (splistItem == null)
			{
				ULS.SendTraceTag(19727427U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "The sharing links list is null or the item wasn't added. {0}", new object[] { this.webForList.Url });
				return false;
			}
			if (!this.SetFieldValuesForSharingLinksItem(splistItem, sharedObjectId, sharingLinks))
			{
				ULS.SendTraceTag(19727428U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Failed to set field values for a sharing link entry in the sharing links list. DocId: {0}, Links: {1}", new object[]
				{
					sharedObjectId.ToString(),
					(sharingLinks != null) ? sharingLinks.ToArray().ToString() : "N/A"
				});
				return false;
			}
			try
			{
				splistItem.SystemUpdate();
			}
			catch (SPException ex2)
			{
				ULS.SendTraceTag(19727429U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Exception while trying to commit changes for a sharing link entry in the sharing links list. {0}", new object[] { ex2 });
				return false;
			}
			return true;
		}

		// Token: 0x0601389B RID: 80027 RVA: 0x0078DEEC File Offset: 0x0078C0EC
		private bool SetFieldValuesForSharingLinksItem(SPListItem sharingLinkListItem, Guid sharedObjectId, List<InternalSharingLinkInfo> sharingLinks)
		{
			string text = string.Empty;
			try
			{
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				javaScriptSerializer.RegisterConverters(new JavaScriptConverter[]
				{
					new InternalSharingLinkInfoConverter(),
					new InviteeConverter()
				});
				text = javaScriptSerializer.Serialize(sharingLinks);
				if (sharingLinkListItem[SPSharingLinksList.FieldIds.SharingDocId] == null)
				{
					sharingLinkListItem[SPSharingLinksList.FieldIds.SharingDocId] = sharedObjectId;
				}
				sharingLinkListItem[SPSharingLinksList.FieldIds.CurrentLink] = 0;
				if (sharingLinks != null)
				{
					sharingLinkListItem[SPSharingLinksList.FieldIds.AvailableLinks] = text;
				}
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(19727430U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Exception while trying to set fields a sharing link entry in the sharing links list SharingDocId: {0}, AvailableLinks: {1} : {2}", new object[] { sharedObjectId, text, ex });
				return false;
			}
			return true;
		}

		// Token: 0x0400CC06 RID: 52230
		private const int MaxOperationFailureRetries = 1;

		// Token: 0x0400CC07 RID: 52231
		internal const string _VTI_SHARINGLINKS_LISTID = "_VTI_SHARINGLINKSLISTID";

		// Token: 0x0400CC08 RID: 52232
		private static readonly Guid DirtyListsCollectionOnCreateListCollisionKillswitchId = new Guid("05E7E134-BDBA-4D90-9F68-E49ABA3725DC");

		// Token: 0x0400CC09 RID: 52233
		private static readonly Guid GetListByTypeWhenNotLookingUpByIdKillswitchId = new Guid("C5AA947D-CCDA-46E7-B62E-18CC6C0CFAD5");

		// Token: 0x0400CC0A RID: 52234
		private readonly SPWeb webForList;

		// Token: 0x0400CC0B RID: 52235
		private readonly SPList sharingLinksList;

		// Token: 0x02001ED0 RID: 7888
		internal static class FieldIds
		{
			// Token: 0x0400CC0C RID: 52236
			internal static Guid SharingDocId = new Guid("BAD902C4-275D-4172-B4E6-370A2810C402");

			// Token: 0x0400CC0D RID: 52237
			internal static Guid CurrentLink = new Guid("20C72202-7B6C-4F5C-B6A3-50467C01A7F0");

			// Token: 0x0400CC0E RID: 52238
			internal static Guid AvailableLinks = new Guid("3108F235-B58A-458E-A66E-DB48DC530067");
		}

		// Token: 0x02001ED1 RID: 7889
		// (Invoke) Token: 0x0601389F RID: 80031
		internal delegate void GetLinksListCallback(SPSharingLinksList sharingLinksList);
	}
}
