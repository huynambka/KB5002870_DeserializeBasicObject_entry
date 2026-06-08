using System;
using System.Collections;
using System.Xml;

namespace Microsoft.SharePoint.Portal;

internal sealed class SmartXmlNodeCollection : IEnumerable
{
	private sealed class SmartXmlNodeEnumerator : IEnumerator
	{
		private SmartXmlNode m_Node;

		private IEnumerator m_InternalEnumerator;

		public object Current
		{
			get
			{
				if (m_InternalEnumerator == null)
				{
					return false;
				}
				XmlNode xmlNode = (XmlNode)m_InternalEnumerator.Current;
				if (xmlNode == null)
				{
					return null;
				}
				if (XmlNodeType.Attribute == xmlNode.NodeType)
				{
					return m_Node.GetAttributeNode(xmlNode.Name);
				}
				return m_Node[xmlNode.Name];
			}
		}

		public SmartXmlNodeEnumerator(SmartXmlNode node, bool attributes)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			m_Node = node;
			XmlNode xmlNode = node.XmlNode;
			if (xmlNode != null)
			{
				if (attributes)
				{
					m_InternalEnumerator = xmlNode.Attributes.GetEnumerator();
				}
				else
				{
					m_InternalEnumerator = xmlNode.GetEnumerator();
				}
			}
			else
			{
				m_InternalEnumerator = null;
			}
		}

		public bool MoveNext()
		{
			if (m_InternalEnumerator == null)
			{
				return false;
			}
			return m_InternalEnumerator.MoveNext();
		}

		public void Reset()
		{
			if (m_InternalEnumerator != null)
			{
				m_InternalEnumerator.Reset();
			}
		}
	}

	private SmartXmlNode m_Node;

	private bool m_Attributes;

	public SmartXmlNode this[string name]
	{
		get
		{
			if (m_Attributes)
			{
				return m_Node.GetAttributeNode(name);
			}
			return m_Node[name];
		}
	}

	internal SmartXmlNodeCollection(SmartXmlNode node)
		: this(node, attributes: false)
	{
	}

	internal SmartXmlNodeCollection(SmartXmlNode node, bool attributes)
	{
		if (node == null)
		{
			throw new ArgumentNullException("node");
		}
		m_Node = node;
		m_Attributes = attributes;
	}

	public IEnumerator GetEnumerator()
	{
		return new SmartXmlNodeEnumerator(m_Node, m_Attributes);
	}
}
