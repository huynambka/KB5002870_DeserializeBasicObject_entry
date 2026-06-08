using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.QuickActionMessageCard;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200124E RID: 4686
	[ClientCallableType(ServerTypeId = "E7DAE9F6-8AA5-4B86-92C8-61941D774C44", Name = "AccessRequests")]
	public static class SPAccessRequests
	{
		// Token: 0x0600B9DB RID: 47579 RVA: 0x004B7240 File Offset: 0x004B5440
		[ClientCallableMethod(RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static MessageCard QuickActionChangeRequestStatus(this SPWeb web, SPAccessRequestRefreshStatus refreshStatus)
		{
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableAccessRequestMessageCard))
			{
				throw new SPExperimentalFeatureException();
			}
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (refreshStatus == null)
			{
				throw new ArgumentNullException("refreshStatus");
			}
			if (HttpContext.Current == null)
			{
				throw new InvalidOperationException("HttpContext does not exist");
			}
			SPAppRequestContext spappRequestContext = SPAppRequestContext.PeekCurrent();
			if (spappRequestContext == null)
			{
				throw new InvalidOperationException("Context does not exist");
			}
			if (!string.Equals(spappRequestContext.ClientId, "48af08dc-f6d2-435f-b2a7-069abd99c086", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(23963610U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Invalid App Id: {0}", new object[] { spappRequestContext.ClientId });
				throw new UnauthorizedAccessException(string.Format("Invalid App Id: {0} ", spappRequestContext.ClientId));
			}
			ULS.SendTraceTag(23963611U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Actionalbe message App Id: {0}", new object[] { spappRequestContext.ClientId });
			MessageCard messageCard = new MessageCard();
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPAccessRequest.QuickActionChangeRequestStatus", TaggingUtilities.ReserveTag(23963612U), TaggingUtilities.ReserveTag(23963613U), TaggingUtilities.ReserveTag(23963614U), SPComponentId.Sharing, SPFeatureId.Sharing_AccessRequest, SPOperationId.Sharing_AccessRequest_QuickActionChangeRequestStatus, SPLogType.Engagement, null))
			{
				try
				{
					try
					{
						byte[] array = SPAccessRequests.ConvertToBytes(refreshStatus.UniqueId);
						if (web.ValidateHash(refreshStatus.Signature, array, SPAccessRequestMessageCard.AccessRequestsMessageCardType))
						{
							using (SPSecurity.CreateSPAppPrincipalAdditionalPermissionsScope("allsites.fullcontrol"))
							{
								using (SPSite spsite = new SPSite(web.Site.ID))
								{
									using (SPWeb spweb = spsite.OpenWeb(web.ID))
									{
										SPList splist = null;
										Guid guid;
										if (!SPAccessRequestsUtility.TryGetAccessRequestList(spweb, out splist) || !Guid.TryParse(refreshStatus.UniqueId, out guid))
										{
											spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23963615U), "Failed to retrive access request", null);
											throw new InvalidOperationException("Failed to retrive access request");
										}
										SPListItem itemByUniqueId = splist.GetItemByUniqueId(guid);
										int status = refreshStatus.Status;
										Dictionary<string, object> dictionary = new Dictionary<string, object> { { "newStatus", status } };
										if ((int)itemByUniqueId[SPAccessRequestsUtility.FieldIds.Status] == 0)
										{
											int id = itemByUniqueId.ID;
											string roleDefinition = SPAccessRequestsUtility.Strings.roleDefinition;
											if (id < 0 || status < 0 || status > 5 || (status != 3 && roleDefinition != SPAccessRequestsUtility.Strings.roleDefinition && roleDefinition != SPAccessRequestsUtility.Strings.sharePointGroup))
											{
												throw new ArgumentException("Please check the arguments that you passed in");
											}
											SPAccessRequestsUtility.EnsureUserHasPermsForAccReqList(spweb);
											if (!SPAccessRequests.ChangeRequestStatus(id, status, string.Empty, roleDefinition, 1073741827, spweb, true, SPAccessRequestsUtility.StatusChangeActionSource.QuickAction))
											{
												spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24171520U), "ChangeRequestStatus Operation failed in QuickActionChangeRequestStatus", null);
												throw new InvalidOperationException("Failed to update access request");
											}
										}
										if (RESTfulOperationContext.Current != null)
										{
											RESTfulOperationContext.Current.CardUpdateInBody = "true";
										}
										SPListItem itemByUniqueId2 = splist.GetItemByUniqueId(guid, null, true);
										string text = ((itemByUniqueId2[SPAccessRequestsUtility.FieldIds.RequestedObjectTitle] != null) ? itemByUniqueId2[SPAccessRequestsUtility.FieldIds.RequestedObjectTitle].ToString() : string.Empty);
										string urlFromFieldUrlValueString = SPAccessRequestsUtility.GetUrlFromFieldUrlValueString(itemByUniqueId2[SPAccessRequestsUtility.FieldIds.RequestedObjectUrl] as string);
										string text2 = ((itemByUniqueId2[SPAccessRequestsUtility.FieldIds.RequestedByDisplayName] != null) ? itemByUniqueId2[SPAccessRequestsUtility.FieldIds.RequestedByDisplayName].ToString() : string.Empty);
										CultureInfo accessRequestEmailCulture = SPSharingEmailHelper.GetAccessRequestEmailCulture(web);
										string text3 = string.Format(accessRequestEmailCulture, DateTime.Parse((string)itemByUniqueId2["Last_x0020_Modified"], accessRequestEmailCulture, DateTimeStyles.AdjustToUniversal).ToShortDateString(), new object[0]);
										string text4 = null;
										if (itemByUniqueId2.Versions != null && itemByUniqueId2.Versions.Count > 0)
										{
											SPListItemVersion splistItemVersion = itemByUniqueId2.Versions[0];
											text4 = string.Format(accessRequestEmailCulture, splistItemVersion.Created.ToShortDateString(), new object[0]);
										}
										string text5 = SPResource.GetString(accessRequestEmailCulture, "AccessReqControlAdminName", new object[0]);
										SPFieldUser spfieldUser = (SPFieldUser)itemByUniqueId2.Fields[SPAccessRequestsUtility.FieldIds.ApprovedBy];
										SPFieldUserValue spfieldUserValue = ((itemByUniqueId2[SPAccessRequestsUtility.FieldIds.ApprovedBy] != null) ? (spfieldUser.GetFieldValue(itemByUniqueId2[SPAccessRequestsUtility.FieldIds.ApprovedBy].ToString()) as SPFieldUserValue) : null);
										if (spfieldUserValue != null)
										{
											text5 = spfieldUserValue.LookupValue;
										}
										bool flag = (int)itemByUniqueId2[SPAccessRequestsUtility.FieldIds.Status] == 1;
										string text6 = (flag ? spfieldUserValue.Email : string.Empty);
										string text7 = ((itemByUniqueId2[SPAccessRequestsUtility.FieldIds.Conversation] != null) ? itemByUniqueId2[SPAccessRequestsUtility.FieldIds.Conversation].ToString() : string.Empty);
										int num = ((itemByUniqueId2[SPAccessRequestsUtility.FieldIds.RequestedByUserId] != null) ? ((int)itemByUniqueId2[SPAccessRequestsUtility.FieldIds.RequestedByUserId]) : (-1));
										SPUser spuser = ((num > 0) ? web.SiteUsers.GetByID(num) : null);
										string text8 = ((spuser != null) ? spuser.Email : string.Empty);
										string text9;
										if (SPAccessRequestsUtility.TryGetFileName(web, itemByUniqueId2, urlFromFieldUrlValueString, out text9))
										{
											text = text9;
										}
										messageCard = SPAccessRequestMessageCard.GetRefreshCard(text, urlFromFieldUrlValueString, text2, text8, text4, text3, text5, text6, text7, flag, web, refreshStatus.HasProfilePicture);
										spreliabilityMonitor.Success(dictionary);
									}
								}
								goto IL_0538;
							}
							goto IL_0516;
							IL_0538:
							goto IL_0560;
						}
						IL_0516:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23963616U), "Invalid signature", null);
						throw new InvalidOperationException("Invalid signature");
					}
					catch (UnauthorizedAccessException ex)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23963617U), ex, null);
						throw;
					}
					catch (Exception ex2)
					{
						spreliabilityMonitor.UnexpectedFailure(ex2, null);
						throw;
					}
					IL_0560:;
				}
				finally
				{
					if (messageCard.Sections == null && RESTfulOperationContext.Current != null)
					{
						RESTfulOperationContext.Current.CardActionStatus = SPResource.GetString(CultureInfo.CurrentUICulture, "AccReqMC_Error_Message", new object[0]);
					}
				}
			}
			return messageCard;
		}

		// Token: 0x0600B9DC RID: 47580 RVA: 0x004B789C File Offset: 0x004B5A9C
		[ClientCallable]
		public static void ChangeRequestStatus(int itemId, int newStatus, string convStr, string permType, int permissionLevel)
		{
			if (SPContext.Current == null || SPContext.Current.Web == null || itemId < 0 || newStatus < 0 || newStatus > 5 || (newStatus != 3 && ((permType != SPAccessRequestsUtility.Strings.roleDefinition && permType != SPAccessRequestsUtility.Strings.sharePointGroup) || permissionLevel < 0)))
			{
				throw new ArgumentException("Please check the arguments that you passed in");
			}
			SPAccessRequestsUtility.EnsureUserHasPermsForAccReqList(SPContext.Current.Web);
			Dictionary<string, object> dictionary = new Dictionary<string, object> { { "newStatus", newStatus } };
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPAccessRequests.ChangeRequestStatus", TaggingUtilities.ReserveTag(20484893U), TaggingUtilities.ReserveTag(20484894U), TaggingUtilities.ReserveTag(20484895U), SPLogType.Engagement, dictionary))
			{
				try
				{
					if (!SPAccessRequests.ChangeRequestStatus(itemId, newStatus, convStr, permType, permissionLevel, SPContext.Current.Web, true, SPAccessRequestsUtility.StatusChangeActionSource.WebPage))
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20526686U), "Operation failed", null);
						throw new InvalidOperationException();
					}
					spreliabilityMonitor.Success(dictionary);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, dictionary);
					throw;
				}
			}
		}

		// Token: 0x0600B9DD RID: 47581 RVA: 0x004B79C0 File Offset: 0x004B5BC0
		[ClientCallable]
		public static void ChangeRequestStatusBulk(List<int> requestIds, int newStatus)
		{
			if (SPContext.Current == null || SPContext.Current.Web == null || requestIds == null || requestIds.Count == 0 || newStatus < 0 || newStatus > 5)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestsArgumentsExceptionMessage", new object[0]));
			}
			SPAccessRequestsUtility.EnsureUserHasPermsForAccReqList(SPContext.Current.Web);
			foreach (int num in requestIds)
			{
				if (num < 0)
				{
					throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestsIvalidItemIdExceptionMessage", new object[0]));
				}
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{ "newStatus", newStatus },
				{ "count", requestIds.Count }
			};
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPAccessRequests.ChangeRequestStatusBulk", TaggingUtilities.ReserveTag(20484896U), TaggingUtilities.ReserveTag(20484897U), TaggingUtilities.ReserveTag(20484898U), SPLogType.Engagement, dictionary))
			{
				try
				{
					bool flag = false;
					SPList splist = null;
					if (SPAccessRequestsUtility.TryGetAccessRequestList(SPContext.Current.Web, out splist))
					{
						SPListItemCollection itemsByManyIds = splist.GetItemsByManyIds(requestIds, (uint)requestIds.Count, true, "");
						itemsByManyIds.BeginLoadData();
						try
						{
							SPUserCollection usersForRequests = SPAccessRequests.GetUsersForRequests(splist, itemsByManyIds);
							SPGroupCollection spgroupCollection = null;
							IEnumerable<SPRoleDefinition> enumerable = null;
							if (newStatus != 3)
							{
								spgroupCollection = SPAccessRequests.GetGroupCollectionForRequests(splist, itemsByManyIds);
								int num2 = -1;
								enumerable = SPSharingPermissionsHelper.GetAssociatedRoleDefinitions(splist.ParentWeb, false, out num2);
							}
							foreach (object obj in itemsByManyIds)
							{
								SPListItem splistItem = (SPListItem)obj;
								int num3 = -1;
								if ((newStatus != 1 && newStatus != 2) || SPAccessRequestsUtility.TryParseValueAsInt(splistItem[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested], out num3))
								{
									SPAccessRequests.UpdateItem(newStatus, null, string.Empty, (string)splistItem[SPAccessRequestsUtility.FieldIds.PermissionType], num3, false, null, splist, splistItem, usersForRequests, spgroupCollection, enumerable, true, false, null, false);
									flag = true;
								}
							}
						}
						finally
						{
							itemsByManyIds.EndLoadData();
						}
					}
					if (!flag)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20484899U), "Operation failed", dictionary);
						throw new InvalidOperationException();
					}
					spreliabilityMonitor.Success(dictionary);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, dictionary);
					throw;
				}
			}
		}

		// Token: 0x0600B9DE RID: 47582 RVA: 0x004B7C84 File Offset: 0x004B5E84
		public static void AcceptInvitation(SPListItem invitation, SPUser guestUser, bool blockGrantPermission)
		{
			SPAccessRequestsUtility.EnsureUserHasPermsForAccReqList(invitation.Web);
			int num = -1;
			if (SPAccessRequestsUtility.TryParseValueAsInt(invitation[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested], out num))
			{
				ULS.SendTraceTag(20500829U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests: AcceptInvitation with disable propagate acl.");
				SPAccessRequests.ChangeRequestStatus(invitation.ID, 2, guestUser, string.Empty, (string)invitation[SPAccessRequestsUtility.FieldIds.PermissionType], num, false, null, invitation.Web, true, !blockGrantPermission, null, SPAccessRequestsUtility.StatusChangeActionSource.General, false);
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0600B9DF RID: 47583 RVA: 0x004B7D04 File Offset: 0x004B5F04
		public static void AcceptInvitation(SPListItem invitation, SPUser guestUser)
		{
			SPAccessRequestsUtility.EnsureUserHasPermsForAccReqList(invitation.Web);
			int num = -1;
			bool flag = false;
			if (SPAccessRequestsUtility.TryParseValueAsInt(invitation[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested], out num))
			{
				try
				{
					flag = invitation["PropagateAcl"] != null && (bool)invitation["PropagateAcl"];
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(18666835U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests: AcceptInvitation current item does not have field propagate acl. Error is {0}.", new object[] { ex.ToString() });
				}
				SPAccessRequests.ChangeRequestStatus(invitation.ID, 2, guestUser, string.Empty, (string)invitation[SPAccessRequestsUtility.FieldIds.PermissionType], num, false, null, invitation.Web, true, flag, null, SPAccessRequestsUtility.StatusChangeActionSource.General, false);
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0600B9E0 RID: 47584 RVA: 0x004B7DC8 File Offset: 0x004B5FC8
		[ClientCallable]
		public static void UpdateConversation(int itemId, string convStr, SPWeb web)
		{
			SPAccessRequestsUtility.EnsureUserHasPermsForAccReqList(web);
			SPAccessRequests.ChangeRequestStatus(itemId, -1, convStr, null, -1, web, true, SPAccessRequestsUtility.StatusChangeActionSource.General);
		}

		// Token: 0x0600B9E1 RID: 47585 RVA: 0x004B7DE0 File Offset: 0x004B5FE0
		internal static bool ChangeRequestStatus(int itemId, int newStatus, SPUser reqForUser, string convStr, string permType, int permissionLevel, bool extendInvitation, string anonLinkType, SPWeb web, bool sendServerManagedNotification = true, bool propagateAcl = false, string emailCustomMessage = null, SPAccessRequestsUtility.StatusChangeActionSource source = SPAccessRequestsUtility.StatusChangeActionSource.General, bool canSendReminderIfEnabled = false)
		{
			SPList splist = null;
			bool flag = false;
			if (SPAccessRequestsUtility.TryGetAccessRequestList(web, out splist))
			{
				SPListItem splistItem = null;
				if (!SPKillSwitch.IsActivated(SPAccessRequests.GetRequestItemWithUTC_KillSwitchId, "02/12/2018", "ChangeRequestStatus"))
				{
					SPListItem itemById = splist.GetItemById(itemId.ToString(), itemId, null, true, null, true);
					splistItem = itemById;
				}
				else
				{
					List<int> list = new List<int>();
					list.Add(itemId);
					SPListItemCollection itemsByManyIds = splist.GetItemsByManyIds(list, 1U, true, "");
					if (itemsByManyIds != null && itemsByManyIds.Count == 1)
					{
						splistItem = itemsByManyIds[0];
					}
				}
				if (splistItem != null)
				{
					flag = SPAccessRequests.ChangeRequestStatusCore(newStatus, reqForUser, convStr, permType, permissionLevel, extendInvitation, anonLinkType, splist, splistItem, propagateAcl, sendServerManagedNotification, emailCustomMessage, canSendReminderIfEnabled);
					if (newStatus != 0)
					{
						IncomingRequestQosEvent incomingRequestQosEvent = new IncomingRequestQosEvent(SPOperationId.Sharing_AccessRequest_ResponseTime, SPScenarioId.SharePoint, SPComponentId.Sharing, SPFeatureId.Sharing_AccessRequest, SPPropertyId.SharePoint, null, true, SPUserEngagement.GetUserKey(), (web.Site.SiteSubscription == null) ? default(Guid) : web.Site.SiteSubscription.Id, ULS.CorrelationGet());
						try
						{
							DateTime dateTime = DateTime.SpecifyKind((DateTime)splistItem[SPAccessRequestsUtility.FieldIds.CreatedId], DateTimeKind.Utc);
							double totalHours = DateTime.UtcNow.Subtract(dateTime).TotalHours;
							Dictionary<string, object> dictionary = new Dictionary<string, object> { { "ResponseTime", totalHours } };
							switch (source)
							{
							case SPAccessRequestsUtility.StatusChangeActionSource.General:
								incomingRequestQosEvent.SetResult(QosErrorType.Success, "success", 0, null);
								break;
							case SPAccessRequestsUtility.StatusChangeActionSource.WebPage:
								SPReliabilityMonitorBase.WriteUsageTag(36230279U, "log web page access request response time", null, (web.Site.SiteSubscription == null) ? default(Guid) : web.Site.SiteSubscription.Id, dictionary, null);
								incomingRequestQosEvent.SetResult(QosErrorType.Success, "success", 0, string.Format("WebPageResponseTime, {0}", totalHours));
								break;
							case SPAccessRequestsUtility.StatusChangeActionSource.QuickAction:
								SPReliabilityMonitorBase.WriteUsageTag(36230278U, "log quick action access request response time", null, (web.Site.SiteSubscription == null) ? default(Guid) : web.Site.SiteSubscription.Id, dictionary, null);
								incomingRequestQosEvent.SetResult(QosErrorType.Success, "success", 0, string.Format("QuickActionResponseTime, {0}", totalHours));
								break;
							}
						}
						catch (Exception ex)
						{
							incomingRequestQosEvent.SetResult(QosErrorType.UnexpectedFailure, "Unexpected failure", 0, "fail to log response time");
							ULS.SendTraceTag(25515862U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests: failed to log access request response time due to {0}", new object[] { ex });
						}
						SPLogger.LogEvent(incomingRequestQosEvent, SPLogLevel.Information, "ChangeRequestStatus", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\SPAccessRequests.cs", 5333);
					}
				}
			}
			return flag;
		}

		// Token: 0x0600B9E2 RID: 47586 RVA: 0x004B80CC File Offset: 0x004B62CC
		internal static bool ChangeRequestStatus(int itemId, int newStatus, string convStr, string permType, int permissionLevel, SPWeb web, bool sendServerManagedNotification = true, SPAccessRequestsUtility.StatusChangeActionSource source = SPAccessRequestsUtility.StatusChangeActionSource.General)
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExtendInvitationOnStatusChangeToPending) && newStatus == 0)
			{
				return SPAccessRequests.ChangeRequestStatus(itemId, newStatus, null, convStr, permType, permissionLevel, true, null, web, sendServerManagedNotification, false, null, source, false);
			}
			return SPAccessRequests.ChangeRequestStatus(itemId, newStatus, null, convStr, permType, permissionLevel, false, null, web, sendServerManagedNotification, false, null, source, false);
		}

		// Token: 0x0600B9E3 RID: 47587 RVA: 0x004B8124 File Offset: 0x004B6324
		internal static bool ChangeRequestStatus(int requestId, int newStatus, SPRoleDefinition roleDef, SPGroup group, AnonymousLinkType anonymousLinkType, SPWeb web, bool sendServerManagedNotification = true, bool propagateAcl = false, string emailCustomMessage = null, bool canSendReminderIfEnabled = false)
		{
			string text = string.Empty;
			int num;
			if (group != null)
			{
				num = group.ID;
				text = SPAccessRequestsUtility.Strings.sharePointGroup;
			}
			else
			{
				if (roleDef == null)
				{
					throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_NoDefaultPermissionsSpecifiedForInvitations", new object[0]));
				}
				num = roleDef.Id;
				text = SPAccessRequestsUtility.Strings.roleDefinition;
			}
			return SPAccessRequests.ChangeRequestStatus(requestId, newStatus, null, string.Empty, text, num, true, anonymousLinkType.ToString(), web, sendServerManagedNotification, propagateAcl, emailCustomMessage, SPAccessRequestsUtility.StatusChangeActionSource.General, canSendReminderIfEnabled);
		}

		// Token: 0x0600B9E4 RID: 47588 RVA: 0x004B81A0 File Offset: 0x004B63A0
		private static bool ChangeRequestStatusCore(int newStatus, SPUser reqFor, string convStr, string permType, int newPermissionLevel, bool extendInvitation, string anonLinkType, SPList accReqList, SPListItem request, bool propagateAcl, bool sendServerManagedNotification = true, string emailCustomMessage = null, bool canSendReminderIfEnabled = false)
		{
			bool flag = false;
			if (request != null)
			{
				SPUserCollection usersForRequest = SPAccessRequests.GetUsersForRequest(accReqList, request, reqFor);
				IEnumerable<SPRoleDefinition> enumerable = null;
				SPGroupCollection spgroupCollection = null;
				if (!string.IsNullOrEmpty(permType))
				{
					if (permType.Equals(SPAccessRequestsUtility.Strings.sharePointGroup))
					{
						spgroupCollection = SPAccessRequests.GetGroupCollectionForRequest(accReqList, permType, newPermissionLevel);
					}
					else
					{
						int num = -1;
						enumerable = SPSharingPermissionsHelper.GetAssociatedRoleDefinitions(accReqList.ParentWeb, false, out num);
					}
				}
				SPAccessRequests.UpdateItem(newStatus, reqFor, convStr, permType, newPermissionLevel, extendInvitation, anonLinkType, accReqList, request, usersForRequest, spgroupCollection, enumerable, sendServerManagedNotification, propagateAcl, emailCustomMessage, canSendReminderIfEnabled);
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600B9E5 RID: 47589 RVA: 0x004B8218 File Offset: 0x004B6418
		private static SPGroupCollection GetGroupCollectionForRequests(SPList accReqList, SPListItemCollection items)
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				SPAccessRequests.AddGroupsNeededForRequest(hashSet, splistItem);
			}
			SPGroupCollection spgroupCollection = null;
			if (hashSet.Count > 0)
			{
				int[] array = new int[hashSet.Count];
				hashSet.CopyTo(array, 0);
				spgroupCollection = accReqList.ParentWeb.SiteGroups.GetCollection(array);
			}
			return spgroupCollection;
		}

		// Token: 0x0600B9E6 RID: 47590 RVA: 0x004B82AC File Offset: 0x004B64AC
		private static SPGroupCollection GetGroupCollectionForRequest(SPList accReqList, string permType, int permissionLevel)
		{
			SPGroupCollection spgroupCollection = null;
			if (permType == SPAccessRequestsUtility.Strings.sharePointGroup)
			{
				List<int> list = new List<int>();
				list.Add(permissionLevel);
				if (list.Count > 0)
				{
					spgroupCollection = accReqList.ParentWeb.SiteGroups.GetCollection(list.ToArray());
				}
			}
			return spgroupCollection;
		}

		// Token: 0x0600B9E7 RID: 47591 RVA: 0x004B82F8 File Offset: 0x004B64F8
		private static void AddGroupsNeededForRequest(HashSet<int> groupsNeeded, SPListItem item)
		{
			if (item[SPAccessRequestsUtility.FieldIds.PermissionType].Equals(SPAccessRequestsUtility.Strings.sharePointGroup))
			{
				object obj = item[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested];
				int num = 0;
				if (SPAccessRequestsUtility.TryParseValueAsInt(obj, out num))
				{
					groupsNeeded.Add(num);
				}
			}
		}

		// Token: 0x0600B9E8 RID: 47592 RVA: 0x004B833C File Offset: 0x004B653C
		private static SPUserCollection GetUsersForRequests(SPList accReqList, SPListItemCollection requestCollection)
		{
			HashSet<string> hashSet = new HashSet<string>();
			HashSet<int> hashSet2 = new HashSet<int>();
			foreach (object obj in requestCollection)
			{
				SPListItem splistItem = (SPListItem)obj;
				SPAccessRequests.GetUserIdFromRequest(splistItem, hashSet2);
			}
			SPAccessRequests.GetUserLoginNamesForRequests(hashSet2, hashSet, accReqList.ParentWeb.SiteUserInfoList);
			string[] array = new string[hashSet.Count];
			hashSet.CopyTo(array);
			return accReqList.ParentWeb.SiteUsers.GetCollection(array);
		}

		// Token: 0x0600B9E9 RID: 47593 RVA: 0x004B83E0 File Offset: 0x004B65E0
		private static SPUserCollection GetUsersForRequest(SPList accReqList, SPListItem item, SPUser invitationUser)
		{
			HashSet<string> hashSet = new HashSet<string>();
			HashSet<int> hashSet2 = new HashSet<int>();
			SPAccessRequests.GetUserIdFromRequest(item, hashSet2);
			SPAccessRequests.GetUserLoginNamesForRequests(hashSet2, hashSet, accReqList.ParentWeb.SiteUserInfoList);
			if (invitationUser != null)
			{
				hashSet.Add(invitationUser.LoginName);
			}
			string[] array = new string[hashSet.Count];
			hashSet.CopyTo(array);
			return accReqList.ParentWeb.SiteUsers.GetCollection(array);
		}

		// Token: 0x0600B9EA RID: 47594 RVA: 0x004B8448 File Offset: 0x004B6648
		private static void GetUserIdFromRequest(SPListItem item, HashSet<int> userIdsHash)
		{
			int num = (int)item[SPAccessRequestsUtility.FieldIds.RequestedByUserId];
			int num2 = (int)item[SPAccessRequestsUtility.FieldIds.RequestedForUserId];
			userIdsHash.Add(num);
			userIdsHash.Add(num2);
		}

		// Token: 0x0600B9EB RID: 47595 RVA: 0x004B8488 File Offset: 0x004B6688
		private static void GetUserLoginNamesForRequests(HashSet<int> userIds, HashSet<string> userLogins, SPList userInfoList)
		{
			List<int> list = new List<int>();
			foreach (int num in userIds)
			{
				list.Add(num);
			}
			SPListItemCollection itemsByManyIds = userInfoList.GetItemsByManyIds(list, (uint)userIds.Count, true, "");
			foreach (object obj in itemsByManyIds)
			{
				SPListItem splistItem = (SPListItem)obj;
				userLogins.Add((string)splistItem[new Guid("bfc6f32c-668c-43c4-a903-847cca2f9b3c")]);
			}
		}

		// Token: 0x0600B9EC RID: 47596 RVA: 0x004B8550 File Offset: 0x004B6750
		private static void UpdateItem(int newStatus, SPUser reqFor, string convStr, string permType, int permissionLevel, bool extendInvitation, string anonLinkType, SPList accReqList, SPListItem item, SPUserCollection users, SPGroupCollection groups, IEnumerable<SPRoleDefinition> roleDefs, bool sendServerManagedNotification = true, bool propagateAcl = false, string emailCustomMessage = null, bool canSendReminderIfEnabled = false)
		{
			try
			{
				SPCachedItemEventProperties spcachedItemEventProperties = new SPCachedItemEventProperties(item);
				spcachedItemEventProperties.Site = accReqList.ParentWeb.Site;
				spcachedItemEventProperties.Web = accReqList.ParentWeb;
				spcachedItemEventProperties.List = accReqList;
				spcachedItemEventProperties.SendInvitationEmail = sendServerManagedNotification;
				spcachedItemEventProperties.PropagateAcl = propagateAcl;
				spcachedItemEventProperties.CanSendReminderIfEnabled = canSendReminderIfEnabled;
				if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalUserPropagateAcl))
				{
					bool flag = SPSharingEmailHelper.UpgradeAccessRequestList(accReqList, "PropagateAcl");
					if (flag)
					{
						item["PropagateAcl"] = propagateAcl;
						ULS.SendTraceTag(18666836U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "UpdateItem: Upgrade Access Request list to update the field {0} has succeeded", new object[] { "PropagateAcl" });
					}
					else
					{
						ULS.SendTraceTag(18666837U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "UpdateItem: Upgrade Access Request list to add the field {0} has failed", new object[] { "PropagateAcl" });
					}
				}
				if (permissionLevel > 0)
				{
					spcachedItemEventProperties.AfterProperties[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested] = permissionLevel.ToString(CultureInfo.InvariantCulture);
				}
				if (!string.IsNullOrEmpty(permType))
				{
					spcachedItemEventProperties.AfterProperties[SPAccessRequestsUtility.FieldIds.PermissionType] = permType;
				}
				if (!string.IsNullOrEmpty(convStr))
				{
					ULS.SendTraceTag(3549335U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPAccessRequests::UpdateItem - Update Access Request conversation start.");
					spcachedItemEventProperties.AfterProperties[SPAccessRequestsUtility.FieldIds.Conversation] = convStr;
				}
				if (emailCustomMessage != null)
				{
					spcachedItemEventProperties.AfterProperties[SPAccessRequestsUtility.FieldIds.ExtendedWelcomeEmailBody] = emailCustomMessage;
				}
				if (newStatus >= 0)
				{
					spcachedItemEventProperties.AfterProperties[SPAccessRequestsUtility.FieldIds.Status] = newStatus.ToString(CultureInfo.InvariantCulture);
				}
				if (reqFor != null)
				{
					spcachedItemEventProperties.AfterProperties[SPAccessRequestsUtility.FieldIds.RequestedForUserId] = reqFor.ID.ToString(CultureInfo.InvariantCulture);
				}
				if (extendInvitation)
				{
					spcachedItemEventProperties.AfterProperties[SPAccessRequestsUtility.FieldIds.Status] = 0.ToString(CultureInfo.InvariantCulture);
					spcachedItemEventProperties.AfterProperties[SPAccessRequestsUtility.FieldIds.Expires] = SPAccessRequestsUtility.GetExpiryDateForInvitations();
				}
				if (!string.IsNullOrEmpty(anonLinkType))
				{
					spcachedItemEventProperties.AfterProperties[SPAccessRequestsUtility.FieldIds.AnonymousLinkType] = anonLinkType;
				}
				SPAuditContext spauditContext = new SPAuditContext();
				if (!SPAccessRequestsOperationHandler.ItemUpdating(spcachedItemEventProperties, users, groups, roleDefs))
				{
					throw new InvalidOperationException("The operation couldn't be completed. Please try again or contact your administrator.");
				}
				ULS.SendTraceTag(23353180U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests::UpdateItem: we will start ItemUpdating for the list item.");
				int num;
				SPAccessRequestsOperationHandler.IsStatusChanging(spcachedItemEventProperties, out num);
				bool flag2 = false;
				if (permissionLevel > 0)
				{
					flag2 = SPAccessRequests.AuditRequestItemPermissionLevelChange(item, spcachedItemEventProperties, spauditContext, groups, roleDefs);
					SPAccessRequests.UpdateRequestItemProperty(SPAccessRequestsUtility.FieldIds.PermissionLevelRequested, "PermissionLevelRequested", item, spcachedItemEventProperties, null);
				}
				if (!string.IsNullOrEmpty(permType))
				{
					SPAccessRequests.UpdateRequestItemProperty(SPAccessRequestsUtility.FieldIds.PermissionType, "PermissionType", item, spcachedItemEventProperties, null);
				}
				if (emailCustomMessage != null)
				{
					SPAccessRequests.UpdateRequestItemProperty(SPAccessRequestsUtility.FieldIds.ExtendedWelcomeEmailBody, "ExtendedWelcomeEmailBody", item, spcachedItemEventProperties, null);
				}
				if (!string.IsNullOrEmpty(convStr))
				{
					SPAccessRequests.UpdateRequestItemProperty(SPAccessRequestsUtility.FieldIds.Conversation, "Conversation", item, spcachedItemEventProperties, null);
				}
				if (newStatus >= 0)
				{
					SPAccessRequests.UpdateRequestItemProperty(SPAccessRequestsUtility.FieldIds.Status, "Status", item, spcachedItemEventProperties, null);
				}
				if (reqFor != null)
				{
					SPAccessRequests.UpdateRequestItemProperty(SPAccessRequestsUtility.FieldIds.RequestedForUserId, "RequestedForUserId", item, spcachedItemEventProperties, null);
				}
				if (extendInvitation)
				{
					ULS.SendTraceTag(23353181U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests::UpdateItem:invitation will be extended.");
					SPAccessRequests.UpdateRequestItemProperty(SPAccessRequestsUtility.FieldIds.Status, "Status", item, spcachedItemEventProperties, null);
					flag2 = SPAccessRequests.UpdateRequestItemProperty(SPAccessRequestsUtility.FieldIds.Expires, "Expire date", item, spcachedItemEventProperties, spauditContext) || flag2;
				}
				if (!string.IsNullOrEmpty(anonLinkType))
				{
					SPAccessRequests.UpdateRequestItemProperty(SPAccessRequestsUtility.FieldIds.AnonymousLinkType, "AnonymousLinkType", item, spcachedItemEventProperties, null);
				}
				ULS.SendTraceTag(23353182U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests::UpdateItem: we set needed properties that will be updated.");
				item.Update();
				ULS.SendTraceTag(23353183U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests::UpdateItem: Successfully finished updating item.");
				SPAccessRequests.AuditItemModifiedAction(item, num, reqFor, groups, roleDefs, spauditContext, flag2);
				if (!string.IsNullOrEmpty(convStr))
				{
					ULS.SendTraceTag(3549336U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPAccessRequests::UpdateItem - Update Access Request conversation success.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23353184U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests::UpdateItem - Update invitation failed with exception {0}.", new object[] { ex.ToString() });
				throw new InvitationUpdateException();
			}
		}

		// Token: 0x0600B9ED RID: 47597 RVA: 0x004B895C File Offset: 0x004B6B5C
		private static bool UpdateRequestItemProperty(Guid propertyGuid, string propertyName, SPListItem requestItem, SPCachedItemEventProperties newProperties, SPAuditContext auditContext)
		{
			bool flag = false;
			if (auditContext != null)
			{
				string text = ((requestItem[propertyGuid] != null) ? requestItem[propertyGuid].ToString() : string.Empty);
				string text2 = ((newProperties.AfterProperties[propertyGuid] != null) ? newProperties.AfterProperties[propertyGuid].ToString() : string.Empty);
				if (!string.Equals(text, text2, StringComparison.OrdinalIgnoreCase))
				{
					auditContext.ModifiedProperties.Add(propertyName, text, text2, null);
					flag = true;
				}
				ULS.SendTraceTag(23353185U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests::UpdateRequestItemProperty:The property '{0}' of value '{1'} will be updated with '{2}'.", new object[] { propertyName, text, text2 });
			}
			requestItem[propertyGuid] = newProperties.AfterProperties[propertyGuid];
			return flag;
		}

		// Token: 0x0600B9EE RID: 47598 RVA: 0x004B8A10 File Offset: 0x004B6C10
		private static bool AuditRequestItemPermissionLevelChange(SPListItem requestItem, SPCachedItemEventProperties newProperties, SPAuditContext auditContext, SPGroupCollection groups, IEnumerable<SPRoleDefinition> roleDefs)
		{
			Guid permissionLevelRequested = SPAccessRequestsUtility.FieldIds.PermissionLevelRequested;
			Guid permissionType = SPAccessRequestsUtility.FieldIds.PermissionType;
			bool flag = false;
			if (auditContext == null)
			{
				ULS.SendTraceTag(23459525U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditRequestItemPermissionLevelChange: auditContext is null.");
				return false;
			}
			if (requestItem == null)
			{
				ULS.SendTraceTag(23459526U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditRequestItemPermissionLevelChange: requestItem is null.");
				return false;
			}
			string text = ((requestItem[permissionLevelRequested] != null) ? requestItem[permissionLevelRequested].ToString() : string.Empty);
			string text2 = ((newProperties.AfterProperties[permissionLevelRequested] != null) ? newProperties.AfterProperties[permissionLevelRequested].ToString() : string.Empty);
			int num;
			int num2;
			if (!string.Equals(text, text2, StringComparison.OrdinalIgnoreCase) && int.TryParse(text2, out num) && int.TryParse(text, out num2))
			{
				string text3 = string.Empty;
				string text4 = string.Empty;
				string text5 = ((requestItem[permissionType] != null) ? requestItem[permissionType].ToString() : string.Empty);
				string text6 = ((newProperties.AfterProperties[permissionType] != null) ? newProperties.AfterProperties[permissionType].ToString() : string.Empty);
				if (!string.IsNullOrEmpty(text5) && !string.IsNullOrEmpty(text6))
				{
					if (text6.Equals(SPAccessRequestsUtility.Strings.roleDefinition, StringComparison.OrdinalIgnoreCase))
					{
						if (roleDefs == null || !roleDefs.Any<SPRoleDefinition>())
						{
							goto IL_01B7;
						}
						using (IEnumerator<SPRoleDefinition> enumerator = roleDefs.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								SPRoleDefinition sproleDefinition = enumerator.Current;
								if (sproleDefinition != null && num == sproleDefinition.Id)
								{
									text3 = sproleDefinition.Name;
									break;
								}
							}
							goto IL_01B7;
						}
					}
					if (groups != null)
					{
						text3 = groups.GetStringNoThrow();
					}
					if (string.IsNullOrEmpty(text3))
					{
						SPGroup byIDNoThrow = requestItem.Web.SiteGroups.GetByIDNoThrow(num);
						if (byIDNoThrow != null)
						{
							text3 = byIDNoThrow.Name;
						}
					}
					IL_01B7:
					if (text5.Equals(SPAccessRequestsUtility.Strings.roleDefinition, StringComparison.OrdinalIgnoreCase))
					{
						SPRoleDefinition byIdNoThrow = requestItem.Web.RoleDefinitions.GetByIdNoThrow(num2);
						if (byIdNoThrow != null)
						{
							text4 = byIdNoThrow.Name;
						}
					}
					else
					{
						SPGroup byIDNoThrow2 = requestItem.Web.SiteGroups.GetByIDNoThrow(num2);
						if (byIDNoThrow2 != null)
						{
							text4 = byIDNoThrow2.Name;
						}
					}
				}
				flag = true;
				auditContext.ModifiedProperties.Add("Sharing level", string.IsNullOrEmpty(text4) ? text : text4, string.IsNullOrEmpty(text3) ? text2 : text3, null);
			}
			return flag;
		}

		// Token: 0x0600B9EF RID: 47599 RVA: 0x004B8C68 File Offset: 0x004B6E68
		private static void AuditItemModifiedAction(SPListItem requestItem, int itemStatus, SPUser affectedUser, SPGroupCollection groups, IEnumerable<SPRoleDefinition> roleDefs, SPAuditContext auditContext, bool isUpdated)
		{
			Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation? sharePointAuditOperation = null;
			SPSecurableObject spsecurableObject;
			bool flag;
			if (!SPAccessRequests.ShouldAuditItemModified(requestItem, itemStatus, isUpdated, out spsecurableObject, out sharePointAuditOperation, out flag) || sharePointAuditOperation == null || SPAuditLog.ShouldSuppressAuditOperation(sharePointAuditOperation.Value))
			{
				return;
			}
			try
			{
				string text = SPAccessRequestsUtility.GetRequestItemFieldString(requestItem, SPAccessRequestsUtility.FieldIds.RequestedFor);
				string requestItemFieldString = SPAccessRequestsUtility.GetRequestItemFieldString(requestItem, SPAccessRequestsUtility.FieldIds.RequestedForUserId);
				bool flag2 = Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingInvitationAccepted == sharePointAuditOperation;
				AffectedPrincipal auditItemModifiedAffectedPrincipal = SPAccessRequests.GetAuditItemModifiedAffectedPrincipal(affectedUser, requestItemFieldString, text, flag2);
				if (auditItemModifiedAffectedPrincipal == null)
				{
					ULS.SendTraceTag(17326228U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditItemModifiedAction: Failed to extract AffectedPrincipal. RequestedFor: '{0}'. RequestedForId: '{1}'.", new object[] { text, requestItemFieldString });
				}
				else
				{
					string requestItemFieldString2 = SPAccessRequestsUtility.GetRequestItemFieldString(requestItem, SPAccessRequestsUtility.FieldIds.PermissionLevelRequested);
					if (auditContext == null)
					{
						auditContext = new SPAuditContext();
					}
					if (Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AccessRequestApproved == sharePointAuditOperation)
					{
						SPAccessRequests.AuditItemModifiedSetPermissionsEventData(auditContext, groups, roleDefs, requestItemFieldString2);
					}
					if (flag2)
					{
						SPAccessRequests.AuditItemModifiedSetPermissionsEventData(auditContext, groups, roleDefs, requestItemFieldString2);
						string text2 = SPAccessRequestsUtility.GetRequestItemFieldString(requestItem, SPAccessRequestsUtility.FieldIds.RequestedBy);
						if (!string.IsNullOrEmpty(text2))
						{
							if (SPClaimEncodingManager.IsEncodedClaim(text2))
							{
								text2 = SPClaimEncodingManager.DecodeClaim(text2).Value;
							}
							auditContext.EventData.Add("Shared by", text2);
						}
						if (!string.IsNullOrEmpty(text))
						{
							if (SPClaimEncodingManager.IsEncodedClaim(text))
							{
								text = SPClaimEncodingManager.DecodeClaim(text).Value;
							}
							auditContext.EventData.Add("Invited account", text);
						}
						if (affectedUser != null)
						{
							auditContext.CurrentUserName = affectedUser.LoginName;
							auditContext.CurrentUserKey = affectedUser.SystemUserKey;
						}
					}
					Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointSharingOperationAuditRecord.WriteItem(sharePointAuditOperation.Value, spsecurableObject, auditItemModifiedAffectedPrincipal, auditContext);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17326229U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditItemModifiedAction: Exception encountered '{0}'", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0600B9F0 RID: 47600 RVA: 0x004B8E54 File Offset: 0x004B7054
		private static bool ShouldAuditItemModified(SPListItem requestItem, int itemStatus, bool isUpdated, out SPSecurableObject target, out Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation? operationType, out bool isInvitation)
		{
			target = null;
			operationType = null;
			isInvitation = false;
			if (!SPAuditLog.Enabled)
			{
				return false;
			}
			if (requestItem == null)
			{
				ULS.SendTraceTag(17326230U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "ShouldAuditItemModified: requestItem is null.");
				return false;
			}
			try
			{
				RequestedObjectInfo requestedObjectInfo = SPAccessRequestsOperationHandler.FindUniquelyPermissionedObjectRequested(requestItem, requestItem.Web, true);
				if (requestedObjectInfo.SecurableObject == null)
				{
					ULS.SendTraceTag(17326231U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "ShouldAuditItemModified: Failed to load the shared/requested sharepoint resource for item: '{0}'.", new object[] { requestItem.ID });
					return false;
				}
				target = requestedObjectInfo.SecurableObject;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17326232U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "ShouldAuditItemModified: Exception encountered while extracting requested object: '{0}'", new object[] { ex.ToString() });
				return false;
			}
			try
			{
				if (!SPAccessRequestsUtility.TryGetRequestItemFieldBool(requestItem, SPAccessRequestsUtility.FieldIds.IsInvitation, out isInvitation))
				{
					ULS.SendTraceTag(17334409U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "ShouldAuditItemModified: Could not determine the type of the request.");
					return false;
				}
				Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation? itemModifiedOperationType = SPAccessRequests.GetItemModifiedOperationType((SPAccessRequestsUtility.StatusToInt)itemStatus, isInvitation, isUpdated);
				if (itemModifiedOperationType == null)
				{
					ULS.SendTraceTag(17326233U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "ShouldAuditItemModified: Skipping audit for this event. Status: '{0}'. IsInvitation: '{1}'.", new object[] { itemStatus, isInvitation });
					return false;
				}
				operationType = itemModifiedOperationType;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(17326234U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "ShouldAuditItemModified: Failed to extract operation type: '{0}'", new object[] { ex2.ToString() });
				return false;
			}
			return true;
		}

		// Token: 0x0600B9F1 RID: 47601 RVA: 0x004B8FF8 File Offset: 0x004B71F8
		private static AffectedPrincipal GetAuditItemModifiedAffectedPrincipal(SPUser affectedUser, string requestedForIdString, string requestedFor, bool isInvitationAccepted)
		{
			int num = 0;
			AffectedPrincipal affectedPrincipal;
			if (affectedUser != null)
			{
				affectedPrincipal = new AffectedPrincipal(affectedUser);
			}
			else if (isInvitationAccepted)
			{
				Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType targetUserOrGroupType = Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType.Guest;
				string text;
				string text2;
				if (Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointBaseAuditRecord.TryGetCurrentUser(out text, out text2))
				{
					ULS.SendTraceTag(17326235U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "GetAuditItemModifiedAffectedPrincipal: Extracting current thread user to log as affected principal. RequestedFor: '{0}'. RequestedForId: '{1}'.", new object[] { requestedFor, requestedForIdString });
					affectedPrincipal = new AffectedPrincipal(text, targetUserOrGroupType);
				}
				else
				{
					ULS.SendTraceTag(17326236U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "GetAuditItemModifiedAffectedPrincipal: Failed to extract current thread user. Will not record affected principal.", new object[] { requestedFor, requestedForIdString });
					affectedPrincipal = new AffectedPrincipal();
				}
			}
			else if (!string.IsNullOrEmpty(requestedFor))
			{
				ULS.SendTraceTag(17326237U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "GetAuditItemModifiedAffectedPrincipal: Using requestedFor user id to grab affected principal info. RequestedFor: '{0}'. RequestedForId: '{1}'.", new object[] { requestedFor, requestedForIdString });
				affectedPrincipal = new AffectedPrincipal(requestedFor);
			}
			else if (!string.IsNullOrEmpty(requestedForIdString) && int.TryParse(requestedForIdString, out num) && num > 0)
			{
				ULS.SendTraceTag(17326238U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "GetAuditItemModifiedAffectedPrincipal: Using requestedFor user id to grab affected principal info. RequestedFor: '{0}'. RequestedForId: '{1}'.", new object[] { requestedFor, num });
				affectedPrincipal = new AffectedPrincipal(num);
			}
			else
			{
				ULS.SendTraceTag(17326239U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "GetAuditItemModifiedAffectedPrincipal: Failed to find affected user. RequestedFor: '{0}'. RequestedForId: '{1}'.", new object[] { requestedFor, requestedForIdString });
				affectedPrincipal = new AffectedPrincipal();
			}
			return affectedPrincipal;
		}

		// Token: 0x0600B9F2 RID: 47602 RVA: 0x004B9150 File Offset: 0x004B7350
		private static void AuditItemModifiedSetPermissionsEventData(SPAuditContext auditContext, SPGroupCollection groups, IEnumerable<SPRoleDefinition> roleDefs, string permissionLevelRequested)
		{
			if (auditContext == null)
			{
				return;
			}
			if (groups != null && groups.Count > 0)
			{
				string stringNoThrow = groups.GetStringNoThrow();
				auditContext.EventData.Add("Added to group", stringNoThrow);
			}
			int num;
			if (roleDefs != null && roleDefs.Any<SPRoleDefinition>() && int.TryParse(permissionLevelRequested, out num))
			{
				string text = string.Empty;
				foreach (SPRoleDefinition sproleDefinition in roleDefs)
				{
					if (sproleDefinition != null && num == sproleDefinition.Id)
					{
						text = sproleDefinition.Name;
						break;
					}
				}
				auditContext.EventData.Add("Permissions granted", text);
			}
		}

		// Token: 0x0600B9F3 RID: 47603 RVA: 0x004B9200 File Offset: 0x004B7400
		private static Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation? GetItemModifiedOperationType(SPAccessRequestsUtility.StatusToInt itemStatus, bool isInvitation, bool isUpdated)
		{
			Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation? sharePointAuditOperation = null;
			switch (itemStatus)
			{
			case SPAccessRequestsUtility.StatusToInt.Pending:
				if (isUpdated)
				{
					sharePointAuditOperation = new Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation?(isInvitation ? Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingInvitationUpdated : Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AccessRequestUpdated);
				}
				break;
			case SPAccessRequestsUtility.StatusToInt.Approve:
			case SPAccessRequestsUtility.StatusToInt.Accepted:
				sharePointAuditOperation = new Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation?(isInvitation ? Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingInvitationAccepted : Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AccessRequestApproved);
				break;
			case SPAccessRequestsUtility.StatusToInt.Denied:
			case SPAccessRequestsUtility.StatusToInt.Revoked:
				sharePointAuditOperation = new Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation?(isInvitation ? Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingInvitationRevoked : Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AccessRequestRejected);
				break;
			case SPAccessRequestsUtility.StatusToInt.Expired:
				sharePointAuditOperation = null;
				break;
			}
			return sharePointAuditOperation;
		}

		// Token: 0x0600B9F4 RID: 47604 RVA: 0x004B9278 File Offset: 0x004B7478
		internal static byte[] ConvertToBytes(string uniqueId)
		{
			UTF8Encoding utf8Encoding = new UTF8Encoding();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(uniqueId);
			return utf8Encoding.GetBytes(stringBuilder.ToString());
		}

		// Token: 0x04006DB3 RID: 28083
		private const string fullControlPermissions = "allsites.fullcontrol";

		// Token: 0x04006DB4 RID: 28084
		private const int contributorRole = 1073741827;

		// Token: 0x04006DB5 RID: 28085
		private static readonly Guid GetRequestItemWithUTC_KillSwitchId = new Guid("EB179C12-EC78-4A1F-9111-BD77DAC88074");
	}
}
