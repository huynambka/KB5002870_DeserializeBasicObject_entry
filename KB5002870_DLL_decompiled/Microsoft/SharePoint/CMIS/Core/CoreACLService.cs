using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public sealed class CoreACLService : CoreServiceBase
{
	private CoreACLService()
	{
	}

	public static cmisACLType GetACL(SPWeb web, string repositoryId, string objectId, bool? onlyBasicPermissions, cmisExtensionType extension)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		CoreServiceHelper.CheckRequiredStringParameter("repositoryId", repositoryId);
		CoreServiceHelper.CheckRequiredStringParameter("objectId", objectId);
		SPList listById = CoreServiceBase.GetListById(web, repositoryId);
		bool flag = CoreServiceBase.GetBool(onlyBasicPermissions, CMISParameterBool.OnlyBasicPermissions);
		bool flag2 = CoreServiceHelper.HasAllCmisBasicPermission(web.RoleDefinitions);
		if (flag && !flag2)
		{
			throw new InvalidArgumentException("CMISParameterBool.OnlyBasicPermissions", CMISResourcesHelper.GetResourceString("RepositoryDoesNotSupportBasicPermissions"));
		}
		cmisACLType val = null;
		if (string.Equals("-1", objectId, StringComparison.OrdinalIgnoreCase))
		{
			return GetAccessControlList(((SPSecurableObject)listById).RoleAssignments, flag2, flag);
		}
		SPListItem sPListItemByCmisObjectId = CoreServiceBase.GetSPListItemByCmisObjectId(listById, objectId, mustLatestVersion: false);
		return GetAccessControlList(((SPSecurableObject)sPListItemByCmisObjectId).RoleAssignments, flag2, flag);
	}

	public static cmisACLType ApplyACL(SPWeb web, string repositoryId, string objectId, cmisAccessControlListType addACEs, cmisAccessControlListType removeACEs, enumACLPropagation? ACLPropagation, cmisExtensionType extension)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		CoreServiceHelper.CheckRequiredStringParameter("repositoryId", repositoryId);
		CoreServiceHelper.CheckRequiredStringParameter("objectId", objectId);
		if (ACLPropagation.HasValue && (int)ACLPropagation.Value != 0)
		{
			ULS.SendTraceTag(373187u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreACLService::ApplyACL - Invalid ACLPropagation='{0}'. Throwing.", ACLPropagation.HasValue ? ACLPropagation.ToString() : "NULL");
			throw new InvalidArgumentException("ACLPropagation", CMISResourcesHelper.GetResourceString("CmisPropagationValueNotSupport"));
		}
		web.AllowUnsafeUpdates = true;
		SPList listById = CoreServiceBase.GetListById(web, repositoryId);
		cmisACLType val = null;
		if (string.Equals("-1", objectId, StringComparison.OrdinalIgnoreCase))
		{
			return ApplyACL(web, null, listItemSpecified: false, listById, listSpecified: true, addACEs, removeACEs, ACLPropagation, extension);
		}
		SPListItem sPListItemByCmisObjectId = CoreServiceBase.GetSPListItemByCmisObjectId(listById, objectId, mustLatestVersion: true);
		return ApplyACL(web, sPListItemByCmisObjectId, listItemSpecified: true, null, listSpecified: false, addACEs, removeACEs, ACLPropagation, extension);
	}

	public static cmisACLType ApplyACL(SPWeb web, SPListItem listItem, bool listItemSpecified, SPList list, bool listSpecified, cmisAccessControlListType addACEs, cmisAccessControlListType removeACEs, enumACLPropagation? ACLPropagation, cmisExtensionType extension)
	{
		//IL_0030: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		InnerLogicErrorException.Assert(listSpecified || listItemSpecified);
		InnerLogicErrorException.Assert(!listSpecified || !listItemSpecified);
		if (listItemSpecified)
		{
			((SPSecurableObject)listItem).BreakRoleInheritance(true);
			try
			{
				((SPItem)listItem).Update();
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(373188u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreACLService::ApplyACL - Caught Exception:'{0}'. Will re-throw.", ((object)ex2).ToString());
				throw new InvalidArgumentException("objectId", ((Exception)(object)ex2).Message, (Exception)(object)ex2);
			}
		}
		bool mapToCmisBasicPermissions = CoreServiceHelper.HasAllCmisBasicPermission(web.RoleDefinitions);
		AddACLs(web, addACEs, list, listSpecified, listItem, listItemSpecified, mapToCmisBasicPermissions);
		RemoveACLs(removeACEs, listItem, listItemSpecified, list, listSpecified, mapToCmisBasicPermissions);
		return GetAccessControlList(list, listSpecified, listItem, listItemSpecified, onlyBasicPermission: false, mapToCmisBasicPermissions);
	}

	private static void RemoveACLs(cmisAccessControlListType removeACEs, SPListItem listItem, bool listItemSpecified, SPList list, bool listSpecified, bool mapToCmisBasicPermissions)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		InnerLogicErrorException.Assert(listSpecified || listItemSpecified);
		InnerLogicErrorException.Assert(!listSpecified || !listItemSpecified);
		if (removeACEs == null || removeACEs.permission == null)
		{
			return;
		}
		cmisAccessControlEntryType[] permission = removeACEs.permission;
		foreach (cmisAccessControlEntryType val in permission)
		{
			SPRoleAssignment val2 = null;
			SPRoleAssignmentCollection val3 = null;
			val3 = ((!listSpecified) ? ((SPSecurableObject)listItem).RoleAssignments : ((SPSecurableObject)list).RoleAssignments);
			foreach (SPRoleAssignment item in (SPBaseCollection)val3)
			{
				SPRoleAssignment val4 = item;
				if (val4.Member.LoginName.Equals(val.principal.principalId, StringComparison.OrdinalIgnoreCase))
				{
					val2 = val4;
					break;
				}
			}
			if (val2 == null)
			{
				ULS.SendTraceTag(373189u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreACLService::RemoveACLs - Unable to get role assignment. Throwing exception.");
				throw new InvalidArgumentException("removeACEs", CMISResourcesHelper.GetResourceString("CmisThereIsNoLoginName"));
			}
			string[] permission2 = val.permission;
			foreach (string permission3 in permission2)
			{
				SPRoleDefinition sPRoleDefinitionFromCmisPermission = GetSPRoleDefinitionFromCmisPermission((IEnumerable)val2.RoleDefinitionBindings, permission3, mapToCmisBasicPermissions);
				if (sPRoleDefinitionFromCmisPermission != null)
				{
					val2.RoleDefinitionBindings.Remove(sPRoleDefinitionFromCmisPermission);
					val2.Update();
				}
			}
		}
		if (listSpecified)
		{
			list.Update();
		}
		else
		{
			((SPItem)listItem).Update();
		}
	}

	private static SPRoleDefinition GetSPRoleDefinitionFromCmisPermission(IEnumerable definitions, string permission, bool mapToCmisBasicPermissions)
	{
		int num = -1;
		SPRoleDefinition val = null;
		if (mapToCmisBasicPermissions)
		{
			num = GetSPRoleDefinitionIdFromBasicCmisPermission(permission);
		}
		if (num != -1)
		{
			return GetSPRoleDefinitionById(definitions, num);
		}
		return GetSPRoleDefinitionByName(definitions, permission);
	}

	private static SPRoleDefinition GetSPRoleDefinitionByName(IEnumerable definitions, string roleDefinitionName)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		SPRoleDefinition result = null;
		foreach (SPRoleDefinition definition in definitions)
		{
			SPRoleDefinition val = definition;
			if (val.Name.Equals(roleDefinitionName, StringComparison.OrdinalIgnoreCase))
			{
				result = val;
				break;
			}
		}
		return result;
	}

	private static SPRoleDefinition GetSPRoleDefinitionById(IEnumerable definitions, int roleDefinitionId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		SPRoleDefinition result = null;
		foreach (SPRoleDefinition definition in definitions)
		{
			SPRoleDefinition val = definition;
			if (val.Id == roleDefinitionId)
			{
				result = val;
				break;
			}
		}
		return result;
	}

	private static int GetSPRoleDefinitionIdFromBasicCmisPermission(string cmisPermissionName)
	{
		int result = -1;
		if (string.Equals(cmisPermissionName, "cmis:read", StringComparison.OrdinalIgnoreCase))
		{
			result = 1073741826;
		}
		else if (string.Equals(cmisPermissionName, "cmis:write", StringComparison.OrdinalIgnoreCase))
		{
			result = 1073741827;
		}
		else if (string.Equals(cmisPermissionName, "cmis:all", StringComparison.OrdinalIgnoreCase))
		{
			result = 1073741829;
		}
		return result;
	}

	private static void AddACLs(SPWeb web, cmisAccessControlListType addACEs, SPList list, bool listSpecified, SPListItem listItem, bool listItemSpecified, bool mapToCmisBasicPermissions)
	{
		//IL_01cb: Expected O, but got Unknown
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Expected O, but got Unknown
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected O, but got Unknown
		InnerLogicErrorException.Assert(listSpecified || listItemSpecified);
		InnerLogicErrorException.Assert(!listSpecified || !listItemSpecified);
		if (addACEs == null || addACEs.permission == null)
		{
			return;
		}
		cmisAccessControlEntryType[] permission = addACEs.permission;
		foreach (cmisAccessControlEntryType val in permission)
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			string empty3 = string.Empty;
			string empty4 = string.Empty;
			empty3 = val.principal.principalId;
			empty = val.principal.principalId;
			SPRoleAssignment val2 = null;
			bool flag = false;
			SPRoleAssignmentCollection val3 = null;
			val3 = ((!listSpecified) ? ((SPSecurableObject)listItem).RoleAssignments : ((SPSecurableObject)list).RoleAssignments);
			foreach (SPRoleAssignment item in (SPBaseCollection)val3)
			{
				SPRoleAssignment val4 = item;
				if (val4.Member.LoginName.Equals(empty3, StringComparison.OrdinalIgnoreCase))
				{
					val2 = val4;
					break;
				}
			}
			if (val2 == null)
			{
				val2 = new SPRoleAssignment(empty, empty2, empty3, empty4);
				flag = true;
			}
			string[] permission2 = val.permission;
			foreach (string text in permission2)
			{
				SPRoleDefinition sPRoleDefinitionFromCmisPermission = GetSPRoleDefinitionFromCmisPermission((IEnumerable)web.RoleDefinitions, text, mapToCmisBasicPermissions);
				if (sPRoleDefinitionFromCmisPermission == null)
				{
					ULS.SendTraceTag(373190u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreACLService::AddACLs - Could not find a RoleDefinition corresponding to permission '{0}'. Throwing.", text);
					throw new InvalidArgumentException("addACEs", (string)null);
				}
				bool flag2 = false;
				foreach (SPRoleDefinition item2 in (SPBaseCollection)val2.RoleDefinitionBindings)
				{
					SPRoleDefinition val5 = item2;
					if (string.Equals(val5.Name, sPRoleDefinitionFromCmisPermission.Name, StringComparison.OrdinalIgnoreCase))
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					try
					{
						val2.RoleDefinitionBindings.Add(sPRoleDefinitionFromCmisPermission);
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						ULS.SendTraceTag(373191u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreACLService::AddACLs - Caught exception:'{0}'.", ((object)ex2).ToString());
						throw new InvalidArgumentException("addACEs", ((Exception)(object)ex2).Message, (Exception)(object)ex2);
					}
				}
			}
			if (flag)
			{
				try
				{
					if (listItemSpecified)
					{
						((SPSecurableObject)listItem).RoleAssignments.Add(val2);
					}
					else
					{
						((SPSecurableObject)list).RoleAssignments.Add(val2);
					}
				}
				catch (SPException ex3)
				{
					SPException ex4 = ex3;
					ULS.SendTraceTag(373192u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreACLService::AddACLs - Caught exception:'{0}'.", ((object)ex4).ToString());
					throw new InvalidArgumentException("addACEs", ((Exception)(object)ex4).Message, (Exception)(object)ex4);
				}
			}
			else
			{
				val2.Update();
			}
		}
		if (listItemSpecified)
		{
			((SPItem)listItem).Update();
		}
		else
		{
			list.Update();
		}
	}

	internal static cmisACLType GetAccessControlList(SPList list, bool listSpecified, SPListItem listItem, bool listItemSpecified, bool onlyBasicPermission, bool mapToCmisBasicPermissions)
	{
		SPRoleAssignmentCollection val = null;
		val = ((!listSpecified) ? ((SPSecurableObject)listItem).RoleAssignments : ((SPSecurableObject)list).RoleAssignments);
		return GetAccessControlList(val, mapToCmisBasicPermissions, onlyBasicPermission);
	}

	internal static cmisACLType GetAccessControlList(SPRoleAssignmentCollection roleAssignments, bool mapToCmisBasicPermissions, bool onlyBasicPermission)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		cmisACLType val = new cmisACLType();
		List<cmisAccessControlEntryType> list = new List<cmisAccessControlEntryType>();
		foreach (SPRoleAssignment item in (SPBaseCollection)roleAssignments)
		{
			SPRoleAssignment val2 = item;
			cmisAccessControlEntryType val3 = new cmisAccessControlEntryType();
			cmisAccessControlPrincipalType val4 = new cmisAccessControlPrincipalType();
			val4.principalId = val2.Member.LoginName;
			cmisAccessControlPrincipalType principal = val4;
			val3.principal = principal;
			List<string> list2 = new List<string>();
			foreach (SPRoleDefinition item2 in (SPBaseCollection)val2.RoleDefinitionBindings)
			{
				SPRoleDefinition val5 = item2;
				if (!onlyBasicPermission || CoreServiceHelper.DoesMatchCmisBasicPermission(val5))
				{
					list2.Add(mapToCmisBasicPermissions ? CoreServiceHelper.GetCmisPermissionName(val5) : val5.Name);
				}
			}
			if (list2.Count != 0)
			{
				val3.permission = list2.ToArray();
				val3.direct = val2.ParentSecurableObject.HasUniqueRoleAssignments;
				list.Add(val3);
			}
		}
		val.ACL = new cmisAccessControlListType();
		val.ACL.permission = list.ToArray();
		val.exact = false;
		val.exactSpecified = true;
		return val;
	}
}
