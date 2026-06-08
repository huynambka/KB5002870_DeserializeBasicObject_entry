using System;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPPersistedColumnDefinition : SPPersistedObject
{
	[Persisted]
	private SqlDbType m_Type;

	[Persisted]
	private int m_Size;

	[Persisted]
	private int m_Order;

	[Persisted]
	private int m_MaxValue;

	public SqlDbType Type
	{
		get
		{
			return m_Type;
		}
		internal set
		{
			m_Type = value;
		}
	}

	public int Size
	{
		get
		{
			return m_Size;
		}
		internal set
		{
			m_Size = value;
		}
	}

	public int MaxValue
	{
		get
		{
			return m_MaxValue;
		}
		internal set
		{
			m_MaxValue = value;
		}
	}

	public int Order => m_Order;

	public SPPersistedColumnDefinition(string name, SqlDbType type, int size, int order, int maxValue)
	{
		Name = name;
		base.Id = Guid.NewGuid();
		m_Type = type;
		m_Size = size;
		m_Order = order;
		m_MaxValue = maxValue;
	}

	public SPPersistedColumnDefinition()
	{
	}
}
