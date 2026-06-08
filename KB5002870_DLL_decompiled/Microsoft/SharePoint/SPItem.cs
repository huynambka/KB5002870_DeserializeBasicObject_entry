using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public abstract class SPItem : SPSecurableObject
{
	public const int InvalidItemId = 0;

	internal const int NewItemId = -1;

	protected SPFieldCollection m_Fields;

	private Dictionary<string, object> m_itemData;

	public virtual SPFieldCollection Fields
	{
		get
		{
			return m_Fields;
		}
		set
		{
			m_Fields = value;
		}
	}

	public virtual int ID
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public abstract object this[int index] { get; set; }

	public abstract object this[string fieldName] { get; set; }

	public virtual Dictionary<string, object> ClientFormItemData
	{
		get
		{
			if (m_itemData == null)
			{
				m_itemData = new Dictionary<string, object>();
			}
			return m_itemData;
		}
	}

	internal override SPSecurableObjectImpl SecurableObjectImpl
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override SPBasePermissions EffectiveBasePermissions
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override SPReusableAcl ReusableAcl
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override SPSecurableObject FirstUniqueAncestorSecurableObject
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
	protected SPItem()
	{
	}

	public abstract void Update();

	public abstract void Delete();

	internal override SPReusableAcl GetReusableAcl(bool requirePermissionCheck, bool useCache)
	{
		throw new NotImplementedException();
	}

	public override SPBasePermissions GetUserEffectivePermissions(string userName)
	{
		throw new NotImplementedException();
	}

	internal override SPBasePermissions GetUserEffectivePermissionsOptimized(SPUser user)
	{
		throw new NotImplementedException();
	}

	public override SPPermissionInfo GetUserEffectivePermissionInfo(string userName)
	{
		throw new NotImplementedException();
	}
}
