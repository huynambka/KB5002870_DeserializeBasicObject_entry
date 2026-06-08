using System;
using System.Globalization;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.ReputationModel;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal;

internal static class CommunityUtils
{
	internal static Guid HashTagsFieldGuid = new Guid("{7C0BA659-E1C0-45D8-91F1-8B96D1D48BA7}");

	internal static string HashTagsFieldInternalName = "HashTags";

	internal static Guid HashTagsTermSetId = new Guid("3CEB0050-69A1-40E7-A427-83E2FAC80C27");

	public static void CreateDefaultAssociatedGroups(SPWeb web)
	{
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Expected O, but got Unknown
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		if (!web.IsRootWeb && !((SPSecurableObject)web).HasUniqueRoleAssignments)
		{
			return;
		}
		if (!web.IsRootWeb && !web.HasUniqueRoleDefinitions)
		{
			ULS.SendTraceTag(791833u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "Breaking role definition inheritance to be able to create moderate role for web: {0}", web.Url);
			web.RoleDefinitions.BreakInheritance(true, true);
		}
		web.CreateDefaultAssociatedGroups((string)null, (string)null, web.Title);
		if (GetModeratorsGroup(web) == null)
		{
			ULS.SendTraceTag(791834u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "Moderators group does npt exist. Creating moderators group for web: {0}", web.Url);
			string name = string.Format(web.UICulture, StringResourceManager.GetStringWithCultureInfo((LocStringId)8184, web.UICulture), new object[1] { web.Title });
			name = NormalizeSharePointGroupName(name, web.Title);
			string text = string.Format(web.UICulture, StringResourceManager.GetStringWithCultureInfo((LocStringId)8185, web.UICulture), new object[1] { web.Title });
			string groupDescRichText = string.Format(web.UICulture, StringResourceManager.GetStringWithCultureInfo((LocStringId)8185, web.UICulture), new object[1] { string.Format(CultureInfo.CurrentCulture, CommunitiesConstants.CommunityGroupDescLinkFormat, new object[2]
			{
				SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(web.ServerRelativeUrl, false)),
				SPHttpUtility.HtmlEncode(web.Title)
			}) });
			web.SiteGroups.Add(name, (SPMember)(object)web.AssociatedOwnerGroup, (SPUser)null, text);
			SPGroup val = web.SiteGroups[name];
			string value = (string)web.AllProperties[CommunitiesConstants.MKEY_AssociateGroups] + CommunitiesConstants.AssociateGroupSeparator + ((SPMember)val).ID.ToString(CultureInfo.InvariantCulture);
			web.AllProperties[CommunitiesConstants.MKEY_AssociateGroups] = value;
			web.AllProperties[CommunitiesConstants.MKEY_CreatedAssociateGroups] = value;
			SPRoleDefinition moderateRole = GetModerateRole(web);
			if (moderateRole == null)
			{
				ULS.SendTraceTag(791835u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "Moderate role does not exist. Creating moderate role for web: {0}", web.Url);
				moderateRole = new SPRoleDefinition();
				moderateRole.Name = StringResourceManager.GetStringWithCultureInfo((LocStringId)8186, web.UICulture);
				moderateRole.Description = StringResourceManager.GetStringWithCultureInfo((LocStringId)8187, web.UICulture);
				SPRoleDefinition byType = web.RoleDefinitions.GetByType((SPRoleType)3);
				moderateRole.BasePermissions = (SPBasePermissions)(byType.BasePermissions | 0x800 | 0x100);
				web.RoleDefinitions.Add(moderateRole);
			}
			UpdateGroupDescInUserInfoList(web, val, text, groupDescRichText);
			GrantPermissionsToGroup(web, val, GetModerateRole(web));
		}
		web.Update();
	}

	private static void UpdateGroupDescInUserInfoList(SPWeb web, SPGroup group, string groupDesc, string groupDescRichText)
	{
		SPFieldMultiLineText val = null;
		try
		{
			SPField val2 = web.SiteUserInfoList.Fields[SPBuiltInFieldId.Notes];
			val = (SPFieldMultiLineText)(object)((val2 is SPFieldMultiLineText) ? val2 : null);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1061197u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "CommunityUtils.UpdateGroupDescInUserInfoList: Notes field does not exist on the user info list for web: {0}", web.Url);
		}
		if (val != null)
		{
			string empty = string.Empty;
			empty = ((!val.RichText) ? groupDesc : groupDescRichText);
			SPListItem itemByIdSelectedFields = web.SiteUserInfoList.GetItemByIdSelectedFields(((SPMember)group).ID, new string[0]);
			((SPItem)itemByIdSelectedFields)[((SPField)val).InternalName] = empty;
			((SPItem)itemByIdSelectedFields).Update();
		}
	}

	private static string NormalizeSharePointGroupName(string name, string webTitle)
	{
		name = name.Trim();
		checked
		{
			int num = name.Length - CommunitiesConstants.MaxTPTextLength;
			if (num > 0)
			{
				name = name.Replace(webTitle, webTitle.Substring(0, webTitle.Length - num));
				if (name.Length > CommunitiesConstants.MaxTPTextLength)
				{
					name = name.Substring(0, CommunitiesConstants.MaxTPTextLength);
				}
			}
			char[] array = name.ToCharArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (CommunitiesConstants.IllegalCharsInGroupName.IndexOf(array[i]) >= 0)
				{
					array[i] = '_';
				}
			}
			return new string(array);
		}
	}

	private static SPGroup GetSPGroup(SPWeb web, string groupName)
	{
		SPGroup result = null;
		int count = ((SPBaseCollection)web.SiteGroups).Count;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			if (string.Compare(((SPPrincipal)web.SiteGroups[i]).Name, groupName, ignoreCase: true, web.UICulture) == 0)
			{
				result = web.SiteGroups[i];
				break;
			}
		}
		return result;
	}

	private static SPGroup GetModeratorsGroup(SPWeb web)
	{
		string name = string.Format(web.UICulture, StringResourceManager.GetStringWithCultureInfo((LocStringId)8184, web.UICulture), new object[1] { web.Title });
		name = NormalizeSharePointGroupName(name, web.Title);
		return GetSPGroup(web, name);
	}

	private static SPRoleDefinition GetSPRoleDefinition(SPWeb web, string roleName)
	{
		SPRoleDefinition result = null;
		int count = ((SPBaseCollection)web.RoleDefinitions).Count;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			if (string.Compare(web.RoleDefinitions[i].Name, roleName, ignoreCase: true, web.UICulture) == 0)
			{
				result = web.RoleDefinitions[i];
				break;
			}
		}
		return result;
	}

	private static SPRoleDefinition GetModerateRole(SPWeb web)
	{
		string stringWithCultureInfo = StringResourceManager.GetStringWithCultureInfo((LocStringId)8186, web.UICulture);
		return GetSPRoleDefinition(web, stringWithCultureInfo);
	}

	private static void GrantPermissionsToGroup(SPWeb web, SPGroup group, SPRoleDefinition roleDefinition)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SPRoleDefinitionBindingCollection val = new SPRoleDefinitionBindingCollection();
		val.Add(roleDefinition);
		SPRoleAssignment val2 = new SPRoleAssignment((SPPrincipal)(object)group);
		val2.ImportRoleDefinitionBindings(val);
		((SPSecurableObject)web).RoleAssignments.AddToCurrentScopeOnly(val2);
	}

	public static void BreakRoleInheritance(SPList list)
	{
		if (!((SPSecurableObject)list).HasUniqueRoleAssignments)
		{
			((SPSecurableObject)list).BreakRoleInheritance(false, false);
		}
	}

	public static void GrantListPermissionsToGroup(SPWeb web, SPList list, SPGroup group, SPRoleType roleType)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		GrantListPermissionsToGroup(list, group, web.RoleDefinitions.GetByType(roleType));
	}

	public static void GrantListPermissionsToGroup(SPList list, SPGroup group, SPRoleDefinition roleDefinition)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SPRoleDefinitionBindingCollection val = new SPRoleDefinitionBindingCollection();
		val.Add(roleDefinition);
		SPRoleAssignment val2 = new SPRoleAssignment((SPPrincipal)(object)group);
		val2.ImportRoleDefinitionBindings(val);
		((SPSecurableObject)list).RoleAssignments.AddToCurrentScopeOnly(val2);
	}

	public static void SetupPermissionsForList(SPWeb web, SPList list)
	{
		if (web.IsRootWeb || ((SPSecurableObject)web).HasUniqueRoleAssignments)
		{
			BreakRoleInheritance(list);
			SPGroup associatedOwnerGroup = web.AssociatedOwnerGroup;
			if (associatedOwnerGroup != null)
			{
				GrantListPermissionsToGroup(web, list, associatedOwnerGroup, (SPRoleType)5);
			}
			SPGroup associatedMemberGroup = web.AssociatedMemberGroup;
			if (associatedMemberGroup != null)
			{
				GrantListPermissionsToGroup(web, list, associatedMemberGroup, (SPRoleType)2);
			}
			SPGroup associatedVisitorGroup = web.AssociatedVisitorGroup;
			if (associatedVisitorGroup != null)
			{
				GrantListPermissionsToGroup(web, list, associatedVisitorGroup, (SPRoleType)2);
			}
			SPGroup moderatorsGroup = GetModeratorsGroup(web);
			SPRoleDefinition moderateRole = GetModerateRole(web);
			if (moderatorsGroup != null && moderateRole != null)
			{
				GrantListPermissionsToGroup(list, moderatorsGroup, moderateRole);
			}
			list.AnonymousPermMask64 = (SPBasePermissions)200801;
			list.Update();
		}
	}

	public static void AddToFollowedContent(SPWeb web)
	{
		//IL_008e: Expected O, but got Unknown
		ULS.SendTraceTag(1704083u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityUtils.AddSPWebToFollowedContent(): Adding web {0} to the current user's followed content", web.Url);
		try
		{
			if (UserProfileManager.IsAvailable(SPServiceContext.Current))
			{
				UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
				if (userProfile != null)
				{
					FollowedContent followedContent = userProfile.FollowedContent;
					followedContent.Follow(new Uri(web.Url), null);
				}
				else
				{
					ULS.SendTraceTag(1704084u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "CommunityUtils.AddSPWebToFollowedContent(): Cannot create UserProfile object for the current user");
				}
			}
			else
			{
				ULS.SendTraceTag(1704085u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "CommunityUtils.AddSPWebToFollowedContent(): User Profile Manager is not available");
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(1704086u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "CommunityUtils.AddSPWebToFollowedContent(): exception while adding site to followed content: {0}", ((object)ex2).ToString());
		}
	}

	public static SPListItem EnsureUserInMembersList(EventChangeRecord record, int userID)
	{
		SPListItem val = GetMembersListItemForUser(record, userID);
		if (val == null)
		{
			SPFieldUserValue user = record.GetUser(userID.ToString(CultureInfo.InvariantCulture));
			if (user != null && user.User != null)
			{
				val = EnsureUserInMembersList(record, user.User);
			}
		}
		else if (!IsMemberActive(val))
		{
			SPFieldUserValue user2 = record.GetUser(userID.ToString(CultureInfo.InvariantCulture));
			if (user2 != null && user2.User != null)
			{
				SetUserStatusInMembersList(record, user2.User, CommunitiesConstants.MemberStatusInt_Active);
			}
		}
		return val;
	}

	public static SPListItem EnsureUserInMembersList(EventChangeRecord record, SPUser user)
	{
		SPListItem val = GetMembersListItemForUser(record, user);
		if (val == null)
		{
			ULS.SendTraceTag(791836u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityUtils.EnsureUserInMembersList(): User does not exist in members list");
			if (DoesUserHavePermissionsToBecomeMember(record.Web, user, bRedirect: true))
			{
				val = AddUserToMembersList(record, user);
			}
		}
		else if (!IsMemberActive(val))
		{
			SetUserStatusInMembersList(record, user, CommunitiesConstants.MemberStatusInt_Active);
		}
		return val;
	}

	public static void UpdateMemberCountInWebPropertyBag(EventChangeRecord record, int change = 0)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		SPWeb web = record.Web;
		bool flag = false;
		if (change != 0)
		{
			int result = 0;
			if (int.TryParse(web.AllProperties["Community_MembersCount"] as string, out result))
			{
				web.AllProperties["Community_MembersCount"] = checked(result + change).ToString(CultureInfo.InvariantCulture);
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(4540228u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "CommunityUtils.UpdateMemberCountInWebPropertyBag(): Invalid value in the property bag for member count");
			}
		}
		else
		{
			SPList list = record.GetList("members", () => FunctionalityEnablers.GetCommunityList(record.Web, FunctionalityEnablers.CommunityListType.MembersList));
			if (list != null)
			{
				SPQuery val = new SPQuery();
				val.ViewFields = "<FieldRef Name=\"ID\" />";
				val.ViewFieldsOnly = true;
				val.Query = "<Where><Eq><FieldRef Name='" + CommunitiesConstants.StatusIntFieldName + "'/><Value Type='Integer'>" + CommunitiesConstants.MemberStatusInt_Active + "</Value></Eq></Where>";
				SPListItemCollection items = list.GetItems(val);
				if (items != null)
				{
					ULS.SendTraceTag(4540229u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityUtils.UpdateMemberCountInWebPropertyBag(): Updating member count in the web property bag");
					web.AllProperties["Community_MembersCount"] = ((SPBaseCollection)items).Count.ToString(CultureInfo.InvariantCulture);
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(4540230u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "CommunityUtils.UpdateMemberCountInWebPropertyBag(): Cannot fetch member items in the members list");
				}
			}
			else
			{
				ULS.SendTraceTag(4540232u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "CommunityUtils.UpdateMemberCountInWebPropertyBag(): Cannot find members list");
			}
		}
		if (flag)
		{
			web.AllowUnsafeUpdates = true;
			web.Update();
		}
	}

	public static bool IsMemberActive(SPListItem listItem)
	{
		return (int)((SPItem)listItem)[CommunitiesConstants.StatusIntFieldName] == CommunitiesConstants.MemberStatusInt_Active;
	}

	public static SPListItem GetMembersListItemForUser(EventChangeRecord record, SPUser user)
	{
		SPListItem result = null;
		if (user != null)
		{
			result = GetMembersListItemForUser(record, ((SPMember)user).ID);
		}
		return result;
	}

	public static SPListItem GetMembersListItemForUser(EventChangeRecord record, int userID)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		SPListItem item = null;
		SPList list = record.GetList("members", () => FunctionalityEnablers.GetCommunityList(record.Web, FunctionalityEnablers.CommunityListType.MembersList));
		SPQuery val = new SPQuery();
		val.RowLimit = 1u;
		val.Query = "<Where><Eq><FieldRef Name='" + CommunitiesConstants.MemberFieldName + "' LookupId='TRUE'/><Value Type='Lookup'>" + userID + "</Value></Eq></Where>";
		SPListItemCollection items = list.GetItems(val);
		if (((SPBaseCollection)items).Count > 1)
		{
			throw new SPException();
		}
		if (((SPBaseCollection)items).Count == 1)
		{
			item = items[0];
			if (item != null)
			{
				item = record.GetListItem(list, ((SPItem)item).ID, () => item);
			}
		}
		return item;
	}

	public static bool DoesUserHavePermissionsToBecomeMember(SPWeb web, SPUser user, bool bRedirect = false)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPBasePermissions val = (SPBasePermissions)14;
		if (user != null)
		{
			if (web.CurrentUser.UserToken.CompareUser(user.UserToken))
			{
				if (((SPSecurableObject)web).DoesUserHavePermissions(val))
				{
					flag = true;
				}
			}
			else if (web.DoesUserHavePermissions(((SPPrincipal)user).LoginName, val))
			{
				flag = true;
			}
		}
		if (!flag && bRedirect)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException(StringResourceManager.GetString((LocStringId)8124)));
		}
		return flag;
	}

	private static SPListItem AddUserToMembersList(EventChangeRecord record, SPUser user)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		SPListItem val = null;
		SPList list = record.GetList("members", () => FunctionalityEnablers.GetCommunityList(record.Web, FunctionalityEnablers.CommunityListType.MembersList));
		ULS.SendTraceTag(791837u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityUtils.AddUserToMembersList(): Adding user to members list");
		if (list != null)
		{
			SPListItem membersListItemForUser = GetMembersListItemForUser(record, user);
			if (membersListItemForUser == null)
			{
				SPList communityList = FunctionalityEnablers.GetCommunityList(record.Web, FunctionalityEnablers.CommunityListType.MembersList);
				val = ElevatedPrivilegesHelper.AddElevatedItem(communityList);
				SPContentTypeId val2 = communityList.ContentTypes.BestMatch(new SPContentTypeId(CommunitiesConstants.CommunityMember_ContentTypeId));
				val[SPBuiltInFieldId.ContentTypeId] = val2;
				val[SPBuiltInFieldId.Title] = ((SPPrincipal)user).Name;
				((SPItem)val)[CommunitiesConstants.MemberFieldName] = user;
				((SPItem)val)[CommunitiesConstants.StatusIntFieldName] = CommunitiesConstants.MemberStatusInt_Active;
				val.SystemUpdate();
				UpdateMemberCountInWebPropertyBag(record);
			}
		}
		else
		{
			ULS.SendTraceTag(791838u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "CommunityUtils.AddUserToMembersList(): members list does not exist");
		}
		return val;
	}

	private static void SetUserStatusInMembersList(EventChangeRecord record, SPUser user, int status)
	{
		ULS.SendTraceTag(895107u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityUtils.SetUserStatusInMembersList(): setting user status in members list to {0}", status);
		SPWeb web = record.Web;
		web.AllowUnsafeUpdates = true;
		SPListItem membersListItemForUser = GetMembersListItemForUser(record, ((SPMember)user).ID);
		if (membersListItemForUser != null)
		{
			((SPItem)membersListItemForUser)[CommunitiesConstants.StatusIntFieldName] = status;
			membersListItemForUser[CommunitiesConstants.CommunityMembership_ReputationScore_FieldId] = GetReputationScoreForStatusChange(status, BaseCommunityEventHandler.ParseAsInt(membersListItemForUser[CommunitiesConstants.CommunityMembership_ReputationScore_FieldId]));
			record.AddDirtyItem(membersListItemForUser);
			UpdateMemberCountInWebPropertyBag(record, (status == CommunitiesConstants.MemberStatusInt_Active) ? 1 : (-1));
		}
	}

	internal static int GetReputationScoreForStatusChange(int status, int currentScore)
	{
		checked
		{
			if (status == CommunitiesConstants.MemberStatusInt_Active)
			{
				return Math.Max(0, Math.Abs(currentScore) - 1);
			}
			return -1 * Math.Abs(currentScore) - 1;
		}
	}

	public static void MarkUserAsInactiveInMembersList(SPWeb web, SPUser user)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			SPSite val = new SPSite(web.Site.ID);
			try
			{
				SPWeb val2 = val.OpenWeb(web.ID);
				try
				{
					EventChangeRecord eventChangeRecord = new EventChangeRecord(val2);
					SetUserStatusInMembersList(eventChangeRecord, user, CommunitiesConstants.MemberStatusInt_Inactive);
					eventChangeRecord.UpdateDirtyItems();
					UpdateMemberCountInWebPropertyBag(eventChangeRecord);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	public static void SetWebPartVisibility(bool hideWebPart, WebPart webPart)
	{
		if (hideWebPart)
		{
			if (((WebPart)(object)webPart).IsStandalone)
			{
				((Control)(object)webPart).Visible = false;
			}
			else
			{
				((WebPart)(object)webPart).Hidden = true;
			}
		}
		else
		{
			((Control)(object)webPart).Visible = true;
			((WebPart)(object)webPart).Hidden = false;
		}
	}

	public static SPView GetViewByBaseViewID(SPList list, string baseViewID)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		SPView result = null;
		foreach (SPView item in (SPBaseCollection)list.Views)
		{
			SPView val = item;
			if (val.BaseViewID == baseViewID)
			{
				result = val;
				break;
			}
		}
		return result;
	}

	public static void EnsureCommunityAccessRequestsEventReceiver(SPWeb web)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PageSecurityValidationFailed", new object[0]));
		}
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			SPSite val = new SPSite(web.Site.ID);
			try
			{
				SPWeb val2 = val.OpenWeb(web.ID);
				try
				{
					SPWeb firstUniqueAncestorWeb = val2.FirstUniqueAncestorWeb;
					SPList arl = null;
					if (SPAccessRequestsUtility.TryGetAccessRequestList(firstUniqueAncestorWeb, out arl))
					{
						if (arl != null && !HasCommunityAccessRequestsEventReceiver(arl))
						{
							AddEventReceiver(arl, (SPEventReceiverType)10002);
						}
					}
					else
					{
						ULS.SendTraceTag(791839u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "Access Requests list does not exist for web: {0} with the first unique ancestor web: {1}", web.Url, firstUniqueAncestorWeb.Url);
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	private static bool HasCommunityAccessRequestsEventReceiver(SPList list)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		bool result = false;
		SPEventReceiverDefinitionCollection eventReceivers = list.EventReceivers;
		for (int i = 0; i < ((SPBaseCollection)eventReceivers).Count; i = checked(i + 1))
		{
			if (eventReceivers[i].Name == typeof(CommunityAccessRequestsEventReceiver).Name && (int)eventReceivers[i].Type == 10002)
			{
				result = true;
			}
		}
		return result;
	}

	private static void AddEventReceiver(SPList list, SPEventReceiverType recType)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(791840u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "Adding event receiver to the Access Requests list: {0}", list.DefaultViewUrl);
		list.ParentWeb.AllowUnsafeUpdates = true;
		SPEventReceiverDefinitionCollection eventReceivers = list.EventReceivers;
		SPEventReceiverDefinition val = eventReceivers.Add();
		val.Name = typeof(CommunityAccessRequestsEventReceiver).Name;
		val.Synchronization = (SPEventReceiverSynchronization)2;
		val.Type = recType;
		val.SequenceNumber = 2001;
		val.Assembly = typeof(CommunityAccessRequestsEventReceiver).Assembly.ToString();
		val.Class = typeof(CommunityAccessRequestsEventReceiver).ToString();
		val.Update();
		list.ParentWeb.AllowUnsafeUpdates = false;
	}

	public static bool IsAutoApprovalEnabled(SPWeb web)
	{
		bool result = false;
		if (web.IsRootWeb && web.AllProperties[CommunitiesConstants.CommunityEnableAutoApprovalKey] != null && !bool.TryParse(web.AllProperties[CommunitiesConstants.CommunityEnableAutoApprovalKey].ToString(), out result))
		{
			ULS.SendTraceTag(791841u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "CommunityUtils.IsAutoApprovalEnabled(): Invalid value stored for auto approval property on the SPWeb");
		}
		return result;
	}

	public static bool IsAnonymousAccess()
	{
		IPrincipal currentPrincipal = Thread.CurrentPrincipal;
		if (currentPrincipal != null && currentPrincipal.Identity != null && currentPrincipal.Identity.IsAuthenticated)
		{
			return false;
		}
		return true;
	}

	public static bool IsRequestAccessEnabled(SPWeb web)
	{
		bool result = false;
		if (!IsAnonymousAccess())
		{
			SPOutboundMailServiceInstance outboundMailServiceInstance = web.Site.WebApplication.OutboundMailServiceInstance;
			if ((SPPersistedObject)(object)outboundMailServiceInstance != (SPPersistedObject)null && !string.IsNullOrEmpty(((SPServiceInstance)outboundMailServiceInstance).Server.Address) && !((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPWebService>().CreateActiveDirectoryAccounts && web.RequestAccessEnabled)
			{
				result = true;
			}
		}
		return result;
	}

	public static void HandleAutoApprovalRequest(SPWeb web, SPUser requestedUser)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(791842u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityUtils.HandleAutoApprovalRequest(): Start auto approval request");
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PageSecurityValidationFailed", new object[0]));
		}
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			SPSite val = new SPSite(web.Site.ID);
			try
			{
				SPWeb val2 = val.OpenWeb(web.ID);
				try
				{
					EventChangeRecord eventChangeRecord = new EventChangeRecord(val2);
					val2.AllowUnsafeUpdates = true;
					ULS.SendTraceTag(791843u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityUtils.HandleAutoApprovalRequest(): Making sure that default member group exists");
					CreateDefaultAssociatedGroups(val2);
					SPGroup associatedMemberGroup = val2.AssociatedMemberGroup;
					if (associatedMemberGroup != null)
					{
						ULS.SendTraceTag(791872u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityUtils.HandleAutoApprovalRequest(): Adding user to group");
						associatedMemberGroup.AddUser(requestedUser);
					}
					EnsureUserInMembersList(eventChangeRecord, requestedUser);
					eventChangeRecord.UpdateDirtyItems();
					val2.AllowUnsafeUpdates = false;
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	public static int GetAccessRequestStatusForCurrentUser(SPWeb web)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		CodeToRunElevated val = null;
		int result = -1;
		SPListItem item = null;
		int currentUserId = ((web.CurrentUser != null) ? ((SPMember)web.CurrentUser).ID : (-1));
		SPWeb webWithAccessRequestsList = web.FirstUniqueAncestorWeb;
		if (currentUserId != -1)
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					//IL_0016: Expected O, but got Unknown
					SPSite val2 = new SPSite(webWithAccessRequestsList.Site.ID);
					try
					{
						SPWeb val3 = val2.OpenWeb(webWithAccessRequestsList.ID);
						try
						{
							if (SPAccessRequestsUtility.TryGetExistingAccessRequest(val3, web, null, null, currentUserId, currentUserId, null, isInvitation: false, out item))
							{
								if (item != null)
								{
									result = (int)item[CommunitiesConstants.AccessRequestsListStatusFieldId];
								}
								else
								{
									ULS.SendTraceTag(791873u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityUtils.GetAccessRequestStatusForCurrentUser(): Access request does not exist for the user");
								}
							}
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		return result;
	}

	public static string GetLayoutsPageUrl(SPWeb web, string pageName)
	{
		string text = web.ServerRelativeUrl;
		if (!text.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			text += "/";
		}
		return text + SPUtility.GetLayoutsFolder(web) + "/" + pageName;
	}

	public static SPView GetAbuseReportsView(SPList list)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		SPView result = null;
		if (list.ParentWeb.AllProperties[CommunitiesConstants.CommunityAbuseReportsViewGuid] != null)
		{
			if (!Guid.TryParse(list.ParentWeb.AllProperties[CommunitiesConstants.CommunityAbuseReportsViewGuid].ToString(), out var result2))
			{
				ULS.SendTraceTag(895108u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "CommunityUtils.GetAbuseReportsView(): Invalid value stored for view guid property on the SPWeb");
			}
			else
			{
				foreach (SPView item in (SPBaseCollection)list.Views)
				{
					SPView val = item;
					if (val.ID == result2)
					{
						result = val;
						break;
					}
				}
			}
		}
		return result;
	}

	public static string GetMonitorReportedContentUrl(SPWeb web)
	{
		SPView abuseReportsView = GetAbuseReportsView(FunctionalityEnablers.GetCommunityList(web, FunctionalityEnablers.CommunityListType.DiscussionsList));
		string result = string.Empty;
		if (abuseReportsView != null)
		{
			result = abuseReportsView.ServerRelativeUrl;
			string text = result;
			result = text + "?" + CommunitiesConstants.ShowModerationTabQueryString + "=" + CommunitiesConstants.ShowModerationTabQueryStringValue;
		}
		else
		{
			ULS.SendTraceTag(2127563u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "Abuse reports view does not exist in the web: {0}", web.Url);
		}
		return result;
	}

	public static SPView GetViewFromListPropertiesByGuid(SPList list, string propertyKey)
	{
		SPView result = null;
		object obj = list.RootFolder.Properties[propertyKey];
		if (obj != null && Guid.TryParse(obj.ToString(), out var result2))
		{
			result = list.Views[result2];
		}
		else
		{
			ULS.SendTraceTag(1914914u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "CommunityUtils.GetViewFromListPropertiesByGuid: Unable to retrieve specified view from list");
		}
		return result;
	}

	public static bool HasModeratorRights()
	{
		SPWeb web = SPContext.Current.Web;
		bool result = false;
		if (web != null)
		{
			result = ((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)256);
		}
		return result;
	}

	public static bool IsReportAbuseEnabled(SPWeb web)
	{
		bool result = false;
		if (web.AllProperties[CommunitiesConstants.CommunityEnableReportAbuseKey] != null && !bool.TryParse(web.AllProperties[CommunitiesConstants.CommunityEnableReportAbuseKey].ToString(), out result))
		{
			ULS.SendTraceTag(895109u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "CommunityUtils.IsReportAbuseEnabled(): Invalid value stored for report abuse property on the SPWeb");
		}
		return result;
	}

	public static bool IsAbuseReportsView(SPContext context)
	{
		bool result = false;
		if (context != null)
		{
			SPViewContext viewContext = context.ViewContext;
			result = viewContext != null && viewContext.View != null && viewContext.View.BaseViewID == "6";
		}
		return result;
	}

	public static bool IsCommunitySite(SPWeb web)
	{
		return web.WebTemplate == CommunitiesConstants.CommunityTemplateName;
	}

	public static bool IsCommunityDiscussionList(SPList list)
	{
		bool flag = list != null && list.ParentWeb.Features[CommunitiesConstants.Site_FeatureId] != null;
		if (flag)
		{
			string url = list.RootFolder.Url;
			string communityListRelativePath = FunctionalityEnablers.GetCommunityListRelativePath(list.ParentWeb, FunctionalityEnablers.CommunityListType.DiscussionsList);
			flag = url.StartsWith(communityListRelativePath, ignoreCase: true, list.ParentWeb.UICulture);
		}
		return flag;
	}

	public static bool IsCommunitySiteFeatureActivated(SPWeb web)
	{
		return web.Features[CommunitiesConstants.Site_FeatureId] != null;
	}

	public static void SetDateTimeControlSettings(SPContext spContext, DateTimeControl ctrl)
	{
		checked
		{
			if (ctrl != null && spContext != null)
			{
				ctrl.LocaleId = (int)spContext.RegionalSettings.LocaleId;
				ctrl.TimeZoneID = spContext.RegionalSettings.TimeZone.ID;
				ctrl.HijriAdjustment = spContext.RegionalSettings.AdjustHijriDays;
				ctrl.FirstDayOfWeek = (int)spContext.RegionalSettings.FirstDayOfWeek;
				ctrl.FirstWeekOfYear = spContext.RegionalSettings.FirstWeekOfYear;
				ctrl.ShowWeekNumber = spContext.RegionalSettings.ShowWeeks;
				ctrl.Calendar = (SPCalendarType)spContext.RegionalSettings.CalendarType;
			}
		}
	}

	public static void UpdateWebIndexedPropertyBag(SPWeb elevatedWeb, SPList discussionsList, bool replyAdded = false)
	{
		elevatedWeb.AllowUnsafeUpdates = true;
		bool flag = false;
		if (discussionsList != null)
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WexLegacyCommunityTimeUpdate))
			{
				DateTime timeLastModified = discussionsList.RootFolder.TimeLastModified;
				elevatedWeb.AllProperties["Community_LastUpdated"] = DateTime.SpecifyKind(timeLastModified, DateTimeKind.Utc).ToString(CultureInfo.InvariantCulture);
				if (!elevatedWeb.IndexedPropertyKeys.Contains("Community_LastUpdated"))
				{
					elevatedWeb.IndexedPropertyKeys.Add("Community_LastUpdated");
				}
			}
			else
			{
				int itemCount = discussionsList.RootFolder.ItemCount;
				int num = checked(discussionsList.ItemCount + 1 - itemCount);
				if (replyAdded && num < 50)
				{
					elevatedWeb.AllProperties["Community_RepliesCount"] = num.ToString(CultureInfo.InvariantCulture);
					flag = true;
				}
				else
				{
					elevatedWeb.AllProperties["Community_TopicsCount"] = itemCount.ToString(CultureInfo.InvariantCulture);
					elevatedWeb.AllProperties["Community_RepliesCount"] = num.ToString(CultureInfo.InvariantCulture);
					flag = true;
				}
			}
			flag = true;
		}
		if (flag)
		{
			elevatedWeb.Update();
		}
	}

	public static void UpdateCategoryNameAndUrlInWebPropertyBag(SPWeb web, SPListItem categoryItem)
	{
		web.AllowUnsafeUpdates = true;
		bool flag = false;
		if (categoryItem != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(web.Url);
			stringBuilder.Append(string.Format(CommunitiesConstants.CommunityCategoryURL, categoryItem.ParentList.RootFolder.Properties["CategoryPageName"]));
			stringBuilder.Append(((SPItem)categoryItem).ID.ToString());
			stringBuilder.Append(CommunitiesConstants.CommunityCategorySiteMapQuerryStringParameter);
			stringBuilder.Append(categoryItem.Name);
			if (!web.IndexedPropertyKeys.Contains("Category_Name"))
			{
				web.IndexedPropertyKeys.Add("Category_Name");
				web.IndexedPropertyKeys.Add("Category_URL");
			}
			web.AllProperties["Category_Name"] = categoryItem.Name;
			web.AllProperties["Category_URL"] = stringBuilder.ToString();
			flag = true;
		}
		if (flag)
		{
			web.Update();
		}
	}

	public static SPListItem TryGetItem(string listID, int itemID)
	{
		SPListItem result = null;
		if (SPContext.Current != null && SPContext.Current.Web != null && Guid.TryParse(listID, out var result2))
		{
			SPList list = SPContext.Current.Web.Lists.GetList(result2, false);
			if (list != null)
			{
				result = list.GetItemById(itemID);
			}
		}
		return result;
	}

	public static void RemoveEventReceiver(SPList list, string receiverClass)
	{
		if (list.EventReceivers == null)
		{
			return;
		}
		for (int i = 0; i < ((SPBaseCollection)list.EventReceivers).Count; i = checked(i + 1))
		{
			SPEventReceiverDefinition val = list.EventReceivers[i];
			if (string.CompareOrdinal(val.Class, receiverClass) == 0)
			{
				val.Delete();
			}
		}
	}
}
