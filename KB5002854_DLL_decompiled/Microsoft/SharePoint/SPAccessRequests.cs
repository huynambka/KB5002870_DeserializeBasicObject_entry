using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Audit.Schema.SharePoint;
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

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "E7DAE9F6-8AA5-4B86-92C8-61941D774C44", Name = "AccessRequests")]
public static class SPAccessRequests
{
	private const string fullControlPermissions = "allsites.fullcontrol";

	private const int contributorRole = 1073741827;

	private static readonly Guid GetRequestItemWithUTC_KillSwitchId = new Guid("EB179C12-EC78-4A1F-9111-BD77DAC88074");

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
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			throw new InvalidOperationException("HttpContext does not exist");
		}
		SPAppRequestContext sPAppRequestContext = SPAppRequestContext.PeekCurrent();
		if (sPAppRequestContext != null)
		{
			if (!string.Equals(sPAppRequestContext.ClientId, "48af08dc-f6d2-435f-b2a7-069abd99c086", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(23963610u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Invalid App Id: {0}", sPAppRequestContext.ClientId);
				throw new UnauthorizedAccessException($"Invalid App Id: {sPAppRequestContext.ClientId} ");
			}
			ULS.SendTraceTag(23963611u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Actionalbe message App Id: {0}", sPAppRequestContext.ClientId);
			MessageCard messageCard = new MessageCard();
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPAccessRequest.QuickActionChangeRequestStatus", TaggingUtilities.ReserveTag(23963612u), TaggingUtilities.ReserveTag(23963613u), TaggingUtilities.ReserveTag(23963614u), SPComponentId.Sharing, SPFeatureId.Sharing_AccessRequest, SPOperationId.Sharing_AccessRequest_QuickActionChangeRequestStatus))
			{
				try
				{
					byte[] data = ConvertToBytes(refreshStatus.UniqueId);
					if (!web.ValidateHash(refreshStatus.Signature, data, SPAccessRequestMessageCard.AccessRequestsMessageCardType))
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23963616u), "Invalid signature");
						throw new InvalidOperationException("Invalid signature");
					}
					using (SPSecurity.CreateSPAppPrincipalAdditionalPermissionsScope("allsites.fullcontrol"))
					{
						using SPSite sPSite = new SPSite(web.Site.ID);
						using SPWeb web2 = sPSite.OpenWeb(web.ID);
						SPList arl = null;
						if (!SPAccessRequestsUtility.TryGetAccessRequestList(web2, out arl) || !Guid.TryParse(refreshStatus.UniqueId, out var result))
						{
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23963615u), "Failed to retrive access request");
							throw new InvalidOperationException("Failed to retrive access request");
						}
						SPListItem itemByUniqueId = arl.GetItemByUniqueId(result);
						int status = refreshStatus.Status;
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						dictionary.Add("newStatus", status);
						Dictionary<string, object> properties = dictionary;
						if ((int)itemByUniqueId[SPAccessRequestsUtility.FieldIds.Status] == 0)
						{
							int iD = itemByUniqueId.ID;
							string roleDefinition = SPAccessRequestsUtility.Strings.roleDefinition;
							if (iD < 0 || status < 0 || status > 5 || (status != 3 && roleDefinition != SPAccessRequestsUtility.Strings.roleDefinition && roleDefinition != SPAccessRequestsUtility.Strings.sharePointGroup))
							{
								throw new ArgumentException("Please check the arguments that you passed in");
							}
							SPAccessRequestsUtility.EnsureUserHasPermsForAccReqList(web2);
							if (!ChangeRequestStatus(iD, status, string.Empty, roleDefinition, 1073741827, web2, sendServerManagedNotification: true, SPAccessRequestsUtility.StatusChangeActionSource.QuickAction))
							{
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24171520u), "ChangeRequestStatus Operation failed in QuickActionChangeRequestStatus");
								throw new InvalidOperationException("Failed to update access request");
							}
						}
						if (RESTfulOperationContext.Current != null)
						{
							RESTfulOperationContext.Current.CardUpdateInBody = "true";
						}
						SPListItem itemByUniqueId2 = arl.GetItemByUniqueId(result, null, bDatesInUtc: true);
						string requestedObjectTitle = ((itemByUniqueId2[SPAccessRequestsUtility.FieldIds.RequestedObjectTitle] != null) ? itemByUniqueId2[SPAccessRequestsUtility.FieldIds.RequestedObjectTitle].ToString() : string.Empty);
						string urlFromFieldUrlValueString = SPAccessRequestsUtility.GetUrlFromFieldUrlValueString(itemByUniqueId2[SPAccessRequestsUtility.FieldIds.RequestedObjectUrl] as string);
						string requestedByDisplayname = ((itemByUniqueId2[SPAccessRequestsUtility.FieldIds.RequestedByDisplayName] != null) ? itemByUniqueId2[SPAccessRequestsUtility.FieldIds.RequestedByDisplayName].ToString() : string.Empty);
						string text = null;
						CultureInfo accessRequestEmailCulture = SPSharingEmailHelper.GetAccessRequestEmailCulture(web);
						text = string.Format(accessRequestEmailCulture, DateTime.Parse((string)itemByUniqueId2["Last_x0020_Modified"], accessRequestEmailCulture, DateTimeStyles.AdjustToUniversal).ToShortDateString());
						string requestCreatedTime = null;
						if (itemByUniqueId2.Versions != null && itemByUniqueId2.Versions.Count > 0)
						{
							SPListItemVersion sPListItemVersion = itemByUniqueId2.Versions[0];
							requestCreatedTime = string.Format(accessRequestEmailCulture, sPListItemVersion.Created.ToShortDateString());
						}
						string approvedByDisplayName = SPResource.GetString(accessRequestEmailCulture, "AccessReqControlAdminName");
						SPFieldUser sPFieldUser = (SPFieldUser)itemByUniqueId2.Fields[SPAccessRequestsUtility.FieldIds.ApprovedBy];
						SPFieldUserValue sPFieldUserValue = ((itemByUniqueId2[SPAccessRequestsUtility.FieldIds.ApprovedBy] != null) ? (sPFieldUser.GetFieldValue(itemByUniqueId2[SPAccessRequestsUtility.FieldIds.ApprovedBy].ToString()) as SPFieldUserValue) : null);
						if (sPFieldUserValue != null)
						{
							approvedByDisplayName = sPFieldUserValue.LookupValue;
						}
						bool flag = (int)itemByUniqueId2[SPAccessRequestsUtility.FieldIds.Status] == 1;
						string approvedByEmail = (flag ? sPFieldUserValue.Email : string.Empty);
						string requestConversation = ((itemByUniqueId2[SPAccessRequestsUtility.FieldIds.Conversation] != null) ? itemByUniqueId2[SPAccessRequestsUtility.FieldIds.Conversation].ToString() : string.Empty);
						int num = ((itemByUniqueId2[SPAccessRequestsUtility.FieldIds.RequestedByUserId] != null) ? ((int)itemByUniqueId2[SPAccessRequestsUtility.FieldIds.RequestedByUserId]) : (-1));
						SPUser sPUser = ((num > 0) ? web.SiteUsers.GetByID(num) : null);
						string requestedByEmail = ((sPUser != null) ? sPUser.Email : string.Empty);
						if (SPAccessRequestsUtility.TryGetFileName(web, itemByUniqueId2, urlFromFieldUrlValueString, out var fileName))
						{
							requestedObjectTitle = fileName;
						}
						messageCard = SPAccessRequestMessageCard.GetRefreshCard(requestedObjectTitle, urlFromFieldUrlValueString, requestedByDisplayname, requestedByEmail, requestCreatedTime, text, approvedByDisplayName, approvedByEmail, requestConversation, flag, web, refreshStatus.HasProfilePicture);
						sPReliabilityMonitor.Success(properties);
					}
				}
				catch (UnauthorizedAccessException ex)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23963617u), ex);
					throw;
				}
				catch (Exception ex2)
				{
					sPReliabilityMonitor.UnexpectedFailure(ex2);
					throw;
				}
				finally
				{
					if (messageCard.Sections == null && RESTfulOperationContext.Current != null)
					{
						RESTfulOperationContext.Current.CardActionStatus = SPResource.GetString(CultureInfo.CurrentUICulture, "AccReqMC_Error_Message");
					}
				}
			}
			return messageCard;
		}
		throw new InvalidOperationException("Context does not exist");
	}

	[ClientCallable]
	public static void ChangeRequestStatus(int itemId, int newStatus, string convStr, string permType, int permissionLevel)
	{
		if (SPContext.Current == null || SPContext.Current.Web == null || itemId < 0 || newStatus < 0 || newStatus > 5 || (newStatus != 3 && ((permType != SPAccessRequestsUtility.Strings.roleDefinition && permType != SPAccessRequestsUtility.Strings.sharePointGroup) || permissionLevel < 0)))
		{
			throw new ArgumentException("Please check the arguments that you passed in");
		}
		SPAccessRequestsUtility.EnsureUserHasPermsForAccReqList(SPContext.Current.Web);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("newStatus", newStatus);
		Dictionary<string, object> properties = dictionary;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPAccessRequests.ChangeRequestStatus", TaggingUtilities.ReserveTag(20484893u), TaggingUtilities.ReserveTag(20484894u), TaggingUtilities.ReserveTag(20484895u), SPLogType.Engagement, properties);
		try
		{
			if (!ChangeRequestStatus(itemId, newStatus, convStr, permType, permissionLevel, SPContext.Current.Web, sendServerManagedNotification: true, SPAccessRequestsUtility.StatusChangeActionSource.WebPage))
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20526686u), "Operation failed");
				throw new InvalidOperationException();
			}
			sPReliabilityMonitor.Success(properties);
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex, properties);
			throw;
		}
	}

	[ClientCallable]
	public static void ChangeRequestStatusBulk(List<int> requestIds, int newStatus)
	{
		if (SPContext.Current == null || SPContext.Current.Web == null || requestIds == null || requestIds.Count == 0 || newStatus < 0 || newStatus > 5)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestsArgumentsExceptionMessage"));
		}
		SPAccessRequestsUtility.EnsureUserHasPermsForAccReqList(SPContext.Current.Web);
		foreach (int requestId in requestIds)
		{
			if (requestId < 0)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestsIvalidItemIdExceptionMessage"));
			}
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("newStatus", newStatus);
		dictionary.Add("count", requestIds.Count);
		Dictionary<string, object> properties = dictionary;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPAccessRequests.ChangeRequestStatusBulk", TaggingUtilities.ReserveTag(20484896u), TaggingUtilities.ReserveTag(20484897u), TaggingUtilities.ReserveTag(20484898u), SPLogType.Engagement, properties);
		try
		{
			bool flag = false;
			SPList arl = null;
			if (SPAccessRequestsUtility.TryGetAccessRequestList(SPContext.Current.Web, out arl))
			{
				SPListItemCollection itemsByManyIds = arl.GetItemsByManyIds(requestIds, (uint)requestIds.Count, cacheRowsetAndId: true);
				itemsByManyIds.BeginLoadData();
				try
				{
					SPUserCollection usersForRequests = GetUsersForRequests(arl, itemsByManyIds);
					SPGroupCollection groups = null;
					IEnumerable<SPRoleDefinition> roleDefs = null;
					if (newStatus != 3)
					{
						groups = GetGroupCollectionForRequests(arl, itemsByManyIds);
						int defaultRoleDefinitionId = -1;
						roleDefs = SPSharingPermissionsHelper.GetAssociatedRoleDefinitions(arl.ParentWeb, usePredefinedRoles: false, out defaultRoleDefinitionId);
					}
					foreach (SPListItem item in itemsByManyIds)
					{
						int valueAsInt = -1;
						if ((newStatus != 1 && newStatus != 2) || SPAccessRequestsUtility.TryParseValueAsInt(item[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested], out valueAsInt))
						{
							UpdateItem(newStatus, null, string.Empty, (string)item[SPAccessRequestsUtility.FieldIds.PermissionType], valueAsInt, extendInvitation: false, null, arl, item, usersForRequests, groups, roleDefs);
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
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20484899u), "Operation failed", properties);
				throw new InvalidOperationException();
			}
			sPReliabilityMonitor.Success(properties);
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex, properties);
			throw;
		}
	}

	public static void AcceptInvitation(SPListItem invitation, SPUser guestUser, bool blockGrantPermission)
	{
		SPAccessRequestsUtility.EnsureUserHasPermsForAccReqList(invitation.Web);
		int valueAsInt = -1;
		if (SPAccessRequestsUtility.TryParseValueAsInt(invitation[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested], out valueAsInt))
		{
			ULS.SendTraceTag(20500829u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests: AcceptInvitation with disable propagate acl.");
			ChangeRequestStatus(invitation.ID, 2, guestUser, string.Empty, (string)invitation[SPAccessRequestsUtility.FieldIds.PermissionType], valueAsInt, extendInvitation: false, null, invitation.Web, sendServerManagedNotification: true, !blockGrantPermission);
			return;
		}
		throw new InvalidOperationException();
	}

	public static void AcceptInvitation(SPListItem invitation, SPUser guestUser)
	{
		SPAccessRequestsUtility.EnsureUserHasPermsForAccReqList(invitation.Web);
		int valueAsInt = -1;
		bool propagateAcl = false;
		if (SPAccessRequestsUtility.TryParseValueAsInt(invitation[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested], out valueAsInt))
		{
			try
			{
				propagateAcl = invitation["PropagateAcl"] != null && (bool)invitation["PropagateAcl"];
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(18666835u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests: AcceptInvitation current item does not have field propagate acl. Error is {0}.", ex.ToString());
			}
			ChangeRequestStatus(invitation.ID, 2, guestUser, string.Empty, (string)invitation[SPAccessRequestsUtility.FieldIds.PermissionType], valueAsInt, extendInvitation: false, null, invitation.Web, sendServerManagedNotification: true, propagateAcl);
			return;
		}
		throw new InvalidOperationException();
	}

	[ClientCallable]
	public static void UpdateConversation(int itemId, string convStr, SPWeb web)
	{
		SPAccessRequestsUtility.EnsureUserHasPermsForAccReqList(web);
		ChangeRequestStatus(itemId, -1, convStr, null, -1, web);
	}

	internal static bool ChangeRequestStatus(int itemId, int newStatus, SPUser reqForUser, string convStr, string permType, int permissionLevel, bool extendInvitation, string anonLinkType, SPWeb web, bool sendServerManagedNotification = true, bool propagateAcl = false, string emailCustomMessage = null, SPAccessRequestsUtility.StatusChangeActionSource source = SPAccessRequestsUtility.StatusChangeActionSource.General, bool canSendReminderIfEnabled = false)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected O, but got Unknown
		SPList arl = null;
		bool result = false;
		if (SPAccessRequestsUtility.TryGetAccessRequestList(web, out arl))
		{
			SPListItem sPListItem = null;
			if (!SPKillSwitch.IsActivated(GetRequestItemWithUTC_KillSwitchId, "02/12/2018", "ChangeRequestStatus"))
			{
				SPListItem itemById = arl.GetItemById(itemId.ToString(), itemId, null, cacheRowsetAndId: true, null, bDatesInUtc: true);
				sPListItem = itemById;
			}
			else
			{
				List<int> list = new List<int>();
				list.Add(itemId);
				SPListItemCollection itemsByManyIds = arl.GetItemsByManyIds(list, 1u, cacheRowsetAndId: true);
				if (itemsByManyIds != null && itemsByManyIds.Count == 1)
				{
					sPListItem = itemsByManyIds[0];
				}
			}
			if (sPListItem != null)
			{
				result = ChangeRequestStatusCore(newStatus, reqForUser, convStr, permType, permissionLevel, extendInvitation, anonLinkType, arl, sPListItem, propagateAcl, sendServerManagedNotification, emailCustomMessage, canSendReminderIfEnabled);
				if (newStatus != 0)
				{
					IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)SPOperationId.Sharing_AccessRequest_ResponseTime), NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint), NullableEnum.op_Implicit((Enum)SPComponentId.Sharing), NullableEnum.op_Implicit((Enum)SPFeatureId.Sharing_AccessRequest), NullableEnum.op_Implicit((Enum)SPPropertyId.SharePoint), NullableEnum.op_Implicit((Enum)null), true, SPUserEngagement.GetUserKey(), (web.Site.SiteSubscription == null) ? default(Guid) : ((Guid)web.Site.SiteSubscription.Id), ULS.CorrelationGet());
					try
					{
						DateTime value = DateTime.SpecifyKind((DateTime)sPListItem[SPAccessRequestsUtility.FieldIds.CreatedId], DateTimeKind.Utc);
						double totalHours = DateTime.UtcNow.Subtract(value).TotalHours;
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						dictionary.Add("ResponseTime", totalHours);
						Dictionary<string, object> properties = dictionary;
						switch (source)
						{
						case SPAccessRequestsUtility.StatusChangeActionSource.General:
							((QosEventBase)val).SetResult((QosErrorType)0, "success", 0, (string)null);
							break;
						case SPAccessRequestsUtility.StatusChangeActionSource.QuickAction:
							SPReliabilityMonitorBase.WriteUsageTag(36230278u, "log quick action access request response time", null, (web.Site.SiteSubscription == null) ? default(Guid) : ((Guid)web.Site.SiteSubscription.Id), properties);
							((QosEventBase)val).SetResult((QosErrorType)0, "success", 0, $"QuickActionResponseTime, {totalHours}");
							break;
						case SPAccessRequestsUtility.StatusChangeActionSource.WebPage:
							SPReliabilityMonitorBase.WriteUsageTag(36230279u, "log web page access request response time", null, (web.Site.SiteSubscription == null) ? default(Guid) : ((Guid)web.Site.SiteSubscription.Id), properties);
							((QosEventBase)val).SetResult((QosErrorType)0, "success", 0, $"WebPageResponseTime, {totalHours}");
							break;
						}
					}
					catch (Exception ex)
					{
						((QosEventBase)val).SetResult((QosErrorType)2, "Unexpected failure", 0, "fail to log response time");
						ULS.SendTraceTag(25515862u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests: failed to log access request response time due to {0}", ex);
					}
					SPLogger.LogEvent(val, SPLogLevel.Information, "ChangeRequestStatus", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\SPAccessRequests.cs", 5333);
				}
			}
		}
		return result;
	}

	internal static bool ChangeRequestStatus(int itemId, int newStatus, string convStr, string permType, int permissionLevel, SPWeb web, bool sendServerManagedNotification = true, SPAccessRequestsUtility.StatusChangeActionSource source = SPAccessRequestsUtility.StatusChangeActionSource.General)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExtendInvitationOnStatusChangeToPending) && newStatus == 0)
		{
			return ChangeRequestStatus(itemId, newStatus, null, convStr, permType, permissionLevel, extendInvitation: true, null, web, sendServerManagedNotification, propagateAcl: false, null, source);
		}
		return ChangeRequestStatus(itemId, newStatus, null, convStr, permType, permissionLevel, extendInvitation: false, null, web, sendServerManagedNotification, propagateAcl: false, null, source);
	}

	internal static bool ChangeRequestStatus(int requestId, int newStatus, SPRoleDefinition roleDef, SPGroup group, AnonymousLinkType anonymousLinkType, SPWeb web, bool sendServerManagedNotification = true, bool propagateAcl = false, string emailCustomMessage = null, bool canSendReminderIfEnabled = false)
	{
		string empty = string.Empty;
		int num = -1;
		if (group != null)
		{
			num = group.ID;
			empty = SPAccessRequestsUtility.Strings.sharePointGroup;
		}
		else
		{
			if (roleDef == null)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessRequestList_NoDefaultPermissionsSpecifiedForInvitations"));
			}
			num = roleDef.Id;
			empty = SPAccessRequestsUtility.Strings.roleDefinition;
		}
		return ChangeRequestStatus(requestId, newStatus, null, string.Empty, empty, num, extendInvitation: true, anonymousLinkType.ToString(), web, sendServerManagedNotification, propagateAcl, emailCustomMessage, SPAccessRequestsUtility.StatusChangeActionSource.General, canSendReminderIfEnabled);
	}

	private static bool ChangeRequestStatusCore(int newStatus, SPUser reqFor, string convStr, string permType, int newPermissionLevel, bool extendInvitation, string anonLinkType, SPList accReqList, SPListItem request, bool propagateAcl, bool sendServerManagedNotification = true, string emailCustomMessage = null, bool canSendReminderIfEnabled = false)
	{
		bool result = false;
		if (request != null)
		{
			SPUserCollection usersForRequest = GetUsersForRequest(accReqList, request, reqFor);
			IEnumerable<SPRoleDefinition> roleDefs = null;
			SPGroupCollection groups = null;
			if (!string.IsNullOrEmpty(permType))
			{
				if (permType.Equals(SPAccessRequestsUtility.Strings.sharePointGroup))
				{
					groups = GetGroupCollectionForRequest(accReqList, permType, newPermissionLevel);
				}
				else
				{
					int defaultRoleDefinitionId = -1;
					roleDefs = SPSharingPermissionsHelper.GetAssociatedRoleDefinitions(accReqList.ParentWeb, usePredefinedRoles: false, out defaultRoleDefinitionId);
				}
			}
			UpdateItem(newStatus, reqFor, convStr, permType, newPermissionLevel, extendInvitation, anonLinkType, accReqList, request, usersForRequest, groups, roleDefs, sendServerManagedNotification, propagateAcl, emailCustomMessage, canSendReminderIfEnabled);
			result = true;
		}
		return result;
	}

	private static SPGroupCollection GetGroupCollectionForRequests(SPList accReqList, SPListItemCollection items)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (SPListItem item in items)
		{
			AddGroupsNeededForRequest(hashSet, item);
		}
		SPGroupCollection result = null;
		if (hashSet.Count > 0)
		{
			int[] array = new int[hashSet.Count];
			hashSet.CopyTo(array, 0);
			result = accReqList.ParentWeb.SiteGroups.GetCollection(array);
		}
		return result;
	}

	private static SPGroupCollection GetGroupCollectionForRequest(SPList accReqList, string permType, int permissionLevel)
	{
		SPGroupCollection result = null;
		if (permType == SPAccessRequestsUtility.Strings.sharePointGroup)
		{
			List<int> list = new List<int>();
			list.Add(permissionLevel);
			if (list.Count > 0)
			{
				result = accReqList.ParentWeb.SiteGroups.GetCollection(list.ToArray());
			}
		}
		return result;
	}

	private static void AddGroupsNeededForRequest(HashSet<int> groupsNeeded, SPListItem item)
	{
		if (item[SPAccessRequestsUtility.FieldIds.PermissionType].Equals(SPAccessRequestsUtility.Strings.sharePointGroup))
		{
			object value = item[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested];
			int valueAsInt = 0;
			if (SPAccessRequestsUtility.TryParseValueAsInt(value, out valueAsInt))
			{
				groupsNeeded.Add(valueAsInt);
			}
		}
	}

	private static SPUserCollection GetUsersForRequests(SPList accReqList, SPListItemCollection requestCollection)
	{
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (SPListItem item in requestCollection)
		{
			GetUserIdFromRequest(item, hashSet2);
		}
		GetUserLoginNamesForRequests(hashSet2, hashSet, accReqList.ParentWeb.SiteUserInfoList);
		string[] array = new string[hashSet.Count];
		hashSet.CopyTo(array);
		return accReqList.ParentWeb.SiteUsers.GetCollection(array);
	}

	private static SPUserCollection GetUsersForRequest(SPList accReqList, SPListItem item, SPUser invitationUser)
	{
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<int> hashSet2 = new HashSet<int>();
		GetUserIdFromRequest(item, hashSet2);
		GetUserLoginNamesForRequests(hashSet2, hashSet, accReqList.ParentWeb.SiteUserInfoList);
		if (invitationUser != null)
		{
			hashSet.Add(invitationUser.LoginName);
		}
		string[] array = new string[hashSet.Count];
		hashSet.CopyTo(array);
		return accReqList.ParentWeb.SiteUsers.GetCollection(array);
	}

	private static void GetUserIdFromRequest(SPListItem item, HashSet<int> userIdsHash)
	{
		int item2 = (int)item[SPAccessRequestsUtility.FieldIds.RequestedByUserId];
		int item3 = (int)item[SPAccessRequestsUtility.FieldIds.RequestedForUserId];
		userIdsHash.Add(item2);
		userIdsHash.Add(item3);
	}

	private static void GetUserLoginNamesForRequests(HashSet<int> userIds, HashSet<string> userLogins, SPList userInfoList)
	{
		List<int> list = new List<int>();
		foreach (int userId in userIds)
		{
			list.Add(userId);
		}
		SPListItemCollection itemsByManyIds = userInfoList.GetItemsByManyIds(list, (uint)userIds.Count, cacheRowsetAndId: true);
		foreach (SPListItem item in itemsByManyIds)
		{
			userLogins.Add((string)item[new Guid("bfc6f32c-668c-43c4-a903-847cca2f9b3c")]);
		}
	}

	private static void UpdateItem(int newStatus, SPUser reqFor, string convStr, string permType, int permissionLevel, bool extendInvitation, string anonLinkType, SPList accReqList, SPListItem item, SPUserCollection users, SPGroupCollection groups, IEnumerable<SPRoleDefinition> roleDefs, bool sendServerManagedNotification = true, bool propagateAcl = false, string emailCustomMessage = null, bool canSendReminderIfEnabled = false)
	{
		try
		{
			SPCachedItemEventProperties sPCachedItemEventProperties = new SPCachedItemEventProperties(item);
			sPCachedItemEventProperties.Site = accReqList.ParentWeb.Site;
			sPCachedItemEventProperties.Web = accReqList.ParentWeb;
			sPCachedItemEventProperties.List = accReqList;
			sPCachedItemEventProperties.SendInvitationEmail = sendServerManagedNotification;
			sPCachedItemEventProperties.PropagateAcl = propagateAcl;
			sPCachedItemEventProperties.CanSendReminderIfEnabled = canSendReminderIfEnabled;
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalUserPropagateAcl))
			{
				if (SPSharingEmailHelper.UpgradeAccessRequestList(accReqList, "PropagateAcl"))
				{
					item["PropagateAcl"] = propagateAcl;
					ULS.SendTraceTag(18666836u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "UpdateItem: Upgrade Access Request list to update the field {0} has succeeded", "PropagateAcl");
				}
				else
				{
					ULS.SendTraceTag(18666837u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "UpdateItem: Upgrade Access Request list to add the field {0} has failed", "PropagateAcl");
				}
			}
			if (permissionLevel > 0)
			{
				sPCachedItemEventProperties.AfterProperties[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested] = permissionLevel.ToString(CultureInfo.InvariantCulture);
			}
			if (!string.IsNullOrEmpty(permType))
			{
				sPCachedItemEventProperties.AfterProperties[SPAccessRequestsUtility.FieldIds.PermissionType] = permType;
			}
			if (!string.IsNullOrEmpty(convStr))
			{
				ULS.SendTraceTag(3549335u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPAccessRequests::UpdateItem - Update Access Request conversation start.");
				sPCachedItemEventProperties.AfterProperties[SPAccessRequestsUtility.FieldIds.Conversation] = convStr;
			}
			if (emailCustomMessage != null)
			{
				sPCachedItemEventProperties.AfterProperties[SPAccessRequestsUtility.FieldIds.ExtendedWelcomeEmailBody] = emailCustomMessage;
			}
			if (newStatus >= 0)
			{
				sPCachedItemEventProperties.AfterProperties[SPAccessRequestsUtility.FieldIds.Status] = newStatus.ToString(CultureInfo.InvariantCulture);
			}
			if (reqFor != null)
			{
				sPCachedItemEventProperties.AfterProperties[SPAccessRequestsUtility.FieldIds.RequestedForUserId] = reqFor.ID.ToString(CultureInfo.InvariantCulture);
			}
			if (extendInvitation)
			{
				sPCachedItemEventProperties.AfterProperties[SPAccessRequestsUtility.FieldIds.Status] = 0.ToString(CultureInfo.InvariantCulture);
				sPCachedItemEventProperties.AfterProperties[SPAccessRequestsUtility.FieldIds.Expires] = SPAccessRequestsUtility.GetExpiryDateForInvitations();
			}
			if (!string.IsNullOrEmpty(anonLinkType))
			{
				sPCachedItemEventProperties.AfterProperties[SPAccessRequestsUtility.FieldIds.AnonymousLinkType] = anonLinkType;
			}
			SPAuditContext auditContext = new SPAuditContext();
			if (SPAccessRequestsOperationHandler.ItemUpdating(sPCachedItemEventProperties, users, groups, roleDefs))
			{
				ULS.SendTraceTag(23353180u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests::UpdateItem: we will start ItemUpdating for the list item.");
				SPAccessRequestsOperationHandler.IsStatusChanging(sPCachedItemEventProperties, out var newStatus2);
				bool flag = false;
				if (permissionLevel > 0)
				{
					flag = AuditRequestItemPermissionLevelChange(item, sPCachedItemEventProperties, auditContext, groups, roleDefs);
					UpdateRequestItemProperty(SPAccessRequestsUtility.FieldIds.PermissionLevelRequested, "PermissionLevelRequested", item, sPCachedItemEventProperties, null);
				}
				if (!string.IsNullOrEmpty(permType))
				{
					UpdateRequestItemProperty(SPAccessRequestsUtility.FieldIds.PermissionType, "PermissionType", item, sPCachedItemEventProperties, null);
				}
				if (emailCustomMessage != null)
				{
					UpdateRequestItemProperty(SPAccessRequestsUtility.FieldIds.ExtendedWelcomeEmailBody, "ExtendedWelcomeEmailBody", item, sPCachedItemEventProperties, null);
				}
				if (!string.IsNullOrEmpty(convStr))
				{
					UpdateRequestItemProperty(SPAccessRequestsUtility.FieldIds.Conversation, "Conversation", item, sPCachedItemEventProperties, null);
				}
				if (newStatus >= 0)
				{
					UpdateRequestItemProperty(SPAccessRequestsUtility.FieldIds.Status, "Status", item, sPCachedItemEventProperties, null);
				}
				if (reqFor != null)
				{
					UpdateRequestItemProperty(SPAccessRequestsUtility.FieldIds.RequestedForUserId, "RequestedForUserId", item, sPCachedItemEventProperties, null);
				}
				if (extendInvitation)
				{
					ULS.SendTraceTag(23353181u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests::UpdateItem:invitation will be extended.");
					UpdateRequestItemProperty(SPAccessRequestsUtility.FieldIds.Status, "Status", item, sPCachedItemEventProperties, null);
					flag = UpdateRequestItemProperty(SPAccessRequestsUtility.FieldIds.Expires, "Expire date", item, sPCachedItemEventProperties, auditContext) || flag;
				}
				if (!string.IsNullOrEmpty(anonLinkType))
				{
					UpdateRequestItemProperty(SPAccessRequestsUtility.FieldIds.AnonymousLinkType, "AnonymousLinkType", item, sPCachedItemEventProperties, null);
				}
				ULS.SendTraceTag(23353182u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests::UpdateItem: we set needed properties that will be updated.");
				item.Update();
				ULS.SendTraceTag(23353183u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests::UpdateItem: Successfully finished updating item.");
				AuditItemModifiedAction(item, newStatus2, reqFor, groups, roleDefs, auditContext, flag);
				if (!string.IsNullOrEmpty(convStr))
				{
					ULS.SendTraceTag(3549336u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPAccessRequests::UpdateItem - Update Access Request conversation success.");
				}
				return;
			}
			throw new InvalidOperationException("The operation couldn't be completed. Please try again or contact your administrator.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23353184u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests::UpdateItem - Update invitation failed with exception {0}.", ex.ToString());
			throw new InvitationUpdateException();
		}
	}

	private static bool UpdateRequestItemProperty(Guid propertyGuid, string propertyName, SPListItem requestItem, SPCachedItemEventProperties newProperties, SPAuditContext auditContext)
	{
		bool result = false;
		if (auditContext != null)
		{
			string text = ((requestItem[propertyGuid] != null) ? requestItem[propertyGuid].ToString() : string.Empty);
			string text2 = ((newProperties.AfterProperties[propertyGuid] != null) ? newProperties.AfterProperties[propertyGuid].ToString() : string.Empty);
			if (!string.Equals(text, text2, StringComparison.OrdinalIgnoreCase))
			{
				auditContext.ModifiedProperties.Add(propertyName, text, text2);
				result = true;
			}
			ULS.SendTraceTag(23353185u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPAccessRequests::UpdateRequestItemProperty:The property '{0}' of value '{1'} will be updated with '{2}'.", propertyName, text, text2);
		}
		requestItem[propertyGuid] = newProperties.AfterProperties[propertyGuid];
		return result;
	}

	private static bool AuditRequestItemPermissionLevelChange(SPListItem requestItem, SPCachedItemEventProperties newProperties, SPAuditContext auditContext, SPGroupCollection groups, IEnumerable<SPRoleDefinition> roleDefs)
	{
		Guid permissionLevelRequested = SPAccessRequestsUtility.FieldIds.PermissionLevelRequested;
		Guid permissionType = SPAccessRequestsUtility.FieldIds.PermissionType;
		bool result = false;
		if (auditContext == null)
		{
			ULS.SendTraceTag(23459525u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditRequestItemPermissionLevelChange: auditContext is null.");
			return false;
		}
		if (requestItem == null)
		{
			ULS.SendTraceTag(23459526u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditRequestItemPermissionLevelChange: requestItem is null.");
			return false;
		}
		string text = ((requestItem[permissionLevelRequested] != null) ? requestItem[permissionLevelRequested].ToString() : string.Empty);
		string text2 = ((newProperties.AfterProperties[permissionLevelRequested] != null) ? newProperties.AfterProperties[permissionLevelRequested].ToString() : string.Empty);
		if (!string.Equals(text, text2, StringComparison.OrdinalIgnoreCase) && int.TryParse(text2, out var result2) && int.TryParse(text, out var result3))
		{
			string text3 = string.Empty;
			string text4 = string.Empty;
			string text5 = ((requestItem[permissionType] != null) ? requestItem[permissionType].ToString() : string.Empty);
			string text6 = ((newProperties.AfterProperties[permissionType] != null) ? newProperties.AfterProperties[permissionType].ToString() : string.Empty);
			if (!string.IsNullOrEmpty(text5) && !string.IsNullOrEmpty(text6))
			{
				if (text6.Equals(SPAccessRequestsUtility.Strings.roleDefinition, StringComparison.OrdinalIgnoreCase))
				{
					if (roleDefs != null && roleDefs.Any())
					{
						foreach (SPRoleDefinition roleDef in roleDefs)
						{
							if (roleDef != null && result2 == roleDef.Id)
							{
								text3 = roleDef.Name;
								break;
							}
						}
					}
				}
				else
				{
					if (groups != null)
					{
						text3 = groups.GetStringNoThrow();
					}
					if (string.IsNullOrEmpty(text3))
					{
						SPGroup byIDNoThrow = requestItem.Web.SiteGroups.GetByIDNoThrow(result2);
						if (byIDNoThrow != null)
						{
							text3 = byIDNoThrow.Name;
						}
					}
				}
				if (text5.Equals(SPAccessRequestsUtility.Strings.roleDefinition, StringComparison.OrdinalIgnoreCase))
				{
					SPRoleDefinition byIdNoThrow = requestItem.Web.RoleDefinitions.GetByIdNoThrow(result3);
					if (byIdNoThrow != null)
					{
						text4 = byIdNoThrow.Name;
					}
				}
				else
				{
					SPGroup byIDNoThrow2 = requestItem.Web.SiteGroups.GetByIDNoThrow(result3);
					if (byIDNoThrow2 != null)
					{
						text4 = byIDNoThrow2.Name;
					}
				}
			}
			result = true;
			auditContext.ModifiedProperties.Add("Sharing level", string.IsNullOrEmpty(text4) ? text : text4, string.IsNullOrEmpty(text3) ? text2 : text3);
		}
		return result;
	}

	private static void AuditItemModifiedAction(SPListItem requestItem, int itemStatus, SPUser affectedUser, SPGroupCollection groups, IEnumerable<SPRoleDefinition> roleDefs, SPAuditContext auditContext, bool isUpdated)
	{
		Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation? operationType = null;
		if (!ShouldAuditItemModified(requestItem, itemStatus, isUpdated, out var target, out operationType, out var _) || !operationType.HasValue || SPAuditLog.ShouldSuppressAuditOperation(operationType.Value))
		{
			return;
		}
		try
		{
			string text = SPAccessRequestsUtility.GetRequestItemFieldString(requestItem, SPAccessRequestsUtility.FieldIds.RequestedFor);
			string requestItemFieldString = SPAccessRequestsUtility.GetRequestItemFieldString(requestItem, SPAccessRequestsUtility.FieldIds.RequestedForUserId);
			bool flag = Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingInvitationAccepted == operationType;
			AffectedPrincipal auditItemModifiedAffectedPrincipal = GetAuditItemModifiedAffectedPrincipal(affectedUser, requestItemFieldString, text, flag);
			if (auditItemModifiedAffectedPrincipal == null)
			{
				ULS.SendTraceTag(17326228u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditItemModifiedAction: Failed to extract AffectedPrincipal. RequestedFor: '{0}'. RequestedForId: '{1}'.", text, requestItemFieldString);
				return;
			}
			string requestItemFieldString2 = SPAccessRequestsUtility.GetRequestItemFieldString(requestItem, SPAccessRequestsUtility.FieldIds.PermissionLevelRequested);
			if (auditContext == null)
			{
				auditContext = new SPAuditContext();
			}
			if (Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AccessRequestApproved == operationType)
			{
				AuditItemModifiedSetPermissionsEventData(auditContext, groups, roleDefs, requestItemFieldString2);
			}
			if (flag)
			{
				AuditItemModifiedSetPermissionsEventData(auditContext, groups, roleDefs, requestItemFieldString2);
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
			Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointSharingOperationAuditRecord.WriteItem(operationType.Value, target, auditItemModifiedAffectedPrincipal, auditContext);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17326229u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditItemModifiedAction: Exception encountered '{0}'", ex.ToString());
		}
	}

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
			ULS.SendTraceTag(17326230u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "ShouldAuditItemModified: requestItem is null.");
			return false;
		}
		try
		{
			RequestedObjectInfo requestedObjectInfo = SPAccessRequestsOperationHandler.FindUniquelyPermissionedObjectRequested(requestItem, requestItem.Web, doNotBreakInheritance: true);
			if (requestedObjectInfo.SecurableObject == null)
			{
				ULS.SendTraceTag(17326231u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "ShouldAuditItemModified: Failed to load the shared/requested sharepoint resource for item: '{0}'.", requestItem.ID);
				return false;
			}
			target = requestedObjectInfo.SecurableObject;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17326232u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "ShouldAuditItemModified: Exception encountered while extracting requested object: '{0}'", ex.ToString());
			return false;
		}
		try
		{
			if (!SPAccessRequestsUtility.TryGetRequestItemFieldBool(requestItem, SPAccessRequestsUtility.FieldIds.IsInvitation, out isInvitation))
			{
				ULS.SendTraceTag(17334409u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "ShouldAuditItemModified: Could not determine the type of the request.");
				return false;
			}
			Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation? itemModifiedOperationType = GetItemModifiedOperationType((SPAccessRequestsUtility.StatusToInt)itemStatus, isInvitation, isUpdated);
			if (!itemModifiedOperationType.HasValue)
			{
				ULS.SendTraceTag(17326233u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "ShouldAuditItemModified: Skipping audit for this event. Status: '{0}'. IsInvitation: '{1}'.", itemStatus, isInvitation);
				return false;
			}
			operationType = itemModifiedOperationType;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(17326234u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "ShouldAuditItemModified: Failed to extract operation type: '{0}'", ex2.ToString());
			return false;
		}
		return true;
	}

	private static AffectedPrincipal GetAuditItemModifiedAffectedPrincipal(SPUser affectedUser, string requestedForIdString, string requestedFor, bool isInvitationAccepted)
	{
		AffectedPrincipal affectedPrincipal = null;
		int result = 0;
		if (affectedUser != null)
		{
			return new AffectedPrincipal(affectedUser);
		}
		if (isInvitationAccepted)
		{
			Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType type = Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType.Guest;
			if (Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointBaseAuditRecord.TryGetCurrentUser(out var loginName, out var _))
			{
				ULS.SendTraceTag(17326235u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "GetAuditItemModifiedAffectedPrincipal: Extracting current thread user to log as affected principal. RequestedFor: '{0}'. RequestedForId: '{1}'.", requestedFor, requestedForIdString);
				return new AffectedPrincipal(loginName, type);
			}
			ULS.SendTraceTag(17326236u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "GetAuditItemModifiedAffectedPrincipal: Failed to extract current thread user. Will not record affected principal.", requestedFor, requestedForIdString);
			return new AffectedPrincipal();
		}
		if (!string.IsNullOrEmpty(requestedFor))
		{
			ULS.SendTraceTag(17326237u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "GetAuditItemModifiedAffectedPrincipal: Using requestedFor user id to grab affected principal info. RequestedFor: '{0}'. RequestedForId: '{1}'.", requestedFor, requestedForIdString);
			return new AffectedPrincipal(requestedFor);
		}
		if (!string.IsNullOrEmpty(requestedForIdString) && int.TryParse(requestedForIdString, out result) && result > 0)
		{
			ULS.SendTraceTag(17326238u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "GetAuditItemModifiedAffectedPrincipal: Using requestedFor user id to grab affected principal info. RequestedFor: '{0}'. RequestedForId: '{1}'.", requestedFor, result);
			return new AffectedPrincipal(result);
		}
		ULS.SendTraceTag(17326239u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "GetAuditItemModifiedAffectedPrincipal: Failed to find affected user. RequestedFor: '{0}'. RequestedForId: '{1}'.", requestedFor, requestedForIdString);
		return new AffectedPrincipal();
	}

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
		if (roleDefs == null || !roleDefs.Any() || !int.TryParse(permissionLevelRequested, out var result))
		{
			return;
		}
		string valueName = string.Empty;
		foreach (SPRoleDefinition roleDef in roleDefs)
		{
			if (roleDef != null && result == roleDef.Id)
			{
				valueName = roleDef.Name;
				break;
			}
		}
		auditContext.EventData.Add("Permissions granted", valueName);
	}

	private static Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation? GetItemModifiedOperationType(SPAccessRequestsUtility.StatusToInt itemStatus, bool isInvitation, bool isUpdated)
	{
		Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation? result = null;
		switch (itemStatus)
		{
		case SPAccessRequestsUtility.StatusToInt.Denied:
		case SPAccessRequestsUtility.StatusToInt.Revoked:
			result = (isInvitation ? Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingInvitationRevoked : Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AccessRequestRejected);
			break;
		case SPAccessRequestsUtility.StatusToInt.Approve:
		case SPAccessRequestsUtility.StatusToInt.Accepted:
			result = (isInvitation ? Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingInvitationAccepted : Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AccessRequestApproved);
			break;
		case SPAccessRequestsUtility.StatusToInt.Expired:
			result = null;
			break;
		case SPAccessRequestsUtility.StatusToInt.Pending:
			if (isUpdated)
			{
				result = (isInvitation ? Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingInvitationUpdated : Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AccessRequestUpdated);
			}
			break;
		}
		return result;
	}

	internal static byte[] ConvertToBytes(string uniqueId)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(uniqueId);
		return uTF8Encoding.GetBytes(stringBuilder.ToString());
	}
}
