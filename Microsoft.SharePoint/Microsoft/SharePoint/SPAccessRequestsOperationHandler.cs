using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200124A RID: 4682
	internal static class SPAccessRequestsOperationHandler
	{
		// Token: 0x0600B99A RID: 47514 RVA: 0x004B5850 File Offset: 0x004B3A50
		public static void ItemAddedHandler(SPCachedItemEventProperties properties)
		{
			try
			{
				SPListItem listItem = properties.ListItem;
				bool flag = (bool)listItem[SPAccessRequestsUtility.FieldIds.IsInvitation];
				if (flag)
				{
					SPAccessRequestsOperationHandler.HandleNewInvitation(properties);
				}
				else
				{
					SPAccessRequestsOperationHandler.HandleNewAccessRequests(properties);
				}
				SPAccessRequestsOperationHandler.CleanUpList(properties);
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(374341U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, ex.Message);
			}
		}

		// Token: 0x0600B99B RID: 47515 RVA: 0x004B58B8 File Offset: 0x004B3AB8
		public static bool ItemUpdating(SPCachedItemEventProperties properties, SPUserCollection users, SPGroupCollection groups, IEnumerable<SPRoleDefinition> roleDefs)
		{
			bool flag = false;
			try
			{
				SPListItem listItem = properties.ListItem;
				bool flag2 = (bool)listItem[SPAccessRequestsUtility.FieldIds.IsInvitation];
				int num = -1;
				if (flag2)
				{
					if (SPAccessRequestsOperationHandler.IsStatusChanging(properties, out num))
					{
						flag = SPAccessRequestsOperationHandler.HandleInvitationStatusChanging(properties, users, groups, roleDefs);
					}
					else
					{
						flag = SPAccessRequestsOperationHandler.HandleExistingInvitation(properties);
					}
				}
				else if (SPAccessRequestsOperationHandler.IsStatusChanging(properties, out num))
				{
					flag = SPAccessRequestsOperationHandler.HandleRequestStatusChanging(properties, users, groups, roleDefs);
				}
				else if (SPAccessRequestsOperationHandler.ConversationAdding(properties))
				{
					if (!SPAccessRequestsOperationHandler.HandleConversationAdding(properties, users))
					{
						ULS.SendTraceTag(3978758U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Failed to send conversation update to user. Please investigate.");
					}
					flag = true;
				}
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(374342U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AccessRequestsList.ItemUpdating() exception {0}", new object[] { ex.Message });
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600B99C RID: 47516 RVA: 0x004B5988 File Offset: 0x004B3B88
		internal static RequestedObjectInfo FindUniquelyPermissionedObjectRequested(SPListItem request, SPWeb eventItemWeb, bool doNotBreakInheritance = false)
		{
			SPSite site = eventItemWeb.Site;
			Guid empty = Guid.Empty;
			bool flag = Guid.TryParse((string)request[SPAccessRequestsUtility.FieldIds.RequestedWebID], out empty);
			if (flag && empty != Guid.Empty)
			{
				SPWeb spweb = eventItemWeb;
				bool flag2 = false;
				if (eventItemWeb.ID != empty)
				{
					spweb = site.OpenWeb(empty);
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenGuestInheritedWeb))
					{
						flag2 = true;
						ULS.SendTraceTag(8999903U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Requested web '{0}' is different from the access request list web '{1}'", new object[]
						{
							(spweb != null) ? spweb.Url : "n/a",
							(eventItemWeb != null) ? eventItemWeb.Url : "n/a"
						});
					}
				}
				SPList splist = null;
				SPListItem splistItem = null;
				Guid empty2 = Guid.Empty;
				flag = Guid.TryParse((string)request[SPAccessRequestsUtility.FieldIds.ListId], out empty2);
				if (flag && empty2 != Guid.Empty)
				{
					splist = spweb.Lists.GetById(empty2);
					Guid empty3 = Guid.Empty;
					flag = Guid.TryParse((string)request[SPAccessRequestsUtility.FieldIds.ListItemId], out empty3);
					if (flag && empty3 != Guid.Empty)
					{
						ULS.SendTraceTag(23459810U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests::FindUniquelyPermissionedObjectRequested:listItemRequestedId is equal to {0}.", new object[] { empty3.ToString() });
						splistItem = splist.GetItemByUniqueId(empty3);
					}
				}
				if (splistItem != null)
				{
					bool flag3 = false;
					try
					{
						string text = null;
						using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
						{
							text = spweb.RootFolder.WelcomePage;
						}
						flag3 = !splistItem.Url.Equals(text, StringComparison.OrdinalIgnoreCase);
					}
					catch (Exception ex)
					{
						flag3 = true;
						ULS.SendTraceTag(19785291U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception occured while accessing the welcome page related information. {0}", new object[] { ex.Message });
					}
					if (flag3)
					{
						if (!doNotBreakInheritance)
						{
							SPSharingPermissionsHelper.EnsureUniquePermissions(splistItem, true);
						}
						if (!flag2)
						{
							return new RequestedObjectInfo(splistItem, splist, splistItem, splistItem.Web.Site);
						}
						return new RequestedObjectInfo(splistItem, splist, splistItem, splistItem.Web.Site, spweb);
					}
				}
				if (splist != null)
				{
					if (!doNotBreakInheritance)
					{
						SPSharingPermissionsHelper.EnsureUniquePermissions(splist, true);
						ULS.SendTraceTag(8697030U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The list or DocLib : '{0}' now has unique permissions", new object[] { splist.RootFolderUrl });
					}
					if (!flag2)
					{
						return new RequestedObjectInfo(splist, splist, null, splist.ParentWeb.Site);
					}
					return new RequestedObjectInfo(splist, splist, null, splist.ParentWeb.Site, spweb);
				}
				else if (spweb != null && spweb.HasUniqueRoleAssignments)
				{
					if (!flag2)
					{
						return new RequestedObjectInfo(spweb, null, null, spweb.Site);
					}
					return new RequestedObjectInfo(spweb, null, null, spweb.Site, spweb);
				}
			}
			ULS.SendTraceTag(588285124U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPAccessRequests::FindUniquelyPermissionedObjectRequested: The requested object cannot be found");
			return new RequestedObjectInfo(null, null, null, null);
		}

		// Token: 0x0600B99D RID: 47517 RVA: 0x004B5C90 File Offset: 0x004B3E90
		private static void HandleNewInvitation(SPCachedItemEventProperties properties)
		{
			SPAccessRequestsOperationHandler.HandleInvitationCore(properties, false);
		}

		// Token: 0x0600B99E RID: 47518 RVA: 0x004B5C9C File Offset: 0x004B3E9C
		private static bool HandleExistingInvitation(SPCachedItemEventProperties properties)
		{
			bool flag = false;
			int num;
			if (SPAccessRequestsOperationHandler.TryGetIntFromAfterField(properties, SPAccessRequestsUtility.FieldIds.Status, out num))
			{
				if (num == 0)
				{
					SPAccessRequestsOperationHandler.HandleInvitationCore(properties, true);
					SPAccessRequestsOperationHandler.ExtendInvitationIfNeeded(properties);
				}
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600B99F RID: 47519 RVA: 0x004B5CD0 File Offset: 0x004B3ED0
		private static void ExtendInvitationIfNeeded(SPCachedItemEventProperties properties)
		{
			int num = -1;
			DateTime dateTime = (DateTime)properties.ListItem[SPAccessRequestsUtility.FieldIds.Expires];
			if (!SPAccessRequestsOperationHandler.IsStatusChanging(properties, out num))
			{
				num = (int)properties.ListItem[SPAccessRequestsUtility.FieldIds.Status];
			}
			if (SPAccessRequestsUtility.ShouldExtendInvitationCore(num, dateTime))
			{
				DateTime expiryDateForInvitations = SPAccessRequestsUtility.GetExpiryDateForInvitations();
				properties.AfterProperties[SPAccessRequestsUtility.FieldIds.Expires] = SPUtility.CreateISO8601DateTimeFromSystemDateTime(expiryDateForInvitations);
			}
		}

		// Token: 0x0600B9A0 RID: 47520 RVA: 0x004B5D3C File Offset: 0x004B3F3C
		internal static void HandleInvitationCore(SPCachedItemEventProperties properties, bool isMessageUpdate)
		{
			if (!SPSharingEmailHelper.ReturnInvitationLinkFeatureEnabled() || (properties != null && properties.SendInvitationEmail))
			{
				SPSharingEmailHelper.ErrorStatus errorStatus = SPSharingEmailHelper.ErrorStatus.Undefined;
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TaskOwnerNotification))
				{
					try
					{
						ULS.SendTraceTag(25261528U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests::HandleInvitationCore:TaskSendInvitation starting.");
						Stopwatch stopwatch = new Stopwatch();
						stopwatch.Start();
						TaskCachedProperties taskCachedProperties = new TaskCachedProperties(properties);
						SPSharingEmailHelper.TaskSendInvitation(taskCachedProperties);
						stopwatch.Stop();
						ULS.SendTraceTag(25261529U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests::HandleInvitationCore:TaskSendInvitation time elapsed {0}.", new object[] { stopwatch.Elapsed.ToString() });
						return;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(25261530U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SpAccessRequests::HandleInvitationCore: error in invoking task send invitation. Exception thrown is '{0}'.", new object[] { ex.ToString() });
						return;
					}
				}
				if (!SPSharingEmailHelper.SendInvitation(properties, isMessageUpdate, out errorStatus))
				{
					ULS.SendTraceTag(374340U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Invitation email not sent.");
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenBccExternalSharingInvitations))
					{
						string text = null;
						if (properties.ListItem != null)
						{
							SPListItem listItem = properties.ListItem;
							try
							{
								text = (string)listItem[SPAccessRequestsUtility.FieldIds.RequestedFor];
								goto IL_0168;
							}
							catch (ArgumentException ex2)
							{
								ULS.SendTraceTag(20977238U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, ex2.ToString());
								goto IL_0168;
							}
						}
						ULS.SendTraceTag(8743139U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not get invitee email.");
						IL_0168:
						string text2 = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_FailedToSendEmail", new object[0]), new object[]
						{
							text,
							ULS.CorrelationGetVisibleID()
						});
						InvalidOperationException ex3 = new InvalidOperationException(text2);
						ex3.Data.Add(ObjectSharingContext.ShareFailureKey, ObjectSharingContext.ShareFailure.InvitationNotSent);
						if (errorStatus == SPSharingEmailHelper.ErrorStatus.UnexpectedFailure)
						{
							ex3.Data.Add(ObjectSharingContext.ExpectedShareFailureKey, false);
						}
						else if (errorStatus != SPSharingEmailHelper.ErrorStatus.Undefined)
						{
							ex3.Data.Add(ObjectSharingContext.ExpectedShareFailureKey, true);
						}
						throw ex3;
					}
				}
			}
		}

		// Token: 0x0600B9A1 RID: 47521 RVA: 0x004B5F68 File Offset: 0x004B4168
		private static void HandleNewAccessRequests(SPCachedItemEventProperties properties)
		{
			SPListItem listItem = properties.ListItem;
			string conversationFromItem = SPAccessRequestsUtility.GetConversationFromItem(listItem);
			string text = (string)listItem[SPAccessRequestsUtility.FieldIds.RequestedObjectTitle];
			if (!SPSharingEmailHelper.SendSiteOwnerNotification(properties, text, properties.RequestedBy, properties.RequestedFor, conversationFromItem))
			{
				ULS.SendTraceTag(1337431U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site owner notification not sent");
			}
		}

		// Token: 0x0600B9A2 RID: 47522 RVA: 0x004B5FC0 File Offset: 0x004B41C0
		private static bool HandleConversationAdding(SPCachedItemEventProperties properties, SPUserCollection users)
		{
			SPWeb web = properties.Web;
			SPListItem listItem = properties.ListItem;
			string conversationFromItem = SPAccessRequestsOperationHandler.GetConversationFromItem(properties);
			int num = (int)properties.ListItem[SPAccessRequestsUtility.FieldIds.RequestedForUserId];
			int num2 = (int)properties.ListItem[SPAccessRequestsUtility.FieldIds.RequestedByUserId];
			bool flag = web.CurrentUser.ID == 1073741823;
			string text = (string)listItem[SPAccessRequestsUtility.FieldIds.RequestedObjectTitle];
			if (flag)
			{
				return SPSharingEmailHelper.SendSiteOwnerNotification(properties, text, users.GetByID(num2), users.GetByID(num), conversationFromItem);
			}
			return SPSharingEmailHelper.SendRequestorNotification(properties, text, users.GetByID(num2), users.GetByID(num), conversationFromItem, true, -1);
		}

		// Token: 0x0600B9A3 RID: 47523 RVA: 0x004B606C File Offset: 0x004B426C
		private static bool ConversationAdding(SPCachedItemEventProperties properties)
		{
			try
			{
				string text = (string)properties.AfterProperties[SPAccessRequestsUtility.FieldIds.Conversation];
				if (!string.IsNullOrWhiteSpace(text))
				{
					return true;
				}
			}
			catch (ArgumentNullException ex)
			{
				ULS.SendTraceTag(374347U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Exception occured while accessing the conversation from an item in access request list. {0}", new object[] { ex.Message });
			}
			return false;
		}

		// Token: 0x0600B9A4 RID: 47524 RVA: 0x004B60DC File Offset: 0x004B42DC
		internal static bool IsStatusChanging(SPCachedItemEventProperties properties, out int newStatus)
		{
			bool flag = false;
			newStatus = -1;
			SPListItem listItem = properties.ListItem;
			if (listItem != null)
			{
				try
				{
					int num = (int)listItem[SPAccessRequestsUtility.FieldIds.Status];
					if (SPAccessRequestsOperationHandler.TryGetIntFromAfterField(properties, SPAccessRequestsUtility.FieldIds.Status, out newStatus) && num != newStatus)
					{
						flag = true;
					}
				}
				catch (ArgumentNullException ex)
				{
					ULS.SendTraceTag(1372570U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Exception occured while accessing the status from an item in access request list. {0}", new object[] { ex.Message });
				}
			}
			return flag;
		}

		// Token: 0x0600B9A5 RID: 47525 RVA: 0x004B6160 File Offset: 0x004B4360
		private static bool HandleRequestStatusChanging(SPCachedItemEventProperties properties, SPUserCollection users, SPGroupCollection groups, IEnumerable<SPRoleDefinition> roleDefs)
		{
			bool flag = false;
			int num = (int)properties.ListItem[SPAccessRequestsUtility.FieldIds.RequestedForUserId];
			int num2 = (int)properties.ListItem[SPAccessRequestsUtility.FieldIds.RequestedByUserId];
			int num3;
			if (SPAccessRequestsOperationHandler.TryGetIntFromAfterField(properties, SPAccessRequestsUtility.FieldIds.Status, out num3))
			{
				flag = true;
				SPListItem listItem = properties.ListItem;
				string text = string.Empty;
				switch (num3)
				{
				case 0:
					text = SPAccessRequestsUtility.StatusToInt.Pending.ToString();
					SPAccessRequestsOperationHandler.HandleConversationAdding(properties, users);
					break;
				case 1:
					text = SPAccessRequestsUtility.StatusToInt.Approve.ToString();
					flag = SPAccessRequestsOperationHandler.HandleStatusChangingToApprove(properties, num2, num, num3, users, groups, roleDefs);
					break;
				case 2:
					text = SPAccessRequestsUtility.StatusToInt.Accepted.ToString();
					break;
				case 3:
				{
					ULS.SendTraceTag(3549331U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPAccessRequestsOperationHandler::HandleRequestStatusChanging - Deny Access Request start.");
					string conversationFromItem = SPAccessRequestsOperationHandler.GetConversationFromItem(properties);
					string text2 = (string)listItem[SPAccessRequestsUtility.FieldIds.RequestedObjectTitle];
					SPSharingEmailHelper.SendRequestorNotification(properties, text2, users.GetByID(num2), users.GetByID(num2), conversationFromItem, false, num3);
					text = SPAccessRequestsUtility.StatusToInt.Denied.ToString();
					ULS.SendTraceTag(3549332U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPAccessRequestsOperationHandler::HandleRequestStatusChanging - Deny Access Request success.");
					break;
				}
				case 4:
					text = SPAccessRequestsUtility.StatusToInt.Expired.ToString();
					break;
				case 5:
					text = SPAccessRequestsUtility.StatusToInt.Revoked.ToString();
					break;
				}
				ULS.SendTraceTag(374349U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Changed item status to {0}", new object[] { text });
			}
			return flag;
		}

		// Token: 0x0600B9A6 RID: 47526 RVA: 0x004B62E4 File Offset: 0x004B44E4
		private static bool HandleStatusChangingToApprove(SPCachedItemEventProperties properties, int reqByUserId, int reqForUserId, int newStatus, SPUserCollection users, SPGroupCollection groups, IEnumerable<SPRoleDefinition> roleDefs)
		{
			bool flag = false;
			SPWeb web = properties.Web;
			SPListItem listItem = properties.ListItem;
			SPSecurableObject spsecurableObject = SPAccessRequestsOperationHandler.FindUniquelyPermissionedObjectRequested(properties.Web, listItem);
			if (SPAccessRequestsOperationHandler.CanGrantOnObjectRequested(spsecurableObject))
			{
				bool flag2 = true;
				int num = (int)listItem[SPAccessRequestsUtility.FieldIds.Status];
				if (num == 1)
				{
					flag2 = false;
				}
				if (flag2)
				{
					ULS.SendTraceTag(3549333U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPAccessRequestsOperationHandler::HandleStatusChangingToApprove - Approve Access Request start.");
					if (SPAccessRequestsOperationHandler.AddUser(spsecurableObject, properties, reqForUserId, users, groups, roleDefs))
					{
						flag = true;
						SPAccessRequestsOperationHandler.AddApprovedByToItem(properties);
						SPUser byID = users.GetByID(reqByUserId);
						SPUser byID2 = users.GetByID(reqForUserId);
						string conversationFromItem = SPAccessRequestsOperationHandler.GetConversationFromItem(properties);
						string text = (string)listItem[SPAccessRequestsUtility.FieldIds.RequestedObjectTitle];
						SPSharingEmailHelper.SendRequestorNotification(properties, text, byID, byID2, conversationFromItem, false, newStatus);
						if (reqByUserId != reqForUserId)
						{
							bool flag3 = (bool)listItem[SPAccessRequestsUtility.FieldIds.SendWelcomeEmail];
							if (flag3)
							{
								string text2 = (string)listItem[SPAccessRequestsUtility.FieldIds.WelcomeEmailSubject];
								string text3 = SPSharingEmailHelper.GetMessageBody(listItem);
								text3 = (string.IsNullOrWhiteSpace(text3) ? "" : text3);
								if ((!string.IsNullOrWhiteSpace(text2) || !SPKillSwitch.IsActivated(SPAccessRequestsOperationHandler.DoNotCheckEmailSubjectKSId, "01/08/2018", "DoNotCheckEmailSubject")) && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessRequestEmailImprovements))
								{
									List<SPUser> list = new List<SPUser>();
									list.Add(byID2);
									if (SPUtility.IsFlightActive(ExpFeatureId.IncludeLinkTypeInSharingEmail))
									{
										SPSharingEmailHelper.SendResourceIsAvailableNotification(web, spsecurableObject, null, text3, byID, false, list, null, null);
									}
									else
									{
										SPSharingEmailHelper.SendResourceIsAvailableNotification(web, spsecurableObject, text3, list, null, null, byID, false, null, null, true, false);
									}
								}
							}
						}
						ULS.SendTraceTag(3549334U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPAccessRequestsOperationHandler::HandleStatusChangingToApprove - Approve Access Request success.");
					}
				}
			}
			return flag;
		}

		// Token: 0x0600B9A7 RID: 47527 RVA: 0x004B6490 File Offset: 0x004B4690
		private static SPSecurableObject FindUniquelyPermissionedObjectRequested(SPWeb web, SPListItem request)
		{
			return SPAccessRequestsOperationHandler.FindUniquelyPermissionedObjectRequested(request, web, false).SecurableObject;
		}

		// Token: 0x0600B9A8 RID: 47528 RVA: 0x004B64AD File Offset: 0x004B46AD
		private static bool CanGrantOnObjectRequested(SPSecurableObject objectRequested)
		{
			return objectRequested != null && objectRequested.HasUniqueRoleAssignments && objectRequested.DoesUserHavePermissions(SPBasePermissions.ManagePermissions);
		}

		// Token: 0x0600B9A9 RID: 47529 RVA: 0x004B64C8 File Offset: 0x004B46C8
		private static bool HandleInvitationStatusChanging(SPCachedItemEventProperties properties, SPUserCollection users, SPGroupCollection groups, IEnumerable<SPRoleDefinition> roleDefs)
		{
			bool flag = false;
			int num;
			if (SPAccessRequestsOperationHandler.TryGetIntFromAfterField(properties, SPAccessRequestsUtility.FieldIds.Status, out num))
			{
				string text = string.Empty;
				switch (num)
				{
				case 0:
				case 4:
				case 5:
					flag = true;
					goto IL_0095;
				case 2:
				{
					int num2;
					if (SPAccessRequestsOperationHandler.TryGetIntFromAfterField(properties, SPAccessRequestsUtility.FieldIds.RequestedForUserId, out num2))
					{
						SPAccessRequestsOperationHandler.HandleStatusChangingToAccepted(properties, num2, users, groups, roleDefs);
						text = SPAccessRequestsUtility.StatusToInt.Accepted.ToString();
						flag = true;
						goto IL_0095;
					}
					goto IL_0095;
				}
				}
				ULS.SendTraceTag(2427100U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "HandleStatusChanging: status {0} was unexpected for an invitation", new object[] { (SPAccessRequestsUtility.StatusToInt)num });
				IL_0095:
				if (!string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(1372571U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "HandleStatusChanging: item status to {0}", new object[] { text });
				}
			}
			return flag;
		}

		// Token: 0x0600B9AA RID: 47530 RVA: 0x004B6598 File Offset: 0x004B4798
		private static void HandleStatusChangingToAccepted(SPCachedItemEventProperties properties, int reqForUserId, SPUserCollection users, SPGroupCollection groups, IEnumerable<SPRoleDefinition> roleDefs)
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenGuestInheritedWeb))
			{
				SPAccessRequestsOperationHandler.HandleStatusChangingToAcceptedV2(properties, reqForUserId, users, groups, roleDefs);
				return;
			}
			SPAccessRequestsOperationHandler.HandleStatusChangingToAcceptedV1(properties, reqForUserId, users, groups, roleDefs);
		}

		// Token: 0x0600B9AB RID: 47531 RVA: 0x004B65C0 File Offset: 0x004B47C0
		private static void HandleStatusChangingToAcceptedV1(SPCachedItemEventProperties properties, int reqForUserId, SPUserCollection users, SPGroupCollection groups, IEnumerable<SPRoleDefinition> roleDefs)
		{
			SPListItem listItem = properties.ListItem;
			SPWeb web = properties.Web;
			SPSecurableObject spsecurableObject = SPAccessRequestsOperationHandler.FindUniquelyPermissionedObjectRequested(web, listItem);
			if (!web.Site.ShareByEmailEnabled)
			{
				ULS.SendTraceTag(1372572U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Accepted handler will not give access to the invitee because share-by-email is not enabled on the requested object's site collection");
				return;
			}
			if (!SPAccessRequestsOperationHandler.CanGrantOnObjectRequested(spsecurableObject))
			{
				ULS.SendTraceTag(1372573U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Accepted handler will not give access to the invitee because the current user doesn't have grant permissions on the requested object");
				return;
			}
			bool flag = true;
			int num = (int)listItem[SPAccessRequestsUtility.FieldIds.Status];
			if (num == 2)
			{
				flag = false;
			}
			if (flag)
			{
				SPAccessRequestsOperationHandler.AddUser(spsecurableObject, properties, reqForUserId, users, groups, roleDefs);
			}
		}

		// Token: 0x0600B9AC RID: 47532 RVA: 0x004B6688 File Offset: 0x004B4888
		private static void HandleStatusChangingToAcceptedV2(SPCachedItemEventProperties properties, int reqForUserId, SPUserCollection users, SPGroupCollection groups, IEnumerable<SPRoleDefinition> roleDefs)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			SPListItem listItem = properties.ListItem;
			if (listItem == null)
			{
				throw new InvalidOperationException("ListItem cannot be null.");
			}
			SPWeb web = properties.Web;
			RequestedObjectInfo requestedObjectInfo = SPAccessRequestsOperationHandler.FindUniquelyPermissionedObjectRequested(listItem, web, false);
			SPSecurableObject objectRequested = requestedObjectInfo.SecurableObject;
			if (!web.Site.ShareByEmailEnabled)
			{
				ULS.SendTraceTag(8999904U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Accepted handler will not give access to the invitee because share-by-email is not enabled on the requested object's site collection");
				return;
			}
			if (!SPAccessRequestsOperationHandler.CanGrantOnObjectRequested(objectRequested))
			{
				ULS.SendTraceTag(8999905U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Accepted handler will not give access to the invitee because the current user doesn't have grant permissions on the requested object");
				return;
			}
			bool flag = true;
			int num = (int)listItem[SPAccessRequestsUtility.FieldIds.Status];
			if (num == 2)
			{
				flag = false;
			}
			if (flag)
			{
				if (requestedObjectInfo.Web == null)
				{
					SPAccessRequestsOperationHandler.AddUser(objectRequested, properties, reqForUserId, users, groups, roleDefs);
					return;
				}
				SPSecurity.RunWithAllowUnsafeUpdates(requestedObjectInfo.Web, delegate
				{
					SPAccessRequestsOperationHandler.AddUser(objectRequested, properties, reqForUserId, users, groups, roleDefs);
				});
			}
		}

		// Token: 0x0600B9AD RID: 47533 RVA: 0x004B67E0 File Offset: 0x004B49E0
		private static bool TryGetIntFromAfterField(SPCachedItemEventProperties properties, Guid fieldId, out int value)
		{
			value = -1;
			string text = null;
			try
			{
				text = properties.AfterProperties[fieldId] as string;
			}
			catch
			{
			}
			return int.TryParse(text, out value);
		}

		// Token: 0x0600B9AE RID: 47534 RVA: 0x004B6820 File Offset: 0x004B4A20
		internal static string GetConversationFromItem(SPCachedItemEventProperties properties)
		{
			string text;
			SPAccessRequestsOperationHandler.TryGetStringFromAfterField(properties, SPAccessRequestsUtility.FieldIds.Conversation, out text);
			return text;
		}

		// Token: 0x0600B9AF RID: 47535 RVA: 0x004B683C File Offset: 0x004B4A3C
		internal static string GetEmailCustomMessageFromItem(SPCachedItemEventProperties properties)
		{
			string text;
			SPAccessRequestsOperationHandler.TryGetStringFromAfterField(properties, SPAccessRequestsUtility.FieldIds.ExtendedWelcomeEmailBody, out text);
			return text;
		}

		// Token: 0x0600B9B0 RID: 47536 RVA: 0x004B6858 File Offset: 0x004B4A58
		internal static SPRoleDefinition GetSPRoleDefinition(SPCachedItemEventProperties properties, IEnumerable<SPRoleDefinition> roleDefs)
		{
			int num;
			if (!SPAccessRequestsOperationHandler.TryGetPermissionLevel(properties, out num))
			{
				return null;
			}
			return SPAccessRequestsOperationHandler.GetRoleDefFromEnumerable(roleDefs, num);
		}

		// Token: 0x0600B9B1 RID: 47537 RVA: 0x004B6878 File Offset: 0x004B4A78
		private static bool TryGetStringFromAfterField(SPCachedItemEventProperties properties, Guid fieldId, out string value)
		{
			value = null;
			try
			{
				value = properties.AfterProperties[fieldId] as string;
			}
			catch
			{
			}
			return !string.IsNullOrEmpty(value);
		}

		// Token: 0x0600B9B2 RID: 47538 RVA: 0x004B68BC File Offset: 0x004B4ABC
		private static void AddApprovedByToItem(SPCachedItemEventProperties properties)
		{
			SPUser currentUser = properties.Web.CurrentUser;
			SPFieldUserValue spfieldUserValue = new SPFieldUserValue(properties.Web, currentUser.ID, currentUser.LoginName);
			properties.ListItem[SPAccessRequestsUtility.FieldIds.ApprovedBy] = spfieldUserValue;
		}

		// Token: 0x0600B9B3 RID: 47539 RVA: 0x004B6900 File Offset: 0x004B4B00
		private static bool AddUser(SPSecurableObject objectRequested, SPCachedItemEventProperties properties, int reqForUserId, SPUserCollection users, SPGroupCollection groups, IEnumerable<SPRoleDefinition> roleDefs)
		{
			bool flag = false;
			try
			{
				string text;
				bool flag2 = SPAccessRequestsOperationHandler.TryGetPermissionType(properties, out text);
				int num;
				bool flag3 = SPAccessRequestsOperationHandler.TryGetPermissionLevel(properties, out num);
				if (flag3 && flag2)
				{
					if (text.Equals(SPAccessRequestsUtility.Strings.roleDefinition))
					{
						if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalUserPropagateAcl) && properties.PropagateAcl)
						{
							ULS.SendTraceTag(19149022U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Propagate Acl is enabled and set by user, we will not add user role definition.");
						}
						else
						{
							flag = SPAccessRequestsOperationHandler.AddUserGivenRoleDefinition(objectRequested, num, reqForUserId, users, roleDefs);
						}
					}
					else
					{
						flag = SPAccessRequestsOperationHandler.AddUserToSharePointGroup(objectRequested, num, reqForUserId, users, groups);
					}
				}
				else
				{
					ULS.SendTraceTag(1856290U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "No permission level or type set on the access request. Can't add user.");
					flag = false;
				}
			}
			catch (SPException ex)
			{
				flag = false;
				ULS.SendTraceTag(374350U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception occured while adding a user to the site. {0}", new object[] { ex.Message });
			}
			return flag;
		}

		// Token: 0x0600B9B4 RID: 47540 RVA: 0x004B69E8 File Offset: 0x004B4BE8
		private static bool TryGetPermissionType(SPCachedItemEventProperties properties, out string permissionType)
		{
			bool flag = SPAccessRequestsOperationHandler.TryGetStringFromAfterField(properties, SPAccessRequestsUtility.FieldIds.PermissionType, out permissionType);
			if (!flag)
			{
				permissionType = (string)properties.ListItem[SPAccessRequestsUtility.FieldIds.PermissionType];
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600B9B5 RID: 47541 RVA: 0x004B6A24 File Offset: 0x004B4C24
		private static bool TryGetPermissionLevel(SPCachedItemEventProperties properties, out int permissionLevel)
		{
			bool flag = SPAccessRequestsOperationHandler.TryGetIntFromAfterField(properties, SPAccessRequestsUtility.FieldIds.PermissionLevelRequested, out permissionLevel);
			if (!flag)
			{
				flag = SPAccessRequestsUtility.TryParseValueAsInt(properties.ListItem[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested], out permissionLevel);
			}
			return flag;
		}

		// Token: 0x0600B9B6 RID: 47542 RVA: 0x004B6A5C File Offset: 0x004B4C5C
		private static bool AddUserToSharePointGroup(SPSecurableObject objectRequested, int permissionLevel, int reqForUserId, SPUserCollection users, SPGroupCollection groups)
		{
			if (objectRequested.DoesUserHavePermissions(SPBasePermissions.ManagePermissions) && users != null && groups != null)
			{
				SPGroup byIDNoThrow = groups.GetByIDNoThrow(permissionLevel);
				if (byIDNoThrow != null)
				{
					SPUser byID = users.GetByID(reqForUserId);
					try
					{
						byIDNoThrow.Users.AddUser(byID);
					}
					catch (UnauthorizedAccessException ex)
					{
						if (!byIDNoThrow.CanCurrentUserEditMembership)
						{
							ULS.SendTraceTag(6333189U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "UnauthorizedAccessException occured while adding a user to the SPGroup [id={0}]. User {1} does not have the right permissions for this operation. {2}", new object[] { permissionLevel, byID.LoginName, ex });
						}
						throw;
					}
					if (SPSecurity.CurrentProcessIsSharepointSystemProcess() && Thread.CurrentPrincipal != null && Thread.CurrentPrincipal.Identity != null && (!Thread.CurrentPrincipal.Identity.IsAuthenticated || SPSecurity.IsSystemAccountName(Thread.CurrentPrincipal.Identity.Name)))
					{
						ULS.SendTraceTag(18374801U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "AddUserToSharePointGroup: Setting actor user to be the same as the target for audit: '{0}'. CurrentPrincipalName: '{1}'.", new object[]
						{
							byID.LoginName,
							Thread.CurrentPrincipal.Identity.Name
						});
						SPAuditContext spauditContext = new SPAuditContext();
						spauditContext.EventData.Add("Group", byIDNoThrow.Name);
						spauditContext.CurrentUserName = byID.LoginName;
						spauditContext.CurrentUserKey = byID.SystemUserKey;
						SharePointSharingOperationAuditRecord.WriteItem(SharePointAuditOperation.AddedToGroup, objectRequested, new AffectedPrincipal(byID), spauditContext);
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600B9B7 RID: 47543 RVA: 0x004B6BD0 File Offset: 0x004B4DD0
		private static bool AddUserGivenRoleDefinition(SPSecurableObject objectRequested, int permissionLevel, int reqForUserId, SPUserCollection users, IEnumerable<SPRoleDefinition> roleDefs)
		{
			if (objectRequested.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
			{
				try
				{
					SPRoleDefinition roleDefFromEnumerable = SPAccessRequestsOperationHandler.GetRoleDefFromEnumerable(roleDefs, permissionLevel);
					if (roleDefFromEnumerable != null)
					{
						SPUser byID = users.GetByID(reqForUserId);
						if (byID != null)
						{
							SPRoleAssignment sproleAssignment = new SPRoleAssignment(byID);
							sproleAssignment.RoleDefinitionBindings.Add(roleDefFromEnumerable);
							SPSharingPermissionsHelper.EnsureUniquePermissions(objectRequested, true);
							objectRequested.RoleAssignments.Add(sproleAssignment);
							return true;
						}
					}
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(374351U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception occured while adding a user to the site user role defintions. {0}", new object[] { ex.Message });
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600B9B8 RID: 47544 RVA: 0x004B6C70 File Offset: 0x004B4E70
		private static SPRoleDefinition GetRoleDefFromEnumerable(IEnumerable<SPRoleDefinition> roleDefs, int permissionLevel)
		{
			foreach (SPRoleDefinition sproleDefinition in roleDefs)
			{
				if (sproleDefinition.Id == permissionLevel)
				{
					return sproleDefinition;
				}
			}
			return null;
		}

		// Token: 0x0600B9B9 RID: 47545 RVA: 0x004B6CC4 File Offset: 0x004B4EC4
		private static void CleanUpList(SPCachedItemEventProperties properties)
		{
			SPSite site = properties.Site;
			SPList list = properties.List;
			uint maxItemsPerThrottledOperation = site.WebApplication.MaxItemsPerThrottledOperation;
			if (list.ItemCount > (int)(0.9 * maxItemsPerThrottledOperation))
			{
				ParameterizedThreadStart parameterizedThreadStart = new ParameterizedThreadStart(SPAccessRequestsOperationHandler.CleanUpListIfNeeded);
				new Thread(parameterizedThreadStart)
				{
					IsBackground = true
				}.Start(SPAccessRequestsUtility.GetUrlToPendingRequestsPage(properties.Web, SPAccessRequestsUtility.RequestsPageType.PendingRequestsAndInvitations));
			}
		}

		// Token: 0x0600B9BA RID: 47546 RVA: 0x004B6D30 File Offset: 0x004B4F30
		private static void CleanUpListIfNeeded(object objInfo)
		{
			using (new SPTaskUsageMonitoredScope(null, "SPAccessRequests List Clean Up Scope"))
			{
				string text = (string)objInfo;
				using (SPSite spsite = new SPSite(text))
				{
					using (SPWeb spweb = spsite.OpenWeb())
					{
						SPList list = spweb.GetList(spweb.GetServerRelativeUrlFromUrl(text));
						uint maxItemsPerThrottledOperation = spsite.WebApplication.MaxItemsPerThrottledOperation;
						uint num = 0U;
						try
						{
							Convert.ToUInt32((double)list.ItemCount - 0.7 * maxItemsPerThrottledOperation);
						}
						catch (OverflowException ex)
						{
							ULS.SendTraceTag(2361093U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPAccessRequests.cs::CleanUpListIfNeeded Overflow exception when trying to find items to delete from access requests list. Message was: " + ex.Message);
						}
						if (num > 0U)
						{
							ULS.SendTraceTag(374344U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPAccessRequests.cs::CleanUpListIfNeeded Access Request List clean up started. Trying to delete {0} old items (atmost {1} items at a time.)", new object[] { num, maxItemsPerThrottledOperation });
							while (num > 0U)
							{
								SPQuery spquery = new SPQuery();
								uint num2 = Math.Min(maxItemsPerThrottledOperation, num);
								spquery.RowLimit = num2;
								num -= num2;
								spquery.ViewFields = "<FieldRef Name='ID' />";
								spquery.ViewFieldsOnly = true;
								spquery.Query = string.Format(CultureInfo.InvariantCulture, "<OrderBy><FieldRef Name='{0}' Ascending='TRUE' /></OrderBy>", new object[] { list.Fields[SPBuiltInFieldId.Modified].InternalName });
								int num3 = 0;
								try
								{
									SPListItemCollection items = list.GetItems(spquery);
									int count = items.Count;
									int[] array = new int[count];
									for (int i = 0; i < count; i++)
									{
										SPListItem splistItem = items[i];
										array[i] = splistItem.ID;
									}
									for (int j = 0; j < count; j++)
									{
										SPListItem itemByIdSelectedFields = list.GetItemByIdSelectedFields(array[j], new string[0]);
										itemByIdSelectedFields.Delete();
										num3++;
									}
									list.Update();
								}
								catch (SPException ex2)
								{
									ULS.SendTraceTag(374345U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPAccessRequests.cs::CleanUpListIfNeeded Exception while cleaning up Access Request list. {0}", new object[] { ex2.Message });
								}
								ULS.SendTraceTag(374346U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPAccessRequests.cs::CleanUpListIfNeeded Access Request List cleaned up. Deleted {0} old items.", new object[] { num3 });
							}
							ULS.SendTraceTag(2361094U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPAccessRequests.cs::CleanUpListIfNeeded Access Request List clean up finished.)", new object[] { num, maxItemsPerThrottledOperation });
						}
					}
				}
			}
		}

		// Token: 0x04006DB1 RID: 28081
		private static readonly Guid DoNotCheckEmailSubjectKSId = new Guid("AEE937C5-9764-4C88-9BF5-7F316AB74BCE");
	}
}
