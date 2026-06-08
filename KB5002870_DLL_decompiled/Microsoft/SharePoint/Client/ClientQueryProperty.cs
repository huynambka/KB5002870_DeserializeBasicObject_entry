using System.Xml;

namespace Microsoft.SharePoint.Client;

public class ClientQueryProperty
{
	private ClientObjectQuery m_objectQuery;

	private bool? m_scalarProperty;

	private string m_name;

	public bool? ScalarProperty => m_scalarProperty;

	public string Name
	{
		get
		{
			return m_name;
		}
		internal set
		{
			m_name = value;
		}
	}

	public ClientObjectQuery ObjectQuery
	{
		get
		{
			return m_objectQuery;
		}
		internal set
		{
			m_objectQuery = value;
		}
	}

	internal ClientQueryProperty()
	{
	}

	public ClientQueryProperty(XmlElement xe)
	{
		ClientQuery query = null;
		ClientQuery childItemQuery = null;
		m_name = xe.Attributes["Name"].Value;
		XmlNode xmlNode = xe.SelectSingleNode("cq:Query", ClientMethodsProcessor.NamespaceManager);
		if (xmlNode != null && xmlNode.NodeType == XmlNodeType.Element)
		{
			query = new ClientQuery((XmlElement)xmlNode);
		}
		xmlNode = xe.SelectSingleNode("cq:ChildItemQuery", ClientMethodsProcessor.NamespaceManager);
		if (xmlNode != null && xmlNode.NodeType == XmlNodeType.Element)
		{
			childItemQuery = new ClientQuery((XmlElement)xmlNode);
		}
		XmlAttribute xmlAttribute = xe.Attributes["ScalarProperty"];
		if (xmlAttribute != null)
		{
			m_scalarProperty = Utility.IsBooleanValueTrue(xmlAttribute.Value);
		}
		bool selectAll = false;
		XmlAttribute xmlAttribute2 = xe.Attributes["SelectAll"];
		if (xmlAttribute2 != null)
		{
			selectAll = Utility.IsBooleanValueTrue(xmlAttribute2.Value);
		}
		m_objectQuery = new ClientObjectQuery(selectAll, query, childItemQuery);
	}
}
