using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RoleAssignment", ServerTypeId = "{07da03be-4d19-48f3-9c5f-7c67b134a93b}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", EntityKeyPropertyNames = "PrincipalId", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/RoleAssignments({principalid})")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPRoleAssignment
{
	private SPPrincipal m_principal;

	private List<int> m_originalRoleIds;

	private SPRoleDefinitionBindingCollection m_roleBindings;

	private SPSecurableObject m_parent;

	private string m_strLogin;

	private string m_strEmail;

	private string m_strName;

	private string m_strNotes;

	[ClientCallableConstraint(FixedId = "identifier", Type = ClientCallableConstraintType.Custom, Value = "The identifier of the user or group MUST be greater than zero. ")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPPrincipal Member => m_principal;

	internal string CanonicalId => SPObjectFactory.GetRoleAssignmentCanonicalId(this);

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPRoleDefinitionBindingCollection RoleDefinitionBindings
	{
		get
		{
			if (m_roleBindings == null)
			{
				m_roleBindings = new SPRoleDefinitionBindingCollection();
			}
			return m_roleBindings;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public ISecurableObject Parent => ParentSecurableObject;

	public SPSecurableObject ParentSecurableObject => m_parent;

	[ClientCallable]
	internal int PrincipalId
	{
		get
		{
			if (m_principal == null)
			{
				throw new ArgumentNullException("Member");
			}
			return m_principal.ID;
		}
	}

	internal string LoginName => m_strLogin;

	internal string Email => m_strEmail;

	internal string Name => m_strName;

	internal string Notes => m_strNotes;

	internal SPRoleAssignment(SPSecurableObject parent, SPPrincipal principal, SPRoleDefinitionBindingCollection roleBindings)
	{
		m_parent = parent;
		m_principal = principal;
		m_roleBindings = roleBindings;
		PopulateRoleIdsFromRoleBindings(m_roleBindings);
	}

	private void PopulateRoleIdsFromRoleBindings(SPRoleDefinitionBindingCollection roleBindings)
	{
		if (roleBindings != null && roleBindings.Count > 0)
		{
			m_originalRoleIds = new List<int>(roleBindings.Count);
			for (int i = 0; i < roleBindings.Count; i++)
			{
				m_originalRoleIds.Add(roleBindings[i].Id);
			}
		}
		else
		{
			m_originalRoleIds = null;
		}
	}

	public SPRoleAssignment(SPPrincipal principal)
	{
		if (principal == null)
		{
			throw new ArgumentNullException();
		}
		m_principal = principal;
	}

	public SPRoleAssignment(string LoginName, string Email, string Name, string Notes)
	{
		SPGlobal.FilterSize(LoginName, 251, "loginName");
		SPGlobal.FilterSize(Email, 255, "email");
		SPGlobal.FilterSize(Name, 255, "name");
		SPGlobal.FilterSize(Notes, 1023, "notes");
		m_strLogin = LoginName;
		m_strEmail = Email;
		m_strName = Name;
		m_strNotes = Notes;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void ImportRoleDefinitionBindings(SPRoleDefinitionBindingCollection roleDefinitionBindings)
	{
		m_roleBindings = roleDefinitionBindings;
	}

	[ClientCallable]
	public void Update()
	{
		if (m_parent == null)
		{
			throw new ArgumentException(SPResource.GetString("ErrorCannotUpdateNewAssignment"));
		}
		m_parent.RoleAssignments.UpdateAssignment(Member.ID, RoleDefinitionBindings, m_originalRoleIds, addOnly: false, addToCurrentScopeOnly: false, allowAddToLimitedAccess: false, propagateAcl: false, null);
		PopulateRoleIdsFromRoleBindings(RoleDefinitionBindings);
	}

	[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
	internal void Delete()
	{
		m_parent.RoleAssignments.Remove(m_principal);
	}
}
