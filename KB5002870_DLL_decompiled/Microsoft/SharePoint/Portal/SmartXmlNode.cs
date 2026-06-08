using System;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.Portal;

internal sealed class SmartXmlNode
{
	private SmartXmlNode m_Parent;

	private XmlNode m_Node;

	private string m_Name;

	private XmlNodeType m_Type;

	private SmartXmlNode Parent => m_Parent;

	public SmartXmlNode this[string name] => new SmartXmlNode(name, this, XmlNodeType.Element);

	public SmartXmlNodeCollection ChildNodes => new SmartXmlNodeCollection(this);

	public SmartXmlNodeCollection Attributes => new SmartXmlNodeCollection(this, attributes: true);

	public string Name => m_Name;

	public string Value
	{
		get
		{
			if (m_Node == null)
			{
				return null;
			}
			if (XmlNodeType.Element == m_Type)
			{
				return m_Node.InnerText;
			}
			return m_Node.Value;
		}
		set
		{
			if (value != null)
			{
				Ensure();
				if (XmlNodeType.Element == m_Type)
				{
					m_Node.InnerText = value;
				}
				else
				{
					m_Node.Value = value;
				}
			}
			else
			{
				Remove();
			}
		}
	}

	internal XmlNode XmlNode => m_Node;

	private XmlNodeType NodeType => m_Type;

	public string OuterXml
	{
		get
		{
			if (m_Node == null)
			{
				return null;
			}
			return m_Node.OuterXml;
		}
	}

	public SmartXmlNode()
		: this((XmlNode)new XmlDocument())
	{
	}

	public SmartXmlNode(XmlDocument document)
		: this((XmlNode)document)
	{
	}

	public SmartXmlNode(string xml)
	{
		XmlDocument xmlDocument = new XmlDocument();
		if (xml != null)
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xml));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		m_Parent = null;
		m_Node = xmlDocument;
		m_Name = xmlDocument.Name;
		m_Type = xmlDocument.NodeType;
	}

	private SmartXmlNode(XmlNode node)
	{
		if (node == null)
		{
			throw new ArgumentNullException();
		}
		m_Parent = null;
		m_Node = node;
		m_Name = node.Name;
		m_Type = node.NodeType;
	}

	private SmartXmlNode(string name, SmartXmlNode parent, XmlNodeType type)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		m_Parent = parent;
		m_Node = null;
		m_Name = name;
		m_Type = type;
		if (parent == null)
		{
			return;
		}
		XmlNode xmlNode = parent.XmlNode;
		if (xmlNode != null)
		{
			if (XmlNodeType.Attribute == type)
			{
				m_Node = xmlNode.Attributes[name];
			}
			else
			{
				m_Node = xmlNode[name];
			}
		}
	}

	public SmartXmlNode GetAttributeNode(string name)
	{
		return new SmartXmlNode(name, this, XmlNodeType.Attribute);
	}

	public void Remove()
	{
		if (m_Node != null)
		{
			m_Parent.RemoveChild(this);
			m_Node = null;
		}
	}

	private void Ensure()
	{
		if (m_Node == null)
		{
			m_Node = m_Parent.EnsureChild(this);
		}
	}

	private void Release()
	{
		if (m_Node != null && !m_Node.HasChildNodes && m_Node.Attributes != null && m_Node.Attributes.Count == 0)
		{
			m_Parent.RemoveChild(this);
			m_Node = null;
		}
	}

	private XmlNode EnsureChild(SmartXmlNode simpleNode)
	{
		Ensure();
		XmlNode xmlNode = ((XmlNodeType.Attribute != simpleNode.NodeType) ? ((XmlNode)m_Node[simpleNode.Name]) : ((XmlNode)m_Node.Attributes[simpleNode.Name]));
		if (xmlNode == null)
		{
			xmlNode = ((XmlNodeType.Document == m_Type) ? ((XmlDocument)m_Node).CreateNode(simpleNode.NodeType, simpleNode.Name, null) : m_Node.OwnerDocument.CreateNode(simpleNode.NodeType, simpleNode.Name, null));
			if (XmlNodeType.Attribute == xmlNode.NodeType)
			{
				m_Node.Attributes.Append((XmlAttribute)xmlNode);
			}
			else
			{
				m_Node.AppendChild(xmlNode);
			}
		}
		return xmlNode;
	}

	private void RemoveChild(SmartXmlNode simpleNode)
	{
		if (m_Node != null)
		{
			if (XmlNodeType.Attribute == simpleNode.NodeType)
			{
				m_Node.Attributes.Remove((XmlAttribute)simpleNode.XmlNode);
			}
			else
			{
				m_Node.RemoveChild(simpleNode.XmlNode);
			}
			Release();
		}
	}

	public void SetValue(object value)
	{
		Value = Convert.ToString(value, CultureInfo.InvariantCulture);
	}

	public object GetValue(Type type)
	{
		return GetValue(type, null, throwOnConversionFailure: true);
	}

	public object GetValue(Type type, object defaultValue)
	{
		return GetValue(type, defaultValue, throwOnConversionFailure: false);
	}

	public object GetValue(Type type, object defaultValue, bool throwOnConversionFailure)
	{
		object result = defaultValue;
		string value = Value;
		if (value != null)
		{
			try
			{
				result = Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
			}
			catch (Exception)
			{
				if (throwOnConversionFailure)
				{
					throw;
				}
			}
		}
		return result;
	}

	public override string ToString()
	{
		return Value;
	}

	public string ToString(string defaultValue)
	{
		string text = Value;
		if (text == null)
		{
			text = defaultValue;
		}
		return text;
	}
}
