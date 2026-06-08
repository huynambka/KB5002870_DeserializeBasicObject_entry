using System;
using System.Collections;
using System.Xml;
using System.Xml.XPath;

namespace Microsoft.SharePoint.WebControls;

internal class AggregateXPathNavigator : XPathNavigator
{
	internal bool _flagAttr;

	internal bool _atAggNamespace;

	internal int _nodeLevel;

	internal int _nodeIndex;

	internal ArrayList _navigatorList;

	internal XPathNavigator _curNavigator;

	internal string _attrName = string.Empty;

	internal bool _hasSeparateRoot;

	internal bool _atSeparateRoot;

	internal string[] _schemaCollection;

	private static NameTable _nameTable;

	private static string aggNamespaceURI = "http://schemas.microsoft.com/sharepoint/aggregatesource";

	private static string aggPrefix = "agg";

	public override string BaseURI => string.Empty;

	public override bool HasChildren
	{
		get
		{
			if (_curNavigator != null)
			{
				return _curNavigator.HasChildren;
			}
			return true;
		}
	}

	public override bool HasAttributes
	{
		get
		{
			if (_curNavigator != null)
			{
				if (_curNavigator.HasAttributes)
				{
					return true;
				}
				if (PositionHasAggSourceAttribute(_curNavigator))
				{
					return true;
				}
				return false;
			}
			return false;
		}
	}

	public override bool IsEmptyElement
	{
		get
		{
			if (_curNavigator != null)
			{
				return _curNavigator.HasAttributes;
			}
			return false;
		}
	}

	public override string LocalName
	{
		get
		{
			string result = _nameTable.Add(Name);
			if (_atAggNamespace)
			{
				result = _nameTable.Add(aggPrefix);
			}
			else if (_curNavigator != null && !_flagAttr)
			{
				result = _nameTable.Add(_curNavigator.LocalName);
			}
			return result;
		}
	}

	public override string Name
	{
		get
		{
			if (_curNavigator != null)
			{
				if (_flagAttr)
				{
					return _nameTable.Add(_attrName);
				}
				return _nameTable.Add(_curNavigator.Name);
			}
			if (_nodeLevel == 0)
			{
				return "";
			}
			if (_nodeLevel == 1)
			{
				if (_atSeparateRoot && _nodeIndex < _schemaCollection.Length)
				{
					return _nameTable.Add(GetSeparateRootName(_schemaCollection[_nodeIndex]));
				}
				return _nameTable.Add("dsQueryResponse");
			}
			return "";
		}
	}

	public override string NamespaceURI
	{
		get
		{
			if (_flagAttr)
			{
				return aggNamespaceURI;
			}
			if (_atAggNamespace)
			{
				return aggNamespaceURI;
			}
			if (_curNavigator != null)
			{
				return _curNavigator.NamespaceURI;
			}
			return string.Empty;
		}
	}

	public override XmlNameTable NameTable => _nameTable;

	public override XPathNodeType NodeType
	{
		get
		{
			if (_flagAttr)
			{
				return XPathNodeType.Attribute;
			}
			if (_atAggNamespace)
			{
				return XPathNodeType.Namespace;
			}
			if (_atSeparateRoot)
			{
				return XPathNodeType.Element;
			}
			if (_curNavigator != null)
			{
				return _curNavigator.NodeType;
			}
			if (isRoot())
			{
				return XPathNodeType.Root;
			}
			return XPathNodeType.Element;
		}
	}

	public override string Prefix
	{
		get
		{
			if (_flagAttr)
			{
				return aggPrefix;
			}
			if (_curNavigator != null)
			{
				return _curNavigator.Prefix;
			}
			return string.Empty;
		}
	}

	public override string Value
	{
		get
		{
			if (_curNavigator != null)
			{
				if (_flagAttr && _nodeIndex < _schemaCollection.Length)
				{
					return _schemaCollection[_nodeIndex];
				}
				if (_atAggNamespace)
				{
					return aggNamespaceURI;
				}
				if (_atSeparateRoot)
				{
					return string.Empty;
				}
				return _curNavigator.Value;
			}
			if (_atAggNamespace)
			{
				return aggNamespaceURI;
			}
			return string.Empty;
		}
	}

	public override string XmlLang => string.Empty;

	public AggregateXPathNavigator()
	{
		_navigatorList = new ArrayList();
		_nameTable = new NameTable();
	}

	public void AddNavigator(XPathNavigator navigator)
	{
		if (navigator != null)
		{
			_navigatorList.Add(navigator);
		}
	}

	public AggregateXPathNavigator(AggregateXPathNavigator nav)
	{
		_flagAttr = nav._flagAttr;
		_atAggNamespace = nav._atAggNamespace;
		_hasSeparateRoot = nav._hasSeparateRoot;
		_atSeparateRoot = nav._atSeparateRoot;
		_nodeLevel = nav._nodeLevel;
		_nodeIndex = nav._nodeIndex;
		_attrName = nav._attrName;
		_curNavigator = ((nav._curNavigator == null) ? null : nav._curNavigator.Clone());
		_schemaCollection = nav._schemaCollection;
		_navigatorList = nav._navigatorList;
	}

	public override XPathNavigator Clone()
	{
		return new AggregateXPathNavigator(this);
	}

	private string GetSeparateRootName(string sourceName)
	{
		int num = sourceName.LastIndexOf('.');
		if (num > 0)
		{
			return sourceName.Substring(0, num);
		}
		return sourceName;
	}

	public AggregateXPathNavigator(string attrName, string[] schemaCollection, bool hasSeparateRoot)
	{
		_attrName = attrName;
		_hasSeparateRoot = hasSeparateRoot;
		_schemaCollection = schemaCollection;
		_navigatorList = new ArrayList();
		_nameTable = new NameTable();
	}

	private bool PositionHasAggSourceAttribute(XPathNavigator navigator)
	{
		if (navigator == null)
		{
			return false;
		}
		XPathNavigator xPathNavigator = navigator.Clone();
		if (_atSeparateRoot)
		{
			return true;
		}
		if (!_hasSeparateRoot && xPathNavigator.NodeType == XPathNodeType.Element && xPathNavigator.LocalName != "dsQueryResponse" && xPathNavigator.MoveToParent())
		{
			if (xPathNavigator.LocalName == "dsQueryResponse")
			{
				if (xPathNavigator.MoveToParent() && xPathNavigator.NodeType == XPathNodeType.Root)
				{
					return true;
				}
			}
			else if (xPathNavigator.NodeType == XPathNodeType.Root)
			{
				return true;
			}
		}
		return false;
	}

	private bool PositionToRealContent(XPathNavigator navigator)
	{
		if (navigator != null && navigator.NodeType == XPathNodeType.Root && navigator.MoveToFirstChild())
		{
			if (navigator.LocalName == "dsQueryResponse")
			{
				navigator.MoveToFirstChild();
			}
			return true;
		}
		return false;
	}

	public bool isRoot()
	{
		if (_curNavigator != null)
		{
			return false;
		}
		if (_nodeLevel == 0)
		{
			return true;
		}
		return false;
	}

	public override string GetAttribute(string localName, string namespaceURI)
	{
		if (_curNavigator != null)
		{
			if (_flagAttr && localName == _attrName)
			{
				return _schemaCollection[_nodeIndex];
			}
			if (_atSeparateRoot)
			{
				return "";
			}
			return _curNavigator.GetAttribute(localName, namespaceURI);
		}
		return string.Empty;
	}

	public override string GetNamespace(string name)
	{
		if (_flagAttr && name == aggPrefix)
		{
			return aggNamespaceURI;
		}
		if (_curNavigator != null)
		{
			return _curNavigator.GetNamespace(name);
		}
		return string.Empty;
	}

	public override bool IsDescendant(XPathNavigator nav)
	{
		if (nav.GetType() == GetType())
		{
			if (!(nav is AggregateXPathNavigator aggregateXPathNavigator))
			{
				return false;
			}
			if (_curNavigator != null)
			{
				if (aggregateXPathNavigator._curNavigator != null)
				{
					if (_flagAttr && !aggregateXPathNavigator._flagAttr && aggregateXPathNavigator.NodeType == XPathNodeType.Element)
					{
						return false;
					}
					return _curNavigator.IsDescendant(aggregateXPathNavigator._curNavigator);
				}
				return false;
			}
			if (_nodeLevel < aggregateXPathNavigator._nodeLevel)
			{
				return true;
			}
			if (_atSeparateRoot)
			{
				XPathNavigator xPathNavigator = _curNavigator.Clone();
				xPathNavigator.MoveToParent();
				if (xPathNavigator.NodeType == XPathNodeType.Root)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override bool IsSamePosition(XPathNavigator other)
	{
		if (other.GetType() == GetType())
		{
			if (!(other is AggregateXPathNavigator aggregateXPathNavigator))
			{
				return false;
			}
			if (_curNavigator != null)
			{
				if (_flagAttr != aggregateXPathNavigator._flagAttr)
				{
					return false;
				}
				if (_atAggNamespace != aggregateXPathNavigator._atAggNamespace)
				{
					return false;
				}
				if (_flagAttr)
				{
					if (NodeType == XPathNodeType.Attribute)
					{
						MoveToParent();
					}
					if (aggregateXPathNavigator.NodeType == XPathNodeType.Attribute)
					{
						aggregateXPathNavigator.MoveToParent();
					}
				}
				return _curNavigator.IsSamePosition(aggregateXPathNavigator._curNavigator);
			}
			if (_atSeparateRoot != aggregateXPathNavigator._atSeparateRoot)
			{
				return false;
			}
			if (aggregateXPathNavigator._curNavigator == null && aggregateXPathNavigator._nodeLevel == _nodeLevel && aggregateXPathNavigator._nodeIndex == _nodeIndex)
			{
				if (_atSeparateRoot == aggregateXPathNavigator._atSeparateRoot && _atSeparateRoot && _flagAttr == aggregateXPathNavigator._flagAttr)
				{
					return true;
				}
				if (_atSeparateRoot == aggregateXPathNavigator._atSeparateRoot && !_atSeparateRoot)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override bool MoveTo(XPathNavigator other)
	{
		if (other.GetType() == GetType())
		{
			_flagAttr = ((AggregateXPathNavigator)other)._flagAttr;
			_atAggNamespace = ((AggregateXPathNavigator)other)._atAggNamespace;
			_hasSeparateRoot = ((AggregateXPathNavigator)other)._hasSeparateRoot;
			_atSeparateRoot = ((AggregateXPathNavigator)other)._atSeparateRoot;
			_nodeLevel = ((AggregateXPathNavigator)other)._nodeLevel;
			_nodeIndex = ((AggregateXPathNavigator)other)._nodeIndex;
			_attrName = ((AggregateXPathNavigator)other)._attrName;
			_schemaCollection = ((AggregateXPathNavigator)other)._schemaCollection;
			_curNavigator = ((((AggregateXPathNavigator)other)._curNavigator == null) ? null : ((AggregateXPathNavigator)other)._curNavigator.Clone());
			_navigatorList = ((AggregateXPathNavigator)other)._navigatorList;
			return true;
		}
		return false;
	}

	public override bool MoveToAttribute(string localName, string namespaceURI)
	{
		if (_curNavigator != null)
		{
			if (PositionHasAggSourceAttribute(_curNavigator) && localName == _attrName)
			{
				_curNavigator.MoveToFirstAttribute();
				_flagAttr = true;
				_atAggNamespace = false;
				return true;
			}
			return _curNavigator.MoveToAttribute(localName, namespaceURI);
		}
		return false;
	}

	public override bool MoveToFirstAttribute()
	{
		if (_curNavigator != null)
		{
			if (PositionHasAggSourceAttribute(_curNavigator))
			{
				_flagAttr = true;
				_atAggNamespace = false;
				_curNavigator.MoveToFirstAttribute();
				return true;
			}
			return _curNavigator.MoveToFirstAttribute();
		}
		return false;
	}

	public override bool MoveToNextAttribute()
	{
		if (_curNavigator != null)
		{
			if (_flagAttr)
			{
				if (_curNavigator.NodeType == XPathNodeType.Element)
				{
					return false;
				}
				if (_curNavigator.Name == _attrName)
				{
					if (_curNavigator.MoveToNextAttribute())
					{
						_flagAttr = false;
						_atAggNamespace = false;
						return true;
					}
					return false;
				}
				_flagAttr = false;
				_atAggNamespace = false;
				return true;
			}
			return _curNavigator.MoveToNextAttribute();
		}
		return false;
	}

	public override bool MoveToFirstChild()
	{
		if (_atAggNamespace)
		{
			return false;
		}
		if (_curNavigator != null)
		{
			if (_flagAttr)
			{
				return false;
			}
			if (_atAggNamespace)
			{
				return false;
			}
			return _curNavigator.MoveToFirstChild();
		}
		if (_nodeLevel < 1)
		{
			try
			{
				_nodeIndex = 0;
				_nodeLevel++;
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}
		if (_nodeLevel == 1)
		{
			try
			{
				if (_hasSeparateRoot && !_atSeparateRoot && _nodeIndex >= 0 && _nodeIndex < _schemaCollection.Length)
				{
					_atSeparateRoot = true;
					return true;
				}
				_curNavigator = ((XPathNavigator)_navigatorList[_nodeIndex]).Clone();
				if (PositionToRealContent(_curNavigator))
				{
					if (_atSeparateRoot)
					{
						_atSeparateRoot = false;
					}
					return true;
				}
				_curNavigator = null;
				return false;
			}
			catch (Exception)
			{
				return false;
			}
		}
		return false;
	}

	public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
	{
		if (_curNavigator != null)
		{
			if (PositionHasAggSourceAttribute(_curNavigator) && !_atAggNamespace)
			{
				_atAggNamespace = true;
				return true;
			}
			return _curNavigator.MoveToFirstNamespace(namespaceScope);
		}
		return false;
	}

	public override bool MoveToId(string id)
	{
		if (_curNavigator != null)
		{
			return _curNavigator.MoveToId(id);
		}
		return false;
	}

	public override bool MoveToNamespace(string name)
	{
		if (_curNavigator != null)
		{
			if (PositionHasAggSourceAttribute(_curNavigator) && name == aggPrefix)
			{
				_atAggNamespace = true;
				return true;
			}
			return _curNavigator.MoveToNamespace(name);
		}
		return false;
	}

	public override bool MoveToNext()
	{
		if (_curNavigator != null)
		{
			if (_flagAttr)
			{
				return false;
			}
			if (_atAggNamespace)
			{
				return false;
			}
			if (_curNavigator.MoveToNext())
			{
				return true;
			}
			if (PositionHasAggSourceAttribute(_curNavigator) && _nodeIndex < _navigatorList.Count - 1 && !_hasSeparateRoot)
			{
				_nodeIndex++;
				XPathNavigator xPathNavigator = ((XPathNavigator)_navigatorList[_nodeIndex]).Clone();
				if (PositionToRealContent(xPathNavigator))
				{
					_curNavigator = xPathNavigator;
					return true;
				}
				_nodeIndex--;
				return false;
			}
		}
		else if (_atSeparateRoot && _nodeIndex < _navigatorList.Count - 1)
		{
			_nodeIndex++;
			return true;
		}
		return false;
	}

	public override bool MoveToNextNamespace(XPathNamespaceScope namespaceScope)
	{
		if (_curNavigator != null)
		{
			if (PositionHasAggSourceAttribute(_curNavigator) && _atAggNamespace)
			{
				_ = _curNavigator.UnderlyingObject;
				bool flag = _curNavigator.MoveToFirstNamespace(namespaceScope);
				if (flag)
				{
					_atAggNamespace = false;
				}
				return flag;
			}
			return _curNavigator.MoveToNextNamespace(namespaceScope);
		}
		return false;
	}

	public override bool MoveToParent()
	{
		if (_curNavigator != null)
		{
			if (_flagAttr)
			{
				_flagAttr = false;
				_atAggNamespace = false;
				if (_curNavigator.NodeType == XPathNodeType.Attribute)
				{
					_curNavigator.MoveToParent();
				}
				return true;
			}
			if (_atAggNamespace)
			{
				_flagAttr = false;
				_atAggNamespace = false;
				if (_curNavigator.NodeType == XPathNodeType.Namespace)
				{
					_curNavigator.MoveToParent();
				}
				return true;
			}
			if (_atSeparateRoot)
			{
				MoveToRoot();
				return true;
			}
			if (PositionHasAggSourceAttribute(_curNavigator))
			{
				if (_hasSeparateRoot && !_atSeparateRoot)
				{
					_atSeparateRoot = true;
				}
				_curNavigator = null;
				_nodeLevel = 1;
				_flagAttr = false;
				_atAggNamespace = false;
			}
			else
			{
				if (!_curNavigator.MoveToParent())
				{
					MoveToRoot();
					return false;
				}
				if (_curNavigator.NodeType == XPathNodeType.Root)
				{
					if (_hasSeparateRoot)
					{
						_atSeparateRoot = true;
						_curNavigator = null;
						_nodeLevel = 1;
						_flagAttr = false;
						_atAggNamespace = false;
					}
					else
					{
						MoveToRoot();
					}
				}
			}
			if (_hasSeparateRoot && _curNavigator != null && _curNavigator.NodeType == XPathNodeType.Element && _curNavigator.LocalName == "dsQueryResponse")
			{
				XPathNavigator xPathNavigator = _curNavigator.Clone();
				xPathNavigator.MoveToParent();
				if (xPathNavigator.NodeType == XPathNodeType.Root)
				{
					_atSeparateRoot = true;
					_curNavigator = null;
					return true;
				}
			}
			return true;
		}
		if (_atAggNamespace)
		{
			_atAggNamespace = false;
			return true;
		}
		if (_hasSeparateRoot && _atSeparateRoot)
		{
			_nodeIndex = 0;
			_atSeparateRoot = false;
			return true;
		}
		if (_nodeLevel > 0)
		{
			_nodeIndex = 0;
			_nodeLevel--;
			return true;
		}
		return false;
	}

	public override bool MoveToPrevious()
	{
		if (_curNavigator != null)
		{
			if (_flagAttr)
			{
				return false;
			}
			if (_atAggNamespace)
			{
				return false;
			}
			if (_curNavigator.MoveToPrevious())
			{
				return true;
			}
			if (_nodeIndex > 0)
			{
				_nodeIndex--;
				XPathNavigator xPathNavigator = ((XPathNavigator)_navigatorList[_nodeIndex]).Clone();
				if (PositionToRealContent(xPathNavigator))
				{
					_curNavigator = xPathNavigator;
					return true;
				}
				_nodeIndex++;
				return false;
			}
		}
		if (_atSeparateRoot && _nodeIndex > 0)
		{
			_nodeIndex--;
			return true;
		}
		return false;
	}

	public override bool MoveToFirst()
	{
		if (_atAggNamespace)
		{
			return false;
		}
		if (_atSeparateRoot)
		{
			_nodeIndex = 0;
			return true;
		}
		if (_curNavigator != null)
		{
			if (_flagAttr)
			{
				return false;
			}
			return _curNavigator.MoveToFirst();
		}
		if (_nodeLevel == 1)
		{
			_nodeIndex = 0;
			return true;
		}
		return false;
	}

	public override void MoveToRoot()
	{
		_atSeparateRoot = false;
		_flagAttr = false;
		_atAggNamespace = false;
		_nodeLevel = 0;
		_nodeIndex = 0;
		_curNavigator = null;
	}
}
