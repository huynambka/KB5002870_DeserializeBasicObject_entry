using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPAccessRequestList
{
	internal enum AccessRequestType
	{
		Requests,
		Invitations
	}

	private readonly SPWeb webForList;

	private readonly SPList accessRequestsList;

	private bool extendedWelcomeBodyFlightEnabled = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExtendedWelcomeEmailBody);

	private bool useExtendedWelcomeBodyField;

	private static readonly Guid UseSPFieldUrlValueForReqObjUrl_KillSwitchId = new Guid("F1E2A606-B632-4318-B2DC-6F7347649E73");

	private static readonly Guid FixSharePermissionForInvitation_KillSwitchId = new Guid("FB94B4E4-52ED-49FF-B7BE-4BD09F284FF7");

	public SPAccessRequestList(SPWeb web, bool createIfAbsent)
		: this(web, createIfAbsent, fixAccessRequestListIfNeeded: false)
	{
	}

	internal SPAccessRequestList(SPWeb web, bool createIfAbsent, bool fixAccessRequestListIfNeeded)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (!web.HasUniqueRoleAssignments)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_CreateFailedWebNotUniquePermissions"));
		}
		webForList = web;
		bool incompatibleListWithSameNameExists = false;
		bool flag = false;
		if (!SPAccessRequestsUtility.TryGetAccessRequestListCore(webForList, out accessRequestsList, ignoreRoleAssignments: false, out incompatibleListWithSameNameExists))
		{
			flag = createIfAbsent;
		}
		else if (fixAccessRequestListIfNeeded)
		{
			FixAccessRequestListIfNeeded(accessRequestsList);
		}
		if (flag)
		{
			ULS.SendTraceTag(3549327u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPAccessRequestList::SPAccessRequestList (constructor) - Create Access Request List start.");
			accessRequestsList = CreateList(incompatibleListWithSameNameExists);
			AddWebPartsToDefaultViewPage(accessRequestsList);
			HideHeroIconOnWebPartViews(accessRequestsList);
			ULS.SendTraceTag(3549328u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPAccessRequestList::SPAccessRequestList (constructor) - Create Access Request List success.");
		}
		else if (accessRequestsList == null)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_CreateFailedListMissingOnWeb"));
		}
		ValidateExtendedWelcomeEmailBodyField(accessRequestsList);
	}

	private void ValidateExtendedWelcomeEmailBodyField(SPList list)
	{
		if (!extendedWelcomeBodyFlightEnabled)
		{
			useExtendedWelcomeBodyField = false;
			return;
		}
		SPField fieldById = list.Fields.GetFieldById(SPAccessRequestsUtility.FieldIds.ExtendedWelcomeEmailBody, bThrowException: false);
		ULS.ShipAssertTag(4825684u, ULSCat.msoulscat_WSS_General, fieldById != null, "ExtendedWelcomeBodyField: ExtendedWelcomeEmailBody field is not found in the Access Control list. This field is expected to be on all Access Control Lists!");
		if (fieldById != null)
		{
			ULS.ShipAssertTag(4825685u, ULSCat.msoulscat_WSS_General, fieldById.Type == SPFieldType.Note, "ExtendedWelcomeBodyField: The AccessRequest list in this web has a ExtendedWelcomeEmailBody field that is not of type Note.  \nIf an OCE ever sees this message because a customer having issues with the access request email message, then one solution you should investgate is to have the customer delete that field.  Then this code should then self-heal by ensuring that the field of the right type is created the next time an access request event happens.  \nweb title=\"{0}\"; Field.Title=\"{1}\"; Field.type=\"{2}\"", list.ParentWeb.Title, fieldById.Title, fieldById.Type.ToString(CultureInfo.InvariantCulture));
		}
		useExtendedWelcomeBodyField = fieldById != null && fieldById.Type == SPFieldType.Note;
	}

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
		return AddPendingRequest(web, list, item, reqBy, reqBy, message, sendWelcomeEmail, welcomeEmailSubject, welcomeEmailBody);
	}

	internal bool AddPendingRequestBulk(SPSecurableObject elevatedSecurable, SPWeb web, SPList list, SPListItem item, SPUser reqBy, IEnumerable<SPUser> users, string message, bool sendWelcomeEmail, string welcomeEmailSubject, string welcomeEmailBody, List<int> accReqUserIds)
	{
		List<string> list2 = new List<string>();
		Dictionary<int, UserRequestPair> dictionary = new Dictionary<int, UserRequestPair>();
		foreach (SPUser user2 in users)
		{
			dictionary[user2.ID] = new UserRequestPair(user2, null);
		}
		GetExistingAccessRequestBulk(web, list, item, reqBy.ID, dictionary);
		CachedSenderInformation senderInformation = new CachedSenderInformation();
		bool flag = true;
		bool flag2 = SPSharingEmailHelper.AccessRequestEmailImprovementsEnabled();
		foreach (UserRequestPair value in dictionary.Values)
		{
			SPUser user = value.User;
			SPListItem request = value.Request;
			string message2 = string.Format(CultureInfo.InvariantCulture, message, new object[1] { user.Name });
			if (!SPSharingPermissionsHelper.UserHasPermissions(user, SPBasePermissions.ViewListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts, elevatedSecurable))
			{
				bool flag3 = AddPendingRequest(web, list, item, reqBy, user, message2, sendWelcomeEmail, welcomeEmailSubject, welcomeEmailBody, senderInformation, request, useCachedRequest: true);
				flag = flag && flag3;
				if (flag2)
				{
					accReqUserIds?.Add(user.ID);
					if (flag3)
					{
						list2.Add(user.Name);
					}
					else
					{
						ULS.SendTraceTag(6107919u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to add a pending access request for: {0}" + user.LoginName);
					}
				}
			}
			else
			{
				ULS.SendTraceTag(588285125u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddPendingRequestBulk: the user has reader permission already so skip creating new access request");
			}
		}
		if (list2.Count > 0 && flag2)
		{
			SPSharingEmailHelper.SendSharerAccessRequestListEmail(elevatedSecurable, web, reqBy, list2);
		}
		return flag;
	}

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
		return AddPendingRequestCore(web, list, item, reqBy, reqFor, message, sendWelcomeEmail, welcomeEmailSubject, welcomeEmailBody, senderInformation, cachedRequest, useCachedRequest);
	}

	internal bool CheckIfAnyRequestsArePending()
	{
		if (SPAccessRequestsUtility.TryGetAccessRequestList(webForList, out var arl))
		{
			string internalName = arl.Fields[SPAccessRequestsUtility.FieldIds.Status].InternalName;
			string internalName2 = arl.Fields[SPAccessRequestsUtility.FieldIds.IsInvitation].InternalName;
			SPQuery sPQuery = new SPQuery();
			sPQuery.RowLimit = 1u;
			sPQuery.ViewFieldsOnly = true;
			sPQuery.ViewFields = "<FieldRef Name='ID' />";
			sPQuery.Query = string.Format(CultureInfo.InvariantCulture, SPAccessRequestsUtility.Strings.camlWhereClause2, internalName, "Integer", 0, internalName2, "Boolean", "FALSE");
			SPListItemCollection sPListItemCollection = null;
			try
			{
				sPListItemCollection = arl.GetItems(sPQuery);
				if (sPListItemCollection.Count > 0)
				{
					return true;
				}
			}
			catch (SPQueryThrottledException ex)
			{
				ULS.SendTraceTag(19441235u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPQueryThrottledException: {0}. Query used was {1}", ex.Message, sPQuery.Query);
				return true;
			}
			catch (SPException ex2)
			{
				ULS.SendTraceTag(374302u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPException while querying access request list {0}. Query used was {1}", ex2.Message, sPQuery.Query);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(19441236u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception while querying access request list {0}. Query used was {1}", ex3.Message, sPQuery.Query);
			}
			return false;
		}
		return false;
	}

	internal void GetExistingAccessRequestBulk(SPWeb reqWeb, SPList reqList, SPListItem reqItem, int reqByUserId, Dictionary<int, UserRequestPair> accessRequestsForUsers)
	{
		SPAccessRequestsUtility.GetExistingAccessRequestBulk(accessRequestsList, reqWeb, reqList, reqItem, reqByUserId, accessRequestsForUsers);
	}

	internal IEnumerable<SPInvitationCreationResult> AddPendingInvitation(SPWeb webForInvite, SPUser invitedBy, List<string> toEmailAddress, SPGroup group, SPRoleDefinition roleDef, string emailSubject, string emailCustomMessage, bool propagateAcl = false, CachedSenderInformation senderInformation = null, bool sendServerManagedNotification = true)
	{
		if (webForInvite == null)
		{
			throw new ArgumentNullException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_ArgumentNullMessage"));
		}
		return AddPendingInvitationCore(webForInvite, null, null, invitedBy, toEmailAddress, group, roleDef, includeAnonymousLink: false, emailSubject, emailCustomMessage, propagateAcl, senderInformation, sendServerManagedNotification);
	}

	internal IEnumerable<SPInvitationCreationResult> AddPendingInvitation(SPList listForInvite, SPUser invitedBy, List<string> toEmailAddress, SPGroup group, SPRoleDefinition roleDef, string emailSubject, string emailCustomMessage, CachedSenderInformation senderInformation = null, bool sendServerManagedNotification = true)
	{
		if (listForInvite == null)
		{
			throw new ArgumentNullException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_ArgumentNullMessage"));
		}
		return AddPendingInvitationCore(listForInvite.ParentWeb, listForInvite, null, invitedBy, toEmailAddress, group, roleDef, includeAnonymousLink: false, emailSubject, emailCustomMessage, propagateAcl: false, senderInformation, sendServerManagedNotification);
	}

	internal IEnumerable<SPInvitationCreationResult> AddPendingInvitation(SPListItem itemForInvite, SPUser invitedBy, List<string> toEmailAddress, SPGroup group, SPRoleDefinition roleDef, bool includeAnonymousLink, string emailSubject, string emailCustomMessage, CachedSenderInformation senderInformation = null, bool sendServerManagedNotification = true)
	{
		return AddPendingInvitation(itemForInvite, invitedBy, toEmailAddress, group, roleDef, includeAnonymousLink, useStandardRolesIfAvailable: false, emailSubject, emailCustomMessage, senderInformation, sendServerManagedNotification);
	}

	internal IEnumerable<SPInvitationCreationResult> AddPendingInvitation(SPListItem itemForInvite, SPUser invitedBy, List<string> toEmailAddress, SPGroup group, SPRoleDefinition roleDef, bool includeAnonymousLink, bool useStandardRolesIfAvailable, string emailSubject, string emailCustomMessage, CachedSenderInformation senderInformation = null, bool sendServerManagedNotification = true)
	{
		if (itemForInvite == null)
		{
			throw new ArgumentNullException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_ArgumentNullMessage"));
		}
		return AddPendingInvitationCore(itemForInvite.Web, itemForInvite.ParentList, itemForInvite, invitedBy, toEmailAddress, group, roleDef, includeAnonymousLink, useStandardRolesIfAvailable, emailSubject, emailCustomMessage, senderInformation, propagateAcl: false, sendServerManagedNotification);
	}

	internal IEnumerable<SPInvitationCreationResult> AddPendingInvitation(SPWeb webForInvite, SPList listForInvite, SPListItem itemForInvite, SPUser invitedBy, List<string> toEmailAddress, SPGroup group, SPRoleDefinition roleDef, bool includeAnonymousLink, string emailSubject, string emailCustomMessage, CachedSenderInformation senderInformation = null, bool sendServerManagedNotification = true)
	{
		return AddPendingInvitation(webForInvite, listForInvite, itemForInvite, invitedBy, toEmailAddress, group, roleDef, includeAnonymousLink, useStandardRolesIfAvailable: false, emailSubject, emailCustomMessage, propagateAcl: false, senderInformation, sendServerManagedNotification);
	}

	internal IEnumerable<SPInvitationCreationResult> AddPendingInvitation(SPWeb webForInvite, SPList listForInvite, SPListItem itemForInvite, SPUser invitedBy, List<string> toEmailAddress, SPGroup group, SPRoleDefinition roleDef, bool includeAnonymousLink, bool useStandardRolesIfAvailable, string emailSubject, string emailCustomMessage, bool propagateAcl = false, CachedSenderInformation senderInformation = null, bool sendServerManagedNotification = true)
	{
		if (webForInvite == null)
		{
			throw new ArgumentNullException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_ArgumentNullMessage"));
		}
		return AddPendingInvitationCore(webForInvite, listForInvite, itemForInvite, invitedBy, toEmailAddress, group, roleDef, includeAnonymousLink, useStandardRolesIfAvailable, emailSubject, emailCustomMessage, senderInformation, propagateAcl, sendServerManagedNotification);
	}

	internal bool TryGetPendingInvitation(string inviteForEmail, SPUser reqBy, SPWeb web, out SPListItem retItem)
	{
		return TryGetPendingInvitationCore(inviteForEmail, reqBy, web, null, null, out retItem);
	}

	internal bool TryGetPendingInvitation(string inviteForEmail, SPUser reqBy, SPList list, out SPListItem retItem)
	{
		return TryGetPendingInvitationCore(inviteForEmail, reqBy, list.ParentWeb, list, null, out retItem);
	}

	internal bool TryGetPendingInvitation(string inviteForEmail, SPUser reqBy, SPListItem item, out SPListItem retItem)
	{
		return TryGetPendingInvitationCore(inviteForEmail, reqBy, item.Web, null, item, out retItem);
	}

	internal bool TryGetPendingInvitation(Guid reqId, out SPListItem retItem)
	{
		return SPAccessRequestsUtility.TryGetPendingInvitation(webForList, reqId, out retItem);
	}

	internal bool AcceptInvitation(Guid reqid, SPUser guestUser)
	{
		ULS.SendTraceTag(3549329u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPAccessRequestList::AcceptInvitation - Accept external invitation start.");
		bool flag = SPAccessRequestsUtility.AcceptInvitation(webForList, reqid, guestUser, blockGrantPermission: false);
		if (flag)
		{
			ULS.SendTraceTag(3549330u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPAccessRequestList::AcceptInvitation - Accept external invitation success.");
		}
		return flag;
	}

	private bool AddPendingRequestCore(SPWeb web, SPList list, SPListItem item, SPUser reqBy, SPUser reqFor, string message, bool sendWelcomeEmail, string welcomeEmailSubject, string welcomeEmailBody, CachedSenderInformation senderInformation, SPListItem cachedRequest = null, bool useCachedRequest = false)
	{
		if (!webForList.RequestAccessEnabled)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_AccessRequestNotEnabled"));
		}
		if (web != null && list == null && item == null && web.WebTemplateId == 21)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_ODBAccessDenied"));
		}
		if (list != null && item == null && list.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_ODBAccessDenied"));
		}
		if (reqBy.IsShareByLinkGuestUser)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_AnonymousGuestUserCanNotCreateAccessRequest"));
		}
		if (reqFor.IsShareByLinkGuestUser)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_AnonymousGuestUserCanNotBeAccessRequestTarget"));
		}
		if (reqBy.IsEmailAuthenticationGuestUser)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_EmailAuthGuestUserCanNotCreateAccessRequest"));
		}
		if (reqFor.IsEmailAuthenticationGuestUser)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_EmailAuthGuestUserCanNotBeAccessRequestTarget"));
		}
		bool flag = false;
		bool flag2 = false;
		SPListItem retItem;
		if (useCachedRequest)
		{
			retItem = cachedRequest;
			flag = retItem != null;
		}
		else
		{
			flag = SPAccessRequestsUtility.TryGetExistingAccessRequest(accessRequestsList, web, list, item, reqBy.ID, reqFor.ID, null, isInvitation: false, out retItem);
		}
		if (flag)
		{
			flag2 = (int)retItem[SPAccessRequestsUtility.FieldIds.Status] == 1;
		}
		if (!flag || flag2)
		{
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPAccessRequest.AddPendingRequestCore", TaggingUtilities.ReserveTag(25208207u), TaggingUtilities.ReserveTag(25208208u), TaggingUtilities.ReserveTag(25208209u), SPComponentId.Sharing, SPFeatureId.Sharing_AccessRequest, SPOperationId.Sharing_AccessRequest_AddNewAccessRequests))
			{
				if (AddRequest(web, list, item, reqBy, reqFor, null, null, null, AnonymousLinkType.None, message, sendWelcomeEmail, welcomeEmailSubject, welcomeEmailBody, AccessRequestType.Requests, senderInformation))
				{
					sPReliabilityMonitor.Success();
					return true;
				}
				return false;
			}
		}
		return HandleExistingRequest(retItem, message);
	}

	private bool HandleExistingRequest(SPListItem item, string message)
	{
		bool flag = false;
		int valueAsInt = -1;
		bool flag2 = SPAccessRequestsUtility.TryParseValueAsInt(item[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested], out valueAsInt);
		try
		{
			SPAccessRequests.ChangeRequestStatus(item.ID, 0, message, (string)item[SPAccessRequestsUtility.FieldIds.PermissionType], flag2 ? valueAsInt : (-1), item.Web);
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2414682u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, ex.Message);
			return false;
		}
	}

	private bool AddRequest(SPWeb web, SPList list, SPListItem item, SPUser reqBy, SPUser reqFor, string externalUserEmail, SPRoleDefinition roleDef, SPGroup group, AnonymousLinkType anonymousLinkType, string message, bool sendWelcomeEmail, string welcomeEmailSubject, string welcomeEmailBody, AccessRequestType accReqType, CachedSenderInformation senderInformation)
	{
		Uri invitationLink = null;
		return AddRequest(web, list, item, reqBy, reqFor, externalUserEmail, roleDef, group, anonymousLinkType, message, sendWelcomeEmail, welcomeEmailSubject, welcomeEmailBody, accReqType, senderInformation, out invitationLink);
	}

	private bool AddRequest(SPWeb web, SPList list, SPListItem item, SPUser reqBy, SPUser reqFor, string externalUserEmail, SPRoleDefinition roleDef, SPGroup group, AnonymousLinkType anonymousLinkType, string message, bool sendWelcomeEmail, string welcomeEmailSubject, string welcomeEmailBody, AccessRequestType accReqType, CachedSenderInformation senderInformation, out Uri invitationLink, bool propagateAcl = false, bool canSendReminderIfEnabled = false)
	{
		invitationLink = null;
		string loginName = reqBy.LoginName;
		string name = reqBy.Name;
		int iD = reqBy.ID;
		string permissionLevelRequestedString = string.Empty;
		string text;
		string text2;
		int num;
		if (reqFor != null)
		{
			text = reqFor.LoginName;
			text2 = reqFor.Name;
			num = reqFor.ID;
		}
		else
		{
			text = externalUserEmail;
			text2 = externalUserEmail;
			num = -1;
		}
		bool flag = false;
		if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalUserPropagateAcl))
		{
			flag = SPSharingEmailHelper.UpgradeAccessRequestList(accessRequestsList, "PropagateAcl");
			if (flag)
			{
				ULS.SendTraceTag(18666833u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddRequest: Upgrade Access Request list to add the field {0} has succeeded", "PropagateAcl");
			}
			else
			{
				ULS.SendTraceTag(18666834u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddRequest: Upgrade Access Request list to add the field {0} has failed", "PropagateAcl");
			}
		}
		SPListItem sPListItem = null;
		try
		{
			ULS.SendTraceTag(374303u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding a pending request for user {0}", loginName);
			sPListItem = accessRequestsList.Items.Add();
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(374304u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception while trying to add a request in the Access Request list. {0}", ex.Message);
		}
		if (sPListItem == null)
		{
			ULS.SendTraceTag(374305u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The Access Request list is null or the item wasn't added. {0}", web.Url);
			return false;
		}
		if (flag && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalUserPropagateAcl))
		{
			sPListItem["PropagateAcl"] = propagateAcl;
		}
		sPListItem["Title"] = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_NewItemTitleFormat", name, text2);
		sPListItem[SPAccessRequestsUtility.FieldIds.RequestId] = Guid.NewGuid();
		SetObjRequestedProperties(web, list, item, sPListItem);
		sPListItem[SPAccessRequestsUtility.FieldIds.RequestedBy] = loginName;
		try
		{
			sPListItem[SPAccessRequestsUtility.FieldIds.RequestedByUserId] = iD;
		}
		catch (SPException ex2)
		{
			ULS.SendTraceTag(374306u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, ex2.Message);
		}
		sPListItem[SPAccessRequestsUtility.FieldIds.RequestedByDisplayName] = name;
		sPListItem[SPAccessRequestsUtility.FieldIds.RequestedFor] = text;
		try
		{
			sPListItem[SPAccessRequestsUtility.FieldIds.RequestedForUserId] = num;
		}
		catch (SPException ex3)
		{
			ULS.SendTraceTag(374307u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, ex3.Message);
		}
		sPListItem[SPAccessRequestsUtility.FieldIds.RequestedForDisplayName] = text2;
		sPListItem[SPAccessRequestsUtility.FieldIds.Status] = 0;
		sPListItem[SPAccessRequestsUtility.FieldIds.Expires] = SPAccessRequestsUtility.GetExpiryDateForInvitations();
		if (accReqType == AccessRequestType.Invitations)
		{
			UpdateInvitationPermissions(sPListItem, roleDef, group, anonymousLinkType, out permissionLevelRequestedString);
		}
		else
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessRequestBug1909149))
			{
				SPSecurableObject requestedSecurable = GetRequestedSecurable(web, list, item);
				UpdateRequestPermissions(sPListItem, webForList, requestedSecurable, reqFor, out permissionLevelRequestedString);
			}
			else if (!SPSharingPermissionsHelper.UserHasPermissions(reqFor, SPBasePermissions.ViewPages, webForList))
			{
				SPGroup defaultMemberGroup = GetDefaultMemberGroup(web);
				if (defaultMemberGroup != null && item == null && list == null)
				{
					sPListItem[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested] = defaultMemberGroup.ID;
					sPListItem[SPAccessRequestsUtility.FieldIds.PermissionType] = SPAccessRequestsUtility.Strings.sharePointGroup;
					permissionLevelRequestedString = defaultMemberGroup.Name;
				}
				else
				{
					SPSharingPermissionsHelper.GetAssociatedRoleDefinitions(webForList, out var defaultRoleDefinitionId);
					sPListItem[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested] = defaultRoleDefinitionId;
					sPListItem[SPAccessRequestsUtility.FieldIds.PermissionType] = SPAccessRequestsUtility.Strings.roleDefinition;
				}
			}
			else
			{
				sPListItem[SPAccessRequestsUtility.FieldIds.PermissionType] = SPAccessRequestsUtility.Strings.sharePointGroup;
			}
			sPListItem[SPAccessRequestsUtility.FieldIds.AnonymousLinkType] = AnonymousLinkType.None.ToString();
		}
		if (accReqType == AccessRequestType.Invitations && reqFor == null)
		{
			SPUserEngagement.WriteLog("ShareItemsExternally", new Dictionary<string, object> { 
			{
				"InvitationId",
				sPListItem[SPAccessRequestsUtility.FieldIds.RequestId]
			} });
		}
		sPListItem[SPAccessRequestsUtility.FieldIds.SendWelcomeEmail] = sendWelcomeEmail;
		if (sendWelcomeEmail)
		{
			sPListItem[SPAccessRequestsUtility.FieldIds.WelcomeEmailSubject] = welcomeEmailSubject;
			if (extendedWelcomeBodyFlightEnabled)
			{
				sPListItem[SPAccessRequestsUtility.FieldIds.WelcomeEmailBody] = TrimToFitTextField(welcomeEmailBody);
				if (useExtendedWelcomeBodyField)
				{
					sPListItem[SPAccessRequestsUtility.FieldIds.ExtendedWelcomeEmailBody] = welcomeEmailBody;
				}
			}
			else
			{
				sPListItem[SPAccessRequestsUtility.FieldIds.WelcomeEmailBody] = welcomeEmailBody;
			}
		}
		if (!string.IsNullOrWhiteSpace(message))
		{
			sPListItem[SPAccessRequestsUtility.FieldIds.Conversation] = message;
		}
		bool flag2 = accReqType == AccessRequestType.Invitations;
		sPListItem[SPAccessRequestsUtility.FieldIds.IsInvitation] = flag2;
		sPListItem.Update();
		SPCachedItemEventProperties sPCachedItemEventProperties = new SPCachedItemEventProperties(sPListItem);
		sPCachedItemEventProperties.Site = accessRequestsList.ParentWeb.Site;
		sPCachedItemEventProperties.Web = accessRequestsList.ParentWeb;
		sPCachedItemEventProperties.List = accessRequestsList;
		sPCachedItemEventProperties.RequestedBy = reqBy;
		sPCachedItemEventProperties.RequestedFor = reqFor;
		sPCachedItemEventProperties.SendInvitationEmail = sendWelcomeEmail;
		if (senderInformation != null && senderInformation.SenderInfoCached)
		{
			sPCachedItemEventProperties.CacheSenderInfo(senderInformation.SenderFullName, senderInformation.SenderPictureUrl);
		}
		sPCachedItemEventProperties.PropagateAcl = propagateAcl;
		sPCachedItemEventProperties.AfterProperties[SPAccessRequestsUtility.FieldIds.ExtendedWelcomeEmailBody] = welcomeEmailBody;
		sPCachedItemEventProperties.CanSendReminderIfEnabled = canSendReminderIfEnabled;
		SPAccessRequestsOperationHandler.ItemAddedHandler(sPCachedItemEventProperties);
		if (flag2 && SPSharingEmailHelper.ReturnInvitationLinkFeatureEnabled())
		{
			if (!SPSharingEmailHelper.TryGetInvitationLink(sPCachedItemEventProperties, out invitationLink))
			{
				ULS.SendTraceTag(4486856u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not get Invitation link.");
			}
			else
			{
				ULS.SendTraceTag(4486857u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Retrieved invitation link '{0}'.", invitationLink);
			}
		}
		if (senderInformation != null && sPCachedItemEventProperties.SenderInfoCached)
		{
			senderInformation.CacheSenderInfo(sPCachedItemEventProperties.SenderFullName, sPCachedItemEventProperties.SenderPictureUrl);
		}
		SPSecurableObject requestedSecurable2 = GetRequestedSecurable(web, list, item);
		AuditNewAcessRequestItem(requestedSecurable2, sPListItem, reqFor, text, permissionLevelRequestedString);
		return true;
	}

	private void AuditNewAcessRequestItem(SPSecurableObject requestedSecurable, SPListItem newRequest, SPUser affectedPrincipal, string affectedPrincipalLoginName, string newPermissionString)
	{
		if (!SPAuditLog.Enabled)
		{
			return;
		}
		if (requestedSecurable == null)
		{
			ULS.SendTraceTag(17326223u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditNewAcessRequestItem: Requested object is null.");
			return;
		}
		if (newRequest == null)
		{
			ULS.SendTraceTag(17326224u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditNewAcessRequestItem: Access request item is null.");
			return;
		}
		try
		{
			if (!SPAccessRequestsUtility.TryGetRequestItemFieldBool(newRequest, SPAccessRequestsUtility.FieldIds.IsInvitation, out var resultValue))
			{
				ULS.SendTraceTag(17326225u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditNewAcessRequestItem: Could not determine the type of the request.");
				return;
			}
			Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation operation = (resultValue ? Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingInvitationCreated : Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AccessRequestCreated);
			if (SPAuditLog.ShouldSuppressAuditOperation(operation))
			{
				return;
			}
			SPAuditContext sPAuditContext = new SPAuditContext();
			string requestItemFieldString = SPAccessRequestsUtility.GetRequestItemFieldString(newRequest, SPAccessRequestsUtility.FieldIds.PermissionType);
			if (!string.IsNullOrEmpty(requestItemFieldString))
			{
				if (string.IsNullOrEmpty(newPermissionString))
				{
					newPermissionString = "N/A";
				}
				sPAuditContext.EventData.Add("Sharing level", newPermissionString);
			}
			string requestItemFieldString2 = SPAccessRequestsUtility.GetRequestItemFieldString(newRequest, SPAccessRequestsUtility.FieldIds.Expires);
			sPAuditContext.EventData.Add("ExpirationDate", requestItemFieldString2);
			sPAuditContext.SetCurrentUserAsOriginatingUser();
			if (affectedPrincipal != null)
			{
				Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointSharingOperationAuditRecord.WriteItem(operation, requestedSecurable, affectedPrincipal, sPAuditContext);
			}
			else if (!string.IsNullOrEmpty(affectedPrincipalLoginName))
			{
				Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType type = Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType.Guest;
				Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointSharingOperationAuditRecord.WriteItem(operation, requestedSecurable, new AffectedPrincipal(affectedPrincipalLoginName, type), sPAuditContext);
			}
			else
			{
				ULS.SendTraceTag(17326226u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditNewAcessRequestItem: Invalid affected principal.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17326227u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditNewAcessRequestItem: Exception encountered while attempting to audit. Exception: '{0}'.", ex.ToString());
		}
	}

	private void UpdateRequestPermissions(SPListItem newRequest, SPWeb mainWebSite, SPSecurableObject requestedSecurable, SPUser reqFor, out string permissionLevelRequestedString)
	{
		SPRoleDefinition sPRoleDefinition = null;
		permissionLevelRequestedString = string.Empty;
		SPWeb sPWeb = requestedSecurable as SPWeb;
		SPBasePermissions basePermissions;
		if (sPWeb != null)
		{
			basePermissions = SPBasePermissions.ViewPages;
		}
		else
		{
			sPRoleDefinition = SPSharingPermissionsHelper.GetAssociatedDefaultRoleDefinition(mainWebSite, usePredefinedRoles: false);
			basePermissions = sPRoleDefinition?.BasePermissions ?? SPBasePermissions.EmptyMask;
		}
		if (!UserHasBasePermissionsToSecurable(reqFor, requestedSecurable, basePermissions))
		{
			SPGroup defaultMemberGroup = GetDefaultMemberGroup(mainWebSite);
			if (defaultMemberGroup != null)
			{
				newRequest[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested] = defaultMemberGroup.ID;
				newRequest[SPAccessRequestsUtility.FieldIds.PermissionType] = SPAccessRequestsUtility.Strings.sharePointGroup;
				permissionLevelRequestedString = defaultMemberGroup.Name;
			}
			else
			{
				newRequest[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested] = sPRoleDefinition.Id;
				newRequest[SPAccessRequestsUtility.FieldIds.PermissionType] = SPAccessRequestsUtility.Strings.roleDefinition;
				permissionLevelRequestedString = sPRoleDefinition.Name;
			}
		}
		else
		{
			newRequest[SPAccessRequestsUtility.FieldIds.PermissionType] = ((sPWeb != null) ? SPAccessRequestsUtility.Strings.sharePointGroup : SPAccessRequestsUtility.Strings.roleDefinition);
		}
	}

	private bool UserHasBasePermissionsToSecurable(SPUser reqFor, SPSecurableObject securable, SPBasePermissions basePermissions)
	{
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
		{
			return basePermissions == SPBasePermissions.EmptyMask || SPSharingPermissionsHelper.UserHasPermissions(reqFor, basePermissions, securable);
		}
	}

	private SPSecurableObject GetRequestedSecurable(SPWeb web, SPList list, SPListItem item)
	{
		if (item != null)
		{
			return item;
		}
		if (list != null)
		{
			return list;
		}
		return web;
	}

	private void SetObjRequestedProperties(SPWeb web, SPList list, SPListItem item, SPListItem newRequest)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		Guid inheritingwebGuid = Guid.Empty;
		Guid webGuid = Guid.Empty;
		Guid listGuid = Guid.Empty;
		Guid itemGuid = Guid.Empty;
		SPAccessRequestsUtility.GetObjectReqDetails(accessRequestsList, web, list, item, out inheritingwebGuid, out webGuid, out listGuid, out itemGuid, out var reqObjUrl, out var reqObjDisplayName);
		newRequest[SPAccessRequestsUtility.FieldIds.ListItemId] = itemGuid;
		newRequest[SPAccessRequestsUtility.FieldIds.ListId] = listGuid;
		newRequest[SPAccessRequestsUtility.FieldIds.InheritingRequestedWebId] = inheritingwebGuid;
		newRequest[SPAccessRequestsUtility.FieldIds.RequestedWebID] = webGuid;
		if (!SPKillSwitch.IsActivated(UseSPFieldUrlValueForReqObjUrl_KillSwitchId, "08/30/2017", "UseSPFieldUrlValueForReqObjUrl_KillSwitch"))
		{
			SPFieldUrlValue sPFieldUrlValue = new SPFieldUrlValue();
			sPFieldUrlValue.Url = reqObjUrl;
			newRequest[SPAccessRequestsUtility.FieldIds.RequestedObjectUrl] = sPFieldUrlValue.ToString();
		}
		else
		{
			newRequest[SPAccessRequestsUtility.FieldIds.RequestedObjectUrl] = reqObjUrl;
		}
		newRequest[SPAccessRequestsUtility.FieldIds.RequestedObjectTitle] = reqObjDisplayName;
	}

	private SPList CreateList(bool appendGuidToListName)
	{
		SPList sPList = null;
		CultureInfo culture = ((webForList.UICulture != null) ? webForList.UICulture : CultureInfo.CurrentCulture);
		string text = SPResource.GetString(culture, "AccessRequestList_ListName");
		text = (appendGuidToListName ? (text + Guid.NewGuid().ToString("N")) : text);
		Guid uniqueID = webForList.Lists.Add(text, SPResource.GetString(culture, "AccessRequestList_ListDescription"), SPListTemplateType.AccessRequest);
		sPList = webForList.Lists[uniqueID];
		AddSecurityEventReceiver(webForList);
		SPAccessRequestsUtility.SetupAccReqIdsInPropertyBag(webForList, sPList);
		SetListProperties(sPList);
		AclListToOwners(sPList);
		AddIndicesToList(sPList, isNewList: true);
		sPList.Update();
		webForList.Update();
		return sPList;
	}

	private void FixAccessRequestListIfNeeded(SPList list)
	{
		try
		{
			bool flag = true;
			bool flag2 = false;
			bool flag3 = SetListProperties(list);
			string text = string.Empty;
			int num = 0;
			foreach (SPEventReceiverDefinition eventReceiver in webForList.EventReceivers)
			{
				if (eventReceiver.Class == typeof(AccessRequestsSecurityEventReceiver).FullName)
				{
					flag = false;
					break;
				}
			}
			if (list.HasUniqueRoleAssignments)
			{
				if (list.ParentWeb.AssociatedOwnerGroup != null)
				{
					SPRoleAssignment sPRoleAssignment = list.RoleAssignments.TryGetByPrincipalId(list.ParentWeb.AssociatedOwnerGroup.ID);
					if (sPRoleAssignment == null)
					{
						flag2 = true;
						text = "RoleAssignmentMissing";
						num = list.RoleAssignments.Count;
						ULS.SendTraceTag(18461453u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequest:FixAccessRequestListIfNeeded(): Need to ACL owner group. Current list role assignments count: [{0}].", num);
					}
				}
			}
			else
			{
				flag2 = true;
				text = "NoUniqueRoleAssignments";
			}
			bool flag4 = AddIndicesToList(list, isNewList: false);
			bool flag5 = list.DefaultView != null && AddWebPartsToDefaultViewPage(list);
			if (!flag5 && !flag3 && !flag2 && !flag4 && !flag)
			{
				return;
			}
			ULS.SendTraceTag(18356319u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPAccessRequest:FixAccessRequestListIfNeeded(): Detected a list in bad state. AddedDefaultWebParts[{0}]. ListPropertiesSet: [{1}]. NeedToAclOwnerGroup: [{2}]. AddedIndices: [{3}]. WebTemplateId: [{4}]. AddSecurityEventReceiver: [{5}].", flag5, flag3, text, flag4, webForList.WebTemplateId, flag);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("addedDefaultWebParts", flag5);
			dictionary.Add("listPropertiesSet", flag3);
			dictionary.Add("needToAclOwnerGroup", text);
			dictionary.Add("addedIndices", flag4);
			dictionary.Add("webTemplateId", webForList.WebTemplateId);
			dictionary.Add("addSecurityEventReceiver", flag);
			dictionary.Add("listRoleAssignmentCount", num);
			Dictionary<string, object> properties = dictionary;
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWeb.FixAccessRequestListIfNeeded", TaggingUtilities.ReserveTag(18356320u), TaggingUtilities.ReserveTag(18356321u), TaggingUtilities.ReserveTag(18356322u), SPLogType.Engagement, properties);
			try
			{
				if (flag)
				{
					AddSecurityEventReceiver(webForList);
				}
				if (flag2)
				{
					AclListToOwners(list);
				}
				if (flag3 || flag2 || flag4)
				{
					list.Update();
				}
				if (flag5)
				{
					HideHeroIconOnWebPartViews(list);
				}
				sPReliabilityMonitor.Success();
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode == -2130575305)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18678239u), ex);
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18678240u), ex);
				}
				throw;
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(18356323u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPAccessRequest:FixAccessRequestListIfNeeded(): Exception ocurred while trying to fix access request list. Site Id: [{0}]. Web Id: [{1}]. SiteSubscriptionId: [{2}]. Exception: {3}", webForList.Site.ID, webForList.ID, (webForList.Site.SiteSubscription != null && webForList.Site.SiteSubscription.Id != null) ? webForList.Site.SiteSubscription.Id.ToString() : string.Empty, ex2);
		}
	}

	private void AclListToOwners(SPList list)
	{
		SPGroup associatedOwnerGroup = webForList.AssociatedOwnerGroup;
		SPSharingPermissionsHelper.EnsureUniquePermissions(list, copyRoleAssignments: false);
		if (associatedOwnerGroup != null)
		{
			SPRoleAssignment sPRoleAssignment = new SPRoleAssignment(associatedOwnerGroup);
			SPRoleDefinition byType = webForList.RoleDefinitions.GetByType(SPRoleType.Administrator);
			sPRoleAssignment.RoleDefinitionBindings.Add(byType);
			list.RoleAssignments.Add(sPRoleAssignment);
		}
		else
		{
			ULS.SendTraceTag(624012u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "There is no associated owners group on {0} so the access request list is accessible only by site owner.", webForList.Url);
		}
	}

	private static bool SetListProperties(SPList list)
	{
		bool result = false;
		if (!list.Hidden)
		{
			list.Hidden = true;
			result = true;
		}
		if (list.ReadSecurity != 1)
		{
			list.ReadSecurity = 1;
			result = true;
		}
		if (list.WriteSecurity != 1)
		{
			list.WriteSecurity = 1;
			result = true;
		}
		if (list.RequestAccessEnabled)
		{
			list.RequestAccessEnabled = false;
			result = true;
		}
		if (!list.NoCrawl)
		{
			list.NoCrawl = true;
			result = true;
		}
		if (!list.DisableGridEditing)
		{
			list.DisableGridEditing = true;
			result = true;
		}
		return result;
	}

	private static bool AddIndicesToList(SPList list, bool isNewList)
	{
		bool result = false;
		try
		{
			if (!isNewList && (list.ItemCount > list.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation * 4 || list.FieldIndexes.Count >= SPFieldIndexCollection.Capacity))
			{
				ULS.SendTraceTag(18356352u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPAccessRequest.AddIndicesToList(): Either list item count exceeds the max items per operation or the list has the maximum number of indices. ItemCount: [{0}]. IndicesCount: [{1}].", list.ItemCount, list.FieldIndexes.Count);
				return false;
			}
			SPFieldIndexCollection fieldIndexes = list.FieldIndexes;
			SPFieldIndex sPFieldIndex = null;
			SPFieldIndex sPFieldIndex2 = null;
			SPFieldIndex sPFieldIndex3 = null;
			SPFieldIndex sPFieldIndex4 = null;
			SPFieldIndex sPFieldIndex5 = null;
			if (!isNewList)
			{
				sPFieldIndex = fieldIndexes.GetFieldIndexById(SPAccessRequestsUtility.FieldIds.RequestId, bThrowException: false);
				sPFieldIndex2 = fieldIndexes.GetFieldIndexById(SPAccessRequestsUtility.FieldIds.RequestedByUserId, bThrowException: false);
				sPFieldIndex3 = fieldIndexes.GetFieldIndexById(SPAccessRequestsUtility.FieldIds.RequestedForUserId, bThrowException: false);
				sPFieldIndex4 = fieldIndexes.GetFieldIndexById(SPAccessRequestsUtility.FieldIds.Status, bThrowException: false);
				sPFieldIndex5 = fieldIndexes.GetFieldIndexById(SPAccessRequestsUtility.FieldIds.IsInvitation, bThrowException: false);
			}
			if (sPFieldIndex == null)
			{
				fieldIndexes.Add(list.Fields[SPAccessRequestsUtility.FieldIds.RequestId]);
				result = true;
			}
			if (sPFieldIndex2 == null)
			{
				fieldIndexes.Add(list.Fields[SPAccessRequestsUtility.FieldIds.RequestedByUserId]);
				result = true;
			}
			if (sPFieldIndex3 == null)
			{
				fieldIndexes.Add(list.Fields[SPAccessRequestsUtility.FieldIds.RequestedForUserId]);
				result = true;
			}
			if (sPFieldIndex4 == null)
			{
				fieldIndexes.Add(list.Fields[SPAccessRequestsUtility.FieldIds.Status]);
				result = true;
			}
			if (sPFieldIndex5 == null)
			{
				fieldIndexes.Add(list.Fields[SPAccessRequestsUtility.FieldIds.IsInvitation]);
				result = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18356353u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPAccessRequest.AddIndicesToList(): Unexpected failure when adding default indices to list. ItemCount: [{0}]. IndicesCount: [{1}]. Exception: {2}.", list.ItemCount, list.FieldIndexes.Count, ex);
		}
		return result;
	}

	private void HideHeroIconOnWebPartViews(SPList list)
	{
		string serverRelativeUrl = list.Views.DefaultView.ServerRelativeUrl;
		string fullUrl = SPUtility.GetFullUrl(list.ParentWeb.Site, serverRelativeUrl);
		using SPLimitedWebPartManager sPLimitedWebPartManager = list.ParentWeb.GetLimitedWebPartManager(fullUrl, PersonalizationScope.Shared);
		foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in sPLimitedWebPartManager.WebParts)
		{
			if (webPart is XsltListViewWebPart { View: { } view })
			{
				view.SetToolbarType("None");
				view.Update();
			}
		}
	}

	private bool AddWebPartsToDefaultViewPage(SPList list)
	{
		bool result = false;
		string serverRelativeUrl = list.Views.DefaultView.ServerRelativeUrl;
		string fullUrl = SPUtility.GetFullUrl(list.ParentWeb.Site, serverRelativeUrl);
		using (SPLimitedWebPartManager sPLimitedWebPartManager = list.ParentWeb.GetLimitedWebPartManager(fullUrl, PersonalizationScope.Shared))
		{
			if (sPLimitedWebPartManager.WebParts.Count == 1)
			{
				System.Web.UI.WebControls.WebParts.WebPart webPart = sPLimitedWebPartManager.WebParts[0];
				if (webPart is XsltListViewWebPart { ZoneIndex: var zoneIndex } xsltListViewWebPart)
				{
					string zoneID = sPLimitedWebPartManager.GetZoneID(xsltListViewWebPart);
					SPView viewByBaseViewId = list.Views.GetViewByBaseViewId("1");
					SPView viewByBaseViewId2 = list.Views.GetViewByBaseViewId("3");
					AccessRequestsCSRBridge accessRequestsCSRBridge = new AccessRequestsCSRBridge();
					accessRequestsCSRBridge.ChromeState = PartChromeState.Minimized;
					sPLimitedWebPartManager.AddWebPart(accessRequestsCSRBridge, zoneID, zoneIndex);
					int num;
					sPLimitedWebPartManager.AddWebPart(SetupAccessRequestListView(list.ID.ToString(), viewByBaseViewId), zoneID, num = zoneIndex + 1);
					if (SPCollaborationTypesHelper.GuestSharingUIEnabledOnFarm())
					{
						SPView viewByBaseViewId3 = list.Views.GetViewByBaseViewId("2");
						sPLimitedWebPartManager.AddWebPart(SetupAccessRequestListView(list.ID.ToString(), viewByBaseViewId3), zoneID, ++num);
					}
					sPLimitedWebPartManager.AddWebPart(new AccessRequestsHideOldRequestsLink(), zoneID, ++num);
					sPLimitedWebPartManager.AddWebPart(SetupAccessRequestListView(list.ID.ToString(), viewByBaseViewId2), zoneID, ++num);
					sPLimitedWebPartManager.AddWebPart(new AccessRequestsHideOldRequestsOnLoad(), zoneID, ++num);
					sPLimitedWebPartManager.DeleteWebPart(xsltListViewWebPart);
					result = true;
				}
			}
		}
		return result;
	}

	private static XsltListViewWebPart SetupAccessRequestListView(string listId, SPView view)
	{
		XsltListViewWebPart xsltListViewWebPart = new XsltListViewWebPart();
		xsltListViewWebPart.ListName = listId;
		xsltListViewWebPart.XmlDefinition = view.HtmlSchemaXml;
		SPAccessRequestsUtility.SetWebpartDefault(xsltListViewWebPart);
		return xsltListViewWebPart;
	}

	private string TrimToFitTextField(string text)
	{
		if (text == null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CheckInvitationEmailBodyLimit))
		{
			return null;
		}
		if (text.Length > 255)
		{
			text = text.Trim().Substring(0, 255);
			ULS.SendTraceTag(4825686u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Trimming conversation text to {0} characters.", 255);
		}
		return text;
	}

	private static void AddSecurityEventReceiver(SPWeb web)
	{
		ULS.SendTraceTag(1888393u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Registering AccessRequestsEventReceiver");
		SPEventReceiverDefinition sPEventReceiverDefinition = web.EventReceivers.Add();
		Type typeFromHandle = typeof(AccessRequestsSecurityEventReceiver);
		sPEventReceiverDefinition.Type = SPEventReceiverType.InheritanceReset;
		sPEventReceiverDefinition.Assembly = typeFromHandle.Assembly.FullName;
		sPEventReceiverDefinition.Class = typeFromHandle.FullName;
		sPEventReceiverDefinition.Synchronization = SPEventReceiverSynchronization.Asynchronous;
		sPEventReceiverDefinition.Update();
	}

	private static SPGroup GetDefaultMemberGroup(SPWeb web)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessRequestBug1909149))
		{
			SPGroup sPGroup = null;
			if (web != null)
			{
				sPGroup = web.AssociatedMemberGroup;
				if (sPGroup == null)
				{
					sPGroup = web.AssociatedVisitorGroup;
				}
			}
			return sPGroup;
		}
		SPGroup sPGroup2 = web.AssociatedMemberGroup;
		if (sPGroup2 == null)
		{
			sPGroup2 = web.AssociatedVisitorGroup;
		}
		return sPGroup2;
	}

	private IEnumerable<SPInvitationCreationResult> AddPendingInvitationCore(SPWeb webForInvite, SPList listForInvite, SPListItem itemForInvite, SPUser invitedBy, List<string> toEmailAddress, SPGroup group, SPRoleDefinition roleDef, bool includeAnonymousLink, string emailSubject, string emailCustomMessage, bool propagateAcl = false, CachedSenderInformation senderInformation = null, bool sendServerManagedNotification = true)
	{
		return AddPendingInvitationCore(webForInvite, listForInvite, itemForInvite, invitedBy, toEmailAddress, group, roleDef, includeAnonymousLink, useStandardRolesIfAvailable: false, emailSubject, emailCustomMessage, senderInformation, propagateAcl, sendServerManagedNotification);
	}

	private IEnumerable<SPInvitationCreationResult> AddPendingInvitationCore(SPWeb webForInvite, SPList listForInvite, SPListItem itemForInvite, SPUser invitedBy, List<string> toEmailAddress, SPGroup group, SPRoleDefinition roleDef, bool includeAnonymousLink, bool useStandardRolesIfAvailable, string emailSubject, string emailCustomMessage, CachedSenderInformation senderInformation = null, bool propagateAcl = false, bool sendServerManagedNotification = true)
	{
		if (invitedBy == null || toEmailAddress == null || (group == null && roleDef == null))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_ArgumentNullMessage"));
		}
		if (invitedBy.IsShareByLinkGuestUser)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_AnonymousGuestUserCanNotCreateInvitation"));
		}
		if (invitedBy.IsEmailAuthenticationGuestUser)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_EmailAuthGuestUserCanNotCreateInvitation"));
		}
		List<SPInvitationCreationResult> list = new List<SPInvitationCreationResult>();
		SPSecurableObject sPSecurableObject = ((itemForInvite != null) ? itemForInvite : ((listForInvite == null) ? ((SPSecurableObject)webForInvite) : ((SPSecurableObject)listForInvite)));
		if (!SPKillSwitch.IsActivated(FixSharePermissionForInvitation_KillSwitchId, "03/02/2018", "FixSharePermissionForInvitation"))
		{
			if (!SPUtility.DoesUserHavePermissions(invitedBy, SPBasePermissions.ManagePermissions, sPSecurableObject) && (!webForInvite.MembersCanShare || sPSecurableObject.GetType() == typeof(SPList) || (sPSecurableObject.GetType() == typeof(SPWeb) && !SPMembersCanShareUtility.CanMembersShareWebs(webForInvite)) || (sPSecurableObject.GetType() == typeof(SPListItem) && !SPMembersCanShareUtility.CanMembersShareDocuments(SPStandardRoleInformation.GetStandardRoleDefinitions(webForInvite), invitedBy, itemForInvite))))
			{
				throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_InsufficientPermissionsToCreateInvitation"));
			}
		}
		else if (!SPUtility.DoesUserHavePermissions(invitedBy, SPBasePermissions.ManagePermissions, sPSecurableObject) && sPSecurableObject.GetType() == typeof(SPWeb) && !SPMembersCanShareUtility.CanMembersShareWebs(webForInvite) && sPSecurableObject.GetType() == typeof(SPListItem) && !SPMembersCanShareUtility.CanMembersShareDocuments(SPStandardRoleInformation.GetStandardRoleDefinitions(webForInvite), invitedBy, itemForInvite))
		{
			throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_InsufficientPermissionsToCreateInvitation"));
		}
		AnonymousLinkType anonymousLinkType = AnonymousLinkType.None;
		if (includeAnonymousLink && itemForInvite != null)
		{
			anonymousLinkType = SPSharingByLinkHelper.GetAnonymousLinkTypeFromPermissionsRequested(itemForInvite, group, roleDef, useStandardRolesIfAvailable);
		}
		bool createLink = anonymousLinkType != AnonymousLinkType.None;
		foreach (string item in toEmailAddress)
		{
			SPInvitationCreationResult sPInvitationCreationResult = new SPInvitationCreationResult(succeeded: true, item);
			SPListItem retItem = null;
			bool flag = TryGetPendingInvitationCore(item, invitedBy, webForInvite, listForInvite, itemForInvite, out retItem);
			int num = -1;
			bool flag2 = false;
			bool flag3 = false;
			if (flag)
			{
				num = (int)retItem[SPAccessRequestsUtility.FieldIds.Status];
				flag2 = num == 2;
				flag3 = num == 5;
			}
			if (!flag || flag2 || flag3)
			{
				if (createLink)
				{
					bool readWrite = anonymousLinkType == AnonymousLinkType.Edit;
					SPSharingByLinkHelper.EnsureSharingLink(itemForInvite, readWrite);
					createLink = false;
				}
				Uri invitationLink = null;
				sPInvitationCreationResult.Succeeded = AddRequest(webForInvite, listForInvite, itemForInvite, invitedBy, null, item, roleDef, group, anonymousLinkType, null, sendServerManagedNotification, emailSubject, emailCustomMessage, AccessRequestType.Invitations, senderInformation, out invitationLink, propagateAcl, toEmailAddress.Count == 1);
				if (sPInvitationCreationResult.Succeeded)
				{
					sPInvitationCreationResult.InvitationLink = invitationLink;
				}
			}
			else
			{
				UpdatePermissionsAndExtendInvitationIfNeeded(retItem, itemForInvite, ref createLink, roleDef, group, anonymousLinkType, propagateAcl, sendServerManagedNotification, emailCustomMessage, toEmailAddress.Count == 1);
				if (SPSharingEmailHelper.ReturnInvitationLinkFeatureEnabled())
				{
					Uri invitationLink2 = null;
					if (!SPSharingEmailHelper.TryGetInvitationLink(webForInvite, retItem, out invitationLink2))
					{
						ULS.SendTraceTag(4486858u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not get Invitation link.");
					}
					else
					{
						ULS.SendTraceTag(4486859u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Retrieved invitation link '{0}'.", invitationLink2);
						sPInvitationCreationResult.InvitationLink = invitationLink2;
					}
				}
			}
			list.Add(sPInvitationCreationResult);
		}
		return list;
	}

	private bool TryGetPendingInvitationCore(string inviteForEmail, SPUser reqBy, SPWeb web, SPList list, SPListItem item, out SPListItem retItem)
	{
		return SPAccessRequestsUtility.TryGetExistingAccessRequest(accessRequestsList, web, list, item, reqBy.ID, -1, inviteForEmail, isInvitation: true, out retItem);
	}

	private static void UpdatePermissionsAndExtendInvitationIfNeeded(SPListItem retItem, SPListItem itemForInvite, ref bool createLink, SPRoleDefinition roleDef, SPGroup group, AnonymousLinkType anonymousLinkType, bool propagateAcl, bool sendServerManagedNotification = true, string emailCustomMessage = null, bool canSendReminderIfEnabled = false)
	{
		if (SPAccessRequestsUtility.ShouldExtendInvitation(retItem))
		{
			if (createLink && SPAccessRequestsUtility.GetAnonymousLinkType(retItem) != anonymousLinkType)
			{
				bool readWrite = anonymousLinkType == AnonymousLinkType.Edit;
				SPSharingByLinkHelper.EnsureSharingLink(itemForInvite, readWrite);
				createLink = false;
			}
			ULS.SendTraceTag(23353179u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests::UpdatePermissionAndExtendInvitationIfNeeded.");
			SPSecurity.RunWithAllowUnsafeUpdates(retItem.Web, delegate
			{
				SPAccessRequests.ChangeRequestStatus(retItem.ID, 0, roleDef, group, anonymousLinkType, retItem.Web, sendServerManagedNotification, propagateAcl, emailCustomMessage, canSendReminderIfEnabled);
			});
		}
	}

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
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_NoDefaultPermissionsSpecifiedForInvitations"));
			}
			invitation[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested] = roleDef.Id;
			invitation[SPAccessRequestsUtility.FieldIds.PermissionType] = SPAccessRequestsUtility.Strings.roleDefinition;
			permissionLevelRequestedString = roleDef.Name;
		}
		invitation[SPAccessRequestsUtility.FieldIds.AnonymousLinkType] = anonymousLinkType.ToString();
	}
}
