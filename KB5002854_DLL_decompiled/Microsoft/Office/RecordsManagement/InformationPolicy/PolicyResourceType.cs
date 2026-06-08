using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PolicyResourceType
{
	private XmlNode m_xmlNode;

	public bool IsRequired => string.Equals(m_xmlNode.Attributes["required"].Value, bool.TrueString, StringComparison.OrdinalIgnoreCase);

	public string Id => m_xmlNode.Attributes["id"].Value;

	public string Name
	{
		get
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_xmlNode.OwnerDocument.NameTable);
			xmlNamespaceManager.AddNamespace("p", "urn:schemas-microsoft-com:office:server:policy");
			return m_xmlNode.SelectSingleNode("descendant::p:Name", xmlNamespaceManager).InnerText;
		}
	}

	internal PolicyResourceType(XmlNode xmlNode)
	{
		m_xmlNode = xmlNode;
	}
}
