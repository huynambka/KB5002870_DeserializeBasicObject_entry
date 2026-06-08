using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x020011BB RID: 4539
	internal static class SPAccessRequestsUtility
	{
		// Token: 0x0600B5BF RID: 46527 RVA: 0x0048FAFC File Offset: 0x0048DCFC
		public static bool AcceptInvitation(SPWeb accessRequestListWeb, Guid reqid, SPUser guestUser, bool blockGrantPermission)
		{
			bool flag = false;
			SPListItem splistItem = null;
			if (SPAccessRequestsUtility.TryGetPendingInvitation(accessRequestListWeb, reqid, out splistItem))
			{
				if (blockGrantPermission)
				{
					SPAccessRequests.AcceptInvitation(splistItem, guestUser, blockGrantPermission);
				}
				else
				{
					SPAccessRequests.AcceptInvitation(splistItem, guestUser);
				}
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600B5C0 RID: 46528 RVA: 0x0048FB30 File Offset: 0x0048DD30
		public static string CreateAnonymousLinkMessage(string anonymousLink)
		{
			string text = null;
			if (anonymousLink != null)
			{
				text = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(anonymousLink, true, false));
				text = string.Format(CultureInfo.CurrentCulture, "<a href=\"{0}\">Open anonymous link</a>", new object[] { text });
			}
			return text;
		}

		// Token: 0x0600B5C1 RID: 46529 RVA: 0x0048FB70 File Offset: 0x0048DD70
		public static Uri GetInvitationLink(SPWeb web, SPList list, SPListItem listItem, string invitationId)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (listItem != null && list == null)
			{
				throw new ArgumentException("list should not be null if listItem is not null");
			}
			if (string.IsNullOrEmpty(invitationId))
			{
				throw new ArgumentNullException("invitationId");
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SPUtility.GetWebLayoutsFolder(web));
			stringBuilder.Append("acceptinvite.aspx");
			stringBuilder.Append("?");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("invitation", invitationId));
			if (list != null)
			{
				stringBuilder.Append("&");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("listId", list.ID.ToString()));
				if (listItem != null)
				{
					stringBuilder.Append("&");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("itemId", listItem.UniqueId.ToString()));
				}
			}
			return new Uri(stringBuilder.ToString());
		}

		// Token: 0x0600B5C2 RID: 46530 RVA: 0x0048FC60 File Offset: 0x0048DE60
		public static string GetUrlFromFieldUrlValueString(string fieldUrlValueString)
		{
			string text = null;
			if (!string.IsNullOrEmpty(fieldUrlValueString))
			{
				SPFieldUrlValue spfieldUrlValue = new SPFieldUrlValue(fieldUrlValueString);
				text = spfieldUrlValue.Url;
			}
			return text;
		}

		// Token: 0x0600B5C3 RID: 46531 RVA: 0x0048FC88 File Offset: 0x0048DE88
		public static bool IsInvitationExpired(SPListItem invitation)
		{
			DateTime dateTime = (DateTime)invitation[SPAccessRequestsUtility.FieldIds.Expires];
			int num = (int)invitation[SPAccessRequestsUtility.FieldIds.Status];
			return SPAccessRequestsUtility.IsInvitationExpiredCore(dateTime, num);
		}

		// Token: 0x0600B5C4 RID: 46532 RVA: 0x0048FCBE File Offset: 0x0048DEBE
		public static bool IsInvitationExpiredCore(DateTime expiredTime, int status)
		{
			return DateTime.UtcNow > expiredTime || status == 4;
		}

		// Token: 0x0600B5C5 RID: 46533 RVA: 0x0048FCD4 File Offset: 0x0048DED4
		public static Guid GetAccessRequestsListId(SPWeb web)
		{
			Guid guid = Guid.Empty;
			if (web.AllProperties != null && web.AllProperties.ContainsKey("_VTI_ACCESSREQUESTSLISTID"))
			{
				string text = (string)web.AllProperties["_VTI_ACCESSREQUESTSLISTID"];
				int num = text.IndexOf(',');
				string text2 = string.Empty;
				if (num != -1)
				{
					text2 = text.Substring(0, num);
					if (!string.IsNullOrEmpty(text2) && !Guid.TryParse(text2, out guid))
					{
						guid = Guid.Empty;
					}
				}
			}
			return guid;
		}

		// Token: 0x0600B5C6 RID: 46534 RVA: 0x0048FD4C File Offset: 0x0048DF4C
		public static void EnsureWebpartsDefaultValues(SPList list)
		{
			string serverRelUrlToPendingReqPage = SPAccessRequestsUtility.GetServerRelUrlToPendingReqPage(list);
			string fullUrl = SPUtility.GetFullUrl(list.ParentWeb.Site, serverRelUrlToPendingReqPage);
			using (SPLimitedWebPartManager limitedWebPartManager = list.ParentWeb.GetLimitedWebPartManager(fullUrl, PersonalizationScope.Shared))
			{
				foreach (object obj in limitedWebPartManager.WebParts)
				{
					global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj;
					XsltListViewWebPart xsltListViewWebPart = webPart as XsltListViewWebPart;
					if (xsltListViewWebPart != null)
					{
						SPAccessRequestsUtility.SetWebpartDefault(xsltListViewWebPart);
						limitedWebPartManager.SaveChanges(xsltListViewWebPart);
					}
				}
			}
		}

		// Token: 0x0600B5C7 RID: 46535 RVA: 0x0048FE00 File Offset: 0x0048E000
		public static void SetWebpartDefault(XsltListViewWebPart xlv)
		{
			if (xlv != null)
			{
				xlv.InplaceSearchEnabled = false;
				xlv.ChromeType = PartChromeType.None;
				xlv.DisableSaveAsNewViewButton = true;
				xlv.DisableViewSelectorMenu = true;
			}
		}

		// Token: 0x0600B5C8 RID: 46536 RVA: 0x0048FE24 File Offset: 0x0048E024
		public static void SetupAccReqIdsInPropertyBag(SPWeb web, SPList list)
		{
			Guid id = list.ID;
			web.AllProperties.Add("_VTI_ACCESSREQUESTSLISTID", id.ToString() + "," + list.Title);
			web.AllProperties.Add(SPAccessRequestsUtility._VTI_ACCREQ_PENDREQVWID, SPAccessRequestsUtility.GetServerRelUrlToPendingReqPage(list));
		}

		// Token: 0x0600B5C9 RID: 46537 RVA: 0x0048FE7B File Offset: 0x0048E07B
		private static string GetServerRelUrlToPendingReqPage(SPList list)
		{
			return list.Views.GetViewByBaseViewId("1").ServerRelativeUrl;
		}

		// Token: 0x0600B5CA RID: 46538 RVA: 0x0048FE94 File Offset: 0x0048E094
		public static void CleanAccReqIdsInPropertyBag(SPWeb web)
		{
			if (web.AllProperties.ContainsKey("_VTI_ACCESSREQUESTSLISTID"))
			{
				web.AllProperties.Remove("_VTI_ACCESSREQUESTSLISTID");
			}
			if (web.AllProperties.ContainsKey(SPAccessRequestsUtility._VTI_ACCREQ_PENDREQVWID))
			{
				web.AllProperties.Remove(SPAccessRequestsUtility._VTI_ACCREQ_PENDREQVWID);
			}
			if (web.AllProperties.ContainsKey(SPAccessRequestsUtility._VTI_ACCREQ_PENDINVVWID))
			{
				web.AllProperties.Remove(SPAccessRequestsUtility._VTI_ACCREQ_PENDINVVWID);
			}
			if (web.AllProperties.ContainsKey(SPAccessRequestsUtility._VTI_ACCREQ_OLDREQVWID))
			{
				web.AllProperties.Remove(SPAccessRequestsUtility._VTI_ACCREQ_OLDREQVWID);
			}
		}

		// Token: 0x0600B5CB RID: 46539 RVA: 0x0048FF2C File Offset: 0x0048E12C
		public static bool TryGetAccessRequestList(SPWeb web, out SPList arl, bool ignoreRoleAssignments)
		{
			bool flag;
			return SPAccessRequestsUtility.TryGetAccessRequestListCore(web, out arl, ignoreRoleAssignments, out flag);
		}

		// Token: 0x0600B5CC RID: 46540 RVA: 0x00490018 File Offset: 0x0048E218
		public static bool TryGetAccessRequestListCore(SPWeb web, out SPList arl, bool ignoreRoleAssignments, out bool incompatibleListWithSameNameExists)
		{
			SPList templist = null;
			arl = null;
			incompatibleListWithSameNameExists = false;
			if (web != null && (web.HasUniqueRoleAssignments || ignoreRoleAssignments))
			{
				if (web.AllProperties.ContainsKey(SPAccessRequestsUtility._VTI_ACCREQ_PENDREQVWID))
				{
					try
					{
						templist = web.GetList(web.AllProperties[SPAccessRequestsUtility._VTI_ACCREQ_PENDREQVWID].ToString());
					}
					catch
					{
					}
				}
				if (templist == null)
				{
					Guid accessRequestsListId = SPAccessRequestsUtility.GetAccessRequestsListId(web);
					if (accessRequestsListId != Guid.Empty && web.Lists != null)
					{
						try
						{
							templist = web.Lists[accessRequestsListId];
						}
						catch
						{
						}
					}
					if (templist == null)
					{
						CultureInfo cultureInfo = ((web.UICulture != null) ? web.UICulture : CultureInfo.CurrentCulture);
						string @string = SPResource.GetString(cultureInfo, "AccessRequestList_ListName", new object[0]);
						if (!string.IsNullOrEmpty(@string))
						{
							try
							{
								templist = web.Lists[@string];
							}
							catch
							{
							}
						}
					}
					if (templist != null)
					{
						if (templist.BaseTemplate == SPListTemplateType.AccessRequest)
						{
							goto IL_0246;
						}
					}
					try
					{
						SPListCollection listsOfTemplate = web.GetListsOfTemplate(SPListTemplateType.AccessRequest);
						if (listsOfTemplate.Count > 0)
						{
							ULS.SendTraceTag(18356314U, SPAccessRequestsUtility.GetUlsCat(), ULSTraceLevel.Unexpected, "TryGetAccessRequestListCore: Found access request list with different name than the expected. Access request list count = [{0}] ", new object[] { listsOfTemplate.Count });
							SPReliabilityMonitorBase.WriteUsageTag(18356315U, "Found access request list with different name than the expected", null, default(Guid), null, null);
							templist = listsOfTemplate[0];
							for (int i = 1; i < listsOfTemplate.Count; i++)
							{
								if (templist.Created < listsOfTemplate[i].Created)
								{
									templist = listsOfTemplate[i];
								}
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(18356316U, SPAccessRequestsUtility.GetUlsCat(), ULSTraceLevel.Unexpected, "TryGetAccessRequestListCore: Failed to get access request list. Exception: {0}", new object[] { ex });
					}
					IL_0246:
					if (templist != null && templist.BaseTemplate == SPListTemplateType.AccessRequest)
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							using (SPSite spsite = new SPSite(web.Site.ID))
							{
								using (SPWeb spweb = spsite.OpenWeb(web.ServerRelativeUrl))
								{
									spweb.AllowUnsafeUpdates = true;
									SPAccessRequestsUtility.CleanAccReqIdsInPropertyBag(spweb);
									if (templist != null)
									{
										SPAccessRequestsUtility.SetupAccReqIdsInPropertyBag(spweb, templist);
										SPAccessRequestsUtility.EnsureWebpartsDefaultValues(templist);
									}
									spweb.Update();
									ULS.SendTraceTag(18356317U, SPAccessRequestsUtility.GetUlsCat(), ULSTraceLevel.Unexpected, "TryGetAccessRequestListCore: Self-Heal Access Request List properties in web property bag.");
									SPReliabilityMonitorBase.WriteUsageTag(18356318U, "Self-Heal Access Request List properties in web property bag.", null, default(Guid), null, null);
								}
							}
						});
					}
				}
			}
			if (templist != null)
			{
				if (templist.BaseTemplate == SPListTemplateType.AccessRequest)
				{
					arl = templist;
				}
				else
				{
					incompatibleListWithSameNameExists = true;
				}
			}
			return arl != null;
		}

		// Token: 0x0600B5CD RID: 46541 RVA: 0x00490308 File Offset: 0x0048E508
		public static bool TryGetAccessRequestList(SPWeb web, out SPList arl)
		{
			return SPAccessRequestsUtility.TryGetAccessRequestList(web, out arl, false);
		}

		// Token: 0x0600B5CE RID: 46542 RVA: 0x00490428 File Offset: 0x0048E628
		internal static void GetExistingAccessRequestBulk(SPList accReqList, SPWeb reqWeb, SPList reqList, SPListItem reqItem, int reqByUserId, Dictionary<int, UserRequestPair> accessRequestsForUsers)
		{
			int[] userIds = new int[accessRequestsForUsers.Keys.Count];
			accessRequestsForUsers.Keys.CopyTo(userIds, 0);
			int count = accessRequestsForUsers.Count;
			List<bool> list = new List<bool>(count);
			int crt;
			for (crt = 0; crt < count; crt++)
			{
				list.Add(false);
			}
			string completeQuery = string.Empty;
			crt = 0;
			int num = 0;
			string internalName = accReqList.Fields[SPAccessRequestsUtility.FieldIds.Status].InternalName;
			string text = "Integer";
			string text2 = 0.ToString(CultureInfo.InvariantCulture);
			string text3 = string.Format(CultureInfo.InvariantCulture, SPAccessRequestsUtility.GetEqStr(ref num), new object[] { internalName, text, text2 });
			num = 0;
			string text4 = 3.ToString(CultureInfo.InvariantCulture);
			string text5 = string.Format(CultureInfo.InvariantCulture, SPAccessRequestsUtility.GetEqStr(ref num), new object[] { internalName, text, text4 });
			string filteringClause = SPAccessRequestsUtility.MergeStr(text3, text5, "Or");
			SPAccessRequestsUtility.GetExistingAccessRequestCore(accReqList, reqWeb, reqList, reqItem, list, reqByUserId, delegate(string newQueryComponent)
			{
				string text6 = userIds[crt].ToString(CultureInfo.InvariantCulture);
				crt++;
				newQueryComponent = string.Format(CultureInfo.InvariantCulture, newQueryComponent, new object[] { text6 });
				if (!string.IsNullOrWhiteSpace(completeQuery))
				{
					completeQuery = SPAccessRequestsUtility.MergeStr(completeQuery, newQueryComponent, "Or");
					return;
				}
				completeQuery = newQueryComponent;
			}, () => SPAccessRequestsUtility.MergeStr(filteringClause, completeQuery, "And"), delegate(SPListItemCollection spc)
			{
				foreach (object obj in spc)
				{
					SPListItem splistItem = (SPListItem)obj;
					int num2 = (int)splistItem[SPAccessRequestsUtility.FieldIds.RequestedForUserId];
					UserRequestPair userRequestPair;
					if (accessRequestsForUsers.TryGetValue(num2, out userRequestPair))
					{
						userRequestPair.Request = splistItem;
					}
				}
			});
		}

		// Token: 0x0600B5CF RID: 46543 RVA: 0x0049063C File Offset: 0x0048E83C
		public static bool TryGetExistingAccessRequest(SPList accReqList, SPWeb reqWeb, SPList reqList, SPListItem reqItem, int reqByUserId, int reqForUserId, string inviteForEmail, bool isInvitation, out SPListItem retItem)
		{
			retItem = null;
			SPListItem theRequestOrInvitation = null;
			string completeQuery = string.Empty;
			List<bool> list = new List<bool>(1);
			list.Add(isInvitation);
			string reqForValueQueryFldName;
			if (isInvitation)
			{
				reqForValueQueryFldName = inviteForEmail;
			}
			else
			{
				reqForValueQueryFldName = reqForUserId.ToString(CultureInfo.InvariantCulture);
			}
			SPAccessRequestsUtility.GetExistingAccessRequestCore(accReqList, reqWeb, reqList, reqItem, list, reqByUserId, delegate(string newQueryComponent)
			{
				newQueryComponent = string.Format(CultureInfo.InvariantCulture, newQueryComponent, new object[] { reqForValueQueryFldName });
				if (!string.IsNullOrWhiteSpace(completeQuery))
				{
					completeQuery = "<Or>" + completeQuery + newQueryComponent + "</Or>";
					return;
				}
				completeQuery = newQueryComponent;
			}, () => completeQuery, delegate(SPListItemCollection spc)
			{
				if (spc != null && spc.Count > 0)
				{
					theRequestOrInvitation = spc[0];
				}
			});
			retItem = theRequestOrInvitation;
			return theRequestOrInvitation != null;
		}

		// Token: 0x0600B5D0 RID: 46544 RVA: 0x004906E0 File Offset: 0x0048E8E0
		private static void GetExistingAccessRequestCore(SPList accReqList, SPWeb reqWeb, SPList reqList, SPListItem reqItem, List<bool> isRequestAnInvitation, int reqByUserId, SPAccessRequestsUtility.AddOrClauseToWhereClause addToQueryCallback, SPAccessRequestsUtility.GetCompleteWhereQuery getCompleteQueryCallback, SPAccessRequestsUtility.ProcessResults processResultsCallback)
		{
			if (reqWeb == null)
			{
				throw new ArgumentNullException("reqWeb");
			}
			if (accReqList == null)
			{
				throw new ArgumentNullException("accReqList");
			}
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			Guid empty3 = Guid.Empty;
			Guid empty4 = Guid.Empty;
			string text;
			string text2;
			SPAccessRequestsUtility.GetObjectReqDetails(accReqList, reqWeb, reqList, reqItem, out empty, out empty2, out empty3, out empty4, out text, out text2);
			string internalName = accReqList.Fields[SPAccessRequestsUtility.FieldIds.RequestedWebID].InternalName;
			string internalName2 = accReqList.Fields[SPAccessRequestsUtility.FieldIds.ListId].InternalName;
			string internalName3 = accReqList.Fields[SPAccessRequestsUtility.FieldIds.ListItemId].InternalName;
			string internalName4 = accReqList.Fields[SPAccessRequestsUtility.FieldIds.RequestedByUserId].InternalName;
			string internalName5 = accReqList.Fields[SPAccessRequestsUtility.FieldIds.RequestedForUserId].InternalName;
			string internalName6 = accReqList.Fields[SPAccessRequestsUtility.FieldIds.RequestedFor].InternalName;
			string internalName7 = accReqList.Fields[SPBuiltInFieldId.Modified].InternalName;
			SPQuery spquery = new SPQuery();
			spquery.RowLimit = (uint)isRequestAnInvitation.Count;
			string text3 = string.Empty;
			string text4 = string.Empty;
			string text5 = string.Format(CultureInfo.InvariantCulture, SPAccessRequestsUtility.GetCAMLNestedClause(4, "And"), new object[]
			{
				internalName4,
				"Integer",
				reqByUserId.ToString(CultureInfo.InvariantCulture),
				internalName,
				"Guid",
				empty2.ToString(),
				internalName2,
				"Guid",
				empty3.ToString(),
				internalName3,
				"Guid",
				empty4.ToString()
			});
			foreach (bool flag in isRequestAnInvitation)
			{
				if (flag)
				{
					text3 = internalName6;
					text4 = "Text";
				}
				else
				{
					text3 = internalName5;
					text4 = "Integer";
				}
				int num = 0;
				addToQueryCallback(string.Format(CultureInfo.InvariantCulture, SPAccessRequestsUtility.GetEqStr(ref num), new object[] { text3, text4, "{0}" }));
			}
			string text6 = getCompleteQueryCallback();
			if (string.IsNullOrWhiteSpace(text6))
			{
				text6 = text5;
			}
			else if (!string.IsNullOrWhiteSpace(text5))
			{
				text6 = SPAccessRequestsUtility.MergeStr(text5, text6, "And");
			}
			text6 = SPAccessRequestsUtility.WrapInWhereClause(text6);
			text6 += SPAccessRequestsUtility.GetOrderByClause(internalName7);
			spquery.Query = text6;
			try
			{
				SPListItemCollection items = accReqList.GetItems(spquery);
				processResultsCallback(items);
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(2101249U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception while trying to get user from access request list {0}.", new object[] { ex.Message });
			}
		}

		// Token: 0x0600B5D1 RID: 46545 RVA: 0x004909D8 File Offset: 0x0048EBD8
		public static void GetListTitleAndUri(SPWeb web, SPList listRequested, out string itemTitle, out string itemDirectLinkText, out Uri directUrl)
		{
			itemTitle = listRequested.Title;
			itemDirectLinkText = listRequested.Title;
			string text = web.Site.MakeFullUrl(listRequested.RootFolder.ServerRelativePath.DecodedUrl);
			string text2 = SPHttpUtility.UrlPathEncode(text, false);
			directUrl = new Uri(text2);
		}

		// Token: 0x0600B5D2 RID: 46546 RVA: 0x00490A22 File Offset: 0x0048EC22
		public static void GetItemTitleAndUri(SPWeb web, SPListItem itemRequested, out string itemTitle, out string itemDirectLinkText, out Uri directUrl, out Uri previewUrl, bool supportListFolders = false)
		{
			if (itemRequested.File != null || (itemRequested.Folder != null && itemRequested.ServerRedirected))
			{
				SPAccessRequestsUtility.GetDocumentTitleAndUri(web, itemRequested, out itemTitle, out itemDirectLinkText, out directUrl, out previewUrl);
				return;
			}
			SPAccessRequestsUtility.GetListItemTitleAndUri(web, itemRequested, out itemTitle, out itemDirectLinkText, out directUrl, out previewUrl, supportListFolders);
		}

		// Token: 0x0600B5D3 RID: 46547 RVA: 0x00490A5C File Offset: 0x0048EC5C
		public static void GetListItemTitleAndUri(SPWeb web, SPListItem itemRequested, out string itemTitle, out string itemDirectLinkText, out Uri directUrl, out Uri previewUrl, bool supportListFolders = false)
		{
			if (supportListFolders)
			{
				previewUrl = null;
				if (itemRequested.Folder == null)
				{
					itemTitle = itemRequested.Name;
					itemDirectLinkText = itemRequested.Name;
					string text = SPUtility.ConcatUrls(SPUtility.GetWebLayoutsFolder(web), string.Format(CultureInfo.InvariantCulture, "listform.aspx?{0}&{1}&{2}&{3}", new object[]
					{
						SPHttpUtility.UrlKeyValueEncode("PageType", PAGETYPE.PAGE_DISPLAYFORM.ToString("D")),
						SPHttpUtility.UrlKeyValueEncode("ListId", itemRequested.ParentList.ID.ToString("D")),
						SPHttpUtility.UrlKeyValueEncode("ID", itemRequested.ID.ToString(CultureInfo.InvariantCulture)),
						SPHttpUtility.UrlKeyValueEncode("ContentTypeID", itemRequested.ContentTypeId.ToString())
					}));
					directUrl = new Uri(text);
					return;
				}
				if (itemRequested.ParentList != null && itemRequested.ParentList.BaseType == SPBaseType.GenericList)
				{
					itemTitle = itemRequested.Title;
					itemDirectLinkText = itemRequested.Title;
				}
				else
				{
					itemTitle = itemRequested.Name;
					itemDirectLinkText = itemRequested.Name;
				}
				SPResourcePath serverRelativePathFromPath = itemRequested.Web.GetServerRelativePathFromPath(itemRequested.Path);
				directUrl = null;
				if (serverRelativePathFromPath != null)
				{
					string text2 = SPHttpUtility.UrlPathEncode(itemRequested.Web.Site.MakeFullUrl(serverRelativePathFromPath.DecodedUrl), false);
					directUrl = new Uri(text2);
					return;
				}
			}
			else
			{
				itemTitle = itemRequested.Name;
				itemDirectLinkText = itemRequested.Name;
				previewUrl = null;
				if (itemRequested.Folder != null)
				{
					SPResourcePath serverRelativePathFromPath2 = itemRequested.Web.GetServerRelativePathFromPath(itemRequested.Path);
					directUrl = null;
					if (serverRelativePathFromPath2 != null)
					{
						string text3 = SPHttpUtility.UrlPathEncode(itemRequested.Web.Site.MakeFullUrl(serverRelativePathFromPath2.DecodedUrl), false);
						directUrl = new Uri(text3);
						return;
					}
				}
				else
				{
					string text4 = SPUtility.ConcatUrls(SPUtility.GetWebLayoutsFolder(web), string.Format(CultureInfo.InvariantCulture, "listform.aspx?{0}&{1}&{2}&{3}", new object[]
					{
						SPHttpUtility.UrlKeyValueEncode("PageType", PAGETYPE.PAGE_DISPLAYFORM.ToString("D")),
						SPHttpUtility.UrlKeyValueEncode("ListId", itemRequested.ParentList.ID.ToString("D")),
						SPHttpUtility.UrlKeyValueEncode("ID", itemRequested.ID.ToString(CultureInfo.InvariantCulture)),
						SPHttpUtility.UrlKeyValueEncode("ContentTypeID", itemRequested.ContentTypeId.ToString())
					}));
					directUrl = new Uri(text4);
				}
			}
		}

		// Token: 0x0600B5D4 RID: 46548 RVA: 0x00490CEC File Offset: 0x0048EEEC
		public static void GetDocumentTitleAndUri(SPWeb web, SPListItem itemRequested, out string itemTitle, out string itemDirectLinkText, out Uri directUrl, out Uri previewUrl)
		{
			directUrl = null;
			previewUrl = null;
			itemTitle = Path.GetFileNameWithoutExtension(itemRequested.Name);
			itemDirectLinkText = itemRequested.Name;
			SPResourcePath serverRelativePathFromPath = web.GetServerRelativePathFromPath(itemRequested.Path);
			string text = string.Empty;
			if (serverRelativePathFromPath != null)
			{
				text = serverRelativePathFromPath.DecodedUrl;
			}
			if (itemRequested.ServerRedirected)
			{
				if (SPUtility.ImprovedDurableLinksEnabled() && web.Site.CompatibilityLevel >= 15)
				{
					string text2 = string.Empty;
					if (!string.IsNullOrEmpty(itemRequested.ProgId))
					{
						text2 = (string)itemRequested.GetValue("ProgId", false);
						if (text2 == null)
						{
							text2 = string.Empty;
						}
					}
					directUrl = new Uri(SPUtility.GetServerFileRedirectForLinking2(web, serverRelativePathFromPath, itemRequested.ProgId, text2, itemRequested.UniqueId, false, null));
				}
				else if (SPUtility.DurableLinksEnabled() && web.Site.CompatibilityLevel >= 15)
				{
					directUrl = new Uri(itemRequested.ServerRedirectedUrl);
				}
				else
				{
					directUrl = new Uri(SPUtility.GetServerFileRedirectForLinking(web, serverRelativePathFromPath, itemRequested.ProgId));
				}
				if (!string.IsNullOrEmpty(itemRequested.ServerRedirectedPreviewUrl))
				{
					previewUrl = new Uri(SPHttpUtility.UrlPathEncode(itemRequested.ServerRedirectedPreviewUrl, true));
					return;
				}
			}
			else
			{
				if (!string.IsNullOrEmpty(text))
				{
					directUrl = new Uri(SPHttpUtility.UrlPathEncode(web.Site.MakeFullUrl(text), false));
				}
				previewUrl = null;
			}
		}

		// Token: 0x0600B5D5 RID: 46549 RVA: 0x00490E34 File Offset: 0x0048F034
		public static void GetObjectReqDetails(SPList accReqList, SPWeb reqWeb, SPList reqList, SPListItem reqItem, out Guid inheritingwebGuid, out Guid webGuid, out Guid listGuid, out Guid itemGuid, out string reqObjUrl, out string reqObjDisplayName)
		{
			inheritingwebGuid = Guid.Empty;
			webGuid = Guid.Empty;
			listGuid = Guid.Empty;
			itemGuid = Guid.Empty;
			reqObjDisplayName = string.Empty;
			reqObjUrl = string.Empty;
			if (reqWeb == null)
			{
				throw new ArgumentNullException("reqWeb");
			}
			if (reqItem != null && reqList != null)
			{
				webGuid = reqWeb.ID;
				listGuid = reqList.ID;
				itemGuid = reqItem.UniqueId;
				string empty = string.Empty;
				string empty2 = string.Empty;
				Uri uri = null;
				Uri uri2 = null;
				SPAccessRequestsUtility.GetItemTitleAndUri(reqWeb, reqItem, out reqObjDisplayName, out empty, out uri, out uri2, false);
				reqObjUrl = ((uri != null) ? SPHttpUtility.UrlPathDecode(uri.AbsoluteUri, true) : null);
				if (!(uri2 != null))
				{
					return;
				}
				SPHttpUtility.UrlPathDecode(uri2.AbsoluteUri, true);
				return;
			}
			else
			{
				if (reqItem == null && reqList != null)
				{
					webGuid = reqWeb.ID;
					listGuid = reqList.ID;
					itemGuid = Guid.Empty;
					string empty3 = string.Empty;
					Uri uri3 = null;
					SPAccessRequestsUtility.GetListTitleAndUri(reqWeb, reqList, out reqObjDisplayName, out empty3, out uri3);
					reqObjUrl = ((uri3 != null) ? SPHttpUtility.UrlPathDecode(uri3.AbsoluteUri, true) : null);
					ULS.SendTraceTag(8697028U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Get the List or DocLib url which will be shared: '{0}'; ID: '{1}'", new object[] { reqObjUrl, listGuid });
					return;
				}
				if (!reqWeb.HasUniqueRoleAssignments)
				{
					inheritingwebGuid = reqWeb.ID;
					reqWeb = accReqList.ParentWeb;
				}
				webGuid = reqWeb.ID;
				listGuid = Guid.Empty;
				itemGuid = Guid.Empty;
				reqObjUrl = reqWeb.Site.MakeFullUrl(reqWeb.ServerRelativeUrl);
				reqObjDisplayName = reqWeb.Title;
				return;
			}
		}

		// Token: 0x0600B5D6 RID: 46550 RVA: 0x0049100C File Offset: 0x0048F20C
		public static bool DoesItemHavePendingInvitations(SPList accessRequestList, SPListItem item)
		{
			SPQuery spquery = SPAccessRequestsUtility.GetSPQuery(string.Format(CultureInfo.InvariantCulture, SPAccessRequestsUtility.Strings.camlWhereForInvitationsOfSPListItemWithoutRequestFor, new object[] { item.UniqueId }));
			SPListItemCollection items = accessRequestList.GetItems(spquery);
			return items.Count > 0;
		}

		// Token: 0x0600B5D7 RID: 46551 RVA: 0x00491058 File Offset: 0x0048F258
		public static bool DoesListHavePendingInvitations(SPList accessRequestList, SPList list)
		{
			SPQuery spquery = SPAccessRequestsUtility.GetSPQuery(string.Format(CultureInfo.InvariantCulture, SPAccessRequestsUtility.Strings.camlWhereForInvitationsOfSPListWithoutRequestFor, new object[] { list.ID }));
			SPListItemCollection items = accessRequestList.GetItems(spquery);
			return items.Count > 0;
		}

		// Token: 0x0600B5D8 RID: 46552 RVA: 0x004910A4 File Offset: 0x0048F2A4
		public static bool DoesWebHavePendingInvitations(SPList accessRequestList, SPWeb web)
		{
			SPQuery spquery = SPAccessRequestsUtility.GetSPQuery(string.Format(CultureInfo.InvariantCulture, SPAccessRequestsUtility.Strings.camlWhereForInvitationsOfSPWebWithoutRequestFor, new object[] { web.ID }));
			SPListItemCollection items = accessRequestList.GetItems(spquery);
			return items.Count > 0;
		}

		// Token: 0x0600B5D9 RID: 46553 RVA: 0x004910F0 File Offset: 0x0048F2F0
		private static SPQuery GetSPQuery(string queryText)
		{
			return new SPQuery
			{
				RowLimit = 1U,
				ViewFields = "<FieldRef Name=\"ID\"/>",
				Query = queryText
			};
		}

		// Token: 0x0600B5DA RID: 46554 RVA: 0x00491120 File Offset: 0x0048F320
		public static bool TryGetExistingAccessRequest(SPWeb accReqListWebAsSystem, SPWeb reqWeb, SPList reqList, SPListItem reqItem, int reqByUserId, int reqForUserId, string inviteForEmail, bool isInvitation, out SPListItem retItem)
		{
			if (accReqListWebAsSystem == null)
			{
				throw new ArgumentNullException("accReqListWebAsSystem");
			}
			retItem = null;
			bool flag = false;
			SPList splist;
			if (SPAccessRequestsUtility.TryGetAccessRequestList(accReqListWebAsSystem, out splist))
			{
				flag = SPAccessRequestsUtility.TryGetExistingAccessRequest(splist, reqWeb, reqList, reqItem, reqByUserId, reqForUserId, inviteForEmail, isInvitation, out retItem);
			}
			return flag;
		}

		// Token: 0x0600B5DB RID: 46555 RVA: 0x00491160 File Offset: 0x0048F360
		public static bool TryGetPendingInvitation(SPWeb accessRequestListWeb, Guid reqId, out SPListItem retItem)
		{
			retItem = null;
			bool flag = false;
			SPList splist = null;
			if (SPAccessRequestsUtility.TryGetAccessRequestList(accessRequestListWeb, out splist))
			{
				string internalName = splist.Fields[SPAccessRequestsUtility.FieldIds.RequestId].InternalName;
				SPQuery spquery = new SPQuery();
				spquery.RowLimit = 1U;
				spquery.Query = string.Format(CultureInfo.InvariantCulture, SPAccessRequestsUtility.Strings.camlWhereClause1, new object[] { internalName, "Guid", reqId });
				SPListItemCollection splistItemCollection = null;
				try
				{
					splistItemCollection = splist.GetItems(spquery);
				}
				catch (SPException ex)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "Exception while querying access request list {0}. Query used was {1}", new object[] { ex.Message, spquery.Query });
					ULS.SendTraceTag(2101251U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
				}
				if (splistItemCollection != null && splistItemCollection.Count > 0)
				{
					retItem = splistItemCollection[0];
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600B5DC RID: 46556 RVA: 0x0049125C File Offset: 0x0048F45C
		public static bool TryGetSiteSPUserFromId(SPWeb webAsSystem, int userId, out SPUser user)
		{
			user = null;
			try
			{
				user = webAsSystem.SiteUsers.GetByID(userId);
			}
			catch (SPException)
			{
			}
			return user != null;
		}

		// Token: 0x0600B5DD RID: 46557 RVA: 0x00491298 File Offset: 0x0048F498
		public static bool TryParseValueAsInt(object value, out int valueAsInt)
		{
			if (value is int)
			{
				valueAsInt = (int)value;
				return true;
			}
			string text = ((value == null) ? null : value.ToString());
			return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out valueAsInt);
		}

		// Token: 0x0600B5DE RID: 46558 RVA: 0x004912D4 File Offset: 0x0048F4D4
		public static string GetCAMLWhereClause(int slotCount, string orderByFldName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SPAccessRequestsUtility.WrapInWhereClause(SPAccessRequestsUtility.GetCAMLNestedClause(slotCount, "And")));
			if (!string.IsNullOrWhiteSpace(orderByFldName))
			{
				stringBuilder.Append(SPAccessRequestsUtility.GetOrderByClause(orderByFldName));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600B5DF RID: 46559 RVA: 0x00491319 File Offset: 0x0048F519
		private static string WrapInWhereClause(string innerClause)
		{
			return "<Where>" + innerClause + "</Where>";
		}

		// Token: 0x0600B5E0 RID: 46560 RVA: 0x0049132C File Offset: 0x0048F52C
		private static string GetOrderByClause(string orderByFldName)
		{
			string text = string.Empty;
			if (!string.IsNullOrWhiteSpace(orderByFldName))
			{
				text = string.Format(CultureInfo.InvariantCulture, "<OrderBy><FieldRef Name='{0}' Ascending='FALSE' /></OrderBy>", new object[] { orderByFldName });
			}
			return text;
		}

		// Token: 0x0600B5E1 RID: 46561 RVA: 0x00491364 File Offset: 0x0048F564
		private static string GetCAMLNestedClause(int slotCount, string clauseOperator)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = "";
			string text2 = "";
			int num = 0;
			for (int i = 0; i < slotCount - 1; i++)
			{
				text = SPAccessRequestsUtility.MergeStr(text, text2, ref num, clauseOperator);
			}
			stringBuilder.Append(text);
			return stringBuilder.ToString();
		}

		// Token: 0x0600B5E2 RID: 46562 RVA: 0x004913B0 File Offset: 0x0048F5B0
		private static string MergeStr(string left, string right, ref int level, string clauseOperator)
		{
			string text = "<" + clauseOperator + ">";
			string text2 = "</" + clauseOperator + ">";
			if (string.IsNullOrEmpty(left))
			{
				left = SPAccessRequestsUtility.GetEqStr(ref level);
			}
			if (string.IsNullOrEmpty(right))
			{
				right = SPAccessRequestsUtility.GetEqStr(ref level);
			}
			return text + left + right + text2;
		}

		// Token: 0x0600B5E3 RID: 46563 RVA: 0x00491408 File Offset: 0x0048F608
		private static string GetEqStr(ref int level)
		{
			return string.Concat(new object[]
			{
				"<Eq><FieldRef Name=\"{",
				level++,
				"}\" /><Value Type=\"{",
				level++,
				"}\">{",
				level++,
				"}</Value></Eq>"
			});
		}

		// Token: 0x0600B5E4 RID: 46564 RVA: 0x0049147C File Offset: 0x0048F67C
		private static string MergeStr(string left, string right, string clauseOperator)
		{
			int num = 0;
			return SPAccessRequestsUtility.MergeStr(left, right, ref num, clauseOperator);
		}

		// Token: 0x0600B5E5 RID: 46565 RVA: 0x00491495 File Offset: 0x0048F695
		private static ULSCat GetUlsCat()
		{
			return ULSCat.msoulscat_WSS_General;
		}

		// Token: 0x0600B5E6 RID: 46566 RVA: 0x0049149C File Offset: 0x0048F69C
		internal static string GetConversationFromItem(SPListItem accessRequest)
		{
			string text = null;
			if (accessRequest[SPAccessRequestsUtility.FieldIds.Conversation] != null)
			{
				text = accessRequest[SPAccessRequestsUtility.FieldIds.Conversation].ToString();
			}
			return text;
		}

		// Token: 0x0600B5E7 RID: 46567 RVA: 0x004914CA File Offset: 0x0048F6CA
		internal static void ExtendInvitation(SPListItem retItem)
		{
			if ((int)retItem[SPAccessRequestsUtility.FieldIds.Status] != 0)
			{
				retItem[SPAccessRequestsUtility.FieldIds.Status] = 0;
			}
			retItem[SPAccessRequestsUtility.FieldIds.Expires] = SPAccessRequestsUtility.GetExpiryDateForInvitations();
		}

		// Token: 0x0600B5E8 RID: 46568 RVA: 0x00491504 File Offset: 0x0048F704
		internal static AnonymousLinkType GetAnonymousLinkType(SPListItem invitation)
		{
			return SPAccessRequestsUtility.GetAnonymousLinkTypeCore((string)invitation[SPAccessRequestsUtility.FieldIds.AnonymousLinkType]);
		}

		// Token: 0x0600B5E9 RID: 46569 RVA: 0x0049151C File Offset: 0x0048F71C
		internal static AnonymousLinkType GetAnonymousLinkTypeCore(string anonymousType)
		{
			AnonymousLinkType anonymousLinkType = AnonymousLinkType.None;
			if (!Enum.TryParse<AnonymousLinkType>(anonymousType, out anonymousLinkType))
			{
				anonymousLinkType = AnonymousLinkType.None;
			}
			return anonymousLinkType;
		}

		// Token: 0x0600B5EA RID: 46570 RVA: 0x00491538 File Offset: 0x0048F738
		internal static bool TryGetAnonymousLinkType(SPCachedItemEventProperties properties, out AnonymousLinkType anonymousLinkType)
		{
			anonymousLinkType = AnonymousLinkType.None;
			if (properties.ListItem[SPAccessRequestsUtility.FieldIds.AnonymousLinkType] == null)
			{
				return false;
			}
			if (!Enum.TryParse<AnonymousLinkType>((string)properties.ListItem[SPAccessRequestsUtility.FieldIds.AnonymousLinkType], out anonymousLinkType))
			{
				anonymousLinkType = AnonymousLinkType.None;
				return false;
			}
			return true;
		}

		// Token: 0x0600B5EB RID: 46571 RVA: 0x00491574 File Offset: 0x0048F774
		internal static DateTime GetExpiryDateForInvitations()
		{
			int num = SPAccessRequestsUtility.DAYS_BEFORE_EXPIRE;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenExtendedInvitationPeriod))
			{
				num = 90;
				ULS.SendTraceTag(17597389U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Invitation expiration period: '{0}' days", new object[] { num });
			}
			return DateTime.UtcNow + TimeSpan.FromDays((double)num);
		}

		// Token: 0x0600B5EC RID: 46572 RVA: 0x004915D0 File Offset: 0x0048F7D0
		internal static bool ShouldExtendInvitation(SPListItem retItem)
		{
			int num = (int)retItem[SPAccessRequestsUtility.FieldIds.Status];
			DateTime dateTime = (DateTime)retItem[SPAccessRequestsUtility.FieldIds.Expires];
			return SPAccessRequestsUtility.ShouldExtendInvitationCore(num, dateTime);
		}

		// Token: 0x0600B5ED RID: 46573 RVA: 0x00491606 File Offset: 0x0048F806
		internal static bool ShouldExtendInvitationCore(int status, DateTime expiryTime)
		{
			return SPAccessRequestsUtility.IsInvitationExpiredCore(expiryTime, status) || status == 0;
		}

		// Token: 0x0600B5EE RID: 46574 RVA: 0x00491617 File Offset: 0x0048F817
		internal static string GetSharingLinkFromInvitation(SPCachedItemEventProperties properties, SPSecurableObject objectRequested, out AnonymousLinkType anonymousLinkType, out SharingLinkInfo sharingLinkInfo)
		{
			sharingLinkInfo = null;
			if (SPAccessRequestsUtility.TryGetAnonymousLinkType(properties, out anonymousLinkType))
			{
				return SPAccessRequestsUtility.GetSharingLinkFromAnonType(objectRequested, anonymousLinkType, out sharingLinkInfo);
			}
			return SPAccessRequestsUtility.GetSharingLinkFromInvitation(properties.ListItem, objectRequested, out anonymousLinkType, out sharingLinkInfo);
		}

		// Token: 0x0600B5EF RID: 46575 RVA: 0x0049163D File Offset: 0x0048F83D
		internal static void EnsureUserHasPermsForAccReqList(SPWeb web)
		{
			if (!SPAccessRequestsUtility.DoesUserHavePermsForAccReqList(web))
			{
				SPUtility.HandleAccessDenied(new UnauthorizedAccessException());
			}
		}

		// Token: 0x0600B5F0 RID: 46576 RVA: 0x00491654 File Offset: 0x0048F854
		public static void DeleteAccessRequestsList(SPWeb web)
		{
			SPList splist;
			if (SPAccessRequestsUtility.TryGetAccessRequestList(web, out splist, true) && web.ID == splist.ParentWeb.ID)
			{
				splist.Delete();
				SPAccessRequestsUtility.CleanAccReqIdsInPropertyBag(web);
				web.Update();
			}
		}

		// Token: 0x0600B5F1 RID: 46577 RVA: 0x00491698 File Offset: 0x0048F898
		internal static bool DoesUserHavePermsForAccReqList(SPWeb web)
		{
			if (web == null)
			{
				ULS.SendTraceTag(20484892U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequestsUtility::DoesUserHavePermsForAccReqList: Web is null.");
				return false;
			}
			if (web.AssociatedOwnerGroup != null && web.AssociatedOwnerGroup.ContainsCurrentUser)
			{
				return true;
			}
			if (web.CurrentUser != null && web.CurrentUser.IsSiteAdmin)
			{
				return true;
			}
			ULS.SendTraceTag(20484891U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequestsUtility::DoesUserHavePermsForAccReqList: CurrentUser doesn't belong to the owners group and is not a site admin. Associated owner group set = {0}. Current User set = {1}", new object[]
			{
				web.AssociatedOwnerGroup != null,
				web.CurrentUser != null
			});
			return false;
		}

		// Token: 0x0600B5F2 RID: 46578 RVA: 0x00491738 File Offset: 0x0048F938
		internal static bool CanUserShareWeb(SPWeb web)
		{
			if (web != null && SPUtilityInternal.IsUserAuthenticated)
			{
				if (web.CurrentUser == null)
				{
					if (web.Site.ReadOnly)
					{
						ULS.SendTraceTag(5616659U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequestsUtility::CanUserShareWeb: CurrentUser is null because the site is readonly.");
					}
					else
					{
						ULS.SendTraceTag(5616660U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPAccessRequestsUtility::CanUserShareWeb: CurrentUser is null - they cannot share the web.");
					}
					return false;
				}
				if (web.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
				{
					ULS.SendTraceTag(3237019U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPAccessRequestsUtility::CanUserShareWeb: User with Id {0} can share web {1} since he has manage permissions.", new object[]
					{
						web.CurrentUser.ID,
						web.ID
					});
					return true;
				}
				if (web.Site.WebApplication.RequestAccessEnabled && web.RequestAccessEnabled && web.DoesUserHavePermissions(SPBasePermissions.ViewPages))
				{
					ULS.SendTraceTag(3237021U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPAccessRequestsUtility::CanUserShareWeb: User with Id {0} can share web on behalf {1} since he has atleast ViewPages permissions access requests are turned on.", new object[]
					{
						web.CurrentUser.ID,
						web.ID
					});
					return true;
				}
				if (web.MembersCanShare && web.AssociatedMemberGroup != null && web.AssociatedMemberGroup.ContainsCurrentUser)
				{
					ULS.SendTraceTag(3237020U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPAccessRequestsUtility::CanUserShareWeb: User with Id {0} can share web on behalf {1} since he is a member and web.MembersCanShare is TRUE.", new object[]
					{
						web.CurrentUser.ID,
						web.ID
					});
					return true;
				}
			}
			ULS.SendTraceTag(3237022U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPAccessRequestsUtility::CanUserShareWeb: User NOT ALLOWED to share web or make access requests on behalf.");
			return false;
		}

		// Token: 0x0600B5F3 RID: 46579 RVA: 0x004918D4 File Offset: 0x0048FAD4
		internal static bool CanUserForwardWeb(SPWeb web)
		{
			if (web != null && SPUtilityInternal.IsUserAuthenticated)
			{
				if (web.CurrentUser == null)
				{
					if (web.Site.ReadOnly)
					{
						ULS.SendTraceTag(7639573U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequestsUtility::CanUserForwardWeb: CurrentUser is null because the site is readonly.");
					}
					else
					{
						ULS.SendTraceTag(7639574U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPAccessRequestsUtility::CanUserForwardWeb: CurrentUser is null - they cannot share the web.");
					}
					return false;
				}
				if (web.DoesUserHavePermissions(SPBasePermissions.ViewPages | SPBasePermissions.BrowseUserInfo))
				{
					ULS.SendTraceTag(7639575U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPAccessRequestsUtility::CanUserForwardWeb: User with Id {0} can forward web {1} since he has at least ViewPages permissions and he can share email link without ACLs change.", new object[]
					{
						web.CurrentUser.ID,
						web.ID
					});
					return true;
				}
			}
			ULS.SendTraceTag(7639576U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPAccessRequestsUtility::CanUserForwardWeb: User NOT ALLOWED to forward web.");
			return false;
		}

		// Token: 0x0600B5F4 RID: 46580 RVA: 0x004919A4 File Offset: 0x0048FBA4
		internal static bool IsUserRequestPending(SPWeb web)
		{
			try
			{
				SPAccessRequestList spaccessRequestList = new SPAccessRequestList(web.FirstUniqueAncestorWeb, false);
				return spaccessRequestList.CheckIfAnyRequestsArePending();
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1713162U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, ex.Message);
			}
			return false;
		}

		// Token: 0x0600B5F5 RID: 46581 RVA: 0x004919F4 File Offset: 0x0048FBF4
		internal static WebAccessRequestsPromptStatus GetWebAccessRequestsPromptStatus(SPWeb firstUniqueAncestorWeb)
		{
			bool flag = firstUniqueAncestorWeb.Site.WebApplication.RequestAccessEnabled && firstUniqueAncestorWeb.RequestAccessEnabled;
			return new WebAccessRequestsPromptStatus
			{
				ShouldPromptUserForPendingAccessRequests = ((flag || firstUniqueAncestorWeb.Site.ShareByEmailEnabled) && SPAccessRequestsUtility.DoesUserHavePermsForAccReqList(firstUniqueAncestorWeb) && SPAccessRequestsUtility.IsUserRequestPending(firstUniqueAncestorWeb))
			};
		}

		// Token: 0x0600B5F6 RID: 46582 RVA: 0x00491A4C File Offset: 0x0048FC4C
		internal static string GetRelativeCreatedTime(SPWeb webAsSystem, SPListItemVersion spiv)
		{
			DateTime dateTime = DateTime.SpecifyKind(spiv.Created, DateTimeKind.Utc);
			return SPRelativeDateTime.GetRelativeDateString(webAsSystem, DateTime.UtcNow, dateTime);
		}

		// Token: 0x0600B5F7 RID: 46583 RVA: 0x00491A74 File Offset: 0x0048FC74
		internal static string FindAppropriateDisplayNameForMessage(SPListItemVersion vItem, SPListItem reqItem, string defaultPersonName)
		{
			string text = defaultPersonName;
			if (vItem.CreatedBy != null && 1073741823 == vItem.CreatedBy.LookupId)
			{
				SPFieldUser spfieldUser = (SPFieldUser)reqItem.Fields[SPAccessRequestsUtility.FieldIds.ReqByUser];
				SPFieldUserValue spfieldUserValue = spfieldUser.GetFieldValue(reqItem[SPAccessRequestsUtility.FieldIds.ReqByUser].ToString()) as SPFieldUserValue;
				if (spfieldUserValue != null)
				{
					text = spfieldUserValue.LookupValue;
				}
			}
			return text;
		}

		// Token: 0x0600B5F8 RID: 46584 RVA: 0x00491ADC File Offset: 0x0048FCDC
		internal static string GetUrlToPendingRequestsPage(SPWeb web, SPAccessRequestsUtility.RequestsPageType rqpType)
		{
			string text = null;
			if (rqpType == SPAccessRequestsUtility.RequestsPageType.PersonalViewOfPermissions)
			{
				text = SPUtility.GetWebLayoutsFolder(web) + "mypermissions.aspx";
			}
			else if (web.AllProperties.ContainsKey(SPAccessRequestsUtility._VTI_ACCREQ_PENDREQVWID))
			{
				string text2 = (string)web.AllProperties[SPAccessRequestsUtility._VTI_ACCREQ_PENDREQVWID];
				text = SPUtility.GetFullUrl(web.Site, text2);
				if (!SPKillSwitch.IsActivated(SPAccessRequestsUtility.AccessRequestUrlBypassMobileRedirect, "08/29/2017", "AccessRequestUrlBypassMobileRedirect"))
				{
					text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "mbypass", 1);
				}
			}
			if (text == null)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccReqUrlsNotFound", new object[0]));
			}
			return text;
		}

		// Token: 0x0600B5F9 RID: 46585 RVA: 0x00491B7C File Offset: 0x0048FD7C
		internal static SPObjectType DetermineSPObjectTypeRequested(SPListItem request)
		{
			SPObjectType spobjectType = SPObjectType.Web;
			Guid guid;
			if (Guid.TryParse(request[SPAccessRequestsUtility.FieldIds.ListId] as string, out guid) && guid != Guid.Empty)
			{
				spobjectType = SPObjectType.List;
			}
			if (Guid.TryParse(request[SPAccessRequestsUtility.FieldIds.ListItemId] as string, out guid) && guid != Guid.Empty)
			{
				spobjectType = SPObjectType.Item;
			}
			return spobjectType;
		}

		// Token: 0x0600B5FA RID: 46586 RVA: 0x00491BDC File Offset: 0x0048FDDC
		internal static SPObjectType DetermineSPObjectTypeRequested(HttpRequest request, out Guid listId, out int listItemId)
		{
			listId = Guid.Empty;
			listItemId = -1;
			SPObjectType spobjectType = SPObjectType.Web;
			if (SPRequestParameterUtility.QueryStringEquals(request, "type", "list", StringComparison.OrdinalIgnoreCase))
			{
				Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(request, "name");
				if (guid != null)
				{
					listId = guid.Value;
					spobjectType = SPObjectType.List;
				}
			}
			else if (SPRequestParameterUtility.QueryStringEquals(request, "type", "item", StringComparison.OrdinalIgnoreCase))
			{
				Guid? guid2 = SPRequestParameterUtility.TryGetValue<Guid?>(request, "name");
				if (guid2 != null)
				{
					listId = guid2.Value;
					int? num = SPRequestParameterUtility.TryGetValue<int?>(request, "listItemId");
					if (num != null)
					{
						listItemId = num.Value;
						spobjectType = SPObjectType.Item;
					}
				}
			}
			return spobjectType;
		}

		// Token: 0x0600B5FB RID: 46587 RVA: 0x00491D84 File Offset: 0x0048FF84
		internal static bool IsRequestForListOrItem(HttpRequest request, string webUrl, out SPObjectType objectType, out Guid listId, out int listItemId)
		{
			Guid requestedListId = Guid.Empty;
			int itemId = -1;
			bool isRequestForListOrItem = false;
			SPObjectType requestedObjectType = SPObjectType.Web;
			string objectUrl = SPRequestParameterUtility.TryGetValue<string>(request, "objectUrl");
			if (!string.IsNullOrWhiteSpace(objectUrl))
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					try
					{
						using (SPSite spsite = new SPSite(webUrl))
						{
							using (SPWeb spweb = spsite.OpenWeb())
							{
								SPListItem splistItem = spweb.TryGetListItemByUrl(objectUrl);
								if (splistItem != null)
								{
									requestedObjectType = SPObjectType.Item;
									requestedListId = splistItem.ParentList.ID;
									itemId = splistItem.ID;
									isRequestForListOrItem = true;
								}
								else
								{
									SPList splist = spweb.TryGetListByUrl(objectUrl);
									if (splist != null)
									{
										requestedObjectType = SPObjectType.List;
										requestedListId = splist.ID;
										isRequestForListOrItem = true;
									}
								}
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(17647772U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPAccessRequestsUtility.IsRequestForItem() - Failure when getting the object information. Exception: {0}.", new object[] { ex });
					}
				});
			}
			listId = requestedListId;
			listItemId = itemId;
			objectType = requestedObjectType;
			return isRequestForListOrItem;
		}

		// Token: 0x0600B5FC RID: 46588 RVA: 0x00491E18 File Offset: 0x00490018
		internal static void GetListAndItemRequested(Guid requestedListId, int listItemId, SPObjectType requestedType, SPWeb webAsSystem, out SPList requestedListAsSystem, out SPListItem requestedListItemAsSystem)
		{
			requestedListAsSystem = null;
			requestedListItemAsSystem = null;
			if (requestedListId != Guid.Empty)
			{
				if (requestedType != SPObjectType.List)
				{
					if (requestedType != SPObjectType.Item)
					{
						return;
					}
				}
				try
				{
					requestedListAsSystem = webAsSystem.Lists.GetById(requestedListId);
				}
				catch (SPException)
				{
				}
				catch (ArgumentException)
				{
				}
				if (requestedType == SPObjectType.Item && requestedListAsSystem != null)
				{
					try
					{
						requestedListItemAsSystem = requestedListAsSystem.GetItemById(listItemId);
					}
					catch (SPException)
					{
					}
					catch (ArgumentException)
					{
					}
				}
			}
		}

		// Token: 0x0600B5FD RID: 46589 RVA: 0x00491EAC File Offset: 0x004900AC
		internal static bool ShouldDisplayMembersCanShareAttractUI(SPWeb web)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MembersCanShareAttractUI) && !web.MembersCanShare;
		}

		// Token: 0x0600B5FE RID: 46590 RVA: 0x00491ED8 File Offset: 0x004900D8
		internal static bool ShouldInitAccessRequestsCtrl(ref SPObjectType requestedType, SPWeb webAsSystem, SPList requestedListAsSystem, SPListItem requestedListItemAsSystem)
		{
			bool flag = SPAccessRequestsUtility.IsRequestForWeb(requestedType, webAsSystem, requestedListAsSystem, requestedListItemAsSystem);
			bool flag2 = SPAccessRequestsUtility.IsRequestForList(requestedType, requestedListAsSystem, requestedListItemAsSystem);
			bool flag3 = SPAccessRequestsUtility.IsRequestForItem(requestedType, requestedListAsSystem, requestedListItemAsSystem);
			if (flag3)
			{
				requestedType = SPObjectType.Item;
			}
			else if (flag2)
			{
				requestedType = SPObjectType.List;
				if (requestedListAsSystem.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
				{
					return false;
				}
			}
			else if (flag)
			{
				requestedType = SPObjectType.Web;
				if (webAsSystem.WebTemplateId == 21)
				{
					return false;
				}
			}
			return webAsSystem.Site.WebApplication.RequestAccessEnabled && (flag || flag2 || flag3);
		}

		// Token: 0x0600B5FF RID: 46591 RVA: 0x00491F50 File Offset: 0x00490150
		internal static bool TryGetFileName(SPWeb web, SPListItem accReq, string objUrl, out string fileName)
		{
			fileName = string.Empty;
			SPObjectType spobjectType = SPAccessRequestsUtility.DetermineSPObjectTypeRequested(accReq);
			if (spobjectType == SPObjectType.Item)
			{
				SPListItem splistItem = web.TryGetListItemByUrl(objUrl);
				if (splistItem != null)
				{
					SPFile file = splistItem.File;
					if (file != null)
					{
						fileName = file.Name;
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600B600 RID: 46592 RVA: 0x00491F90 File Offset: 0x00490190
		private static bool IsRequestForItem(SPObjectType objectTypeRequested, SPList listRequested, SPListItem itemRequested)
		{
			return listRequested != null && itemRequested != null && objectTypeRequested == SPObjectType.Item && (itemRequested.ParentList.BaseType == SPBaseType.DocumentLibrary || itemRequested.ParentList.BaseType == SPBaseType.GenericList) && !itemRequested.Url.Equals(listRequested.ParentWeb.RootFolder.WelcomePage, StringComparison.OrdinalIgnoreCase) && listRequested.RequestAccessEnabled && listRequested.ParentWeb.FirstUniqueAncestorWeb.RequestAccessEnabled;
		}

		// Token: 0x0600B601 RID: 46593 RVA: 0x00492000 File Offset: 0x00490200
		private static bool IsRequestForList(SPObjectType objectTypeRequested, SPList listRequested, SPListItem itemRequested)
		{
			return listRequested != null && (objectTypeRequested == SPObjectType.List || (objectTypeRequested == SPObjectType.Item && itemRequested != null && !itemRequested.HasUniqueRoleAssignments)) && listRequested.HasUniqueRoleAssignments && listRequested.RequestAccessEnabled && listRequested.ParentWeb.FirstUniqueAncestorWeb.RequestAccessEnabled;
		}

		// Token: 0x0600B602 RID: 46594 RVA: 0x00492048 File Offset: 0x00490248
		private static bool IsRequestForWeb(SPObjectType objectTypeRequested, SPWeb webRequested, SPList listRequested, SPListItem itemRequested)
		{
			return webRequested != null && (objectTypeRequested == SPObjectType.Web || (objectTypeRequested == SPObjectType.List && listRequested != null && !listRequested.HasUniqueRoleAssignments) || (objectTypeRequested == SPObjectType.Item && itemRequested != null && !itemRequested.HasUniqueRoleAssignments && !itemRequested.ParentList.HasUniqueRoleAssignments)) && webRequested.FirstUniqueAncestorWeb.RequestAccessEnabled;
		}

		// Token: 0x0600B603 RID: 46595 RVA: 0x00492098 File Offset: 0x00490298
		internal static string GetRequestItemFieldString(SPListItem requestItem, Guid field)
		{
			string text = string.Empty;
			if (requestItem == null || Guid.Empty == field)
			{
				return text;
			}
			object value = requestItem.GetValue(field, false);
			if (value != null)
			{
				text = value.ToString();
			}
			return text;
		}

		// Token: 0x0600B604 RID: 46596 RVA: 0x004920D4 File Offset: 0x004902D4
		internal static bool TryGetRequestItemFieldBool(SPListItem requestItem, Guid fieldId, out bool resultValue)
		{
			bool flag = false;
			resultValue = false;
			if (requestItem == null || Guid.Empty == fieldId)
			{
				return flag;
			}
			object value = requestItem.GetValue(fieldId, false);
			if (value != null)
			{
				try
				{
					resultValue = (bool)value;
					flag = true;
				}
				catch
				{
				}
			}
			return flag;
		}

		// Token: 0x0600B605 RID: 46597 RVA: 0x00492124 File Offset: 0x00490324
		internal static string GetSharingLinkFromInvitation(SPListItem invitation, SPSecurableObject objectRequested, out AnonymousLinkType anonymousLinkType, out SharingLinkInfo sharingLinkInfo)
		{
			sharingLinkInfo = null;
			anonymousLinkType = SPAccessRequestsUtility.GetAnonymousLinkType(invitation);
			return SPAccessRequestsUtility.GetSharingLinkFromAnonType(objectRequested, anonymousLinkType, out sharingLinkInfo);
		}

		// Token: 0x0600B606 RID: 46598 RVA: 0x0049214C File Offset: 0x0049034C
		private static string GetSharingLinkFromAnonType(SPSecurableObject objectRequested, AnonymousLinkType anonymousLinkType, out SharingLinkInfo sharingLinkInfo)
		{
			string text = null;
			sharingLinkInfo = null;
			if (anonymousLinkType != AnonymousLinkType.None)
			{
				SPListItem splistItem = objectRequested as SPListItem;
				if (splistItem != null && splistItem.Web.Site.ShareByLinkEnabled)
				{
					bool flag = anonymousLinkType == AnonymousLinkType.Edit;
					text = SPSharingByLinkHelper.GetSharingLink(objectRequested, flag, null, SPShareByLinkHelper.SharingType.Default, out sharingLinkInfo);
				}
			}
			return text;
		}

		// Token: 0x04006A94 RID: 27284
		public const string PrincipalTypeGuestUser = "GUEST_USER";

		// Token: 0x04006A95 RID: 27285
		public const string GuestUserStatePending = "GUEST_USER_PENDING";

		// Token: 0x04006A96 RID: 27286
		internal const string PropagateAcl = "PropagateAcl";

		// Token: 0x04006A97 RID: 27287
		public const string _VTI_ACCREQ_LISTID = "_VTI_ACCESSREQUESTSLISTID";

		// Token: 0x04006A98 RID: 27288
		public const string AcceptInvitationPageName = "acceptinvite.aspx";

		// Token: 0x04006A99 RID: 27289
		public const string InvitationIdParameterName = "invitation";

		// Token: 0x04006A9A RID: 27290
		public const string ItemIdParameterName = "itemId";

		// Token: 0x04006A9B RID: 27291
		public const string ListIdParameterName = "listId";

		// Token: 0x04006A9C RID: 27292
		internal const string DocIdRedirPage = "DOCIDREDIR.ASPX";

		// Token: 0x04006A9D RID: 27293
		internal const string DocIdRedirItemIdName = "ID";

		// Token: 0x04006A9E RID: 27294
		internal const string DocIdRedirItemHintUrlName = "HintUrl";

		// Token: 0x04006A9F RID: 27295
		internal const string GuestAccessPage = "GUESTACCESS.ASPX";

		// Token: 0x04006AA0 RID: 27296
		internal const string HomePage = "SITEPAGES/HOME.ASPX";

		// Token: 0x04006AA1 RID: 27297
		internal const string ListIndexPropId = "docid_msft_hier_listidx";

		// Token: 0x04006AA2 RID: 27298
		internal const string MDSLoginAllowedUrlName = "MDSLoginAllowedUrl";

		// Token: 0x04006AA3 RID: 27299
		internal const string RootFolderName = "RootFolder";

		// Token: 0x04006AA4 RID: 27300
		internal const string StartPage = "START.ASPX";

		// Token: 0x04006AA5 RID: 27301
		internal const string AllItemPage = "FORMS/ALLITEMS.ASPX";

		// Token: 0x04006AA6 RID: 27302
		internal const string AllItemId = "id";

		// Token: 0x04006AA7 RID: 27303
		internal const string OneDrivePage = "ONEDRIVE.ASPX";

		// Token: 0x04006AA8 RID: 27304
		private const int InvitationExpirationPeriodDays = 90;

		// Token: 0x04006AA9 RID: 27305
		internal static string _VTI_ACCREQ_PENDREQVWID = "_VTI_PENDINGREQUESTSVIEWID";

		// Token: 0x04006AAA RID: 27306
		internal static string _VTI_ACCREQ_PENDINVVWID = "_VTI_PENDINGINVITATIONSVIEWID";

		// Token: 0x04006AAB RID: 27307
		internal static string _VTI_ACCREQ_OLDREQVWID = "_VTI_OLDREQUESTSVIEWID";

		// Token: 0x04006AAC RID: 27308
		private static readonly Guid AccessRequestUrlBypassMobileRedirect = new Guid("26BDCC3D-C0EE-4461-BCAB-C3D5337D05BF");

		// Token: 0x04006AAD RID: 27309
		internal static int _MAX_CONV = 50;

		// Token: 0x04006AAE RID: 27310
		internal static int DAYS_BEFORE_EXPIRE = 7;

		// Token: 0x04006AAF RID: 27311
		internal static string[] IntToStatus = new string[]
		{
			SPResource.GetString(CultureInfo.CurrentUICulture, "AccReqList_Pending", new object[0]),
			SPResource.GetString(CultureInfo.CurrentUICulture, "AccReqList_Approved", new object[0]),
			SPResource.GetString(CultureInfo.CurrentUICulture, "AccReqList_Accepted", new object[0]),
			SPResource.GetString(CultureInfo.CurrentUICulture, "AccReqList_Denied", new object[0]),
			SPResource.GetString(CultureInfo.CurrentUICulture, "AccReqList_Expired", new object[0]),
			SPResource.GetString(CultureInfo.CurrentUICulture, "AccReqList_Revoked", new object[0])
		};

		// Token: 0x020011BC RID: 4540
		public enum StatusToInt
		{
			// Token: 0x04006AB1 RID: 27313
			Pending,
			// Token: 0x04006AB2 RID: 27314
			Approve,
			// Token: 0x04006AB3 RID: 27315
			Accepted,
			// Token: 0x04006AB4 RID: 27316
			Denied,
			// Token: 0x04006AB5 RID: 27317
			Expired,
			// Token: 0x04006AB6 RID: 27318
			Revoked
		}

		// Token: 0x020011BD RID: 4541
		public static class FieldIds
		{
			// Token: 0x04006AB7 RID: 27319
			public static Guid ReqForUser = new Guid("1BEC4DEB-9524-496d-AF14-7547F0581CEF");

			// Token: 0x04006AB8 RID: 27320
			public static Guid ReqByUser = new Guid("1BEC4AEB-9524-496d-AF14-75400B581CEF");

			// Token: 0x04006AB9 RID: 27321
			public static Guid RequestedFor = new Guid("58944C7D-8942-441d-878A-82C7D7065E3E");

			// Token: 0x04006ABA RID: 27322
			public static Guid RequestedForDisplayName = new Guid("{00BB4B7D-8942-441d-878A-82C7D7065E3E}");

			// Token: 0x04006ABB RID: 27323
			public static Guid RequestedForUserId = new Guid("{00BA4B7D-8942-441d-878A-82C7D7065E3E}");

			// Token: 0x04006ABC RID: 27324
			public static Guid Status = new Guid("7CEA1B74-B154-44a9-BCF4-6653E9F93C21");

			// Token: 0x04006ABD RID: 27325
			public static Guid Conversation = new Guid("258C0204-AD04-4e20-99CF-3415F66415C5");

			// Token: 0x04006ABE RID: 27326
			public static Guid RequestedBy = new Guid("E542F930-4FA9-4ec7-AEA3-A5A81C902ECF");

			// Token: 0x04006ABF RID: 27327
			public static Guid RequestedByUserId = new Guid("E542DC30-4FA9-4ec7-AEA3-A5A81C902ECF");

			// Token: 0x04006AC0 RID: 27328
			public static Guid RequestedByDisplayName = new Guid("E54AF930-4FA9-4ec7-AEA3-A5A81C902ECF");

			// Token: 0x04006AC1 RID: 27329
			public static Guid InheritingRequestedWebId = new Guid("8F3ECCCD-CE41-4c7b-89B7-D9609844BC3D");

			// Token: 0x04006AC2 RID: 27330
			public static Guid RequestedWebID = new Guid("8E0C2659-8FAF-4668-B18E-995ABE0F5932");

			// Token: 0x04006AC3 RID: 27331
			public static Guid ListId = new Guid("AC5E39AB-4C14-41d5-AEE4-7CE22DF51979");

			// Token: 0x04006AC4 RID: 27332
			public static Guid ListItemId = new Guid("BB457D8E-D538-4e5e-836A-38CCC8B0D29E");

			// Token: 0x04006AC5 RID: 27333
			public static Guid PermissionType = new Guid("BD9AC514-C078-4d1b-8E12-E06F2791E114");

			// Token: 0x04006AC6 RID: 27334
			public static Guid PermissionLevelRequested = new Guid("4990B6B0-0D65-4dba-910B-A871AEF995EB");

			// Token: 0x04006AC7 RID: 27335
			public static Guid RequestedObjectUrl = new Guid("862D98DB-C09D-4007-B4D5-632D1DBFEA1C");

			// Token: 0x04006AC8 RID: 27336
			public static Guid RequestedObjectTitle = new Guid("CD724C16-3F90-4647-B144-A016D49D30E8");

			// Token: 0x04006AC9 RID: 27337
			public static Guid Expires = new Guid("74190A86-799C-446b-8DF4-7B728064AC6C");

			// Token: 0x04006ACA RID: 27338
			public static Guid SendWelcomeEmail = new Guid("885A4839-745F-4685-9843-25120B275367");

			// Token: 0x04006ACB RID: 27339
			public static Guid AnonymousLinkType = new Guid("EEB5334B-3E6D-4d55-907D-48C5D765BB94");

			// Token: 0x04006ACC RID: 27340
			public static Guid WelcomeEmailSubject = new Guid("F9011CCA-05DE-4315-81AB-CFC24FED6F96");

			// Token: 0x04006ACD RID: 27341
			public static Guid WelcomeEmailBody = new Guid("5E4354E3-BD18-4162-A697-41249088C92C");

			// Token: 0x04006ACE RID: 27342
			public static Guid ExtendedWelcomeEmailBody = new Guid("45BBE78B-3DC0-4D87-995E-96329FF7F0AE");

			// Token: 0x04006ACF RID: 27343
			public static Guid IsInvitation = new Guid("A604DD56-A00D-4955-88FD-27300E60C91E");

			// Token: 0x04006AD0 RID: 27344
			public static Guid ApprovedBy = new Guid("B5157518-8AF8-449c-AD81-34F49AB51069");

			// Token: 0x04006AD1 RID: 27345
			public static Guid RequestId = new Guid("2CD27B85-913E-42ff-BD3F-524D03436A90");

			// Token: 0x04006AD2 RID: 27346
			public static Guid CreatedId = new Guid("8C06BECA-0777-48F7-91C7-6DA68BC07B69");
		}

		// Token: 0x020011BE RID: 4542
		public static class Strings
		{
			// Token: 0x04006AD3 RID: 27347
			public static string pendingRequestsPageName = "AccessRequest.aspx";

			// Token: 0x04006AD4 RID: 27348
			public static string personalRequestsPageName = "MyAccessRequest.aspx";

			// Token: 0x04006AD5 RID: 27349
			public static string camlOrderByClause1 = "<OrderBy UseIndexForOrderBy='TRUE' Override='TRUE' /> ";

			// Token: 0x04006AD6 RID: 27350
			public static string camlWhereClause1 = "<Where><Eq><FieldRef Name=\"{0}\" /><Value Type=\"{1}\">{2}</Value></Eq></Where>";

			// Token: 0x04006AD7 RID: 27351
			public static string camlWhereClause2 = "<Where><And><Eq><FieldRef Name=\"{0}\" /><Value Type=\"{1}\">{2}</Value></Eq><Eq><FieldRef Name=\"{3}\" /><Value Type=\"{4}\">{5}</Value></Eq></And></Where>";

			// Token: 0x04006AD8 RID: 27352
			public static string camlWhereForInvitations = "<Where><And><And><Eq><FieldRef Name=\"{0}\" /><Value Type=\"{1}\">{2}</Value></Eq><Eq><FieldRef Name=\"{3}\" /><Value Type=\"{4}\">{5}</Value></Eq></And><Geq><FieldRef Name=\"Expires\"></FieldRef><Value Type=\"DateTime\"><Today /></Value></Geq></And></Where>";

			// Token: 0x04006AD9 RID: 27353
			public static string camlWhereForInvitationsOfSPWeb = "<Where><And><Eq><FieldRef Name='Status'/><Value Type='Integer'>0</Value></Eq><And><Eq><FieldRef Name='RequestedListItemId'/><Value Type='Lookup'>{0}</Value></Eq><And><Eq><FieldRef Name='RequestedListId'/><Value Type='Lookup'>{0}</Value></Eq><And><Eq><FieldRef Name='RequestedWebId'/><Value Type='Lookup'>{1}</Value></Eq><And><Eq><FieldRef Name='IsInvitation'/><Value Type='Boolean'>1</Value></Eq><And><Gt><FieldRef Name='Expires'/><Value Type='DateTime'><Today /></Value></Gt><Eq><FieldRef Name='RequestedFor'/><Value Type='Text'>{2}</Value></Eq></And></And></And></And></And></And></Where>";

			// Token: 0x04006ADA RID: 27354
			public static string camlWhereForInvitationsOfSPList = "<Where><And><Eq><FieldRef Name='Status'/><Value Type='Integer'>0</Value></Eq><And><Eq><FieldRef Name='RequestedListItemId'/><Value Type='Lookup'>{0}</Value></Eq><And><Eq><FieldRef Name='RequestedListId'/><Value Type='Lookup'>{1}</Value></Eq><And><Eq><FieldRef Name='IsInvitation'/><Value Type='Boolean'>1</Value></Eq><And><Gt><FieldRef Name='Expires'/><Value Type='DateTime'><Today /></Value></Gt><Eq><FieldRef Name='RequestedFor'/><Value Type='Text'>{2}</Value></Eq></And></And></And></And></And></Where>";

			// Token: 0x04006ADB RID: 27355
			public static string camlWhereForInvitationsOfSPListItem = "<Where><And><Eq><FieldRef Name='Status'/><Value Type='Integer'>0</Value></Eq><And><Eq><FieldRef Name='RequestedListItemId'/><Value Type='Lookup'>{0}</Value></Eq><And><Eq><FieldRef Name='IsInvitation'/><Value Type='Boolean'>1</Value></Eq><And><Gt><FieldRef Name='Expires'/><Value Type='DateTime'><Today /></Value></Gt><Eq><FieldRef Name='RequestedFor'/><Value Type='Text'>{1}</Value></Eq></And></And></And></And></Where>";

			// Token: 0x04006ADC RID: 27356
			public static string camlWhereForInvitationsOfSPListItemWithoutRequestFor = "<Where><And><And> <Eq><FieldRef Name='Status'/><Value Type='Integer'>0</Value></Eq><And><Eq><FieldRef Name='RequestedListItemId'/><Value Type='Lookup'>{0}</Value></Eq><Eq><FieldRef Name='IsInvitation'/><Value Type='Boolean'>1</Value></Eq></And></And><Geq><FieldRef Name='Expires'/><Value Type='DateTime'><Today /></Value></Geq></And></Where>";

			// Token: 0x04006ADD RID: 27357
			public static string camlWhereForInvitationsOfSPListWithoutRequestFor = "<Where><And><Eq><FieldRef Name='Status'/><Value Type='Integer'>0</Value></Eq><And><Eq><FieldRef Name='RequestedListItemId'/><Value Type='Lookup'>00000000-0000-0000-0000-000000000000</Value></Eq><And><Eq><FieldRef Name='RequestedListId'/><Value Type='Lookup'>{0}</Value></Eq><And><Eq><FieldRef Name='IsInvitation'/><Value Type='Boolean'>1</Value></Eq><Geq><FieldRef Name='Expires'/><Value Type='DateTime'><Today /></Value></Geq></And></And></And></And></Where>";

			// Token: 0x04006ADE RID: 27358
			public static string camlWhereForInvitationsOfSPWebWithoutRequestFor = "<Where><And><Eq><FieldRef Name='Status'/><Value Type='Integer'>0</Value></Eq><And><Eq><FieldRef Name='RequestedListItemId'/><Value Type='Lookup'>00000000-0000-0000-0000-000000000000</Value></Eq><And><Eq><FieldRef Name='RequestedListId'/><Value Type='Lookup'>00000000-0000-0000-0000-000000000000</Value></Eq><And><Eq><FieldRef Name='RequestedWebId'/><Value Type='Lookup'>{0}</Value></Eq><And><Eq><FieldRef Name='IsInvitation'/><Value Type='Boolean'>1</Value></Eq><Geq><FieldRef Name='Expires'/><Value Type='DateTime'><Today /></Value></Geq></And></And></And></And></And></Where>";

			// Token: 0x04006ADF RID: 27359
			public static string sharePointGroup = "SharePoint Group";

			// Token: 0x04006AE0 RID: 27360
			public static string roleDefinition = "Role Definition";
		}

		// Token: 0x020011BF RID: 4543
		// (Invoke) Token: 0x0600B60B RID: 46603
		private delegate void AddOrClauseToWhereClause(string newQueryComponent);

		// Token: 0x020011C0 RID: 4544
		// (Invoke) Token: 0x0600B60F RID: 46607
		private delegate string GetCompleteWhereQuery();

		// Token: 0x020011C1 RID: 4545
		// (Invoke) Token: 0x0600B613 RID: 46611
		private delegate void ProcessResults(SPListItemCollection spc);

		// Token: 0x020011C2 RID: 4546
		internal enum RequestsPageType
		{
			// Token: 0x04006AE2 RID: 27362
			PendingRequestsAndInvitations,
			// Token: 0x04006AE3 RID: 27363
			PersonalViewOfPermissions
		}

		// Token: 0x020011C3 RID: 4547
		internal enum StatusChangeActionSource
		{
			// Token: 0x04006AE5 RID: 27365
			General,
			// Token: 0x04006AE6 RID: 27366
			WebPage,
			// Token: 0x04006AE7 RID: 27367
			QuickAction
		}
	}
}
