using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPDocTemplate
{
	private SPDocTemplateCollection m_DocTemplates;

	private XmlNode m_node;

	private string m_strName;

	private int m_iType;

	private bool m_bDefault;

	private string m_strDescription;

	internal SPDocTemplateCollection DocTemplates => m_DocTemplates;

	public string Description
	{
		get
		{
			if (m_strDescription == null)
			{
				m_strDescription = SPGlobal.GetNamedStringItem(m_node, "Description");
			}
			return m_strDescription;
		}
	}

	public string Name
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

	public int Type
	{
		get
		{
			if (m_iType == -1)
			{
				m_iType = Convert.ToInt32(SPGlobal.GetNamedStringItem(m_node, "Type"));
			}
			return m_iType;
		}
	}

	public bool DefaultTemplate
	{
		get
		{
			if (!m_bDefault)
			{
				m_bDefault = SPGlobal.GetNamedBoolItem(m_node, "Default");
			}
			return m_bDefault;
		}
	}

	public string SchemaXml => m_node.OuterXml;

	internal SPDocTemplate(SPDocTemplateCollection templates, int iIndex)
	{
		m_DocTemplates = templates;
		m_node = m_DocTemplates.XmlDoc.DocumentElement.ChildNodes.Item(iIndex);
		m_iType = -1;
	}
}
