using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPCopyFieldInformation
{
	private string m_name;

	private string m_internalName;

	private Guid m_id;

	private object m_value;

	private SPFieldType m_type;

	private bool m_readOnly;

	public string DisplayName
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}

	public string InternalName
	{
		get
		{
			return m_internalName;
		}
		set
		{
			m_internalName = value;
		}
	}

	public Guid Id
	{
		get
		{
			return m_id;
		}
		set
		{
			m_id = value;
		}
	}

	public object Value
	{
		get
		{
			return m_value;
		}
		set
		{
			m_value = value;
		}
	}

	public SPFieldType Type
	{
		get
		{
			return m_type;
		}
		set
		{
			m_type = value;
		}
	}

	public bool ReadOnlyField
	{
		get
		{
			return m_readOnly;
		}
		set
		{
			m_readOnly = value;
		}
	}
}
