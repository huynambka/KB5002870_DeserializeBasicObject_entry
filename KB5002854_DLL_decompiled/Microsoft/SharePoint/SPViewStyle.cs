using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPViewStyle
{
	private SPViewStyleCollection m_ViewStyles;

	private XmlNode m_node;

	private string m_strName;

	private int m_iID;

	private string m_strScript;

	private SPBaseType m_spBaseType;

	private bool m_bHasBaseType;

	private SPListTemplateType m_spBaseTemplateType;

	private bool m_bHasTemplateType;

	internal SPViewStyleCollection ViewStyles => m_ViewStyles;

	public SPViewFieldCollection ViewFields => new SPViewFieldCollection(this, m_node);

	public string Title
	{
		get
		{
			if (m_strName == null)
			{
				m_strName = SPGlobal.GetNamedStringItem(m_node, "DisplayName");
			}
			return m_strName;
		}
	}

	public int ID
	{
		get
		{
			if (m_iID == 0)
			{
				m_iID = Convert.ToInt32(SPGlobal.GetNamedStringItem(m_node, "ID"));
			}
			return m_iID;
		}
	}

	public string Script
	{
		get
		{
			if (m_strScript == null)
			{
				XmlNodeList childNodes = m_node.ChildNodes;
				for (int i = 0; i < childNodes.Count; i++)
				{
					if (childNodes.Item(i).Name == "Script")
					{
						m_strScript = childNodes.Item(i).InnerXml;
					}
				}
			}
			return m_strScript;
		}
	}

	public SPBaseType BaseType => m_spBaseType;

	public bool HasBaseType => m_bHasBaseType;

	public SPListTemplateType BaseTemplate => m_spBaseTemplateType;

	public bool HasTemplateType => m_bHasTemplateType;

	internal SPViewStyle(SPViewStyleCollection viewstyles, int iIndex)
	{
		m_ViewStyles = viewstyles;
		m_node = m_ViewStyles.XmlDoc.DocumentElement.ChildNodes.Item(iIndex);
		string namedStringItem = SPGlobal.GetNamedStringItem(m_node, "BaseType");
		if (namedStringItem != null)
		{
			m_bHasBaseType = true;
			m_spBaseType = (SPBaseType)Convert.ToInt32(namedStringItem);
		}
		string namedStringItem2 = SPGlobal.GetNamedStringItem(m_node, "Type");
		if (namedStringItem2 != null)
		{
			m_bHasTemplateType = true;
			m_spBaseTemplateType = (SPListTemplateType)Convert.ToInt32(namedStringItem2);
		}
	}
}
