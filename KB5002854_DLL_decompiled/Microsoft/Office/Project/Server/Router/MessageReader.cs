using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace Microsoft.Office.Project.Server.Router;

internal class MessageReader : XmlDictionaryReader
{
	private class CompareNamespacePrefix : IEqualityComparer<XAttribute>
	{
		public bool Equals(XAttribute x, XAttribute y)
		{
			if (x.IsNamespaceDeclaration && y.IsNamespaceDeclaration)
			{
				return x.Name.LocalName == y.Name.LocalName;
			}
			return false;
		}

		public int GetHashCode(XAttribute obj)
		{
			return obj.Name.LocalName.GetHashCode();
		}
	}

	private class ReaderNamespacePrefixes
	{
		public int Depth { get; private set; }

		public List<string> Prefixes { get; private set; }

		public ReaderNamespacePrefixes(int depth)
		{
			Depth = depth;
			Prefixes = new List<string>();
		}
	}

	private class ReaderAttribute
	{
		public string Prefix;

		public string LocalName;

		public string Value;

		public string NamespaceURI;

		public List<ReaderAttributeValue> Nodes;

		public int NodeIndex = -1;

		public string Name
		{
			get
			{
				if (!string.IsNullOrEmpty(Prefix))
				{
					return Prefix + ":" + LocalName;
				}
				return LocalName;
			}
		}

		public ReaderAttribute(string prefix, string localName, string value, string namespaceURI, List<ReaderAttributeValue> entities)
		{
			Prefix = prefix;
			LocalName = localName;
			Value = value;
			NamespaceURI = namespaceURI;
			Nodes = entities;
		}
	}

	private class ReaderAttributeValue
	{
		public string Value;

		public XmlNodeType NodeType;

		public string NamespaceURI;

		public ReaderAttributeValue(string value, XmlNodeType type, string namespaceURI)
		{
			Value = value;
			NodeType = type;
			NamespaceURI = namespaceURI;
		}
	}

	private XmlDictionaryReader _original;

	private string _atomicXmlns;

	private List<XAttribute> _outerNamespaces;

	private string _namespaceURI;

	private List<ReaderAttribute> _attributes = new List<ReaderAttribute>();

	private int _index = -1;

	private List<ReaderNamespacePrefixes> _namespaceDeclarations = new List<ReaderNamespacePrefixes>();

	private int AttributeIndex
	{
		get
		{
			return _index;
		}
		set
		{
			OnChangingAttributeIndex();
			_index = value;
		}
	}

	private bool InAttributes
	{
		get
		{
			if (AttributeIndex >= 0)
			{
				return AttributeIndex < _attributes.Count;
			}
			return false;
		}
	}

	private bool InAttributeValues
	{
		get
		{
			if (InAttributes)
			{
				ReaderAttribute readerAttribute = _attributes[AttributeIndex];
				if (readerAttribute.NodeIndex >= 0)
				{
					return readerAttribute.NodeIndex < readerAttribute.Nodes.Count;
				}
				return false;
			}
			return false;
		}
	}

	public override int AttributeCount => _attributes.Count;

	public override string BaseURI => _original.BaseURI;

	public override int Depth
	{
		get
		{
			int num = _original.Depth;
			if (InAttributes)
			{
				num++;
				if (InAttributeValues)
				{
					num++;
				}
			}
			return num;
		}
	}

	public override bool EOF => _original.EOF;

	public override bool IsEmptyElement
	{
		get
		{
			if (_original.IsEmptyElement)
			{
				return !InAttributes;
			}
			return false;
		}
	}

	public override string LocalName
	{
		get
		{
			if (InAttributes)
			{
				if (InAttributeValues)
				{
					return null;
				}
				return _attributes[AttributeIndex].LocalName;
			}
			return _original.LocalName;
		}
	}

	public override XmlNameTable NameTable => _original.NameTable;

	public override string NamespaceURI
	{
		get
		{
			if (InAttributes)
			{
				ReaderAttribute readerAttribute = _attributes[AttributeIndex];
				if (InAttributeValues)
				{
					return readerAttribute.Nodes[readerAttribute.NodeIndex].NamespaceURI;
				}
				return readerAttribute.NamespaceURI;
			}
			return _namespaceURI ?? _original.NamespaceURI;
		}
	}

	public override XmlNodeType NodeType
	{
		get
		{
			if (InAttributes)
			{
				ReaderAttribute readerAttribute = _attributes[AttributeIndex];
				if (InAttributeValues)
				{
					return readerAttribute.Nodes[readerAttribute.NodeIndex].NodeType;
				}
				return XmlNodeType.Attribute;
			}
			return _original.NodeType;
		}
	}

	public override string Prefix
	{
		get
		{
			if (InAttributes)
			{
				if (InAttributeValues)
				{
					return null;
				}
				return _attributes[AttributeIndex].Prefix;
			}
			return _original.Prefix;
		}
	}

	public override ReadState ReadState => _original.ReadState;

	public override string Value
	{
		get
		{
			if (InAttributes)
			{
				ReaderAttribute readerAttribute = _attributes[AttributeIndex];
				if (InAttributeValues)
				{
					return readerAttribute.Nodes[readerAttribute.NodeIndex].Value;
				}
				return readerAttribute.Value;
			}
			return _original.Value;
		}
	}

	public MessageReader(XmlDictionaryReader original, XDocument container)
	{
		if (original.Settings != null && original.Settings.DtdProcessing != DtdProcessing.Prohibit)
		{
			throw new XmlException("Dtd processing are not set to prohibit.");
		}
		_original = original;
		_atomicXmlns = _original.NameTable.Get("xmlns");
		CollectOuterNamespaces(container);
		ReadAttributes();
	}

	private void CollectOuterNamespaces(XDocument container)
	{
		XElement root = container.Root;
		if (root == null)
		{
			throw new InvalidOperationException("message is empty");
		}
		XElement xElement = root.Element(root.Name.Namespace + "Body");
		if (xElement == null)
		{
			throw new InvalidOperationException("message envelope does not contain a body element");
		}
		IEnumerable<XAttribute> first = from attr in xElement.Attributes()
			where attr.IsNamespaceDeclaration
			select attr;
		IEnumerable<XAttribute> second = from attr in root.Attributes()
			where attr.IsNamespaceDeclaration
			select attr;
		_outerNamespaces = first.Union(second, new CompareNamespacePrefix()).ToList();
		_outerNamespaces.ForEach(delegate(XAttribute attr)
		{
			_original.NameTable.Add(attr.Name.LocalName);
			_original.NameTable.Add(attr.Value);
		});
	}

	private string LookupOuterNamespace(string prefix)
	{
		string text = (from attr in _outerNamespaces
			where attr.Name.LocalName == prefix
			select attr.Value).FirstOrDefault();
		if (text != null)
		{
			text = _original.NameTable.Get(text);
		}
		return text;
	}

	private void OnChangingAttributeIndex()
	{
		_namespaceURI = null;
		if (InAttributeValues)
		{
			_attributes[_index].NodeIndex = -1;
		}
	}

	private void ResetAttributes()
	{
		_namespaceURI = null;
		_attributes.Clear();
		AttributeIndex = -1;
	}

	private void ReadAttributes()
	{
		ResetAttributes();
		if (_original.NodeType != XmlNodeType.Element)
		{
			return;
		}
		_namespaceURI = _original.NamespaceURI;
		_namespaceDeclarations.RemoveAll((ReaderNamespacePrefixes readerNamespacePrefixes2) => readerNamespacePrefixes2.Depth >= _original.Depth);
		ReaderNamespacePrefixes readerNamespacePrefixes = new ReaderNamespacePrefixes(_original.Depth);
		while (_original.MoveToNextAttribute())
		{
			if (_original.Prefix == _atomicXmlns)
			{
				readerNamespacePrefixes.Prefixes.Add(_original.LocalName);
			}
		}
		_namespaceDeclarations.Add(readerNamespacePrefixes);
		_original.MoveToElement();
		List<string> list = new List<string>();
		CheckUnknownPrefix(_original.Prefix, list);
		while (_original.MoveToNextAttribute())
		{
			string prefix = _original.Prefix;
			string localName = _original.LocalName;
			string value = _original.Value;
			string namespaceURI = _original.NamespaceURI;
			CheckUnknownPrefix(prefix, list);
			string namespacePrefix = GetNamespacePrefix(value);
			if (namespacePrefix != null)
			{
				CheckUnknownPrefix(namespacePrefix, list);
			}
			List<ReaderAttributeValue> list2 = new List<ReaderAttributeValue>(1);
			while (_original.ReadAttributeValue())
			{
				list2.Add(new ReaderAttributeValue(_original.Value, _original.NodeType, _original.NamespaceURI));
			}
			_attributes.Add(new ReaderAttribute(prefix, localName, value, namespaceURI, list2));
		}
		_original.MoveToElement();
		foreach (string item in list.Distinct())
		{
			string text = LookupOuterNamespace(item);
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = _original.NameTable.Get(item);
				string value2 = _original.NameTable.Get(text);
				List<ReaderAttributeValue> list3 = new List<ReaderAttributeValue>(1);
				list3.Add(new ReaderAttributeValue(value2, XmlNodeType.Text, _original.NamespaceURI));
				_attributes.Add(new ReaderAttribute(_atomicXmlns, text2, value2, XNamespace.Xmlns.NamespaceName, list3));
				readerNamespacePrefixes.Prefixes.Add(text2);
			}
		}
	}

	private static string GetNamespacePrefix(string name)
	{
		int num = name.IndexOf(':');
		if (num > 0)
		{
			return name.Substring(0, num);
		}
		return null;
	}

	private void CheckUnknownPrefix(string prefix, List<string> unknownList)
	{
		if (!string.IsNullOrEmpty(prefix) && !_namespaceDeclarations.Select((ReaderNamespacePrefixes declaration) => declaration.Prefixes).Any((List<string> prefixes) => prefixes.Contains(prefix)))
		{
			unknownList.Add(prefix);
		}
	}

	public override void Close()
	{
		_original.Close();
	}

	public override string GetAttribute(int i)
	{
		return _attributes[i].Value;
	}

	public override string GetAttribute(string name, string namespaceURI)
	{
		return GetAttributeValue(FindAttribute(name, namespaceURI));
	}

	private ReaderAttribute FindAttribute(string name, string namespaceURI)
	{
		return _attributes.FirstOrDefault((ReaderAttribute attr) => attr.LocalName == name && LookupNamespace(attr.Prefix) == namespaceURI);
	}

	private static string GetAttributeValue(ReaderAttribute attribute)
	{
		return attribute?.Value;
	}

	public override string GetAttribute(string name)
	{
		return GetAttributeValue(FindAttribute(name));
	}

	private ReaderAttribute FindAttribute(string name)
	{
		return _attributes.FirstOrDefault((ReaderAttribute attr) => attr.Name == name);
	}

	public override string LookupNamespace(string prefix)
	{
		return _original.LookupNamespace(prefix) ?? LookupOuterNamespace(prefix);
	}

	public override bool MoveToAttribute(string name, string ns)
	{
		ReaderAttribute readerAttribute = FindAttribute(name, ns);
		if (readerAttribute != null)
		{
			AttributeIndex = _attributes.IndexOf(readerAttribute);
			return true;
		}
		return false;
	}

	public override bool MoveToAttribute(string name)
	{
		ReaderAttribute readerAttribute = FindAttribute(name);
		if (readerAttribute != null)
		{
			AttributeIndex = _attributes.IndexOf(readerAttribute);
			return true;
		}
		return false;
	}

	public override bool MoveToElement()
	{
		if (InAttributes)
		{
			AttributeIndex = -1;
			return true;
		}
		return _original.MoveToElement();
	}

	public override bool MoveToFirstAttribute()
	{
		if (AttributeIndex != 0 && _attributes.Any())
		{
			AttributeIndex = 0;
			return true;
		}
		return false;
	}

	public override bool MoveToNextAttribute()
	{
		if (AttributeIndex + 1 < _attributes.Count)
		{
			AttributeIndex++;
			return true;
		}
		return false;
	}

	public override bool Read()
	{
		bool flag = _original.Read();
		if (flag)
		{
			ReadAttributes();
		}
		return flag;
	}

	public override bool ReadAttributeValue()
	{
		if (InAttributes)
		{
			ReaderAttribute readerAttribute = _attributes[AttributeIndex];
			if (readerAttribute.NodeIndex + 1 < readerAttribute.Nodes.Count)
			{
				readerAttribute.NodeIndex++;
				return true;
			}
		}
		return false;
	}

	public override void ResolveEntity()
	{
		_original.ResolveEntity();
	}
}
