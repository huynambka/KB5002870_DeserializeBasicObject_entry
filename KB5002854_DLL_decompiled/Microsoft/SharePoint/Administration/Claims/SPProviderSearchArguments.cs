using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPProviderSearchArguments
{
	[DataMember]
	private string m_ProviderName;

	[DataMember]
	private string m_HierarchyNodeID;

	[DataMember]
	private int m_MaxCount;

	public string ProviderName
	{
		get
		{
			return m_ProviderName;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_ProviderName = value;
		}
	}

	public string HierarchyNodeID
	{
		get
		{
			return m_HierarchyNodeID;
		}
		set
		{
			m_HierarchyNodeID = value;
		}
	}

	public int MaxCount
	{
		get
		{
			return m_MaxCount;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_MaxCount = value;
		}
	}

	private SPProviderSearchArguments()
	{
		m_ProviderName = string.Empty;
	}

	public SPProviderSearchArguments(string providerName)
	{
		if (providerName == null)
		{
			throw new ArgumentNullException("providerName");
		}
		m_ProviderName = providerName;
	}

	public SPProviderSearchArguments(string providerName, string hierarchyNodeID)
		: this(providerName)
	{
		if (hierarchyNodeID == null)
		{
			throw new ArgumentNullException("hierarchyNodeID");
		}
		m_HierarchyNodeID = hierarchyNodeID;
	}
}
