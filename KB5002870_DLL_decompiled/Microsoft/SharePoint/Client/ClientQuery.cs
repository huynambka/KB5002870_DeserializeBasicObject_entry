using System.Collections.Generic;
using System.Xml;

namespace Microsoft.SharePoint.Client;

public class ClientQuery
{
	private bool m_selectAllProperties;

	private Dictionary<string, ClientQueryProperty> m_propertiesDictionary;

	private List<ClientQueryProperty> m_properties;

	private ClientQueryableExpression m_queryableExpression;

	public bool SelectAllProperties
	{
		get
		{
			return m_selectAllProperties;
		}
		internal set
		{
			m_selectAllProperties = value;
		}
	}

	private Dictionary<string, ClientQueryProperty> PropertiesDictionary
	{
		get
		{
			if (m_propertiesDictionary == null)
			{
				m_propertiesDictionary = new Dictionary<string, ClientQueryProperty>();
			}
			return m_propertiesDictionary;
		}
	}

	public List<ClientQueryProperty> Properties
	{
		get
		{
			if (m_properties == null)
			{
				m_properties = new List<ClientQueryProperty>();
			}
			return m_properties;
		}
	}

	internal ClientQueryableExpression QueryableExpression
	{
		get
		{
			return m_queryableExpression;
		}
		set
		{
			m_queryableExpression = value;
		}
	}

	internal ClientQuery(bool selectAllProperties)
	{
		m_selectAllProperties = selectAllProperties;
	}

	public ClientQuery(XmlElement xeQuery)
	{
		XmlAttribute xmlAttribute = xeQuery.Attributes["SelectAllProperties"];
		if (xmlAttribute != null)
		{
			m_selectAllProperties = Utility.IsBooleanValueTrue(xmlAttribute.Value);
		}
		XmlNode xmlNode = xeQuery.SelectSingleNode("cq:Properties", ClientMethodsProcessor.NamespaceManager);
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			if (childNode.NodeType == XmlNodeType.Element && childNode.Name == "Property")
			{
				ClientQueryProperty clientQueryProperty = new ClientQueryProperty((XmlElement)childNode);
				if (string.IsNullOrEmpty(clientQueryProperty.Name))
				{
					throw new InvalidClientQueryException();
				}
				if (!PropertiesDictionary.ContainsKey(clientQueryProperty.Name))
				{
					Properties.Add(clientQueryProperty);
					PropertiesDictionary[clientQueryProperty.Name] = clientQueryProperty;
				}
			}
		}
		XmlElement xmlElement = (XmlElement)xeQuery.SelectSingleNode("cq:QueryableExpression", ClientMethodsProcessor.NamespaceManager);
		if (xmlElement != null)
		{
			XmlElement childElement = Utility.GetChildElement(xmlElement, 0);
			if (childElement == null)
			{
				throw new InvalidClientQueryException();
			}
			m_queryableExpression = new XmlClientQueryableExpression(childElement);
		}
	}

	internal bool ContainsProperty(string propName)
	{
		return PropertiesDictionary.ContainsKey(propName);
	}
}
