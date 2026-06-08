using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RoleAssignmentCollection", ServerTypeId = "{2690207a-e174-4d49-b2ca-cff663225dc1}", CollectionIndexerMethodClientName = "GetByPrincipalId", CollectionChildItemType = typeof(SPRoleAssignment), SampleUrl = "{apiroot}/web/RoleAssignments")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPRoleAssignmentCollection : SPBaseCollection
{
	[Flags]
	internal enum GetXmlFlags
	{
		None = 0,
		IncludeDenyMask = 1
	}

	private SPSecurableObject m_SecurableObject;

	private Guid m_Guid;

	private bool m_bInited;

	private int m_Count;

	private ArrayList m_arrRoleAssignment;

	private SPWeb m_web;

	private SPUserCollection m_Users;

	private SPGroupCollection m_Groups;

	internal SPUserCollection Users
	{
		get
		{
			if (m_Users == null)
			{
				m_Users = new SPUserCollection(m_web, null, m_SecurableObject, null, SPUserCollectionType.UCT_AllUsersInRoles);
			}
			return m_Users;
		}
	}

	[ClientCallable]
	public SPGroupCollection Groups
	{
		get
		{
			if (m_Groups == null)
			{
				m_Groups = new SPGroupCollection(m_web, null, m_SecurableObject, null, ownedGroups: false, SPGroupCollectionType.GRCT_AllGroupsInScope);
			}
			return m_Groups;
		}
	}

	internal SPWeb Web => m_web;

	internal override bool IsDirty => !m_bInited;

	public Guid Id => m_Guid;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!m_bInited)
			{
				Undirty();
			}
			return m_Count;
		}
	}

	[Obsolete("Use ParentSecurableObject instead")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public ISecurableObject Parent => ParentSecurableObject;

	public SPSecurableObject ParentSecurableObject => m_SecurableObject;

	public SPRoleAssignment this[int index]
	{
		get
		{
			Init();
			return (SPRoleAssignment)m_arrRoleAssignment[index];
		}
	}

	public string Xml
	{
		get
		{
			using SPChunkedStringBuffer sPChunkedStringBuffer = GetXml(GetXmlFlags.None);
			return sPChunkedStringBuffer.ToString();
		}
	}

	private void Init()
	{
		if (m_bInited)
		{
			return;
		}
		ParentSecurableObject.CheckPermissions(SPBasePermissions.EnumeratePermissions);
		m_Count = Users.Count + Groups.Count;
		m_arrRoleAssignment = new ArrayList(m_Count);
		object pvarDataSet = null;
		object[,] array = null;
		uint pdwRowCount = 0u;
		int num = 0;
		m_web.Request.GetRoleDefsDataAsSafeArray(m_web.Url, 1u, ref m_Guid, out pdwRowCount, out pvarDataSet);
		array = (object[,])pvarDataSet;
		if (array != null)
		{
			SPRoleAssignment sPRoleAssignment = null;
			SPRoleDefinition sPRoleDefinition = null;
			int num2 = (int)array[1, 0];
			SPPrincipal principalFromId = GetPrincipalFromId(num2);
			SPRoleDefinitionBindingCollection sPRoleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
			for (int i = 0; i < pdwRowCount; i++)
			{
				num = (int)array[1, i];
				if (num != num2)
				{
					if (principalFromId != null)
					{
						sPRoleAssignment = new SPRoleAssignment(m_SecurableObject, principalFromId, sPRoleDefinitionBindingCollection);
						m_arrRoleAssignment.Add(sPRoleAssignment);
					}
					num2 = num;
					principalFromId = GetPrincipalFromId(num2);
					sPRoleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
				}
				sPRoleDefinition = m_web.RoleDefinitions.GetByIdNoThrow((int)array[0, i]);
				if (sPRoleDefinition != null)
				{
					sPRoleDefinitionBindingCollection.AddInternal(sPRoleDefinition);
					continue;
				}
				ULS.SendTraceTag(946155641u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Invalid RoleId {0} at scope {1}", (int)array[0, i], m_Guid);
			}
			if (principalFromId != null)
			{
				sPRoleAssignment = new SPRoleAssignment(m_SecurableObject, principalFromId, sPRoleDefinitionBindingCollection);
				m_arrRoleAssignment.Add(sPRoleAssignment);
			}
		}
		if (m_arrRoleAssignment.Count < m_Count)
		{
			m_Count = m_arrRoleAssignment.Count;
		}
		m_bInited = true;
	}

	private SPPrincipal GetPrincipalFromId(int id)
	{
		SPPrincipal byIDNoThrow = Users.GetByIDNoThrow(id);
		if (byIDNoThrow == null)
		{
			byIDNoThrow = Groups.GetByIDNoThrow(id);
		}
		return byIDNoThrow;
	}

	private void RemoveMember(int id)
	{
		RemoveMembers(new int[1] { id }, -1);
	}

	private void ClearVars()
	{
		m_bInited = false;
		m_Users = null;
		m_Groups = null;
		m_arrRoleAssignment = null;
		m_Count = 0;
	}

	internal static SPUserCollection GetAllUsersOfScope(SPWeb web, SPSecurableObject so)
	{
		return new SPUserCollection(web, null, so, null, SPUserCollectionType.UCT_AllUsersInScopeExpanded);
	}

	internal void RemoveMembers(int[] IdsToRemove, int roleId)
	{
		RemoveMembers(IdsToRemove, roleId, removeFromCurrentScopeOnly: false);
	}

	internal void RemoveMembers(int[] IdsToRemove, int roleId, bool removeFromCurrentScopeOnly)
	{
		if (!m_SecurableObject.HasUniqueRoleAssignments)
		{
			throw new InvalidOperationException(SPResource.GetString("ErrorInheritedPermissions"));
		}
		object pvarArrayAdd = null;
		object pvarArrayLoginsRemove = null;
		object pvarArrayAddIds = null;
		object pvarArrayIdsRemove = IdsToRemove;
		if (IdsToRemove != null && IdsToRemove.Any())
		{
			try
			{
				IList<AffectedPrincipal> affectedPrincipals = IdsToRemove.Select((int principalId) => new AffectedPrincipal(GetPrincipalFromId(principalId))).ToList();
				SharePointSharingOperationAuditRecord.WriteItem(SharePointAuditOperation.SharingRevoked, m_SecurableObject, affectedPrincipals);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22913735u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Exception encountered while auditing event SharingRevoked. Web: '{0}'. Exception: '{1}'.", m_web.ID.ToString(), ex.ToString());
			}
		}
		m_web.Request.UpdateMembers(m_web.Url, (uint)m_SecurableObject.SecurableObjectImpl.ObjectType, m_SecurableObject.SecurableObjectImpl.ObjectId, ref m_Guid, roleId, -1, ref pvarArrayAdd, ref pvarArrayAddIds, ref pvarArrayLoginsRemove, ref pvarArrayIdsRemove, removeFromCurrentScopeOnly, bSendEmail: false);
		ClearVars();
	}

	internal void UpdateAssignment(int principalId, SPRoleDefinitionBindingCollection bindings, List<int> originalRoleBindingIds, bool addOnly, bool addToCurrentScopeOnly, bool allowAddToLimitedAccess, bool propagateAcl, List<SPBasePermissions> requiredPermsForPropagation)
	{
		if (!m_SecurableObject.HasUniqueRoleAssignments)
		{
			throw new InvalidOperationException(SPResource.GetString("ErrorInheritedPermissions"));
		}
		ParentSecurableObject.CheckPermissions(SPBasePermissions.ManagePermissions);
		List<int> list = new List<int>();
		foreach (SPRoleDefinition binding in bindings)
		{
			int id = binding.Id;
			if (!addOnly && originalRoleBindingIds != null && originalRoleBindingIds.Contains(id))
			{
				originalRoleBindingIds.Remove(id);
			}
			else
			{
				list.Add(id);
			}
		}
		int[] array = list.ToArray();
		int[] array2 = ((originalRoleBindingIds == null || originalRoleBindingIds.Count == 0) ? null : originalRoleBindingIds.ToArray());
		object pvarArrIdRolesToAdd = array;
		object pvarArrIdRolesToRemove = array2;
		object pvarArrayRequiredPermsForPropagation = requiredPermsForPropagation?.ToArray();
		m_web.Request.UpdateRoleAssignment(m_web.Url, (uint)m_SecurableObject.SecurableObjectImpl.ObjectType, m_SecurableObject.SecurableObjectImpl.ObjectId, ref m_Guid, principalId, addToCurrentScopeOnly, allowAddToLimitedAccess, propagateAcl, ref pvarArrayRequiredPermsForPropagation, ref pvarArrIdRolesToAdd, ref pvarArrIdRolesToRemove);
		HandleRoleAssignmentAudit(principalId, bindings);
	}

	private void HandleRoleAssignmentAudit(int principalId, SPRoleDefinitionBindingCollection bindings)
	{
		if (!SPAuditLog.Enabled)
		{
			return;
		}
		try
		{
			SPAuditContext sPAuditContext = new SPAuditContext();
			if (bindings != null)
			{
				sPAuditContext.EventData.Add("Permissions granted", bindings.GetStringNoThrow());
			}
			SharePointSharingOperationAuditRecord.WriteItem(SharePointAuditOperation.SharingSet, m_SecurableObject, new AffectedPrincipal(GetPrincipalFromId(principalId)), sPAuditContext);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22913736u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Exception encountered while auditing event SharingSet/PermissionsSet. PrincipalId: '{0}'. Web: '{1}'. Exception: '{2}'.", principalId, m_web.ID.ToString(), ex.ToString());
		}
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
		Init();
	}

	internal SPRoleAssignmentCollection(SPWeb web, SPSecurableObject scope, Guid scopeId)
	{
		if (web == null)
		{
			throw new ArgumentException();
		}
		m_web = web;
		m_SecurableObject = scope;
		m_Guid = scopeId;
	}

	[ClientCallableMethod(Name = "GetByPrincipal", ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ReturnObjectIdentity = true)]
	public SPRoleAssignment GetAssignmentByPrincipal([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPPrincipal principalToFind)
	{
		if (principalToFind == null)
		{
			throw new ArgumentNullException();
		}
		return GetByPrincipalId(principalToFind.ID);
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, CacheReturnValue = true, OperationType = OperationType.Read)]
	internal SPRoleAssignment GetByPrincipalId(int principalId)
	{
		SPRoleAssignment sPRoleAssignment = TryGetByPrincipalId(principalId);
		if (sPRoleAssignment == null)
		{
			throw new ArgumentException(SPResource.GetString("PrincipalNotFound", principalId), new ResourceNotFoundException());
		}
		return sPRoleAssignment;
	}

	internal SPRoleAssignment TryGetByPrincipalId(int principalId)
	{
		Init();
		foreach (SPRoleAssignment item in m_arrRoleAssignment)
		{
			if (item.Member.ID == principalId)
			{
				return item;
			}
		}
		return null;
	}

	[ClientCallableMethod(Name = "Add", ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ReturnObjectIdentity = true, AddReturnValueToCollection = true)]
	internal SPRoleAssignment Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPPrincipal principal, [ClientCallableConstraint(FixedId = "childcount", Type = ClientCallableConstraintType.Custom, Value = "It MUST have at least one child in the collection. ")][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPRoleDefinitionBindingCollection roleBindings)
	{
		SPRoleAssignment sPRoleAssignment = new SPRoleAssignment(principal);
		sPRoleAssignment.ImportRoleDefinitionBindings(roleBindings);
		Add(sPRoleAssignment);
		return GetAssignmentByPrincipal(principal);
	}

	public void AddToCurrentScopeOnly(SPRoleAssignment roleAssignment)
	{
		AddInternal(roleAssignment, addToCurrentScopeOnly: true, allowAddToLimitedAccess: false, propagateAcl: false, null);
	}

	internal void AddToCurrentScopeOnlyWithGuest(SPRoleAssignment roleAssignment)
	{
		AddInternal(roleAssignment, addToCurrentScopeOnly: true, allowAddToLimitedAccess: true, propagateAcl: false, null);
	}

	internal void AddToCurrentScopeAndBelow(SPRoleAssignment roleAssignment, bool propagateAcl, List<SPBasePermissions> requiredPermsForPropagation)
	{
		AddInternal(roleAssignment, addToCurrentScopeOnly: true, allowAddToLimitedAccess: false, propagateAcl, requiredPermsForPropagation);
	}

	public void Add(SPRoleAssignment roleAssignment)
	{
		AddInternal(roleAssignment, addToCurrentScopeOnly: false, allowAddToLimitedAccess: false, propagateAcl: false, null);
	}

	public void Add(SPRoleAssignment roleAssignment, bool propagateAcl, List<SPBasePermissions> requiredPermsForPropagation)
	{
		AddInternal(roleAssignment, addToCurrentScopeOnly: false, allowAddToLimitedAccess: false, propagateAcl, requiredPermsForPropagation);
	}

	public void Add(SPPrincipal principal)
	{
		SPRoleAssignment sPRoleAssignment = new SPRoleAssignment(principal);
		SPRoleDefinition byType = m_web.RoleDefinitions.GetByType(SPRoleType.Guest);
		sPRoleAssignment.RoleDefinitionBindings.AddInternal(byType);
		AddInternal(sPRoleAssignment, addToCurrentScopeOnly: false, allowAddToLimitedAccess: true, propagateAcl: false, null);
	}

	[ClientCallableMethod(Name = "AddRoleAssignment", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal void Add_Rest(int principalId, int roleDefId)
	{
		SPPrincipal byIDNoThrow = Web.SiteUsers.GetByIDNoThrow(principalId);
		if (byIDNoThrow == null)
		{
			byIDNoThrow = Web.SiteGroups.GetByIDNoThrow(principalId);
		}
		if (byIDNoThrow == null)
		{
			ULS.SendTraceTag(2991062u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid PrincipalId {0}", principalId);
			throw new ArgumentException();
		}
		SPRoleAssignment sPRoleAssignment = new SPRoleAssignment(byIDNoThrow);
		SPRoleDefinition byId = m_web.RoleDefinitions.GetById(roleDefId);
		sPRoleAssignment.RoleDefinitionBindings.AddInternal(byId);
		AddInternal(sPRoleAssignment, addToCurrentScopeOnly: false, allowAddToLimitedAccess: true, propagateAcl: false, null);
	}

	[ClientCallableMethod(Name = "RemoveRoleAssignment", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal void Remove_Rest(int principalId, int roleDefId)
	{
		RemoveMembers(new int[1] { principalId }, roleDefId, removeFromCurrentScopeOnly: false);
	}

	private void AddInternal(SPRoleAssignment roleAssignment, bool addToCurrentScopeOnly, bool allowAddToLimitedAccess, bool propagateAcl, List<SPBasePermissions> requiredPermsForPropagation)
	{
		if (roleAssignment == null)
		{
			throw new ArgumentNullException();
		}
		if (!m_SecurableObject.HasUniqueRoleAssignments)
		{
			throw new InvalidOperationException(SPResource.GetString("ErrorInheritedPermissions"));
		}
		if (roleAssignment.RoleDefinitionBindings.Count < 1)
		{
			throw new SPException(SPResource.GetString("CannotAddRoleAssignmentWithoutRoleDefinitionBindings"));
		}
		SPPrincipal member = roleAssignment.Member;
		bool flag = false;
		string loginName = roleAssignment.LoginName;
		int plUserId;
		if (member != null)
		{
			plUserId = member.ID;
		}
		else
		{
			if (!m_web.IsADAccountCreationMode)
			{
				SPUtility.FilterValidLoginName(loginName, m_web.Site);
			}
			flag = SPUtility.IsAccountARole(roleAssignment.LoginName, m_web.Site);
			byte[] ppsaSystemId = null;
			int lFlags = -1;
			if (SPClaimProviderOperations.IsDynamicClaim(new Uri(m_web.Url), loginName))
			{
				lFlags = 256;
			}
			m_web.Request.EnsureUserExists(m_web.Url, loginName, roleAssignment.Email, roleAssignment.Name, roleAssignment.Notes, "", lFlags, flag, bSendEmail: false, bForceAdd: false, ref ppsaSystemId, bImportDeleted: false, out plUserId);
		}
		UpdateAssignment(plUserId, roleAssignment.RoleDefinitionBindings, null, addOnly: true, addToCurrentScopeOnly, allowAddToLimitedAccess, propagateAcl, requiredPermsForPropagation);
		if (!string.IsNullOrEmpty(roleAssignment.LoginName))
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("WebUrl", Web.Url);
			dictionary.Add("Role", roleAssignment.RoleDefinitionBindings.Xml);
			Dictionary<string, string> details = dictionary;
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.User.Role.Update", roleAssignment.LoginName, details);
		}
		ClearVars();
	}

	public void RemoveFromCurrentScopeOnly(SPPrincipal member)
	{
		RemoveMembers(new int[1] { member.ID }, -1, removeFromCurrentScopeOnly: true);
	}

	public void Remove(int index)
	{
		RemoveMember(this[index].Member.ID);
	}

	public void Remove(SPPrincipal member)
	{
		RemoveMember(member.ID);
	}

	public void RemoveById(int Id)
	{
		RemoveMember(Id);
	}

	internal SPChunkedStringBuffer GetXml(GetXmlFlags flags)
	{
		SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
		using SPXmlTextWriter sPXmlTextWriter = new SPXmlTextWriter(sPChunkedStringBuffer);
		GetXml(sPXmlTextWriter, flags);
		sPXmlTextWriter.Flush();
		return sPChunkedStringBuffer;
	}

	internal void GetXml(XmlTextWriter w, GetXmlFlags flags)
	{
		w.WriteStartElement("permissions");
		ulong num = 0uL;
		if (m_bInited)
		{
			foreach (SPRoleAssignment item in m_arrRoleAssignment)
			{
				num = 0uL;
				for (int i = 0; i < item.RoleDefinitionBindings.Count; i++)
				{
					num |= (ulong)item.RoleDefinitionBindings[i].BasePermissions;
				}
				AppendPermissionXml(w, item.Member.ID, num, flags);
			}
		}
		else
		{
			if (!m_SecurableObject.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions))
			{
				UnauthorizedAccessException ex = new UnauthorizedAccessException();
				SPGlobal.HandleUnauthorizedAccessException(ex);
				throw ex;
			}
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecGetRoleAssignments(m_web.Site.ID, m_Guid);
			using SqlDataReader sqlDataReader = m_web.Site.SqlSession.ExecuteReader(sPSqlCommand);
			int num2 = -1;
			num = 0uL;
			while (sqlDataReader.Read())
			{
				int num3 = 0;
				int @int = sqlDataReader.GetInt32(num3++);
				if (@int != num2)
				{
					if (num != 0)
					{
						AppendPermissionXml(w, num2, num, flags);
					}
					num = 0uL;
				}
				long int2 = sqlDataReader.GetInt64(num3++);
				num |= (ulong)int2;
				num2 = @int;
			}
			if (num != 0)
			{
				AppendPermissionXml(w, num2, num, flags);
			}
		}
		w.WriteEndElement();
	}

	private void AppendPermissionXml(XmlTextWriter w, int principalId, ulong lmask, GetXmlFlags flags)
	{
		if (flags.HasFlag(GetXmlFlags.IncludeDenyMask) && m_web != null)
		{
			ulong denyPermissionsMask = (ulong)m_web.Site.DenyPermissionsMask;
			lmask &= ~denyPermissionsMask;
		}
		w.WriteStartElement("permission");
		w.WriteAttributeString("memberid", principalId.ToString(CultureInfo.InvariantCulture));
		w.WriteAttributeString("mask", lmask.ToString(CultureInfo.InvariantCulture));
		w.WriteEndElement();
	}
}
