using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Web.CommandUI;

public class DataNode
{
	private XmlNode _node;

	private DataNode _parentNode;

	private List<DataNode> _children;

	public bool HasChildNodes
	{
		get
		{
			if (_children != null)
			{
				return _children.Count > 0;
			}
			return false;
		}
	}

	public DataNode ParentNode => _parentNode;

	public XmlNode Node => _node;

	public XmlAttributeCollection Attributes
	{
		get
		{
			if (Node != null)
			{
				return Node.Attributes;
			}
			return null;
		}
	}

	public string Name
	{
		get
		{
			if (Node != null)
			{
				return Node.Name;
			}
			return string.Empty;
		}
	}

	public RibbonNodeList ChildNodes => new RibbonNodeList(_children);

	public DataNode(XmlNode node)
	{
		_node = node;
		_children = new List<DataNode>();
	}

	public DataNode(XmlNode node, bool bClone)
		: this(node)
	{
		if (!bClone)
		{
			return;
		}
		foreach (XmlNode childNode in node.ChildNodes)
		{
			AppendChild(new DataNode(childNode), bClone: true);
		}
	}

	public void AppendChild(DataNode ribbonNode, bool bClone)
	{
		if (ribbonNode == null || ribbonNode.Node == null)
		{
			return;
		}
		_children.Add(ribbonNode);
		ribbonNode._parentNode = this;
		if (!bClone)
		{
			return;
		}
		foreach (XmlNode childNode in ribbonNode.Node.ChildNodes)
		{
			ribbonNode.AppendChild(new DataNode(childNode), bClone);
		}
	}

	private void GetAttribute(string nodePath, ref string attributeName, ref string attributeValue, ref string nodeName, ref bool bDescendant)
	{
		if (nodePath.StartsWith("descendant::", StringComparison.Ordinal))
		{
			bDescendant = true;
			nodePath = nodePath.Substring("descendant::".Length);
		}
		nodeName = nodePath;
		int num = nodePath.IndexOf('[');
		if (num > 0)
		{
			int num2 = nodePath.IndexOf(']', num);
			if (num2 > 0)
			{
				int num3 = nodePath.IndexOf('=', num);
				if (num3 > num && num3 < num2)
				{
					attributeName = nodePath.Substring(num + 2, num3 - num - 2);
					attributeValue = nodePath.Substring(num3 + 2, num2 - num3 - 3);
				}
			}
			nodeName = nodePath.Substring(0, num);
		}
		num = nodeName.IndexOf(':');
		if (num > 0)
		{
			nodeName = nodeName.Substring(num + 1);
		}
	}

	public DataNode SelectSingleNode(string xpath)
	{
		int num = xpath.IndexOf('/');
		string text = ((num > 0) ? xpath.Substring(0, num) : xpath);
		string attributeName = null;
		string attributeValue = null;
		string nodeName = text;
		bool bDescendant = false;
		bool flag = false;
		GetAttribute(text, ref attributeName, ref attributeValue, ref nodeName, ref bDescendant);
		if (_node != null && _node.LocalName == nodeName)
		{
			flag = true;
			if (!string.IsNullOrEmpty(attributeName) && (_node.Attributes[attributeName] == null || _node.Attributes[attributeName].Value != attributeValue))
			{
				flag = false;
			}
			if (flag)
			{
				if (num <= 0)
				{
					return this;
				}
				for (int i = 0; i < _children.Count; i++)
				{
					DataNode dataNode = _children[i].SelectSingleNode(xpath.Substring(num + 1));
					if (dataNode != null)
					{
						return dataNode;
					}
				}
			}
		}
		if (bDescendant)
		{
			for (int j = 0; j < _children.Count; j++)
			{
				DataNode dataNode2 = _children[j].SelectSingleNode(xpath);
				if (dataNode2 != null)
				{
					return dataNode2;
				}
			}
		}
		return null;
	}

	public RibbonNodeList SelectNodes(string xpath)
	{
		List<DataNode> list = new List<DataNode>();
		SelectNodes(xpath, this, list);
		return new RibbonNodeList(list);
	}

	private void SelectNodes(string xpath, DataNode curNode, List<DataNode> ribbonList)
	{
		string text = xpath;
		int num = xpath.IndexOf('/');
		if (num > 0)
		{
			text = xpath.Substring(0, num);
		}
		string attributeName = null;
		string attributeValue = null;
		string nodeName = text;
		bool bDescendant = false;
		GetAttribute(text, ref attributeName, ref attributeValue, ref nodeName, ref bDescendant);
		for (int i = 0; i < curNode._children.Count; i++)
		{
			XmlNode node = curNode._children[i].Node;
			if (node != null && node.LocalName == nodeName && (string.IsNullOrEmpty(attributeName) || (node.Attributes[attributeName] != null && !(node.Attributes[attributeName].Value != attributeValue))))
			{
				if (num > 0)
				{
					SelectNodes(xpath.Substring(num + 1), curNode._children[i], ribbonList);
				}
				else
				{
					ribbonList.Add(curNode._children[i]);
				}
			}
		}
	}

	public void RemoveChild(DataNode child)
	{
		foreach (DataNode childNode in ChildNodes)
		{
			if (child == childNode)
			{
				_children.Remove(child);
				break;
			}
		}
	}

	public void WriteTo(XmlWriter w)
	{
		if (!(Node is XmlElement xmlElement))
		{
			return;
		}
		w.WriteStartElement(xmlElement.Prefix, xmlElement.LocalName, xmlElement.NamespaceURI);
		if (xmlElement.HasAttributes)
		{
			XmlAttributeCollection attributes = Attributes;
			for (int i = 0; i < attributes.Count; i++)
			{
				XmlAttribute xmlAttribute = attributes[i];
				xmlAttribute.WriteTo(w);
			}
		}
		if (xmlElement.IsEmpty)
		{
			w.WriteEndElement();
			return;
		}
		for (int j = 0; j < _children.Count; j++)
		{
			DataNode dataNode = _children[j];
			dataNode.WriteTo(w);
		}
		w.WriteFullEndElement();
	}
}
