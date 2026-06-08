using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[DataContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPProviderHierarchyElement
{
	private string m_Name;

	private string m_ProviderName;

	private string m_HierarchyNodeID;

	private bool m_IsLeaf;

	private int m_Count;

	private List<PickerEntity> m_PickerEntities;

	private Dictionary<string, SPProviderHierarchyNode> m_Children;

	[DataMember(Name = "Dt")]
	internal SPEntityResultTable DataResults
	{
		get
		{
			SPEntityResultTable sPEntityResultTable = new SPEntityResultTable();
			sPEntityResultTable.AddRows(m_PickerEntities);
			return sPEntityResultTable;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
		}
	}

	[DataMember(Name = "Nm")]
	[XmlElement(ElementName = "Nm")]
	public string Name
	{
		get
		{
			return m_Name;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_Name = value;
		}
	}

	[DataMember(Name = "PNm")]
	public virtual string ProviderName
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
			SPProviderHierarchyNode[] children = Children;
			foreach (SPProviderHierarchyNode sPProviderHierarchyNode in children)
			{
				sPProviderHierarchyNode.ProviderName = value;
			}
		}
	}

	[DataMember(Name = "Id")]
	public virtual string HierarchyNodeID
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

	[DataMember(Name = "Il")]
	public bool IsLeaf
	{
		get
		{
			return m_IsLeaf;
		}
		set
		{
			m_IsLeaf = value;
		}
	}

	[DataMember(Name = "Ch")]
	public SPProviderHierarchyNode[] Children
	{
		get
		{
			return m_Children.Values.ToArray();
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (m_Children == null)
			{
				m_Children = new Dictionary<string, SPProviderHierarchyNode>();
			}
			m_Children.Clear();
			foreach (SPProviderHierarchyNode sPProviderHierarchyNode in value)
			{
				m_Children.Add(sPProviderHierarchyNode.HierarchyNodeID, sPProviderHierarchyNode);
			}
		}
	}

	public List<PickerEntity> EntityData
	{
		get
		{
			return m_PickerEntities;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_PickerEntities = value;
		}
	}

	[DataMember(Name = "Ct")]
	public int Count
	{
		get
		{
			return m_Count;
		}
		set
		{
			m_Count = value;
		}
	}

	[XmlIgnore]
	public bool HasChildren => m_Children.Values.Count > 1;

	protected internal SPProviderHierarchyElement()
	{
		m_Name = string.Empty;
		m_ProviderName = string.Empty;
		m_HierarchyNodeID = string.Empty;
		m_IsLeaf = true;
		m_Count = -1;
		m_PickerEntities = new List<PickerEntity>();
		m_Children = new Dictionary<string, SPProviderHierarchyNode>();
	}

	internal void CalculateCount()
	{
		if (Count == -1)
		{
			Count = 0;
			if (DataResults != null)
			{
				Count += DataResults.Count;
			}
			for (int i = 0; i < Children.Length; i++)
			{
				Children[i].CalculateCount();
				Count += Children[i].Count;
			}
		}
	}

	public void AddChild(SPProviderHierarchyNode child)
	{
		if (child == null)
		{
			throw new ArgumentNullException("child");
		}
		m_IsLeaf = false;
		m_Children.Add(child.HierarchyNodeID, child);
		child.Parent = this;
	}

	public SPProviderHierarchyNode GetChild(string identifier)
	{
		if (identifier == null)
		{
			throw new ArgumentNullException("identifier");
		}
		return m_Children[identifier];
	}

	public bool HasChild(string identifier)
	{
		if (identifier == null)
		{
			throw new ArgumentNullException("identifier");
		}
		return m_Children.ContainsKey(identifier);
	}

	public void AddEntity(PickerEntity entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		m_PickerEntities.Add(entity);
	}

	public void AddEntities(IEnumerable<PickerEntity> entities)
	{
		if (entities == null)
		{
			throw new ArgumentNullException("entities");
		}
		foreach (PickerEntity entity in entities)
		{
			m_PickerEntities.Add(entity);
		}
	}
}
