using System.Xml;
using System.Xml.XPath;

namespace Microsoft.SharePoint.WebControls;

internal class HierarchyXPathNavigator : XPathNavigator
{
	internal XPathNavigator _navigator;

	private static string _separatorFieldNamePrefix = " Separator_";

	private static string _encodedSeparatorPrefix = "_x0020_Separator_";

	private static NameTable _nameTable;

	public override string BaseURI => _navigator.BaseURI;

	public override bool HasChildren
	{
		get
		{
			if (_navigator.NodeType == XPathNodeType.Attribute && NodeType == XPathNodeType.Element)
			{
				XPathNavigator xPathNavigator = _navigator.Clone();
				while (xPathNavigator.MoveToNextAttribute())
				{
					if (IsSeparatorField(xPathNavigator.Name))
					{
						return true;
					}
				}
				return false;
			}
			if (_navigator.NodeType == XPathNodeType.Element && NodeType == XPathNodeType.Element)
			{
				XPathNavigator xPathNavigator2 = _navigator.Clone();
				if (xPathNavigator2.MoveToFirstAttribute())
				{
					do
					{
						if (IsSeparatorField(xPathNavigator2.Name))
						{
							return true;
						}
					}
					while (xPathNavigator2.MoveToNextAttribute());
				}
			}
			return _navigator.HasChildren;
		}
	}

	public override bool HasAttributes
	{
		get
		{
			if (_navigator.NodeType == XPathNodeType.Attribute && NodeType == XPathNodeType.Element)
			{
				XPathNavigator xPathNavigator = _navigator.Clone();
				if (xPathNavigator.MoveToNextAttribute())
				{
					return true;
				}
				return false;
			}
			return _navigator.HasAttributes;
		}
	}

	public override bool IsEmptyElement
	{
		get
		{
			if (_navigator.NodeType == XPathNodeType.Attribute && NodeType == XPathNodeType.Element)
			{
				XPathNavigator xPathNavigator = _navigator.Clone();
				if (xPathNavigator.MoveToNextAttribute())
				{
					return true;
				}
				return false;
			}
			return _navigator.IsEmptyElement;
		}
	}

	public override string LocalName
	{
		get
		{
			if (_navigator.NodeType == XPathNodeType.Attribute && IsSeparatorField(_navigator.Name))
			{
				return _nameTable.Add(GetRealFieldName(_navigator.Name));
			}
			return _nameTable.Add(_navigator.LocalName);
		}
	}

	public override string Name
	{
		get
		{
			if (_navigator.NodeType == XPathNodeType.Attribute && IsSeparatorField(_navigator.Name))
			{
				return _nameTable.Add(GetRealFieldName(_navigator.Name));
			}
			return _nameTable.Add(_navigator.Name);
		}
	}

	public override string NamespaceURI => _navigator.NamespaceURI;

	public override XmlNameTable NameTable => _nameTable;

	public override XPathNodeType NodeType
	{
		get
		{
			if (_navigator.NodeType == XPathNodeType.Attribute && IsSeparatorField(_navigator.Name))
			{
				return XPathNodeType.Element;
			}
			return _navigator.NodeType;
		}
	}

	public override string Prefix => _navigator.Prefix;

	public override string Value
	{
		get
		{
			if (_navigator.NodeType == XPathNodeType.Attribute && IsSeparatorField(_navigator.Name))
			{
				return string.Empty;
			}
			return _navigator.Value;
		}
	}

	public override string XmlLang => _navigator.XmlLang;

	public HierarchyXPathNavigator(XPathNavigator navigator)
	{
		_navigator = navigator;
		_nameTable = new NameTable();
		_nameTable.Add("dsQueryResponse");
		_nameTable.Add(SingleDataSource.GenericResultRoot);
	}

	public HierarchyXPathNavigator(HierarchyXPathNavigator nav)
	{
		_navigator = nav._navigator.Clone();
	}

	public override XPathNavigator Clone()
	{
		return new HierarchyXPathNavigator(this);
	}

	protected bool IsSeparatorField(string fieldName)
	{
		if (fieldName.StartsWith(_separatorFieldNamePrefix) || fieldName.StartsWith(_encodedSeparatorPrefix))
		{
			return true;
		}
		return false;
	}

	protected string GetRealFieldName(string fieldName)
	{
		if (fieldName.StartsWith(_separatorFieldNamePrefix))
		{
			return fieldName.Substring(_separatorFieldNamePrefix.Length);
		}
		if (fieldName.StartsWith(_encodedSeparatorPrefix))
		{
			return fieldName.Substring(_encodedSeparatorPrefix.Length);
		}
		return fieldName;
	}

	public override string GetAttribute(string localName, string namespaceURI)
	{
		if (_navigator.NodeType == XPathNodeType.Attribute && IsSeparatorField(_navigator.Name))
		{
			XPathNavigator xPathNavigator = _navigator.Clone();
			string result = string.Empty;
			while (xPathNavigator.MoveToNextAttribute() && !IsSeparatorField(xPathNavigator.Name))
			{
				if (localName == xPathNavigator.Name)
				{
					result = xPathNavigator.Value;
					break;
				}
			}
			return result;
		}
		return _navigator.GetAttribute(localName, namespaceURI);
	}

	public override string GetNamespace(string name)
	{
		return _navigator.GetNamespace(name);
	}

	public override bool IsDescendant(XPathNavigator nav)
	{
		if (nav.GetType() == GetType())
		{
			if (!(nav is HierarchyXPathNavigator hierarchyXPathNavigator))
			{
				return false;
			}
			if (_navigator.IsDescendant(hierarchyXPathNavigator._navigator))
			{
				return true;
			}
			if (_navigator.NodeType == XPathNodeType.Attribute && hierarchyXPathNavigator.NodeType == XPathNodeType.Attribute)
			{
				XPathNavigator xPathNavigator = _navigator.Clone();
				if (IsSeparatorField(xPathNavigator.Name))
				{
					while (xPathNavigator.MoveToNextAttribute())
					{
						if (xPathNavigator.IsSamePosition(hierarchyXPathNavigator._navigator))
						{
							return true;
						}
					}
				}
			}
			if (_navigator.NodeType == XPathNodeType.Element && hierarchyXPathNavigator.NodeType == XPathNodeType.Attribute && _navigator.GetAttribute(hierarchyXPathNavigator.Name, string.Empty) != string.Empty)
			{
				XPathNavigator xPathNavigator2 = _navigator.Clone();
				while (xPathNavigator2.MoveToNextAttribute())
				{
					if (IsSeparatorField(xPathNavigator2.Name))
					{
						XPathNavigator xPathNavigator3 = hierarchyXPathNavigator.Clone();
						if (xPathNavigator3.MoveToParent() && xPathNavigator3.GetAttribute(xPathNavigator2.Name, string.Empty) == xPathNavigator2.Value)
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	public override bool IsSamePosition(XPathNavigator other)
	{
		if (other.GetType() == GetType())
		{
			if (!(other is HierarchyXPathNavigator hierarchyXPathNavigator))
			{
				return false;
			}
			return _navigator.IsSamePosition(hierarchyXPathNavigator._navigator);
		}
		return false;
	}

	public override bool MoveTo(XPathNavigator other)
	{
		if (other.GetType() == GetType())
		{
			_navigator.MoveTo(((HierarchyXPathNavigator)other)._navigator);
			return true;
		}
		return false;
	}

	public override bool MoveToAttribute(string localName, string namespaceURI)
	{
		if (_navigator.NodeType == XPathNodeType.Attribute && IsSeparatorField(_navigator.Name))
		{
			XPathNavigator xPathNavigator = _navigator.Clone();
			while (xPathNavigator.MoveToNextAttribute() && !IsSeparatorField(xPathNavigator.Name))
			{
				if (xPathNavigator.Name == localName)
				{
					_navigator.MoveTo(xPathNavigator);
					return true;
				}
			}
		}
		return _navigator.MoveToAttribute(localName, namespaceURI);
	}

	public override bool MoveToFirstAttribute()
	{
		if (_navigator.NodeType == XPathNodeType.Attribute && IsSeparatorField(_navigator.Name))
		{
			XPathNavigator xPathNavigator = _navigator.Clone();
			if (xPathNavigator.MoveToNextAttribute() && !IsSeparatorField(xPathNavigator.Name))
			{
				_navigator.MoveTo(xPathNavigator);
				return true;
			}
		}
		else if (_navigator.NodeType == XPathNodeType.Element)
		{
			XPathNavigator xPathNavigator2 = _navigator.Clone();
			if (xPathNavigator2.MoveToFirstAttribute())
			{
				if (!IsSeparatorField(xPathNavigator2.Name))
				{
					_navigator.MoveTo(xPathNavigator2);
					return true;
				}
				return false;
			}
		}
		return false;
	}

	public override bool MoveToNextAttribute()
	{
		if (NodeType != XPathNodeType.Attribute)
		{
			return false;
		}
		XPathNavigator xPathNavigator = _navigator.Clone();
		if (xPathNavigator.MoveToNextAttribute() && IsSeparatorField(xPathNavigator.Name))
		{
			return false;
		}
		return _navigator.MoveToNextAttribute();
	}

	public override bool MoveToFirstChild()
	{
		if (_navigator.NodeType == XPathNodeType.Attribute && NodeType == XPathNodeType.Element)
		{
			XPathNavigator xPathNavigator = _navigator.Clone();
			while (xPathNavigator.MoveToNextAttribute())
			{
				if (IsSeparatorField(xPathNavigator.Name))
				{
					_navigator.MoveTo(xPathNavigator);
					return true;
				}
			}
		}
		else if (_navigator.NodeType == XPathNodeType.Element && NodeType == XPathNodeType.Element)
		{
			XPathNavigator xPathNavigator2 = _navigator.Clone();
			xPathNavigator2.MoveToFirstAttribute();
			do
			{
				if (IsSeparatorField(xPathNavigator2.Name))
				{
					_navigator.MoveTo(xPathNavigator2);
					return true;
				}
			}
			while (xPathNavigator2.MoveToNextAttribute());
		}
		return _navigator.MoveToFirstChild();
	}

	public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
	{
		return _navigator.MoveToFirstNamespace(namespaceScope);
	}

	public override bool MoveToId(string id)
	{
		return _navigator.MoveToId(id);
	}

	public override bool MoveToNamespace(string name)
	{
		return _navigator.MoveToNamespace(name);
	}

	public override bool MoveToNext()
	{
		if (_navigator.NodeType == XPathNodeType.Attribute && IsSeparatorField(_navigator.Name))
		{
			string name = _navigator.Name;
			string value = _navigator.Value;
			string text = null;
			string text2 = null;
			XPathNavigator xPathNavigator = _navigator.Clone();
			while (xPathNavigator.MoveToNextAttribute())
			{
				if (IsSeparatorField(xPathNavigator.Name))
				{
					text = xPathNavigator.Name;
					text2 = xPathNavigator.Value;
					break;
				}
			}
			while (xPathNavigator.MoveToParent() && xPathNavigator.MoveToNext() && xPathNavigator.MoveToFirstAttribute())
			{
				while (xPathNavigator.Name != name)
				{
					xPathNavigator.MoveToNextAttribute();
				}
				if (!(xPathNavigator.Name == name))
				{
					continue;
				}
				if (xPathNavigator.Value != value)
				{
					return false;
				}
				if (text != null)
				{
					XPathNavigator xPathNavigator2 = xPathNavigator.Clone();
					while (xPathNavigator2.MoveToNextAttribute())
					{
						if (xPathNavigator2.Name == text)
						{
							if (text2 == xPathNavigator2.Value)
							{
								break;
							}
							_navigator.MoveTo(xPathNavigator);
							return true;
						}
					}
					continue;
				}
				_navigator.MoveTo(xPathNavigator);
				return true;
			}
			return false;
		}
		if (_navigator.NodeType == XPathNodeType.Element)
		{
			string text3 = null;
			string text4 = null;
			XPathNavigator xPathNavigator3 = _navigator.Clone();
			if (xPathNavigator3.MoveToFirstAttribute())
			{
				do
				{
					if (IsSeparatorField(xPathNavigator3.Name))
					{
						text3 = _separatorFieldNamePrefix + GetRealFieldName(xPathNavigator3.Name);
						text4 = xPathNavigator3.Value;
						break;
					}
				}
				while (xPathNavigator3.MoveToNextAttribute());
			}
			if (text3 != null)
			{
				xPathNavigator3.MoveTo(_navigator);
				while (xPathNavigator3.MoveToNext())
				{
					_navigator.MoveTo(xPathNavigator3);
					if (!_navigator.HasAttributes || _navigator.GetAttribute(text3, string.Empty) != text4)
					{
						_navigator.MoveTo(xPathNavigator3);
						return true;
					}
				}
				return false;
			}
		}
		return _navigator.MoveToNext();
	}

	public override bool MoveToNextNamespace(XPathNamespaceScope namespaceScope)
	{
		return _navigator.MoveToNextNamespace(namespaceScope);
	}

	public override bool MoveToParent()
	{
		if (_navigator.NodeType == XPathNodeType.Attribute)
		{
			XPathNavigator xPathNavigator = _navigator.Clone();
			XPathNavigator xPathNavigator2 = null;
			if (xPathNavigator.MoveToParent() && xPathNavigator.MoveToFirstAttribute())
			{
				do
				{
					if (IsSeparatorField(xPathNavigator.Name) && !xPathNavigator.IsSamePosition(_navigator))
					{
						xPathNavigator2 = xPathNavigator.Clone();
					}
				}
				while (!xPathNavigator.IsSamePosition(_navigator) && xPathNavigator.MoveToNextAttribute());
				if (xPathNavigator2 != null)
				{
					_navigator.MoveTo(xPathNavigator2);
					return true;
				}
			}
		}
		return _navigator.MoveToParent();
	}

	public override bool MoveToPrevious()
	{
		if (_navigator.NodeType == XPathNodeType.Attribute && IsSeparatorField(_navigator.Name))
		{
			string name = _navigator.Name;
			string value = _navigator.Value;
			XPathNavigator xPathNavigator = _navigator.Clone();
			if (xPathNavigator.MoveToParent() && xPathNavigator.MoveToPrevious() && xPathNavigator.MoveToFirstAttribute())
			{
				while (xPathNavigator.Name != name)
				{
					xPathNavigator.MoveToNextAttribute();
				}
				if (xPathNavigator.Name == name && value == xPathNavigator.Value)
				{
					_navigator.MoveTo(xPathNavigator);
					return true;
				}
			}
		}
		return _navigator.MoveToPrevious();
	}

	public override bool MoveToFirst()
	{
		if (_navigator.NodeType == XPathNodeType.Attribute && IsSeparatorField(_navigator.Name))
		{
			string name = _navigator.Name;
			string value = _navigator.Value;
			XPathNavigator xPathNavigator = _navigator.Clone();
			XPathNavigator other = xPathNavigator.Clone();
			while (xPathNavigator.MoveToParent() && xPathNavigator.MoveToPrevious() && xPathNavigator.MoveToFirstAttribute())
			{
				while (xPathNavigator.Name != name)
				{
					xPathNavigator.MoveToNextAttribute();
				}
				if (xPathNavigator.Name == name)
				{
					if (!(value == xPathNavigator.Value))
					{
						_navigator.MoveTo(other);
						return true;
					}
					other = xPathNavigator.Clone();
				}
			}
			return false;
		}
		return _navigator.MoveToFirst();
	}

	public override void MoveToRoot()
	{
		_navigator.MoveToRoot();
	}
}
