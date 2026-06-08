using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPAclRights<TRightsEnum> : SPObjectRights where TRightsEnum : struct
{
	private ulong m_RightsMask;

	internal TRightsEnum InternalRightsMask => (TRightsEnum)(object)m_RightsMask;

	internal SPAclRights(TRightsEnum rightsMask)
	{
		m_RightsMask = (ulong)(object)rightsMask;
	}

	private SPAclRights(ulong rightsMask)
	{
		m_RightsMask = rightsMask;
	}

	public override bool IsSubsetOf(SPObjectRights rights)
	{
		if (rights == null)
		{
			return false;
		}
		SPAclRights<TRightsEnum> aclRights = GetAclRights(rights);
		return m_RightsMask == (m_RightsMask & aclRights.m_RightsMask);
	}

	public override SPObjectRights Union(SPObjectRights rights)
	{
		if (rights == null)
		{
			return this;
		}
		SPAclRights<TRightsEnum> aclRights = GetAclRights(rights);
		return new SPAclRights<TRightsEnum>(m_RightsMask | aclRights.m_RightsMask);
	}

	public override SPObjectRights Except(SPObjectRights rights)
	{
		if (rights == null)
		{
			return this;
		}
		SPAclRights<TRightsEnum> aclRights = GetAclRights(rights);
		return new SPAclRights<TRightsEnum>(m_RightsMask & ~aclRights.m_RightsMask);
	}

	private SPAclRights<TRightsEnum> GetAclRights(IAccessRights rights)
	{
		if (rights != null && GetType() != rights.GetType())
		{
			throw new InvalidOperationException();
		}
		return (SPAclRights<TRightsEnum>)rights;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		return Equals(obj as SPAclRights<TRightsEnum>);
	}

	public bool Equals(SPAclRights<TRightsEnum> rights)
	{
		if ((object)rights == null)
		{
			return false;
		}
		return m_RightsMask == rights.m_RightsMask;
	}

	public override int GetHashCode()
	{
		return m_RightsMask.GetHashCode();
	}

	public static bool operator ==(SPAclRights<TRightsEnum> rights1, SPAclRights<TRightsEnum> rights2)
	{
		if (object.ReferenceEquals(rights1, rights2))
		{
			return true;
		}
		if ((object)rights1 == null || (object)rights2 == null)
		{
			return false;
		}
		return rights1.m_RightsMask == rights2.m_RightsMask;
	}

	public static bool operator !=(SPAclRights<TRightsEnum> rights1, SPAclRights<TRightsEnum> rights2)
	{
		return !(rights1 == rights2);
	}

	public static SPAclRights<TRightsEnum> operator |(SPAclRights<TRightsEnum> rights1, SPAclRights<TRightsEnum> rights2)
	{
		if (null == rights1)
		{
			return rights2;
		}
		return (SPAclRights<TRightsEnum>)rights1.Union(rights2);
	}

	public static implicit operator SPAclRights<TRightsEnum>(TRightsEnum rightsEnum)
	{
		return new SPAclRights<TRightsEnum>(rightsEnum);
	}
}
