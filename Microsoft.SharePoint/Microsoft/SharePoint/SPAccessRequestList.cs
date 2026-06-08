using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x02001242 RID: 4674
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPAccessRequestList
	{
		// Token: 0x0600B91E RID: 47390 RVA: 0x004B2E4F File Offset: 0x004B104F
		public SPAccessRequestList(SPWeb web, bool createIfAbsent)
			: this(web, createIfAbsent, false)
		{
		}

		// Token: 0x0600B91F RID: 47391 RVA: 0x004B2E5C File Offset: 0x004B105C
		internal SPAccessRequestList(SPWeb web, bool createIfAbsent, bool fixAccessRequestListIfNeeded)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (!web.HasUniqueRoleAssignments)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_CreateFailedWebNotUniquePermissions", new object[0]));
			}
			this.webForList = web;
			bool flag = false;
			bool flag2 = false;
			if (!SPAccessRequestsUtility.TryGetAccessRequestListCore(this.webForList, out this.accessRequestsList, false, out flag))
			{
				flag2 = createIfAbsent;
			}
			else if (fixAccessRequestListIfNeeded)
			{
				this.FixAccessRequestListIfNeeded(this.accessRequestsList);
			}
			if (flag2)
			{
				ULS.SendTraceTag(3549327U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPAccessRequestList::SPAccessRequestList (constructor) - Create Access Request List start.");
				this.accessRequestsList = this.CreateList(flag);
				this.AddWebPartsToDefaultViewPage(this.accessRequestsList);
				this.HideHeroIconOnWebPartViews(this.accessRequestsList);
				ULS.SendTraceTag(3549328U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPAccessRequestList::SPAccessRequestList (constructor) - Create Access Request List success.");
			}
			else if (this.accessRequestsList == null)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_CreateFailedListMissingOnWeb", new object[0]));
			}
			this.ValidateExtendedWelcomeEmailBodyField(this.accessRequestsList);
		}

		// Token: 0x0600B920 RID: 47392 RVA: 0x004B2F70 File Offset: 0x004B1170
		private void ValidateExtendedWelcomeEmailBodyField(SPList list)
		{
			if (!this.extendedWelcomeBodyFlightEnabled)
			{
				this.useExtendedWelcomeBodyField = false;
				return;
			}
			SPField fieldById = list.Fields.GetFieldById(SPAccessRequestsUtility.FieldIds.ExtendedWelcomeEmailBody, false);
			ULS.ShipAssertTag(4825684U, ULSCat.msoulscat_WSS_General, fieldById != null, "ExtendedWelcomeBodyField: ExtendedWelcomeEmailBody field is not found in the Access Control list. This field is expected to be on all Access Control Lists!", new object[0]);
			if (fieldById != null)
			{
				ULS.ShipAssertTag(4825685U, ULSCat.msoulscat_WSS_General, fieldById.Type == SPFieldType.Note, "ExtendedWelcomeBodyField: The AccessRequest list in this web has a ExtendedWelcomeEmailBody field that is not of type Note.  \nIf an OCE ever sees this message because a customer having issues with the access request email message, then one solution you should investgate is to have the customer delete that field.  Then this code should then self-heal by ensuring that the field of the right type is created the next time an access request event happens.  \nweb title=\"{0}\"; Field.Title=\"{1}\"; Field.type=\"{2}\"", new object[]
				{
					list.ParentWeb.Title,
					fieldById.Title,
					fieldById.Type.ToString(CultureInfo.InvariantCulture)
				});
			}
			this.useExtendedWelcomeBodyField = fieldById != null && fieldById.Type == SPFieldType.Note;
		}

		// Token: 0x0600B921 RID: 47393 RVA: 0x004B302C File Offset: 0x004B122C
		internal bool AddPendingRequest(SPWeb web, SPList list, SPListItem item, SPUser reqBy, string message, bool sendWelcomeEmail, string welcomeEmailSubject, string welcomeEmailBody)
		{
			if (reqBy == null)
			{
				throw new ArgumentNullException("reqBy");
			}
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return this.AddPendingRequest(web, list, item, reqBy, reqBy, message, sendWelcomeEmail, welcomeEmailSubject, welcomeEmailBody, null, null, false);
		}

		// Token: 0x0600B922 RID: 47394 RVA: 0x004B3070 File Offset: 0x004B1270
		internal bool AddPendingRequestBulk(SPSecurableObject elevatedSecurable, SPWeb web, SPList list, SPListItem item, SPUser reqBy, IEnumerable<SPUser> users, string message, bool sendWelcomeEmail, string welcomeEmailSubject, string welcomeEmailBody, List<int> accReqUserIds)
		{
			List<string> list2 = new List<string>();
			Dictionary<int, UserRequestPair> dictionary = new Dictionary<int, UserRequestPair>();
			foreach (SPUser spuser in users)
			{
				dictionary[spuser.ID] = new UserRequestPair(spuser, null);
			}
			this.GetExistingAccessRequestBulk(web, list, item, reqBy.ID, dictionary);
			CachedSenderInformation cachedSenderInformation = new CachedSenderInformation();
			bool flag = true;
			bool flag2 = SPSharingEmailHelper.AccessRequestEmailImprovementsEnabled();
			foreach (UserRequestPair userRequestPair in dictionary.Values)
			{
				SPUser user = userRequestPair.User;
				SPListItem request = userRequestPair.Request;
				string text = string.Format(CultureInfo.InvariantCulture, message, new object[] { user.Name });
				if (!SPSharingPermissionsHelper.UserHasPermissions(user, SPBasePermissions.ViewListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts, elevatedSecurable))
				{
					bool flag3 = this.AddPendingRequest(web, list, item, reqBy, user, text, sendWelcomeEmail, welcomeEmailSubject, welcomeEmailBody, cachedSenderInformation, request, true);
					flag = flag && flag3;
					if (flag2)
					{
						if (accReqUserIds != null)
						{
							accReqUserIds.Add(user.ID);
						}
						if (flag3)
						{
							list2.Add(user.Name);
						}
						else
						{
							ULS.SendTraceTag(6107919U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to add a pending access request for: {0}" + user.LoginName);
						}
					}
				}
				else
				{
					ULS.SendTraceTag(588285125U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddPendingRequestBulk: the user has reader permission already so skip creating new access request");
				}
			}
			if (list2.Count > 0 && flag2)
			{
				SPSharingEmailHelper.SendSharerAccessRequestListEmail(elevatedSecurable, web, reqBy, list2);
			}
			return flag;
		}

		// Token: 0x0600B923 RID: 47395 RVA: 0x004B3228 File Offset: 0x004B1428
		internal bool AddPendingRequest(SPWeb web, SPList list, SPListItem item, SPUser reqBy, SPUser reqFor, string message, bool sendWelcomeEmail, string welcomeEmailSubject, string welcomeEmailBody, CachedSenderInformation senderInformation = null, SPListItem cachedRequest = null, bool useCachedRequest = false)
		{
			if (reqBy == null)
			{
				throw new ArgumentNullException("reqBy");
			}
			if (reqFor == null)
			{
				throw new ArgumentNullException("reqFor");
			}
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return this.AddPendingRequestCore(web, list, item, reqBy, reqFor, message, sendWelcomeEmail, welcomeEmailSubject, welcomeEmailBody, senderInformation, cachedRequest, useCachedRequest);
		}

		// Token: 0x0600B924 RID: 47396 RVA: 0x004B327C File Offset: 0x004B147C
		internal bool CheckIfAnyRequestsArePending()
		{
			SPList splist;
			if (SPAccessRequestsUtility.TryGetAccessRequestList(this.webForList, out splist))
			{
				string internalName = splist.Fields[SPAccessRequestsUtility.FieldIds.Status].InternalName;
				string internalName2 = splist.Fields[SPAccessRequestsUtility.FieldIds.IsInvitation].InternalName;
				SPQuery spquery = new SPQuery();
				spquery.RowLimit = 1U;
				spquery.ViewFieldsOnly = true;
				spquery.ViewFields = "<FieldRef Name='ID' />";
				spquery.Query = string.Format(CultureInfo.InvariantCulture, SPAccessRequestsUtility.Strings.camlWhereClause2, new object[] { internalName, "Integer", 0, internalName2, "Boolean", "FALSE" });
				try
				{
					SPListItemCollection items = splist.GetItems(spquery);
					if (items.Count > 0)
					{
						return true;
					}
				}
				catch (SPQueryThrottledException ex)
				{
					ULS.SendTraceTag(19441235U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPQueryThrottledException: {0}. Query used was {1}", new object[] { ex.Message, spquery.Query });
					return true;
				}
				catch (SPException ex2)
				{
					ULS.SendTraceTag(374302U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPException while querying access request list {0}. Query used was {1}", new object[] { ex2.Message, spquery.Query });
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(19441236U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception while querying access request list {0}. Query used was {1}", new object[] { ex3.Message, spquery.Query });
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600B925 RID: 47397 RVA: 0x004B3434 File Offset: 0x004B1634
		internal void GetExistingAccessRequestBulk(SPWeb reqWeb, SPList reqList, SPListItem reqItem, int reqByUserId, Dictionary<int, UserRequestPair> accessRequestsForUsers)
		{
			SPAccessRequestsUtility.GetExistingAccessRequestBulk(this.accessRequestsList, reqWeb, reqList, reqItem, reqByUserId, accessRequestsForUsers);
		}

		// Token: 0x0600B926 RID: 47398 RVA: 0x004B3448 File Offset: 0x004B1648
		internal IEnumerable<SPInvitationCreationResult> AddPendingInvitation(SPWeb webForInvite, SPUser invitedBy, List<string> toEmailAddress, SPGroup group, SPRoleDefinition roleDef, string emailSubject, string emailCustomMessage, bool propagateAcl = false, CachedSenderInformation senderInformation = null, bool sendServerManagedNotification = true)
		{
			if (webForInvite == null)
			{
				throw new ArgumentNullException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_ArgumentNullMessage", new object[0]));
			}
			return this.AddPendingInvitationCore(webForInvite, null, null, invitedBy, toEmailAddress, group, roleDef, false, emailSubject, emailCustomMessage, propagateAcl, senderInformation, sendServerManagedNotification);
		}

		// Token: 0x0600B927 RID: 47399 RVA: 0x004B3490 File Offset: 0x004B1690
		internal IEnumerable<SPInvitationCreationResult> AddPendingInvitation(SPList listForInvite, SPUser invitedBy, List<string> toEmailAddress, SPGroup group, SPRoleDefinition roleDef, string emailSubject, string emailCustomMessage, CachedSenderInformation senderInformation = null, bool sendServerManagedNotification = true)
		{
			if (listForInvite == null)
			{
				throw new ArgumentNullException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_ArgumentNullMessage", new object[0]));
			}
			return this.AddPendingInvitationCore(listForInvite.ParentWeb, listForInvite, null, invitedBy, toEmailAddress, group, roleDef, false, emailSubject, emailCustomMessage, false, senderInformation, sendServerManagedNotification);
		}

		// Token: 0x0600B928 RID: 47400 RVA: 0x004B34DC File Offset: 0x004B16DC
		internal IEnumerable<SPInvitationCreationResult> AddPendingInvitation(SPListItem itemForInvite, SPUser invitedBy, List<string> toEmailAddress, SPGroup group, SPRoleDefinition roleDef, bool includeAnonymousLink, string emailSubject, string emailCustomMessage, CachedSenderInformation senderInformation = null, bool sendServerManagedNotification = true)
		{
			return this.AddPendingInvitation(itemForInvite, invitedBy, toEmailAddress, group, roleDef, includeAnonymousLink, false, emailSubject, emailCustomMessage, senderInformation, sendServerManagedNotification);
		}

		// Token: 0x0600B929 RID: 47401 RVA: 0x004B3504 File Offset: 0x004B1704
		internal IEnumerable<SPInvitationCreationResult> AddPendingInvitation(SPListItem itemForInvite, SPUser invitedBy, List<string> toEmailAddress, SPGroup group, SPRoleDefinition roleDef, bool includeAnonymousLink, bool useStandardRolesIfAvailable, string emailSubject, string emailCustomMessage, CachedSenderInformation senderInformation = null, bool sendServerManagedNotification = true)
		{
			if (itemForInvite == null)
			{
				throw new ArgumentNullException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_ArgumentNullMessage", new object[0]));
			}
			return this.AddPendingInvitationCore(itemForInvite.Web, itemForInvite.ParentList, itemForInvite, invitedBy, toEmailAddress, group, roleDef, includeAnonymousLink, useStandardRolesIfAvailable, emailSubject, emailCustomMessage, senderInformation, false, sendServerManagedNotification);
		}

		// Token: 0x0600B92A RID: 47402 RVA: 0x004B3558 File Offset: 0x004B1758
		internal IEnumerable<SPInvitationCreationResult> AddPendingInvitation(SPWeb webForInvite, SPList listForInvite, SPListItem itemForInvite, SPUser invitedBy, List<string> toEmailAddress, SPGroup group, SPRoleDefinition roleDef, bool includeAnonymousLink, string emailSubject, string emailCustomMessage, CachedSenderInformation senderInformation = null, bool sendServerManagedNotification = true)
		{
			return this.AddPendingInvitation(webForInvite, listForInvite, itemForInvite, invitedBy, toEmailAddress, group, roleDef, includeAnonymousLink, false, emailSubject, emailCustomMessage, false, senderInformation, sendServerManagedNotification);
		}

		// Token: 0x0600B92B RID: 47403 RVA: 0x004B3584 File Offset: 0x004B1784
		internal IEnumerable<SPInvitationCreationResult> AddPendingInvitation(SPWeb webForInvite, SPList listForInvite, SPListItem itemForInvite, SPUser invitedBy, List<string> toEmailAddress, SPGroup group, SPRoleDefinition roleDef, bool includeAnonymousLink, bool useStandardRolesIfAvailable, string emailSubject, string emailCustomMessage, bool propagateAcl = false, CachedSenderInformation senderInformation = null, bool sendServerManagedNotification = true)
		{
			if (webForInvite == null)
			{
				throw new ArgumentNullException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_ArgumentNullMessage", new object[0]));
			}
			return this.AddPendingInvitationCore(webForInvite, listForInvite, itemForInvite, invitedBy, toEmailAddress, group, roleDef, includeAnonymousLink, useStandardRolesIfAvailable, emailSubject, emailCustomMessage, senderInformation, propagateAcl, sendServerManagedNotification);
		}

		// Token: 0x0600B92C RID: 47404 RVA: 0x004B35CE File Offset: 0x004B17CE
		internal bool TryGetPendingInvitation(string inviteForEmail, SPUser reqBy, SPWeb web, out SPListItem retItem)
		{
			return this.TryGetPendingInvitationCore(inviteForEmail, reqBy, web, null, null, out retItem);
		}

		// Token: 0x0600B92D RID: 47405 RVA: 0x004B35DD File Offset: 0x004B17DD
		internal bool TryGetPendingInvitation(string inviteForEmail, SPUser reqBy, SPList list, out SPListItem retItem)
		{
			return this.TryGetPendingInvitationCore(inviteForEmail, reqBy, list.ParentWeb, list, null, out retItem);
		}

		// Token: 0x0600B92E RID: 47406 RVA: 0x004B35F1 File Offset: 0x004B17F1
		internal bool TryGetPendingInvitation(string inviteForEmail, SPUser reqBy, SPListItem item, out SPListItem retItem)
		{
			return this.TryGetPendingInvitationCore(inviteForEmail, reqBy, item.Web, null, item, out retItem);
		}

		// Token: 0x0600B92F RID: 47407 RVA: 0x004B3605 File Offset: 0x004B1805
		internal bool TryGetPendingInvitation(Guid reqId, out SPListItem retItem)
		{
			return SPAccessRequestsUtility.TryGetPendingInvitation(this.webForList, reqId, out retItem);
		}

		// Token: 0x0600B930 RID: 47408 RVA: 0x004B3614 File Offset: 0x004B1814
		internal bool AcceptInvitation(Guid reqid, SPUser guestUser)
		{
			ULS.SendTraceTag(3549329U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPAccessRequestList::AcceptInvitation - Accept external invitation start.");
			bool flag = SPAccessRequestsUtility.AcceptInvitation(this.webForList, reqid, guestUser, false);
			if (flag)
			{
				ULS.SendTraceTag(3549330U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPAccessRequestList::AcceptInvitation - Accept external invitation success.");
			}
			return flag;
		}

		// Token: 0x0600B931 RID: 47409 RVA: 0x004B3660 File Offset: 0x004B1860
		private bool AddPendingRequestCore(SPWeb web, SPList list, SPListItem item, SPUser reqBy, SPUser reqFor, string message, bool sendWelcomeEmail, string welcomeEmailSubject, string welcomeEmailBody, CachedSenderInformation senderInformation, SPListItem cachedRequest = null, bool useCachedRequest = false)
		{
			if (!this.webForList.RequestAccessEnabled)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_AccessRequestNotEnabled", new object[0]));
			}
			if (web != null && list == null && item == null && web.WebTemplateId == 21)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_ODBAccessDenied", new object[0]));
			}
			if (list != null && item == null && list.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_ODBAccessDenied", new object[0]));
			}
			if (reqBy.IsShareByLinkGuestUser)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_AnonymousGuestUserCanNotCreateAccessRequest", new object[0]));
			}
			if (reqFor.IsShareByLinkGuestUser)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_AnonymousGuestUserCanNotBeAccessRequestTarget", new object[0]));
			}
			if (reqBy.IsEmailAuthenticationGuestUser)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_EmailAuthGuestUserCanNotCreateAccessRequest", new object[0]));
			}
			if (reqFor.IsEmailAuthenticationGuestUser)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_EmailAuthGuestUserCanNotBeAccessRequestTarget", new object[0]));
			}
			bool flag = false;
			SPListItem splistItem;
			bool flag2;
			if (useCachedRequest)
			{
				splistItem = cachedRequest;
				flag2 = splistItem != null;
			}
			else
			{
				flag2 = SPAccessRequestsUtility.TryGetExistingAccessRequest(this.accessRequestsList, web, list, item, reqBy.ID, reqFor.ID, null, false, out splistItem);
			}
			if (flag2)
			{
				flag = (int)splistItem[SPAccessRequestsUtility.FieldIds.Status] == 1;
			}
			bool flag3 = !flag2 || flag;
			if (flag3)
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPAccessRequest.AddPendingRequestCore", TaggingUtilities.ReserveTag(25208207U), TaggingUtilities.ReserveTag(25208208U), TaggingUtilities.ReserveTag(25208209U), SPComponentId.Sharing, SPFeatureId.Sharing_AccessRequest, SPOperationId.Sharing_AccessRequest_AddNewAccessRequests, SPLogType.Engagement, null))
				{
					if (this.AddRequest(web, list, item, reqBy, reqFor, null, null, null, AnonymousLinkType.None, message, sendWelcomeEmail, welcomeEmailSubject, welcomeEmailBody, SPAccessRequestList.AccessRequestType.Requests, senderInformation))
					{
						spreliabilityMonitor.Success(null);
						return true;
					}
					return false;
				}
			}
			return this.HandleExistingRequest(splistItem, message);
		}

		// Token: 0x0600B932 RID: 47410 RVA: 0x004B3878 File Offset: 0x004B1A78
		private bool HandleExistingRequest(SPListItem item, string message)
		{
			bool flag = false;
			int num = -1;
			bool flag2 = SPAccessRequestsUtility.TryParseValueAsInt(item[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested], out num);
			try
			{
				SPAccessRequests.ChangeRequestStatus(item.ID, 0, message, (string)item[SPAccessRequestsUtility.FieldIds.PermissionType], flag2 ? num : (-1), item.Web, true, SPAccessRequestsUtility.StatusChangeActionSource.General);
				flag = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2414682U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, ex.Message);
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600B933 RID: 47411 RVA: 0x004B38FC File Offset: 0x004B1AFC
		private bool AddRequest(SPWeb web, SPList list, SPListItem item, SPUser reqBy, SPUser reqFor, string externalUserEmail, SPRoleDefinition roleDef, SPGroup group, AnonymousLinkType anonymousLinkType, string message, bool sendWelcomeEmail, string welcomeEmailSubject, string welcomeEmailBody, SPAccessRequestList.AccessRequestType accReqType, CachedSenderInformation senderInformation)
		{
			Uri uri = null;
			return this.AddRequest(web, list, item, reqBy, reqFor, externalUserEmail, roleDef, group, anonymousLinkType, message, sendWelcomeEmail, welcomeEmailSubject, welcomeEmailBody, accReqType, senderInformation, out uri, false, false);
		}

		// Token: 0x0600B934 RID: 47412 RVA: 0x004B3930 File Offset: 0x004B1B30
		private bool AddRequest(SPWeb web, SPList list, SPListItem item, SPUser reqBy, SPUser reqFor, string externalUserEmail, SPRoleDefinition roleDef, SPGroup group, AnonymousLinkType anonymousLinkType, string message, bool sendWelcomeEmail, string welcomeEmailSubject, string welcomeEmailBody, SPAccessRequestList.AccessRequestType accReqType, CachedSenderInformation senderInformation, out Uri invitationLink, bool propagateAcl = false, bool canSendReminderIfEnabled = false)
		{
			invitationLink = null;
			string loginName = reqBy.LoginName;
			string name = reqBy.Name;
			int id = reqBy.ID;
			string text = string.Empty;
			string text2;
			string text3;
			int num;
			if (reqFor != null)
			{
				text2 = reqFor.LoginName;
				text3 = reqFor.Name;
				num = reqFor.ID;
			}
			else
			{
				text2 = externalUserEmail;
				text3 = externalUserEmail;
				num = -1;
			}
			bool flag = false;
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalUserPropagateAcl))
			{
				flag = SPSharingEmailHelper.UpgradeAccessRequestList(this.accessRequestsList, "PropagateAcl");
				if (flag)
				{
					ULS.SendTraceTag(18666833U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddRequest: Upgrade Access Request list to add the field {0} has succeeded", new object[] { "PropagateAcl" });
				}
				else
				{
					ULS.SendTraceTag(18666834U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddRequest: Upgrade Access Request list to add the field {0} has failed", new object[] { "PropagateAcl" });
				}
			}
			SPListItem splistItem = null;
			try
			{
				ULS.SendTraceTag(374303U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding a pending request for user {0}", new object[] { loginName });
				splistItem = this.accessRequestsList.Items.Add();
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(374304U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception while trying to add a request in the Access Request list. {0}", new object[] { ex.Message });
			}
			if (splistItem == null)
			{
				ULS.SendTraceTag(374305U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The Access Request list is null or the item wasn't added. {0}", new object[] { web.Url });
				return false;
			}
			if (flag && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalUserPropagateAcl))
			{
				splistItem["PropagateAcl"] = propagateAcl;
			}
			splistItem["Title"] = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_NewItemTitleFormat", new object[] { name, text3 });
			splistItem[SPAccessRequestsUtility.FieldIds.RequestId] = Guid.NewGuid();
			this.SetObjRequestedProperties(web, list, item, splistItem);
			splistItem[SPAccessRequestsUtility.FieldIds.RequestedBy] = loginName;
			try
			{
				splistItem[SPAccessRequestsUtility.FieldIds.RequestedByUserId] = id;
			}
			catch (SPException ex2)
			{
				ULS.SendTraceTag(374306U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, ex2.Message);
			}
			splistItem[SPAccessRequestsUtility.FieldIds.RequestedByDisplayName] = name;
			splistItem[SPAccessRequestsUtility.FieldIds.RequestedFor] = text2;
			try
			{
				splistItem[SPAccessRequestsUtility.FieldIds.RequestedForUserId] = num;
			}
			catch (SPException ex3)
			{
				ULS.SendTraceTag(374307U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, ex3.Message);
			}
			splistItem[SPAccessRequestsUtility.FieldIds.RequestedForDisplayName] = text3;
			splistItem[SPAccessRequestsUtility.FieldIds.Status] = 0;
			splistItem[SPAccessRequestsUtility.FieldIds.Expires] = SPAccessRequestsUtility.GetExpiryDateForInvitations();
			if (accReqType == SPAccessRequestList.AccessRequestType.Invitations)
			{
				SPAccessRequestList.UpdateInvitationPermissions(splistItem, roleDef, group, anonymousLinkType, out text);
			}
			else
			{
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessRequestBug1909149))
				{
					SPSecurableObject requestedSecurable = this.GetRequestedSecurable(web, list, item);
					this.UpdateRequestPermissions(splistItem, this.webForList, requestedSecurable, reqFor, out text);
				}
				else if (!SPSharingPermissionsHelper.UserHasPermissions(reqFor, SPBasePermissions.ViewPages, this.webForList))
				{
					SPGroup defaultMemberGroup = SPAccessRequestList.GetDefaultMemberGroup(web);
					if (defaultMemberGroup != null && item == null && list == null)
					{
						splistItem[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested] = defaultMemberGroup.ID;
						splistItem[SPAccessRequestsUtility.FieldIds.PermissionType] = SPAccessRequestsUtility.Strings.sharePointGroup;
						text = defaultMemberGroup.Name;
					}
					else
					{
						int num2;
						SPSharingPermissionsHelper.GetAssociatedRoleDefinitions(this.webForList, out num2);
						splistItem[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested] = num2;
						splistItem[SPAccessRequestsUtility.FieldIds.PermissionType] = SPAccessRequestsUtility.Strings.roleDefinition;
					}
				}
				else
				{
					splistItem[SPAccessRequestsUtility.FieldIds.PermissionType] = SPAccessRequestsUtility.Strings.sharePointGroup;
				}
				splistItem[SPAccessRequestsUtility.FieldIds.AnonymousLinkType] = AnonymousLinkType.None.ToString();
			}
			if (accReqType == SPAccessRequestList.AccessRequestType.Invitations && reqFor == null)
			{
				SPUserEngagement.WriteLog("ShareItemsExternally", new Dictionary<string, object> { 
				{
					"InvitationId",
					splistItem[SPAccessRequestsUtility.FieldIds.RequestId]
				} });
			}
			splistItem[SPAccessRequestsUtility.FieldIds.SendWelcomeEmail] = sendWelcomeEmail;
			if (sendWelcomeEmail)
			{
				splistItem[SPAccessRequestsUtility.FieldIds.WelcomeEmailSubject] = welcomeEmailSubject;
				if (this.extendedWelcomeBodyFlightEnabled)
				{
					splistItem[SPAccessRequestsUtility.FieldIds.WelcomeEmailBody] = this.TrimToFitTextField(welcomeEmailBody);
					if (this.useExtendedWelcomeBodyField)
					{
						splistItem[SPAccessRequestsUtility.FieldIds.ExtendedWelcomeEmailBody] = welcomeEmailBody;
					}
				}
				else
				{
					splistItem[SPAccessRequestsUtility.FieldIds.WelcomeEmailBody] = welcomeEmailBody;
				}
			}
			if (!string.IsNullOrWhiteSpace(message))
			{
				splistItem[SPAccessRequestsUtility.FieldIds.Conversation] = message;
			}
			bool flag2 = accReqType == SPAccessRequestList.AccessRequestType.Invitations;
			splistItem[SPAccessRequestsUtility.FieldIds.IsInvitation] = flag2;
			splistItem.Update();
			SPCachedItemEventProperties spcachedItemEventProperties = new SPCachedItemEventProperties(splistItem);
			spcachedItemEventProperties.Site = this.accessRequestsList.ParentWeb.Site;
			spcachedItemEventProperties.Web = this.accessRequestsList.ParentWeb;
			spcachedItemEventProperties.List = this.accessRequestsList;
			spcachedItemEventProperties.RequestedBy = reqBy;
			spcachedItemEventProperties.RequestedFor = reqFor;
			spcachedItemEventProperties.SendInvitationEmail = sendWelcomeEmail;
			if (senderInformation != null && senderInformation.SenderInfoCached)
			{
				spcachedItemEventProperties.CacheSenderInfo(senderInformation.SenderFullName, senderInformation.SenderPictureUrl);
			}
			spcachedItemEventProperties.PropagateAcl = propagateAcl;
			spcachedItemEventProperties.AfterProperties[SPAccessRequestsUtility.FieldIds.ExtendedWelcomeEmailBody] = welcomeEmailBody;
			spcachedItemEventProperties.CanSendReminderIfEnabled = canSendReminderIfEnabled;
			SPAccessRequestsOperationHandler.ItemAddedHandler(spcachedItemEventProperties);
			if (flag2 && SPSharingEmailHelper.ReturnInvitationLinkFeatureEnabled())
			{
				if (!SPSharingEmailHelper.TryGetInvitationLink(spcachedItemEventProperties, out invitationLink))
				{
					ULS.SendTraceTag(4486856U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not get Invitation link.");
				}
				else
				{
					ULS.SendTraceTag(4486857U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Retrieved invitation link '{0}'.", new object[] { invitationLink });
				}
			}
			if (senderInformation != null && spcachedItemEventProperties.SenderInfoCached)
			{
				senderInformation.CacheSenderInfo(spcachedItemEventProperties.SenderFullName, spcachedItemEventProperties.SenderPictureUrl);
			}
			SPSecurableObject requestedSecurable2 = this.GetRequestedSecurable(web, list, item);
			this.AuditNewAcessRequestItem(requestedSecurable2, splistItem, reqFor, text2, text);
			return true;
		}

		// Token: 0x0600B935 RID: 47413 RVA: 0x004B3F30 File Offset: 0x004B2130
		private void AuditNewAcessRequestItem(SPSecurableObject requestedSecurable, SPListItem newRequest, SPUser affectedPrincipal, string affectedPrincipalLoginName, string newPermissionString)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			if (requestedSecurable == null)
			{
				ULS.SendTraceTag(17326223U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditNewAcessRequestItem: Requested object is null.");
				return;
			}
			if (newRequest == null)
			{
				ULS.SendTraceTag(17326224U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditNewAcessRequestItem: Access request item is null.");
				return;
			}
			try
			{
				bool flag;
				if (!SPAccessRequestsUtility.TryGetRequestItemFieldBool(newRequest, SPAccessRequestsUtility.FieldIds.IsInvitation, out flag))
				{
					ULS.SendTraceTag(17326225U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditNewAcessRequestItem: Could not determine the type of the request.");
				}
				else
				{
					Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation sharePointAuditOperation = (flag ? Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingInvitationCreated : Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AccessRequestCreated);
					if (!SPAuditLog.ShouldSuppressAuditOperation(sharePointAuditOperation))
					{
						SPAuditContext spauditContext = new SPAuditContext();
						string requestItemFieldString = SPAccessRequestsUtility.GetRequestItemFieldString(newRequest, SPAccessRequestsUtility.FieldIds.PermissionType);
						if (!string.IsNullOrEmpty(requestItemFieldString))
						{
							if (string.IsNullOrEmpty(newPermissionString))
							{
								newPermissionString = "N/A";
							}
							spauditContext.EventData.Add("Sharing level", newPermissionString);
						}
						string requestItemFieldString2 = SPAccessRequestsUtility.GetRequestItemFieldString(newRequest, SPAccessRequestsUtility.FieldIds.Expires);
						spauditContext.EventData.Add("ExpirationDate", requestItemFieldString2);
						spauditContext.SetCurrentUserAsOriginatingUser();
						if (affectedPrincipal != null)
						{
							Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointSharingOperationAuditRecord.WriteItem(sharePointAuditOperation, requestedSecurable, affectedPrincipal, spauditContext);
						}
						else if (!string.IsNullOrEmpty(affectedPrincipalLoginName))
						{
							Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType targetUserOrGroupType = Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType.Guest;
							Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointSharingOperationAuditRecord.WriteItem(sharePointAuditOperation, requestedSecurable, new AffectedPrincipal(affectedPrincipalLoginName, targetUserOrGroupType), spauditContext);
						}
						else
						{
							ULS.SendTraceTag(17326226U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditNewAcessRequestItem: Invalid affected principal.");
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17326227U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditNewAcessRequestItem: Exception encountered while attempting to audit. Exception: '{0}'.", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0600B936 RID: 47414 RVA: 0x004B40A0 File Offset: 0x004B22A0
		private void UpdateRequestPermissions(SPListItem newRequest, SPWeb mainWebSite, SPSecurableObject requestedSecurable, SPUser reqFor, out string permissionLevelRequestedString)
		{
			SPRoleDefinition sproleDefinition = null;
			permissionLevelRequestedString = string.Empty;
			SPWeb spweb = requestedSecurable as SPWeb;
			SPBasePermissions spbasePermissions;
			if (spweb != null)
			{
				spbasePermissions = SPBasePermissions.ViewPages;
			}
			else
			{
				sproleDefinition = SPSharingPermissionsHelper.GetAssociatedDefaultRoleDefinition(mainWebSite, false);
				spbasePermissions = ((sproleDefinition != null) ? sproleDefinition.BasePermissions : SPBasePermissions.EmptyMask);
			}
			if (this.UserHasBasePermissionsToSecurable(reqFor, requestedSecurable, spbasePermissions))
			{
				newRequest[SPAccessRequestsUtility.FieldIds.PermissionType] = ((spweb != null) ? SPAccessRequestsUtility.Strings.sharePointGroup : SPAccessRequestsUtility.Strings.roleDefinition);
				return;
			}
			SPGroup defaultMemberGroup = SPAccessRequestList.GetDefaultMemberGroup(mainWebSite);
			if (defaultMemberGroup != null)
			{
				newRequest[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested] = defaultMemberGroup.ID;
				newRequest[SPAccessRequestsUtility.FieldIds.PermissionType] = SPAccessRequestsUtility.Strings.sharePointGroup;
				permissionLevelRequestedString = defaultMemberGroup.Name;
				return;
			}
			newRequest[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested] = sproleDefinition.Id;
			newRequest[SPAccessRequestsUtility.FieldIds.PermissionType] = SPAccessRequestsUtility.Strings.roleDefinition;
			permissionLevelRequestedString = sproleDefinition.Name;
		}

		// Token: 0x0600B937 RID: 47415 RVA: 0x004B4178 File Offset: 0x004B2378
		private bool UserHasBasePermissionsToSecurable(SPUser reqFor, SPSecurableObject securable, SPBasePermissions basePermissions)
		{
			bool flag;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
			{
				flag = basePermissions == SPBasePermissions.EmptyMask || SPSharingPermissionsHelper.UserHasPermissions(reqFor, basePermissions, securable);
			}
			return flag;
		}

		// Token: 0x0600B938 RID: 47416 RVA: 0x004B41C4 File Offset: 0x004B23C4
		private SPSecurableObject GetRequestedSecurable(SPWeb web, SPList list, SPListItem item)
		{
			SPSecurableObject spsecurableObject;
			if (item != null)
			{
				spsecurableObject = item;
			}
			else if (list != null)
			{
				spsecurableObject = list;
			}
			else
			{
				spsecurableObject = web;
			}
			return spsecurableObject;
		}

		// Token: 0x0600B939 RID: 47417 RVA: 0x004B41E4 File Offset: 0x004B23E4
		private void SetObjRequestedProperties(SPWeb web, SPList list, SPListItem item, SPListItem newRequest)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			Guid empty3 = Guid.Empty;
			Guid empty4 = Guid.Empty;
			string text;
			string text2;
			SPAccessRequestsUtility.GetObjectReqDetails(this.accessRequestsList, web, list, item, out empty, out empty2, out empty3, out empty4, out text, out text2);
			newRequest[SPAccessRequestsUtility.FieldIds.ListItemId] = empty4;
			newRequest[SPAccessRequestsUtility.FieldIds.ListId] = empty3;
			newRequest[SPAccessRequestsUtility.FieldIds.InheritingRequestedWebId] = empty;
			newRequest[SPAccessRequestsUtility.FieldIds.RequestedWebID] = empty2;
			if (!SPKillSwitch.IsActivated(SPAccessRequestList.UseSPFieldUrlValueForReqObjUrl_KillSwitchId, "08/30/2017", "UseSPFieldUrlValueForReqObjUrl_KillSwitch"))
			{
				SPFieldUrlValue spfieldUrlValue = new SPFieldUrlValue();
				spfieldUrlValue.Url = text;
				newRequest[SPAccessRequestsUtility.FieldIds.RequestedObjectUrl] = spfieldUrlValue.ToString();
			}
			else
			{
				newRequest[SPAccessRequestsUtility.FieldIds.RequestedObjectUrl] = text;
			}
			newRequest[SPAccessRequestsUtility.FieldIds.RequestedObjectTitle] = text2;
		}

		// Token: 0x0600B93A RID: 47418 RVA: 0x004B42D0 File Offset: 0x004B24D0
		private SPList CreateList(bool appendGuidToListName)
		{
			CultureInfo cultureInfo = ((this.webForList.UICulture != null) ? this.webForList.UICulture : CultureInfo.CurrentCulture);
			string text = SPResource.GetString(cultureInfo, "AccessRequestList_ListName", new object[0]);
			text = (appendGuidToListName ? (text + Guid.NewGuid().ToString("N")) : text);
			Guid guid = this.webForList.Lists.Add(text, SPResource.GetString(cultureInfo, "AccessRequestList_ListDescription", new object[0]), SPListTemplateType.AccessRequest);
			SPList splist = this.webForList.Lists[guid];
			SPAccessRequestList.AddSecurityEventReceiver(this.webForList);
			SPAccessRequestsUtility.SetupAccReqIdsInPropertyBag(this.webForList, splist);
			SPAccessRequestList.SetListProperties(splist);
			this.AclListToOwners(splist);
			SPAccessRequestList.AddIndicesToList(splist, true);
			splist.Update();
			this.webForList.Update();
			return splist;
		}

		// Token: 0x0600B93B RID: 47419 RVA: 0x004B43AC File Offset: 0x004B25AC
		private void FixAccessRequestListIfNeeded(SPList list)
		{
			try
			{
				bool flag = true;
				bool flag2 = false;
				bool flag3 = SPAccessRequestList.SetListProperties(list);
				string text = string.Empty;
				int num = 0;
				foreach (object obj in this.webForList.EventReceivers)
				{
					SPEventReceiverDefinition speventReceiverDefinition = (SPEventReceiverDefinition)obj;
					if (speventReceiverDefinition.Class == typeof(AccessRequestsSecurityEventReceiver).FullName)
					{
						flag = false;
						break;
					}
				}
				if (list.HasUniqueRoleAssignments)
				{
					if (list.ParentWeb.AssociatedOwnerGroup != null && list.RoleAssignments.TryGetByPrincipalId(list.ParentWeb.AssociatedOwnerGroup.ID) == null)
					{
						flag2 = true;
						text = "RoleAssignmentMissing";
						num = list.RoleAssignments.Count;
						ULS.SendTraceTag(18461453U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequest:FixAccessRequestListIfNeeded(): Need to ACL owner group. Current list role assignments count: [{0}].", new object[] { num });
					}
				}
				else
				{
					flag2 = true;
					text = "NoUniqueRoleAssignments";
				}
				bool flag4 = SPAccessRequestList.AddIndicesToList(list, false);
				bool flag5 = list.DefaultView != null && this.AddWebPartsToDefaultViewPage(list);
				if (flag5 || flag3 || flag2 || flag4 || flag)
				{
					ULS.SendTraceTag(18356319U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPAccessRequest:FixAccessRequestListIfNeeded(): Detected a list in bad state. AddedDefaultWebParts[{0}]. ListPropertiesSet: [{1}]. NeedToAclOwnerGroup: [{2}]. AddedIndices: [{3}]. WebTemplateId: [{4}]. AddSecurityEventReceiver: [{5}].", new object[]
					{
						flag5,
						flag3,
						text,
						flag4,
						this.webForList.WebTemplateId,
						flag
					});
					Dictionary<string, object> dictionary = new Dictionary<string, object>
					{
						{ "addedDefaultWebParts", flag5 },
						{ "listPropertiesSet", flag3 },
						{ "needToAclOwnerGroup", text },
						{ "addedIndices", flag4 },
						{
							"webTemplateId",
							this.webForList.WebTemplateId
						},
						{ "addSecurityEventReceiver", flag },
						{ "listRoleAssignmentCount", num }
					};
					using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWeb.FixAccessRequestListIfNeeded", TaggingUtilities.ReserveTag(18356320U), TaggingUtilities.ReserveTag(18356321U), TaggingUtilities.ReserveTag(18356322U), SPLogType.Engagement, dictionary))
					{
						try
						{
							if (flag)
							{
								SPAccessRequestList.AddSecurityEventReceiver(this.webForList);
							}
							if (flag2)
							{
								this.AclListToOwners(list);
							}
							if (flag3 || flag2 || flag4)
							{
								list.Update();
							}
							if (flag5)
							{
								this.HideHeroIconOnWebPartViews(list);
							}
							spreliabilityMonitor.Success(null);
						}
						catch (SPException ex)
						{
							if (ex.ErrorCode == -2130575305)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18678239U), ex, null);
							}
							else
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18678240U), ex, null);
							}
							throw;
						}
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(18356323U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPAccessRequest:FixAccessRequestListIfNeeded(): Exception ocurred while trying to fix access request list. Site Id: [{0}]. Web Id: [{1}]. SiteSubscriptionId: [{2}]. Exception: {3}", new object[]
				{
					this.webForList.Site.ID,
					this.webForList.ID,
					(this.webForList.Site.SiteSubscription != null && this.webForList.Site.SiteSubscription.Id != null) ? this.webForList.Site.SiteSubscription.Id.ToString() : string.Empty,
					ex2
				});
			}
		}

		// Token: 0x0600B93C RID: 47420 RVA: 0x004B47A0 File Offset: 0x004B29A0
		private void AclListToOwners(SPList list)
		{
			SPGroup associatedOwnerGroup = this.webForList.AssociatedOwnerGroup;
			SPSharingPermissionsHelper.EnsureUniquePermissions(list, false);
			if (associatedOwnerGroup != null)
			{
				SPRoleAssignment sproleAssignment = new SPRoleAssignment(associatedOwnerGroup);
				SPRoleDefinition byType = this.webForList.RoleDefinitions.GetByType(SPRoleType.Administrator);
				sproleAssignment.RoleDefinitionBindings.Add(byType);
				list.RoleAssignments.Add(sproleAssignment);
				return;
			}
			ULS.SendTraceTag(624012U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "There is no associated owners group on {0} so the access request list is accessible only by site owner.", new object[] { this.webForList.Url });
		}

		// Token: 0x0600B93D RID: 47421 RVA: 0x004B4824 File Offset: 0x004B2A24
		private static bool SetListProperties(SPList list)
		{
			bool flag = false;
			if (!list.Hidden)
			{
				list.Hidden = true;
				flag = true;
			}
			if (list.ReadSecurity != 1)
			{
				list.ReadSecurity = 1;
				flag = true;
			}
			if (list.WriteSecurity != 1)
			{
				list.WriteSecurity = 1;
				flag = true;
			}
			if (list.RequestAccessEnabled)
			{
				list.RequestAccessEnabled = false;
				flag = true;
			}
			if (!list.NoCrawl)
			{
				list.NoCrawl = true;
				flag = true;
			}
			if (!list.DisableGridEditing)
			{
				list.DisableGridEditing = true;
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600B93E RID: 47422 RVA: 0x004B489C File Offset: 0x004B2A9C
		private static bool AddIndicesToList(SPList list, bool isNewList)
		{
			bool flag = false;
			try
			{
				if (!isNewList && ((long)list.ItemCount > (long)((ulong)(list.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation * 4U)) || list.FieldIndexes.Count >= SPFieldIndexCollection.Capacity))
				{
					ULS.SendTraceTag(18356352U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPAccessRequest.AddIndicesToList(): Either list item count exceeds the max items per operation or the list has the maximum number of indices. ItemCount: [{0}]. IndicesCount: [{1}].", new object[]
					{
						list.ItemCount,
						list.FieldIndexes.Count
					});
					return false;
				}
				SPFieldIndexCollection fieldIndexes = list.FieldIndexes;
				SPFieldIndex spfieldIndex = null;
				SPFieldIndex spfieldIndex2 = null;
				SPFieldIndex spfieldIndex3 = null;
				SPFieldIndex spfieldIndex4 = null;
				SPFieldIndex spfieldIndex5 = null;
				if (!isNewList)
				{
					spfieldIndex = fieldIndexes.GetFieldIndexById(SPAccessRequestsUtility.FieldIds.RequestId, false);
					spfieldIndex2 = fieldIndexes.GetFieldIndexById(SPAccessRequestsUtility.FieldIds.RequestedByUserId, false);
					spfieldIndex3 = fieldIndexes.GetFieldIndexById(SPAccessRequestsUtility.FieldIds.RequestedForUserId, false);
					spfieldIndex4 = fieldIndexes.GetFieldIndexById(SPAccessRequestsUtility.FieldIds.Status, false);
					spfieldIndex5 = fieldIndexes.GetFieldIndexById(SPAccessRequestsUtility.FieldIds.IsInvitation, false);
				}
				if (spfieldIndex == null)
				{
					fieldIndexes.Add(list.Fields[SPAccessRequestsUtility.FieldIds.RequestId]);
					flag = true;
				}
				if (spfieldIndex2 == null)
				{
					fieldIndexes.Add(list.Fields[SPAccessRequestsUtility.FieldIds.RequestedByUserId]);
					flag = true;
				}
				if (spfieldIndex3 == null)
				{
					fieldIndexes.Add(list.Fields[SPAccessRequestsUtility.FieldIds.RequestedForUserId]);
					flag = true;
				}
				if (spfieldIndex4 == null)
				{
					fieldIndexes.Add(list.Fields[SPAccessRequestsUtility.FieldIds.Status]);
					flag = true;
				}
				if (spfieldIndex5 == null)
				{
					fieldIndexes.Add(list.Fields[SPAccessRequestsUtility.FieldIds.IsInvitation]);
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18356353U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPAccessRequest.AddIndicesToList(): Unexpected failure when adding default indices to list. ItemCount: [{0}]. IndicesCount: [{1}]. Exception: {2}.", new object[]
				{
					list.ItemCount,
					list.FieldIndexes.Count,
					ex
				});
			}
			return flag;
		}

		// Token: 0x0600B93F RID: 47423 RVA: 0x004B4A88 File Offset: 0x004B2C88
		private void HideHeroIconOnWebPartViews(SPList list)
		{
			string serverRelativeUrl = list.Views.DefaultView.ServerRelativeUrl;
			string fullUrl = SPUtility.GetFullUrl(list.ParentWeb.Site, serverRelativeUrl);
			using (SPLimitedWebPartManager limitedWebPartManager = list.ParentWeb.GetLimitedWebPartManager(fullUrl, PersonalizationScope.Shared))
			{
				foreach (object obj in limitedWebPartManager.WebParts)
				{
					global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj;
					XsltListViewWebPart xsltListViewWebPart = webPart as XsltListViewWebPart;
					if (xsltListViewWebPart != null)
					{
						SPView view = xsltListViewWebPart.View;
						if (view != null)
						{
							view.SetToolbarType("None");
							view.Update();
						}
					}
				}
			}
		}

		// Token: 0x0600B940 RID: 47424 RVA: 0x004B4B58 File Offset: 0x004B2D58
		private bool AddWebPartsToDefaultViewPage(SPList list)
		{
			bool flag = false;
			string serverRelativeUrl = list.Views.DefaultView.ServerRelativeUrl;
			string fullUrl = SPUtility.GetFullUrl(list.ParentWeb.Site, serverRelativeUrl);
			using (SPLimitedWebPartManager limitedWebPartManager = list.ParentWeb.GetLimitedWebPartManager(fullUrl, PersonalizationScope.Shared))
			{
				if (limitedWebPartManager.WebParts.Count == 1)
				{
					global::System.Web.UI.WebControls.WebParts.WebPart webPart = limitedWebPartManager.WebParts[0];
					XsltListViewWebPart xsltListViewWebPart = webPart as XsltListViewWebPart;
					if (xsltListViewWebPart != null)
					{
						int num = xsltListViewWebPart.ZoneIndex;
						string zoneID = limitedWebPartManager.GetZoneID(xsltListViewWebPart);
						SPView viewByBaseViewId = list.Views.GetViewByBaseViewId("1");
						SPView viewByBaseViewId2 = list.Views.GetViewByBaseViewId("3");
						limitedWebPartManager.AddWebPart(new AccessRequestsCSRBridge
						{
							ChromeState = PartChromeState.Minimized
						}, zoneID, num);
						limitedWebPartManager.AddWebPart(SPAccessRequestList.SetupAccessRequestListView(list.ID.ToString(), viewByBaseViewId), zoneID, ++num);
						if (SPCollaborationTypesHelper.GuestSharingUIEnabledOnFarm())
						{
							SPView viewByBaseViewId3 = list.Views.GetViewByBaseViewId("2");
							limitedWebPartManager.AddWebPart(SPAccessRequestList.SetupAccessRequestListView(list.ID.ToString(), viewByBaseViewId3), zoneID, ++num);
						}
						limitedWebPartManager.AddWebPart(new AccessRequestsHideOldRequestsLink(), zoneID, ++num);
						limitedWebPartManager.AddWebPart(SPAccessRequestList.SetupAccessRequestListView(list.ID.ToString(), viewByBaseViewId2), zoneID, ++num);
						limitedWebPartManager.AddWebPart(new AccessRequestsHideOldRequestsOnLoad(), zoneID, num + 1);
						limitedWebPartManager.DeleteWebPart(xsltListViewWebPart);
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600B941 RID: 47425 RVA: 0x004B4D10 File Offset: 0x004B2F10
		private static XsltListViewWebPart SetupAccessRequestListView(string listId, SPView view)
		{
			XsltListViewWebPart xsltListViewWebPart = new XsltListViewWebPart();
			xsltListViewWebPart.ListName = listId;
			xsltListViewWebPart.XmlDefinition = view.HtmlSchemaXml;
			SPAccessRequestsUtility.SetWebpartDefault(xsltListViewWebPart);
			return xsltListViewWebPart;
		}

		// Token: 0x0600B942 RID: 47426 RVA: 0x004B4D40 File Offset: 0x004B2F40
		private string TrimToFitTextField(string text)
		{
			if (text == null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CheckInvitationEmailBodyLimit))
			{
				return null;
			}
			if (text.Length > 255)
			{
				text = text.Trim().Substring(0, 255);
				ULS.SendTraceTag(4825686U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Trimming conversation text to {0} characters.", new object[] { 255 });
			}
			return text;
		}

		// Token: 0x0600B943 RID: 47427 RVA: 0x004B4DB0 File Offset: 0x004B2FB0
		private static void AddSecurityEventReceiver(SPWeb web)
		{
			ULS.SendTraceTag(1888393U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Registering AccessRequestsEventReceiver");
			SPEventReceiverDefinition speventReceiverDefinition = web.EventReceivers.Add();
			Type typeFromHandle = typeof(AccessRequestsSecurityEventReceiver);
			speventReceiverDefinition.Type = SPEventReceiverType.InheritanceReset;
			speventReceiverDefinition.Assembly = typeFromHandle.Assembly.FullName;
			speventReceiverDefinition.Class = typeFromHandle.FullName;
			speventReceiverDefinition.Synchronization = SPEventReceiverSynchronization.Asynchronous;
			speventReceiverDefinition.Update();
		}

		// Token: 0x0600B944 RID: 47428 RVA: 0x004B4E20 File Offset: 0x004B3020
		private static SPGroup GetDefaultMemberGroup(SPWeb web)
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessRequestBug1909149))
			{
				SPGroup spgroup = null;
				if (web != null)
				{
					spgroup = web.AssociatedMemberGroup;
					if (spgroup == null)
					{
						spgroup = web.AssociatedVisitorGroup;
					}
				}
				return spgroup;
			}
			SPGroup spgroup2 = web.AssociatedMemberGroup;
			if (spgroup2 == null)
			{
				spgroup2 = web.AssociatedVisitorGroup;
			}
			return spgroup2;
		}

		// Token: 0x0600B945 RID: 47429 RVA: 0x004B4E70 File Offset: 0x004B3070
		private IEnumerable<SPInvitationCreationResult> AddPendingInvitationCore(SPWeb webForInvite, SPList listForInvite, SPListItem itemForInvite, SPUser invitedBy, List<string> toEmailAddress, SPGroup group, SPRoleDefinition roleDef, bool includeAnonymousLink, string emailSubject, string emailCustomMessage, bool propagateAcl = false, CachedSenderInformation senderInformation = null, bool sendServerManagedNotification = true)
		{
			return this.AddPendingInvitationCore(webForInvite, listForInvite, itemForInvite, invitedBy, toEmailAddress, group, roleDef, includeAnonymousLink, false, emailSubject, emailCustomMessage, senderInformation, propagateAcl, sendServerManagedNotification);
		}

		// Token: 0x0600B946 RID: 47430 RVA: 0x004B4E9C File Offset: 0x004B309C
		private IEnumerable<SPInvitationCreationResult> AddPendingInvitationCore(SPWeb webForInvite, SPList listForInvite, SPListItem itemForInvite, SPUser invitedBy, List<string> toEmailAddress, SPGroup group, SPRoleDefinition roleDef, bool includeAnonymousLink, bool useStandardRolesIfAvailable, string emailSubject, string emailCustomMessage, CachedSenderInformation senderInformation = null, bool propagateAcl = false, bool sendServerManagedNotification = true)
		{
			if (invitedBy == null || toEmailAddress == null || (group == null && roleDef == null))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_ArgumentNullMessage", new object[0]));
			}
			if (invitedBy.IsShareByLinkGuestUser)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_AnonymousGuestUserCanNotCreateInvitation", new object[0]));
			}
			if (invitedBy.IsEmailAuthenticationGuestUser)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_EmailAuthGuestUserCanNotCreateInvitation", new object[0]));
			}
			List<SPInvitationCreationResult> list = new List<SPInvitationCreationResult>();
			SPSecurableObject spsecurableObject;
			if (itemForInvite != null)
			{
				spsecurableObject = itemForInvite;
			}
			else if (listForInvite != null)
			{
				spsecurableObject = listForInvite;
			}
			else
			{
				spsecurableObject = webForInvite;
			}
			if (!SPKillSwitch.IsActivated(SPAccessRequestList.FixSharePermissionForInvitation_KillSwitchId, "03/02/2018", "FixSharePermissionForInvitation"))
			{
				if (!SPUtility.DoesUserHavePermissions(invitedBy, SPBasePermissions.ManagePermissions, spsecurableObject) && (!webForInvite.MembersCanShare || spsecurableObject.GetType() == typeof(SPList) || (spsecurableObject.GetType() == typeof(SPWeb) && !SPMembersCanShareUtility.CanMembersShareWebs(webForInvite)) || (spsecurableObject.GetType() == typeof(SPListItem) && !SPMembersCanShareUtility.CanMembersShareDocuments(SPStandardRoleInformation.GetStandardRoleDefinitions(webForInvite), invitedBy, itemForInvite))))
				{
					throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_InsufficientPermissionsToCreateInvitation", new object[0]));
				}
			}
			else if (!SPUtility.DoesUserHavePermissions(invitedBy, SPBasePermissions.ManagePermissions, spsecurableObject) && spsecurableObject.GetType() == typeof(SPWeb) && !SPMembersCanShareUtility.CanMembersShareWebs(webForInvite) && spsecurableObject.GetType() == typeof(SPListItem) && !SPMembersCanShareUtility.CanMembersShareDocuments(SPStandardRoleInformation.GetStandardRoleDefinitions(webForInvite), invitedBy, itemForInvite))
			{
				throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_InsufficientPermissionsToCreateInvitation", new object[0]));
			}
			AnonymousLinkType anonymousLinkType = AnonymousLinkType.None;
			if (includeAnonymousLink && itemForInvite != null)
			{
				anonymousLinkType = SPSharingByLinkHelper.GetAnonymousLinkTypeFromPermissionsRequested(itemForInvite, group, roleDef, useStandardRolesIfAvailable);
			}
			bool flag = anonymousLinkType != AnonymousLinkType.None;
			foreach (string text in toEmailAddress)
			{
				SPInvitationCreationResult spinvitationCreationResult = new SPInvitationCreationResult(true, text);
				SPListItem splistItem = null;
				bool flag2 = this.TryGetPendingInvitationCore(text, invitedBy, webForInvite, listForInvite, itemForInvite, out splistItem);
				bool flag3 = false;
				bool flag4 = false;
				if (flag2)
				{
					int num = (int)splistItem[SPAccessRequestsUtility.FieldIds.Status];
					flag3 = num == 2;
					flag4 = num == 5;
				}
				if (!flag2 || flag3 || flag4)
				{
					if (flag)
					{
						bool flag5 = anonymousLinkType == AnonymousLinkType.Edit;
						SPSharingByLinkHelper.EnsureSharingLink(itemForInvite, flag5);
						flag = false;
					}
					Uri uri = null;
					spinvitationCreationResult.Succeeded = this.AddRequest(webForInvite, listForInvite, itemForInvite, invitedBy, null, text, roleDef, group, anonymousLinkType, null, sendServerManagedNotification, emailSubject, emailCustomMessage, SPAccessRequestList.AccessRequestType.Invitations, senderInformation, out uri, propagateAcl, toEmailAddress.Count == 1);
					if (spinvitationCreationResult.Succeeded)
					{
						spinvitationCreationResult.InvitationLink = uri;
					}
				}
				else
				{
					SPAccessRequestList.UpdatePermissionsAndExtendInvitationIfNeeded(splistItem, itemForInvite, ref flag, roleDef, group, anonymousLinkType, propagateAcl, sendServerManagedNotification, emailCustomMessage, toEmailAddress.Count == 1);
					if (SPSharingEmailHelper.ReturnInvitationLinkFeatureEnabled())
					{
						Uri uri2 = null;
						if (!SPSharingEmailHelper.TryGetInvitationLink(webForInvite, splistItem, out uri2))
						{
							ULS.SendTraceTag(4486858U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not get Invitation link.");
						}
						else
						{
							ULS.SendTraceTag(4486859U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Retrieved invitation link '{0}'.", new object[] { uri2 });
							spinvitationCreationResult.InvitationLink = uri2;
						}
					}
				}
				list.Add(spinvitationCreationResult);
			}
			return list;
		}

		// Token: 0x0600B947 RID: 47431 RVA: 0x004B5208 File Offset: 0x004B3408
		private bool TryGetPendingInvitationCore(string inviteForEmail, SPUser reqBy, SPWeb web, SPList list, SPListItem item, out SPListItem retItem)
		{
			return SPAccessRequestsUtility.TryGetExistingAccessRequest(this.accessRequestsList, web, list, item, reqBy.ID, -1, inviteForEmail, true, out retItem);
		}

		// Token: 0x0600B948 RID: 47432 RVA: 0x004B528C File Offset: 0x004B348C
		private static void UpdatePermissionsAndExtendInvitationIfNeeded(SPListItem retItem, SPListItem itemForInvite, ref bool createLink, SPRoleDefinition roleDef, SPGroup group, AnonymousLinkType anonymousLinkType, bool propagateAcl, bool sendServerManagedNotification = true, string emailCustomMessage = null, bool canSendReminderIfEnabled = false)
		{
			if (SPAccessRequestsUtility.ShouldExtendInvitation(retItem))
			{
				if (createLink && SPAccessRequestsUtility.GetAnonymousLinkType(retItem) != anonymousLinkType)
				{
					bool flag = anonymousLinkType == AnonymousLinkType.Edit;
					SPSharingByLinkHelper.EnsureSharingLink(itemForInvite, flag);
					createLink = false;
				}
				ULS.SendTraceTag(23353179U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests::UpdatePermissionAndExtendInvitationIfNeeded.");
				SPSecurity.RunWithAllowUnsafeUpdates(retItem.Web, delegate
				{
					SPAccessRequests.ChangeRequestStatus(retItem.ID, 0, roleDef, group, anonymousLinkType, retItem.Web, sendServerManagedNotification, propagateAcl, emailCustomMessage, canSendReminderIfEnabled);
				});
			}
		}

		// Token: 0x0600B949 RID: 47433 RVA: 0x004B5350 File Offset: 0x004B3550
		private static void UpdateInvitationPermissions(SPListItem invitation, SPRoleDefinition roleDef, SPGroup group, AnonymousLinkType anonymousLinkType, out string permissionLevelRequestedString)
		{
			permissionLevelRequestedString = string.Empty;
			if (group != null)
			{
				invitation[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested] = group.ID;
				invitation[SPAccessRequestsUtility.FieldIds.PermissionType] = SPAccessRequestsUtility.Strings.sharePointGroup;
				permissionLevelRequestedString = group.Name;
			}
			else
			{
				if (roleDef == null)
				{
					throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_NoDefaultPermissionsSpecifiedForInvitations", new object[0]));
				}
				invitation[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested] = roleDef.Id;
				invitation[SPAccessRequestsUtility.FieldIds.PermissionType] = SPAccessRequestsUtility.Strings.roleDefinition;
				permissionLevelRequestedString = roleDef.Name;
			}
			invitation[SPAccessRequestsUtility.FieldIds.AnonymousLinkType] = anonymousLinkType.ToString();
		}

		// Token: 0x04006D86 RID: 28038
		private readonly SPWeb webForList;

		// Token: 0x04006D87 RID: 28039
		private readonly SPList accessRequestsList;

		// Token: 0x04006D88 RID: 28040
		private bool extendedWelcomeBodyFlightEnabled = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExtendedWelcomeEmailBody);

		// Token: 0x04006D89 RID: 28041
		private bool useExtendedWelcomeBodyField;

		// Token: 0x04006D8A RID: 28042
		private static readonly Guid UseSPFieldUrlValueForReqObjUrl_KillSwitchId = new Guid("F1E2A606-B632-4318-B2DC-6F7347649E73");

		// Token: 0x04006D8B RID: 28043
		private static readonly Guid FixSharePermissionForInvitation_KillSwitchId = new Guid("FB94B4E4-52ED-49FF-B7BE-4BD09F284FF7");

		// Token: 0x02001243 RID: 4675
		internal enum AccessRequestType
		{
			// Token: 0x04006D8D RID: 28045
			Requests,
			// Token: 0x04006D8E RID: 28046
			Invitations
		}
	}
}
