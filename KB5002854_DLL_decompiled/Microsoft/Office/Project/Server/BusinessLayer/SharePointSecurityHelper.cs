using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.SharepointWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class SharePointSecurityHelper
{
	private const string SPGroupInvalidCharactersRegexPattern = "[\\[\\]=,\\?@]";

	private IPlatformContext _context;

	private static readonly Regex SPGroupInvalidCharactersRegex = new Regex("[\\[\\]=,\\?@]", RegexOptions.Compiled | RegexOptions.RightToLeft);

	public SharePointSecurityHelper(IPlatformContext ctx)
	{
		_context = ctx;
	}

	private string GetLocalizedString(CultureInfo cultureInfo, string securityEntityAttribString)
	{
		return PSResourceManager.PSI.GetString(securityEntityAttribString, cultureInfo);
	}

	private void ConfigureGroupRoleMembershipForEntities(SPWeb web)
	{
		ConfigureGroupRoleMembershipForWeb(web);
		ConfigureGroupRoleMembershipForPDPList(web);
		ConfigureGroupRoleMembershipForWorkflowHistoryList(web);
		ConfigureGroupRoleMembershipForWorkflowTaskList(web);
	}

	internal CultureInfo GetLanguageOfRoleDefinitions(SPWeb web)
	{
		SPWeb firstUniqueRoleDefinitionWeb = web.FirstUniqueRoleDefinitionWeb;
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo((int)firstUniqueRoleDefinitionWeb.Language);
		if (firstUniqueRoleDefinitionWeb != web)
		{
			firstUniqueRoleDefinitionWeb.Dispose();
		}
		return cultureInfo;
	}

	public CultureInfo GetLanguageOfGroupDefinitions(SPWeb web)
	{
		return CultureInfo.GetCultureInfo((int)web.Site.RootWeb.Language);
	}

	private void ConfigureGroupRoleMembershipForWeb(SPWeb web)
	{
		CultureInfo languageOfRoleDefinitions = GetLanguageOfRoleDefinitions(web);
		CultureInfo languageOfGroupDefinitions = GetLanguageOfGroupDefinitions(web);
		AddWssGroupToWssRole(web, null, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_ADMIN_GROUP_NAME"), GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_ADMIN_ROLE_NAME"));
		AddWssGroupToWssRole(web, null, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_PROJECT_MANAGER_GROUP_NAME"), GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_NAME"));
		AddWssGroupToWssRole(web, null, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_TEAM_MEMBER_GROUP_NAME"), GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_TEAM_MEMBER_ROLE_NAME"));
		AddWssGroupToWssRole(web, null, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_READER_GROUP_NAME"), GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_READER_ROLE_NAME"));
	}

	public void ConfigureGroupRoleMembershipForPDPList(SPWeb web)
	{
		SPList pDPListObject = PDPUtility.GetPDPListObject(web.Site);
		if (pDPListObject == null)
		{
			_context.Error.SendTraceTag(1701143862u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "ConfigureGroupRoleMembershipForPDPList: FAILED prepping permission settings for Project Detail Pages Web Part Library list. Project Detail Pages list does not exist.");
			return;
		}
		if (!((SPSecurableObject)pDPListObject).HasUniqueRoleAssignments)
		{
			((SPSecurableObject)pDPListObject).BreakRoleInheritance(true);
		}
		CultureInfo languageOfRoleDefinitions = GetLanguageOfRoleDefinitions(web);
		CultureInfo languageOfGroupDefinitions = GetLanguageOfGroupDefinitions(web);
		AddWssGroupToWssRole(web, pDPListObject, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_WORKFLOW_PDP_GROUP_NAME"), GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_ADMIN_ROLE_NAME"));
		AddWssGroupToWssRole(web, pDPListObject, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_ADMIN_GROUP_NAME"), GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_READER_ROLE_NAME"));
		AddWssGroupToWssRole(web, pDPListObject, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_PROJECT_MANAGER_GROUP_NAME"), GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_READER_ROLE_NAME"));
		AddWssGroupToWssRole(web, pDPListObject, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_TEAM_MEMBER_GROUP_NAME"), GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_READER_ROLE_NAME"));
		AddWssGroupToWssRole(web, pDPListObject, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_READER_GROUP_NAME"), GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_READER_ROLE_NAME"));
		_context.Error.SendTraceTag(1701143863u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "ConfigureGroupRoleMembershipForPDPList: Done prepping permission settings for Project Detail Pages Web Part Library list.");
	}

	internal SPList GetWorkflowHistoryList(SPWeb pwaWeb)
	{
		string text = PSResourceManager.PSI.GetString("WORKFLOW_HISTORY_LIST_NAME");
		try
		{
			return pwaWeb.Lists[text];
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	private void ConfigureGroupRoleMembershipForWorkflowHistoryList(SPWeb web)
	{
		SPList workflowHistoryList = GetWorkflowHistoryList(web);
		if (workflowHistoryList == null)
		{
			_context.Error.SendTraceTag(1701143864u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "ConfigureGroupRoleMembershipForWorkflowHistoryList: FAILED prepping permission settings for Workflow Historylist. The list does not exist.");
			return;
		}
		if (!((SPSecurableObject)workflowHistoryList).HasUniqueRoleAssignments)
		{
			((SPSecurableObject)workflowHistoryList).BreakRoleInheritance(false);
		}
		CultureInfo languageOfRoleDefinitions = GetLanguageOfRoleDefinitions(web);
		CultureInfo languageOfGroupDefinitions = GetLanguageOfGroupDefinitions(web);
		AddWssGroupToWssRole(web, workflowHistoryList, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_WORKFLOW_PDP_GROUP_NAME"), GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_ADMIN_ROLE_NAME"));
		AddWssGroupToWssRole(web, workflowHistoryList, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_ADMIN_GROUP_NAME"), GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_ADMIN_ROLE_NAME"));
		AddWssGroupToWssRole(web, workflowHistoryList, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_PROJECT_MANAGER_GROUP_NAME"), GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_TEAM_MEMBER_ROLE_NAME"));
		AddWssGroupToWssRole(web, workflowHistoryList, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_TEAM_MEMBER_GROUP_NAME"), GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_TEAM_MEMBER_ROLE_NAME"));
		_context.Error.SendTraceTag(1701143865u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "ConfigureGroupRoleMembershipForWorkflowHistoryList: Done prepping permission settings for Workflow Historylist.");
	}

	internal SPList GetWorkflowTaskList(SPWeb pwaWeb)
	{
		string text = PSResourceManager.PSI.GetString("WORKFLOW_TASK_LIST_NAME");
		try
		{
			return pwaWeb.Lists[text];
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	private void ConfigureGroupRoleMembershipForWorkflowTaskList(SPWeb web)
	{
		SPList workflowTaskList = GetWorkflowTaskList(web);
		if (workflowTaskList == null)
		{
			_context.Error.SendTraceTag(1701144112u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "ConfigureGroupRoleMembershipForWorkflowTaskList: FAILED prepping permission settings for Workflow Historylist. The list does not exist.");
			return;
		}
		if (!((SPSecurableObject)workflowTaskList).HasUniqueRoleAssignments)
		{
			((SPSecurableObject)workflowTaskList).BreakRoleInheritance(false);
		}
		CultureInfo languageOfRoleDefinitions = GetLanguageOfRoleDefinitions(web);
		CultureInfo languageOfGroupDefinitions = GetLanguageOfGroupDefinitions(web);
		AddWssGroupToWssRole(web, workflowTaskList, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_WORKFLOW_PDP_GROUP_NAME"), GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_ADMIN_ROLE_NAME"));
		AddWssGroupToWssRole(web, workflowTaskList, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_ADMIN_GROUP_NAME"), GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_ADMIN_ROLE_NAME"));
		AddWssGroupToWssRole(web, workflowTaskList, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_PROJECT_MANAGER_GROUP_NAME"), GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_TEAM_MEMBER_ROLE_NAME"));
		AddWssGroupToWssRole(web, workflowTaskList, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_TEAM_MEMBER_GROUP_NAME"), GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_TEAM_MEMBER_ROLE_NAME"));
		_context.Error.SendTraceTag(1701144113u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "ConfigureGroupRoleMembershipForWorkflowTaskList: Done prepping permission settings for Workflow Historylist.");
	}

	private int CreateRole(SPWeb web, SPRoleDefinition rd, bool isPwaAppRoot)
	{
		//IL_006d: Expected O, but got Unknown
		_context.Error.SendTraceTag(1701144115u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "CreateRole: Creating {0} role for the web {1}", PIIUtility.FormatForPIIScrub(rd.Name), web.Url);
		SPWeb firstUniqueRoleDefinitionWeb = web.FirstUniqueRoleDefinitionWeb;
		try
		{
			firstUniqueRoleDefinitionWeb.RoleDefinitions.Add(rd);
			return firstUniqueRoleDefinitionWeb.RoleDefinitions[rd.Name].Id;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (-2130575293 != ex2.ErrorCode && -2147217873 != ex2.ErrorCode)
			{
				if (!isPwaAppRoot)
				{
					throw;
				}
				ULSEvent.eventULS7105.Send(rd.Name, web.Url, ((Exception)(object)ex2).Message);
			}
		}
		finally
		{
			if (firstUniqueRoleDefinitionWeb != null && firstUniqueRoleDefinitionWeb != web)
			{
				firstUniqueRoleDefinitionWeb.Dispose();
			}
		}
		return 0;
	}

	private void CheckAndFixupRoles(SPWeb web, bool isPwaAppRoot)
	{
		CultureInfo languageOfRoleDefinitions = GetLanguageOfRoleDefinitions(web);
		CheckAndFixupSingleRole(web, (SPBasePermissions)long.MaxValue, GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_ADMIN_ROLE_NAME"), GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_ADMIN_ROLE_DESCRIPTION"), isPwaAppRoot);
		CheckAndFixupSingleRole(web, (SPBasePermissions)1856489069567L, GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_NAME"), GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_DESCRIPTION"), isPwaAppRoot);
		CheckAndFixupSingleRole(web, (SPBasePermissions)1856432706303L, GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_TEAM_MEMBER_ROLE_NAME"), GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_TEAM_MEMBER_ROLE_DESCRIPTION"), isPwaAppRoot);
		CheckAndFixupSingleRole(web, (SPBasePermissions)756048662625L, GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_READER_ROLE_NAME"), GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_READER_ROLE_DESCRIPTION"), isPwaAppRoot);
	}

	private void CheckAndFixupSingleRole(SPWeb web, SPBasePermissions perms, string roleName, string roleDesc, bool isPwaAppRoot)
	{
		//IL_006c: Expected O, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		SPWeb firstUniqueRoleDefinitionWeb = web.FirstUniqueRoleDefinitionWeb;
		try
		{
			SPRoleDefinition val = firstUniqueRoleDefinitionWeb.RoleDefinitions[roleName];
			if (val.BasePermissions != perms)
			{
				val.BasePermissions = perms;
				val.Update();
				_context.Error.SendTraceTag(319690u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "CheckAndFixupSingleRole: Reset permissions for {0} role on web {1}", PIIUtility.FormatForPIIScrub(roleName), web.Url);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (-2146232832 == ex2.ErrorCode)
			{
				SPRoleDefinition val2 = new SPRoleDefinition();
				val2.Name = roleName;
				val2.Description = roleDesc;
				val2.BasePermissions = perms;
				CreateRole(web, val2, isPwaAppRoot);
				return;
			}
			throw;
		}
		finally
		{
			if (firstUniqueRoleDefinitionWeb != null && firstUniqueRoleDefinitionWeb != web)
			{
				firstUniqueRoleDefinitionWeb.Dispose();
			}
		}
	}

	private void CheckAndFixupGroups(SPWeb web)
	{
		CultureInfo languageOfGroupDefinitions = GetLanguageOfGroupDefinitions(web);
		SPGroup val = CheckAndFixupSingleGroup(null, web, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_ADMIN_GROUP_NAME"), GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_ADMIN_GROUP_DESCRIPTION"), isAdmin: true);
		if (web.AssociatedOwnerGroup == null)
		{
			web.AssociatedOwnerGroup = val;
			web.Update();
		}
		CheckAndFixupSingleGroup(val, web, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_PROJECT_MANAGER_GROUP_NAME"), GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_PROJECT_MANAGER_GROUP_DESCRIPTION"), isAdmin: false);
		CheckAndFixupSingleGroup(val, web, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_TEAM_MEMBER_GROUP_NAME"), GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_TEAM_MEMBER_GROUP_DESCRIPTION"), isAdmin: false);
		CheckAndFixupSingleGroup(val, web, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_READER_GROUP_NAME"), GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_READER_GROUP_DESCRIPTION"), isAdmin: false);
		CheckAndFixupSingleGroup(val, web, GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_WORKFLOW_PDP_GROUP_NAME"), GetLocalizedString(languageOfGroupDefinitions, "ADMIN_WSS_PWA_WORKFLOW_PDP_GROUP_DESCRIPTION"), isAdmin: false);
	}

	private SPGroup CheckAndFixupSingleGroup(SPGroup owner, SPWeb web, string groupName, string groupDesc, bool isAdmin)
	{
		//IL_0042: Expected O, but got Unknown
		try
		{
			SPGroup val = web.SiteGroups[groupName];
			if (isAdmin)
			{
				val.Owner = (SPMember)(object)val;
			}
			else
			{
				ULS.ShipAssertTag(2377943u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, owner != null);
				val.Owner = (SPMember)(object)owner;
			}
			val.Update();
			return val;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			_context.Error.SendTraceTag(1595104u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "CheckAndFixupSingleGroup: Expected SPException, Error code: {0}, message: {1}, trace: {2}", ex2.ErrorCode, ex2.NativeErrorMessage, ex2.NativeStackTrace);
			if (ex2.ErrorCode == -2146232832)
			{
				return CreateGroup(web, owner, groupName, groupDesc, isAdmin);
			}
			throw;
		}
	}

	public void DeleteRoles(SPWeb web)
	{
		CultureInfo languageOfRoleDefinitions = GetLanguageOfRoleDefinitions(web);
		DeleteRoleByName(web, GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_ADMIN_ROLE_NAME"));
		DeleteRoleByName(web, GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_NAME"));
		DeleteRoleByName(web, GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_TEAM_MEMBER_ROLE_NAME"));
		DeleteRoleByName(web, GetLocalizedString(languageOfRoleDefinitions, "ADMIN_WSS_PWA_READER_ROLE_NAME"));
	}

	private void DeleteRoleByName(SPWeb web, string roleName)
	{
		//IL_0054: Expected O, but got Unknown
		_context.Error.SendTraceTag(1701144117u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "DeleteRoleByName: Deleting {0} role for the web {1}", PIIUtility.FormatForPIIScrub(roleName), web.Url);
		SPWeb firstUniqueRoleDefinitionWeb = web.FirstUniqueRoleDefinitionWeb;
		try
		{
			firstUniqueRoleDefinitionWeb.RoleDefinitions.Delete(roleName);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (-2146232832 != ex2.ErrorCode)
			{
				throw;
			}
			_context.Error.SendTraceTag(1701144118u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "DeleteRoleByName: deleting {0} role for the web {1}. Error - {2}.", PIIUtility.FormatForPIIScrub(roleName), web.Url, ex2);
		}
		catch (ArgumentException ex3)
		{
			_context.Error.SendTraceTag(1701144119u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "DeleteRoleByName: deleting {0} role for the web {1}. Error - {2}.", PIIUtility.FormatForPIIScrub(roleName), web.Url, ex3);
		}
		finally
		{
			if (firstUniqueRoleDefinitionWeb != null && firstUniqueRoleDefinitionWeb != web)
			{
				firstUniqueRoleDefinitionWeb.Dispose();
			}
		}
	}

	private void TruncateGroupByName(SPWeb web, string groupName)
	{
		//IL_01e8: Expected O, but got Unknown
		if (!TryGetGroupByName(web, groupName, out var group))
		{
			_context.Error.SendTraceTag(6136832u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "TruncateGroupByName: Group with name {0} not found.", PIIUtility.FormatForPIIScrub(groupName));
			return;
		}
		_context.Error.SendTraceTag(1701144120u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "TruncateGroupByName: Truncating {0} group for the web {1}", PIIUtility.FormatForPIIScrub(groupName), web.Url);
		int num = 1;
		while (true)
		{
			try
			{
				string[] array = (from SPUser user in (IEnumerable)@group.Users
					select ((SPPrincipal)user).LoginName).ToArray();
				_context.Error.SendTraceTag(6136833u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "TruncateGroupByName: Removing {0} users from group {1}.", array.Length, PIIUtility.FormatForPIIScrub(groupName));
				group.Users.RemoveCollection(array);
				string[] array2 = (from SPUser user in (IEnumerable)@group.Users
					select ((SPPrincipal)user).LoginName).ToArray();
				if (array2.Length == 0)
				{
					break;
				}
				_context.Error.SendTraceTag(8792007u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "TruncateGroupByName: Users remain after attempting to remove all users from group {0} on attempt {1} of {2}.  Removed users: {3}.  Remaining users: {4}", PIIUtility.FormatForPIIScrub(groupName), num, 5, PIIUtility.FormatForPIIScrub(string.Join(" ", array)), PIIUtility.FormatForPIIScrub(string.Join(" ", array2)));
				if (num >= 5)
				{
					_context.Error.SendTraceTag(8792008u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "TruncateGroupByName: Group truncation had no exception on the final attempt, but users were detected in the group.  Continuing as successful.");
					break;
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				_context.Error.SendTraceTag(6136834u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "TruncateGroupByName: failed to truncate group {0}. Attempt {1} of {2}. Exception: {3}", PIIUtility.FormatForPIIScrub(groupName), num, 5, ex2);
				if (num >= 5)
				{
					_context.Error.SendTraceTag(6136835u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "TruncateGroupByName: Attempt to truncate group {0} failed {1} times. Aborting. Exception: {2}", PIIUtility.FormatForPIIScrub(groupName), 5, ex2);
					throw;
				}
			}
			num++;
		}
	}

	private bool TryGetGroupByName(SPWeb web, string groupName, out SPGroup group)
	{
		try
		{
			group = web.SiteGroups.GetByName(groupName);
		}
		catch (SPException)
		{
			_context.Error.SendTraceTag(6136836u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "TryGetGroupByName: group with name {0} not found. This is most likely a new group that is yet to be created", PIIUtility.FormatForPIIScrub(groupName));
			group = null;
		}
		return group != null;
	}

	private SPGroup CreateGroup(SPWeb web, SPGroup owner, string groupName, string groupDesc, bool isAdmin)
	{
		//IL_007f: Expected O, but got Unknown
		try
		{
			SPMember val = (SPMember)((owner == null) ? ((object)_context.Site.SystemAccount) : ((object)owner));
			web.SiteGroups.Add(groupName, val, (SPUser)null, groupDesc);
			SPGroup val2 = web.SiteGroups[groupName];
			if (isAdmin)
			{
				val2.Owner = (SPMember)(object)val2;
				val2.Update();
			}
			_context.Error.SendTraceTag(319691u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "CreateGroup: created group {0}", PIIUtility.FormatForPIIScrub(groupName));
			return val2;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (ex2.ErrorCode != -2146232060 && ex2.ErrorCode != -2130575293)
			{
				throw;
			}
			_context.Error.SendTraceTag(1701144370u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "CreateGroup: Failed to create group {0}. Group may already exist. Error - {1}", PIIUtility.FormatForPIIScrub(groupName), ex2);
			return null;
		}
	}

	protected void AddWssGroupToWssRole(SPWeb web, SPList list, string groupName, string roleName)
	{
		//IL_013b: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		SPGroup val = web.SiteGroups[groupName];
		SPWeb firstUniqueRoleDefinitionWeb = web.FirstUniqueRoleDefinitionWeb;
		SPRoleDefinition val2 = firstUniqueRoleDefinitionWeb.RoleDefinitions[roleName];
		SPRoleAssignment val3 = null;
		try
		{
			val3 = ((list == null) ? ((SPSecurableObject)web).RoleAssignments.GetAssignmentByPrincipal((SPPrincipal)(object)val) : ((SPSecurableObject)list).RoleAssignments.GetAssignmentByPrincipal((SPPrincipal)(object)val));
		}
		catch (ArgumentException)
		{
		}
		finally
		{
			if (firstUniqueRoleDefinitionWeb != null && firstUniqueRoleDefinitionWeb != web)
			{
				firstUniqueRoleDefinitionWeb.Dispose();
				firstUniqueRoleDefinitionWeb = null;
			}
		}
		if (val3 != null && val3.RoleDefinitionBindings.Contains(val2))
		{
			return;
		}
		SPWeb val4 = null;
		try
		{
			val3 = new SPRoleAssignment((SPPrincipal)(object)val);
			val3.RoleDefinitionBindings.Add(val2);
			if (list != null)
			{
				((SPSecurableObject)list).RoleAssignments.Add(val3);
			}
			else
			{
				val4 = web.FirstUniqueAncestorWeb;
				((SPSecurableObject)val4).RoleAssignments.Add(val3);
			}
			_context.Error.SendTraceTag(1701144372u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "AddWssGroupToWssRole: added group {0} to Wss role {1}", PIIUtility.FormatForPIIScrub(groupName), PIIUtility.FormatForPIIScrub(roleName));
		}
		catch (ArgumentException ex2)
		{
			_context.Error.SendTraceTag(1701144373u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "AddWssGroupToWssRole: Failed to add group id {0} to Wss role id {1}. Error - {2}", PIIUtility.FormatForPIIScrub(groupName), PIIUtility.FormatForPIIScrub(roleName), ex2);
		}
		catch (SPException ex3)
		{
			SPException ex4 = ex3;
			if (-2146232832 != ex4.ErrorCode && -2130575276 != ex4.ErrorCode)
			{
				throw;
			}
			_context.Error.SendTraceTag(1701144374u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "AddWssGroupToWssRole: Failed to add group id {0} to Wss role id {1}. Error - {0}", PIIUtility.FormatForPIIScrub(groupName), PIIUtility.FormatForPIIScrub(roleName), ex4);
		}
		finally
		{
			if (val4 != null && val4 != web)
			{
				val4.Dispose();
				val4 = null;
			}
		}
	}

	internal void DeleteRolesById(SPWeb web, int adminRoleId, int projectManagerRoleId, int teamMemberRoleId, int readerRoleId)
	{
		DeleteRoleById(web, adminRoleId);
		DeleteRoleById(web, projectManagerRoleId);
		DeleteRoleById(web, teamMemberRoleId);
		DeleteRoleById(web, readerRoleId);
	}

	private void DeleteRoleById(SPWeb web, int roleId)
	{
		//IL_0057: Expected O, but got Unknown
		_context.Error.SendTraceTag(1701144626u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "DeleteRoleById: Deleting {0} role for the web {1}", roleId.ToString(CultureInfo.InvariantCulture), web.Url);
		SPWeb firstUniqueRoleDefinitionWeb = web.FirstUniqueRoleDefinitionWeb;
		try
		{
			firstUniqueRoleDefinitionWeb.RoleDefinitions.DeleteById(roleId);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (-2146232832 != ex2.ErrorCode)
			{
				throw;
			}
		}
		catch (ArgumentException)
		{
		}
		finally
		{
			if (firstUniqueRoleDefinitionWeb != null && firstUniqueRoleDefinitionWeb != web)
			{
				firstUniqueRoleDefinitionWeb.Dispose();
			}
		}
	}

	private void CheckAndFixupReportingCenterSubweb(SPSite topSite)
	{
		using ProjectServerReportCenter projectServerReportCenter = new ProjectServerReportCenter(_context);
		if (!projectServerReportCenter.OpenReportCenterIfExists())
		{
			_context.Error.SendTraceTag(1622366u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "CheckandFixupReportingCenterSubweb: web name is null or empty");
			return;
		}
		_context.Error.SendTraceTag(1622367u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "CheckandFixupReportingCenterSubweb: Checking security configurations on web, {0}", PIIUtility.FormatForPIIScrub(projectServerReportCenter.RCWeb.ServerRelativeUrl));
		((SPSecurableObject)projectServerReportCenter.RCWeb).BreakRoleInheritance(false);
		projectServerReportCenter.RCWeb.AllowUnsafeUpdates = true;
		CheckAndFixupRoles(projectServerReportCenter.RCWeb, isPwaAppRoot: false);
		CheckAndFixupGroups(projectServerReportCenter.RCWeb);
		ConfigureGroupRoleMembershipForWeb(projectServerReportCenter.RCWeb);
		_context.Error.SendTraceTag(1622369u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "PrepReportingCenterSubweb: Security configuation on Reporting Center Web {0} is completed", PIIUtility.FormatForPIIScrub(projectServerReportCenter.RCWeb.ServerRelativeUrl));
	}

	internal void CheckAndFixSecurityConfiguration(SPSite topSite, SPWeb pwaWeb)
	{
		pwaWeb.AllowUnsafeUpdates = true;
		CheckAndFixupRoles(pwaWeb, isPwaAppRoot: true);
		CheckAndFixupGroups(pwaWeb);
		ConfigureGroupRoleMembershipForEntities(pwaWeb);
		CheckAndFixupReportingCenterSubweb(topSite);
	}

	internal static bool TryGetSPUserInfo(string loginName, string name, string email, bool siteUsingClaims, out SPUserInfo userInfo)
	{
		return TryGetSPUserInfo(loginName, name, email, string.Empty, siteUsingClaims, out userInfo);
	}

	internal static bool TryGetSPUserInfo(string loginName, string name, string email, string notes, bool siteUsingClaims, out SPUserInfo userInfo)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ULS.SendTraceTag(811746u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "TryGetSPUserInfo: Wrapping user info for {0}", PIIUtility.FormatForPIIScrub(loginName));
			if (string.IsNullOrEmpty(loginName))
			{
				throw new ArgumentNullException("loginName", "Login name is null or empty");
			}
			if (!siteUsingClaims)
			{
				string text = SPClaimProviderManager.Local.ConvertClaimToIdentifier(loginName);
				ULS.SendTraceTag(811747u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "TryGetSPUserInfo: Site collection is not in claims mode, converting login claims {0} to account identifier {1}", PIIUtility.FormatForPIIScrub(loginName), PIIUtility.FormatForPIIScrub(text));
				loginName = text;
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(811776u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "TryGetSPUserInfo: Failed to retrieve user info, invalid login name {0}. Error: {1}", PIIUtility.FormatForPIIScrub(loginName), ex);
			userInfo = default(SPUserInfo);
			return false;
		}
		userInfo = new SPUserInfo
		{
			LoginName = loginName,
			Name = name,
			Email = email,
			Notes = notes
		};
		return true;
	}

	internal static void AddSPUsersToSPGroup(IList<SPUserInfo> userInfoList, ISPGroup group)
	{
		if (group == null)
		{
			ULS.SendTraceTag(811782u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "AddSPUsersToSPGroup: Failed to add {0} users to undefined group", userInfoList.Count);
			return;
		}
		try
		{
			group.AddUserCollection(userInfoList);
			ULS.SendTraceTag(811783u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "AddSPUsersToSPGroup: Added {0} users to group {1}", userInfoList.Count, PIIUtility.FormatForPIIScrub(group.Name));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(811784u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "AddSPUsersToSPGroup: Failed to add {0} users to group {1}. Exception was: {2}", userInfoList.Count, PIIUtility.FormatForPIIScrub(group.Name), ex);
			AddSPUsersToSPGroupOneAtATime(userInfoList, group);
		}
	}

	private static void AddSPUsersToSPGroupOneAtATime(IList<SPUserInfo> userInfoList, ISPGroup group)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(5023522u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "AddSPUsersToSPGroup: Attempting to add one user at a time to group {0}", PIIUtility.FormatForPIIScrub(group.Name));
		int num = 0;
		foreach (SPUserInfo userInfo in userInfoList)
		{
			try
			{
				group.AddUser(userInfo.LoginName, userInfo.Email, userInfo.Name, userInfo.Notes);
				num++;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5023523u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "AddSPUsersToSPGroup: Failed to add user {0} to group {1}. Exception was: {2}", PIIUtility.FormatForPIIScrub(userInfo.LoginName), PIIUtility.FormatForPIIScrub(group.Name), ex);
			}
		}
		ULS.SendTraceTag(5023552u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "AddSPUsersToSPGroup: Added {0} users out of {1} to group {2}", num, userInfoList.Count, PIIUtility.FormatForPIIScrub(group.Name));
	}

	internal static void RemoveSPUsersFromSPGroup(IList<string> loginNameList, ISPGroup group)
	{
		//IL_0074: Expected O, but got Unknown
		if (group == null)
		{
			ULS.SendTraceTag(811785u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "RemoveSPUsersFromSPGroup: Failed to remove {0} users from undefined group", loginNameList.Count);
			return;
		}
		try
		{
			group.RemoveUserCollection(loginNameList);
			ULS.SendTraceTag(811786u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "RemoveSPUsersFromSPGroup: Removed {0} users from group {1}", loginNameList.Count, PIIUtility.FormatForPIIScrub(group.Name));
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (ex2.ErrorCode == -2146232832 || ex2.ErrorCode == -2130575276)
			{
				ULS.SendTraceTag(811787u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "RemoveSPUsersFromSPGroup: Failed to remove {0} users from group {1}. Error: {2}", loginNameList.Count, PIIUtility.FormatForPIIScrub(group.Name), ex2);
				return;
			}
			throw;
		}
	}

	internal SPRoleDefinition EnsureSPRoleDefinitionByPermissionUID(SPWeb web, Guid feaActUid)
	{
		//IL_007a: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		CultureInfo languageOfRoleDefinitions = GetLanguageOfRoleDefinitions(web);
		SPWeb firstUniqueRoleDefinitionWeb = web.FirstUniqueRoleDefinitionWeb;
		string localizedString = GetLocalizedString(languageOfRoleDefinitions, PSPermissionSynchronizer.PermissionRoleMap[feaActUid].Name);
		_context.Error.SendTraceTag(811788u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "EnsureSPRoleDefinitionByPermissionUID: Getting role definition, {0}, from web {1}", localizedString, PIIUtility.FormatForPIIScrub(firstUniqueRoleDefinitionWeb.Name));
		SPRoleDefinition val;
		try
		{
			val = firstUniqueRoleDefinitionWeb.RoleDefinitions[localizedString];
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (-2146232832 != ex2.ErrorCode)
			{
				throw;
			}
			_context.Error.SendTraceTag(906311u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "EnsureSPRoleDefinitionByPermissionUID: Create a new role definition because it does not exist on the current web");
			val = new SPRoleDefinition();
			val.Name = localizedString;
			val.Description = GetLocalizedString(languageOfRoleDefinitions, PSPermissionSynchronizer.PermissionRoleMap[feaActUid].Description);
			val.BasePermissions = PSPermissionSynchronizer.PermissionRoleMap[feaActUid].PermissionMask;
			firstUniqueRoleDefinitionWeb.RoleDefinitions.Add(val);
			val = firstUniqueRoleDefinitionWeb.RoleDefinitions[localizedString];
		}
		finally
		{
			if (firstUniqueRoleDefinitionWeb != null && firstUniqueRoleDefinitionWeb != web)
			{
				firstUniqueRoleDefinitionWeb.Dispose();
			}
		}
		return val;
	}

	internal string GetGroupNameByPermissionUID(SPWeb web, Guid feaActUid, string projName = null)
	{
		CultureInfo languageOfGroupDefinitions = GetLanguageOfGroupDefinitions(web);
		string localizedString = GetLocalizedString(languageOfGroupDefinitions, PSPermissionSynchronizer.PermissionSyncGroupMap[feaActUid].Name);
		if (localizedString.Contains("{0}"))
		{
			string text = (string.IsNullOrEmpty(projName) ? GetWebName(web) : projName);
			return string.Format(languageOfGroupDefinitions, localizedString, new object[1] { text });
		}
		return localizedString;
	}

	private string GetWebName(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		Uri uri = new Uri(web.Url);
		if (uri.Segments.Length <= 1)
		{
			throw new ArgumentException("Trying to get name of an SPWeb at the root web app is not allowed.", "web");
		}
		if (web.IsRootWeb)
		{
			return uri.Segments.Last();
		}
		return web.Name;
	}

	internal SPGroup EnsureSiteGroup(SPWeb web, string groupName, SPGroup owner, string groupDescription)
	{
		//IL_0022: Expected O, but got Unknown
		groupName = FixupSPGroupName(groupName);
		for (int i = 0; i < 3; i++)
		{
			try
			{
				return EnsureSiteGroupAttempt(web, groupName, owner, groupDescription);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				if (i == 2)
				{
					_context.Error.SendTraceTag(5886162u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "EnsureSiteGroup: Ensure site group ({0}) failed {1} times. Aborting.", PIIUtility.FormatForPIIScrub(groupName), 3);
					throw;
				}
				_context.Error.SendTraceTag(5886163u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "EnsureSiteGroup: Ensure site group ({0}) attempt failed with exception: {1}.", PIIUtility.FormatForPIIScrub(groupName), ex2);
			}
		}
		return null;
	}

	private SPGroup EnsureSiteGroupAttempt(SPWeb web, string groupName, SPGroup owner, string groupDescription)
	{
		//IL_008f: Expected O, but got Unknown
		bool flag = false;
		try
		{
			_context.Error.SendTraceTag(811779u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "EnsureSiteGroup: Ensure site group ({0}) exists", PIIUtility.FormatForPIIScrub(groupName));
			SPGroup val = web.SiteGroups[groupName];
			flag = true;
			if (val == null)
			{
				_context.Error.SendTraceTag(811780u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "EnsureSiteGroup: Group ({0}) does not yet exist, creating a new one", PIIUtility.FormatForPIIScrub(groupName));
				val = CreateSPGroup(web, groupName, owner, groupDescription);
			}
			return val;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			_context.Error.SendTraceTag(4485184u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "EnsureSiteGroup: Failed to retrieve\add the Group for Group Name({0}. Exception {1})", PIIUtility.FormatForPIIScrub(groupName), ex2);
			if (flag)
			{
				throw;
			}
			return CreateSPGroup(web, groupName, owner, groupDescription);
		}
	}

	private SPGroup CreateSPGroup(SPWeb web, string groupName, SPGroup owner, string groupDescription)
	{
		_context.Error.SendTraceTag(4485185u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Creating a new site Group ({0})", PIIUtility.FormatForPIIScrub(groupName));
		SPMember val = (SPMember)((owner == null) ? ((object)_context.Site.SystemAccount) : ((object)owner));
		web.SiteGroups.Add(groupName, val, (SPUser)null, groupDescription);
		return web.SiteGroups[groupName];
	}

	private string FixupSPGroupName(string groupName)
	{
		StringBuilder stringBuilder = null;
		foreach (Match item in SPGroupInvalidCharactersRegex.Matches(groupName))
		{
			if (item.Success)
			{
				if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder(groupName);
				}
				int num = item.Value[0];
				_context.Error.SendTraceTag(1624226u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "FixupSPGroupName: Invalid characters found, replacing '{0}' to ASCII '{1}'", item.Value, num);
				stringBuilder.Remove(item.Index, item.Length);
				stringBuilder.Insert(item.Index, num);
			}
		}
		_context.Error.SendTraceTag(1624227u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "FixupSPGroupName: Original group name: {0}; Fixed up group name: {1}", PIIUtility.FormatForPIIScrub(groupName), PIIUtility.FormatForPIIScrub(stringBuilder));
		if (stringBuilder != null)
		{
			return stringBuilder.ToString();
		}
		return groupName;
	}

	internal SPRoleAssignment EnsureRoleAssignment(SPWeb web, SPPrincipal principal, SPRoleDefinition roleDef)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		_context.Error.SendTraceTag(811792u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "EnsureRoleAssignment: Ensure role assignment for principal ({0}) exists on web ({1})", PIIUtility.FormatForPIIScrub(principal.Name), PIIUtility.FormatForPIIScrub(web.Name));
		try
		{
			return ((SPSecurableObject)web).RoleAssignments.GetAssignmentByPrincipal(principal);
		}
		catch (ArgumentException)
		{
			_context.Error.SendTraceTag(811798u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "EnsureRoleAssignment: Role assignment does not yet exist, creating a new one");
			SPRoleAssignment val = new SPRoleAssignment(principal);
			val.RoleDefinitionBindings.Add(roleDef);
			AddRoleAssignment(web, val);
			return val;
		}
	}

	private void AddRoleAssignment(SPWeb web, SPRoleAssignment ra)
	{
		if (((SPSecurableObject)web).HasUniqueRoleAssignments)
		{
			((SPSecurableObject)web).RoleAssignments.Add(ra);
			return;
		}
		_context.Error.SendTraceTag(6350616u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "EnsureRoleAssignment: Role assignment failed because role inheritance is not broken");
		CultureInfo languageOfGroupDefinitions = GetLanguageOfGroupDefinitions(web);
		string message = PSResourceManager.PSI.GetString("WSS_USER_SYNC_INHERITANCE_ERROR_CANCELLATION_MESSAGE", languageOfGroupDefinitions);
		throw new WSSUserSyncException(message);
	}

	internal void TruncateSPGroupByPermissionUID(SPWeb web, Guid feaActUid, string projName = null)
	{
		TruncateGroupByName(web, GetGroupNameByPermissionUID(web, feaActUid, projName));
	}
}
