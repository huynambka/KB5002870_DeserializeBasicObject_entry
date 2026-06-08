using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPProviderHierarchyNode : SPProviderHierarchyElement
{
	private SPProviderHierarchyElement m_Parent;

	internal SPProviderHierarchyElement Parent
	{
		get
		{
			return m_Parent;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_Parent = value;
		}
	}

	private SPProviderHierarchyNode()
	{
		m_Parent = null;
	}

	public SPProviderHierarchyNode(string providerName, string name, string hierarchyNodeID, bool isLeaf)
		: this()
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (providerName == null)
		{
			throw new ArgumentNullException("providerName");
		}
		if (hierarchyNodeID == null)
		{
			throw new ArgumentNullException("hierarchyNodeID");
		}
		ProviderName = providerName;
		base.Name = name;
		HierarchyNodeID = hierarchyNodeID;
		base.IsLeaf = isLeaf;
	}
}
