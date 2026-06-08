using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPProviderHierarchyTree : SPProviderHierarchyElement
{
	private bool m_IsRoot;

	[DataMember(Name = "Id")]
	public override string HierarchyNodeID
	{
		get
		{
			return base.HierarchyNodeID;
		}
		set
		{
			if (value == null)
			{
				m_IsRoot = true;
			}
			else
			{
				m_IsRoot = false;
			}
			base.HierarchyNodeID = value;
		}
	}

	[DataMember(Name = "Ir")]
	public bool IsRoot
	{
		get
		{
			return m_IsRoot;
		}
		set
		{
			m_IsRoot = value;
		}
	}

	private SPProviderHierarchyTree()
	{
		m_IsRoot = true;
	}

	public SPProviderHierarchyTree(string providerName)
		: this()
	{
		if (providerName == null)
		{
			throw new ArgumentNullException("providerName");
		}
		ProviderName = providerName;
		base.Name = providerName;
	}

	public SPProviderHierarchyTree(string providerName, string name, string hierarchyNodeID)
		: this(providerName)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (hierarchyNodeID == null)
		{
			throw new ArgumentNullException("hierarchyNodeID");
		}
		base.Name = name;
		HierarchyNodeID = hierarchyNodeID;
	}
}
