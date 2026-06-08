using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "Principal", ServerTypeId = "{8a76e712-17a1-4a40-b2df-cca7c060d78f}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public abstract class SPPrincipal : SPMember
{
	protected SPWeb m_web;

	internal SPSecurableObject m_SecurableObject;

	protected object[,] m_arrMembersData;

	protected uint m_index;

	protected bool m_bDataInitialized;

	public SPWeb ParentWeb => m_web;

	private SPRoleDefinitionBindingCollection RoleBindings
	{
		get
		{
			try
			{
				return m_web.RoleAssignments.GetAssignmentByPrincipal(this).RoleDefinitionBindings;
			}
			catch (ArgumentException)
			{
				return new SPRoleDefinitionBindingCollection();
			}
		}
	}

	[Obsolete("Use the SPRoleAssignment class instead")]
	public SPRoleCollection Roles => new SPRoleCollection(m_web, RoleBindings);

	[ClientCallable]
	internal abstract SPPrincipalType PrincipalType { get; }

	[ClientCallable(Name = "Title")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	public abstract string Name { get; set; }

	[ClientCallable]
	public abstract string LoginName { get; }

	[ClientCallable(Name = "Id")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxValue, Value = 2147483647u)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 1)]
	public override int ID => 0;

	[ClientCallable]
	public virtual bool IsHiddenInUI => false;

	internal SPPrincipal(SPWeb web, SPSecurableObject scope, object[,] arrMembersData, uint index)
	{
		if (web == null)
		{
			throw new ArgumentException();
		}
		m_web = web;
		m_SecurableObject = scope;
		m_index = index;
		m_arrMembersData = arrMembersData;
		m_bDataInitialized = arrMembersData != null;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected abstract void InitMember();

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected object GetField(uint fieldIndex)
	{
		if (!m_bDataInitialized)
		{
			InitMember();
		}
		if (m_arrMembersData == null)
		{
			throw new ArgumentException();
		}
		if (fieldIndex > m_arrMembersData.GetUpperBound(0))
		{
			return null;
		}
		return m_arrMembersData[fieldIndex, m_index];
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected void SetField(uint fieldIndex, object value)
	{
		if (!m_bDataInitialized)
		{
			InitMember();
		}
		if (m_arrMembersData == null)
		{
			throw new ArgumentException();
		}
		m_arrMembersData[fieldIndex, m_index] = value;
	}
}
