using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class SchemaNavigator : XPathNavigator
{
	private class NavigationState
	{
		public bool NavigationAbortedBecauseOfRecursion;
	}

	internal class Ancestors : IEnumerable<XmlSchemaElement>, IEnumerable
	{
		private StackEx<int> _elementIndices;

		private StackEx<XmlSchemaElement> _elements;

		private StackEx<IList<XmlSchemaElement>> _siblingsStack;

		private StackEx<IList<bool>> _siblingWildcardsStack;

		public int Count => _elements.Count;

		public XmlSchemaElement this[int index] => _elements[index];

		public Ancestors()
		{
			_elements = new StackEx<XmlSchemaElement>();
			_elementIndices = new StackEx<int>();
			_siblingsStack = new StackEx<IList<XmlSchemaElement>>();
			_siblingWildcardsStack = new StackEx<IList<bool>>();
		}

		public Ancestors(Ancestors other)
		{
			_elements = new StackEx<XmlSchemaElement>(other._elements);
			_elementIndices = new StackEx<int>(other._elementIndices);
			_siblingsStack = new StackEx<IList<XmlSchemaElement>>(other._siblingsStack);
			_siblingWildcardsStack = new StackEx<IList<bool>>(other._siblingWildcardsStack);
		}

		public void Clear()
		{
			_elements.Clear();
			_elementIndices.Clear();
			_siblingsStack.Clear();
			_siblingWildcardsStack.Clear();
		}

		public void Push(XmlSchemaElement element, int index, IList<XmlSchemaElement> siblings, IList<bool> siblingWildcards)
		{
			_elements.Push(element);
			_elementIndices.Push(index);
			_siblingsStack.Push(siblings);
			_siblingWildcardsStack.Push(siblingWildcards);
		}

		public void Pop(out XmlSchemaElement element, out int index, out IList<XmlSchemaElement> siblings, out IList<bool> siblingWildcards)
		{
			element = _elements.Pop();
			index = _elementIndices.Pop();
			siblings = _siblingsStack.Pop();
			siblingWildcards = _siblingWildcardsStack.Pop();
		}

		public XmlSchemaElement Peek()
		{
			return _elements.Peek();
		}

		public bool IsSamePosition(Ancestors other)
		{
			return _elementIndices.Equals(other._elementIndices);
		}

		public IEnumerator<XmlSchemaElement> GetRootAtBeginingEnumerator()
		{
			return _elements.GetReverseEnumerator();
		}

		IEnumerator<XmlSchemaElement> IEnumerable<XmlSchemaElement>.GetEnumerator()
		{
			return _elements.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return _elements.GetEnumerator();
		}
	}

	private XmlSchemaSet _schemas;

	private Dictionary<XmlSchemaType, object> _recursiveSchemaTypes;

	private XmlSchemaObject _current;

	private XmlSchemaElement _currentAsElement;

	private XmlSchemaAttribute _currentAsAttribute;

	private NavigationState _navigationState;

	private Ancestors _ancestors;

	private int _itemIndex;

	private IList<bool> _itemIsFromWildcardExpansion;

	private IList<XmlSchemaElement> _elements;

	private IList<XmlSchemaAttribute> _attributes;

	private Dictionary<XmlSchemaObject, bool> _visitedRepeatingTypes;

	private string _domName;

	private XmlQualifiedName _documentElement;

	internal string DomName => _domName;

	internal XmlQualifiedName QualifiedName => new XmlQualifiedName(LocalName, NamespaceURI);

	internal bool IsFromWildcardExpansion
	{
		get
		{
			switch (NodeType)
			{
			case System.Xml.XPath.XPathNodeType.Root:
				return false;
			case System.Xml.XPath.XPathNodeType.Element:
			case System.Xml.XPath.XPathNodeType.Attribute:
				return _itemIsFromWildcardExpansion[_itemIndex];
			default:
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The node type is not recognized: {0}", new object[1] { NodeType }));
			}
		}
	}

	internal bool IsNavigationAbortedBecauseOfRecursion => _navigationState.NavigationAbortedBecauseOfRecursion;

	internal XmlSchemaType SchemaType => NodeType switch
	{
		System.Xml.XPath.XPathNodeType.Root => null, 
		System.Xml.XPath.XPathNodeType.Element => _currentAsElement.ElementSchemaType, 
		System.Xml.XPath.XPathNodeType.Attribute => _currentAsAttribute.AttributeSchemaType, 
		_ => throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The node type is not recognized: {0}", new object[1] { NodeType })), 
	};

	internal Dictionary<XmlSchemaObject, bool> VisitedRepeatingTypes => _visitedRepeatingTypes;

	internal XmlSchemaObject SchemaObject => _current;

	internal decimal MaxOccurs
	{
		get
		{
			if (_currentAsElement != null)
			{
				return _currentAsElement.MaxOccurs;
			}
			return 1m;
		}
	}

	public override System.Xml.XPath.XPathNodeType NodeType
	{
		get
		{
			if (_current == null)
			{
				return System.Xml.XPath.XPathNodeType.Root;
			}
			if (_currentAsElement != null)
			{
				return System.Xml.XPath.XPathNodeType.Element;
			}
			if (_currentAsAttribute != null)
			{
				return System.Xml.XPath.XPathNodeType.Attribute;
			}
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The node type is not recognized: {0}", new object[1] { _current.GetType() }));
		}
	}

	public override string LocalName => NodeType switch
	{
		System.Xml.XPath.XPathNodeType.Root => NameTable.Add(string.Empty), 
		System.Xml.XPath.XPathNodeType.Element => NameTable.Add(_currentAsElement.QualifiedName.Name), 
		System.Xml.XPath.XPathNodeType.Attribute => NameTable.Add(_currentAsAttribute.QualifiedName.Name), 
		_ => throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The node type is not recognized: {0}", new object[1] { NodeType })), 
	};

	public override string NamespaceURI => NodeType switch
	{
		System.Xml.XPath.XPathNodeType.Root => NameTable.Add(string.Empty), 
		System.Xml.XPath.XPathNodeType.Element => NameTable.Add(_currentAsElement.QualifiedName.Namespace), 
		System.Xml.XPath.XPathNodeType.Attribute => NameTable.Add(_currentAsAttribute.QualifiedName.Namespace), 
		_ => throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The node type is not recognized: {0}", new object[1] { NodeType })), 
	};

	public override string Name => NodeType switch
	{
		System.Xml.XPath.XPathNodeType.Root => NameTable.Add(string.Empty), 
		System.Xml.XPath.XPathNodeType.Element => NameTable.Add(_currentAsElement.QualifiedName.ToString()), 
		System.Xml.XPath.XPathNodeType.Attribute => NameTable.Add(_currentAsAttribute.QualifiedName.ToString()), 
		_ => throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The node type is not recognized: {0}", new object[1] { NodeType })), 
	};

	public override XmlNameTable NameTable => _schemas.NameTable;

	public override XmlSchemaType XmlType
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override Type ValueType
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override bool IsEmptyElement
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override string BaseURI
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override double ValueAsDouble
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override DateTime ValueAsDateTime
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override bool ValueAsBoolean
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override string Value
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override object TypedValue
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override string Prefix
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	private SchemaNavigator()
	{
	}

	internal SchemaNavigator(XmlSchemaSet schemas, SchemaAnnotation schemaAnnotation, string domName, XmlQualifiedName documentElement)
	{
		if (schemas == null)
		{
			throw new ArgumentNullException("schemas");
		}
		_schemas = schemas;
		_domName = domName;
		_documentElement = documentElement;
		_navigationState = new NavigationState();
		_ancestors = new Ancestors();
		if (schemaAnnotation == null)
		{
			_recursiveSchemaTypes = new Dictionary<XmlSchemaType, object>();
		}
		else
		{
			_recursiveSchemaTypes = schemaAnnotation.RecursiveTypes;
		}
		_visitedRepeatingTypes = new Dictionary<XmlSchemaObject, bool>();
		MoveToRoot();
	}

	internal void SetNavigationState(bool navigationAbortedBecauseOfRecursion)
	{
		_navigationState.NavigationAbortedBecauseOfRecursion = navigationAbortedBecauseOfRecursion;
	}

	internal EffectiveXmlSchemaDatatype ParseEffectiveDatatype(bool expectStructuralTypes)
	{
		return NodeType switch
		{
			System.Xml.XPath.XPathNodeType.Element => EffectiveXmlSchemaTypeFactory.ParseDatatype(_schemas, _currentAsElement, expectStructuralTypes), 
			System.Xml.XPath.XPathNodeType.Attribute => EffectiveXmlSchemaTypeFactory.ParseDatatype(_schemas, _currentAsAttribute, expectStructuralTypes), 
			System.Xml.XPath.XPathNodeType.Root => null, 
			_ => throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Unexpected node type: {0}", new object[1] { NodeType })), 
		};
	}

	internal EffectiveXmlSchemaStructure ParseEffectiveStructure()
	{
		return NodeType switch
		{
			System.Xml.XPath.XPathNodeType.Element => EffectiveXmlSchemaTypeFactory.ParseStructure(_schemas, _currentAsElement), 
			System.Xml.XPath.XPathNodeType.Root => null, 
			_ => throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Unexpected node type: {0}", new object[1] { NodeType })), 
		};
	}

	private static void AddStepToXPath(XmlNamespaceManager xmlNamespaceManager, StringBuilder currentXPath, string namespaceString, string localName, bool attribute, ref int currentPrefixId)
	{
		string text = xmlNamespaceManager.LookupPrefix(namespaceString);
		if (text == null)
		{
			text = string.Format(CultureInfo.InvariantCulture, "ns{0}", new object[1] { currentPrefixId });
			xmlNamespaceManager.AddNamespace(text, namespaceString);
			currentPrefixId++;
		}
		if (attribute)
		{
			currentXPath.Append("@");
		}
		if (text.Length != 0)
		{
			currentXPath.Append(text);
			currentXPath.Append(":");
		}
		currentXPath.Append(localName);
	}

	private string ComputePathToRoot(XmlNamespaceManager xmlNamespaceManager)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int currentPrefixId = 1;
		IEnumerator<XmlSchemaElement> rootAtBeginingEnumerator = _ancestors.GetRootAtBeginingEnumerator();
		while (rootAtBeginingEnumerator.MoveNext())
		{
			XmlSchemaElement current = rootAtBeginingEnumerator.Current;
			if (current != null)
			{
				XmlQualifiedName qualifiedName = current.QualifiedName;
				AddStepToXPath(xmlNamespaceManager, stringBuilder, qualifiedName.Namespace, qualifiedName.Name, attribute: false, ref currentPrefixId);
				stringBuilder.Append("/");
			}
		}
		if (_current != null)
		{
			AddStepToXPath(xmlNamespaceManager, stringBuilder, NamespaceURI, LocalName, _currentAsAttribute != null, ref currentPrefixId);
		}
		else
		{
			stringBuilder.Append(".");
		}
		return stringBuilder.ToString();
	}

	internal ParsedXPath ComputeSimpleXPathToRoot(XPathManager xPathManager)
	{
		return ComputeSimpleXPathToRoot(xPathManager, allowGetDom: true);
	}

	internal ParsedXPath ComputeSimpleXPathToRoot(XPathManager xPathManager, bool allowGetDom)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
		string text = ComputePathToRoot(xmlNamespaceManager);
		string xPath;
		if (DomName != null && allowGetDom)
		{
			string text2 = xmlNamespaceManager.LookupPrefix("http://schemas.microsoft.com/office/infopath/2003/xslt/xDocument");
			if (string.IsNullOrEmpty(text2))
			{
				text2 = "xdXDocument";
				xmlNamespaceManager.AddNamespace("xdXDocument", "http://schemas.microsoft.com/office/infopath/2003/xslt/xDocument");
			}
			string text3 = string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2]
			{
				text2,
				(DomName.Length == 0) ? "get-DOM()" : string.Format(CultureInfo.InvariantCulture, "GetDOM({0})", new object[1] { XPathPrintVisitor.EscapeQuotesForXPath(DomName) })
			});
			xPath = text3 + "/" + text;
		}
		else
		{
			xPath = "/" + text;
		}
		return xPathManager.CreateXPath(xPath, xmlNamespaceManager, ConverterLogId.ConverterInvalidXPath, ConverterLogLocation.NoInformation());
	}

	internal ParsedXPath ComputeRelativeXPathToTarget(SchemaNavigator target, XPathManager xPathManager)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
		StringBuilder stringBuilder = new StringBuilder();
		int currentPrefixId = 1;
		if (_current == null)
		{
			return xPathManager.CreateXPath(target.ComputePathToRoot(xmlNamespaceManager), xmlNamespaceManager, ConverterLogId.ConverterInvalidXPath, ConverterLogLocation.NoInformation());
		}
		if (target._current == null)
		{
			for (int i = 1; i < _ancestors.Count; i++)
			{
				stringBuilder.Append("../");
			}
			stringBuilder.Append("..");
			return xPathManager.CreateXPath(stringBuilder.ToString(), xmlNamespaceManager, ConverterLogId.ConverterInvalidXPath, ConverterLogLocation.NoInformation());
		}
		int num = AncestorElementCount() - 2;
		int num2 = target.AncestorElementCount() - 2;
		while (num >= 0 && num2 >= 0 && AncestorElementAt(num) == target.AncestorElementAt(num2))
		{
			if (_visitedRepeatingTypes.ContainsKey(AncestorElementAt(num)))
			{
				num++;
				num2++;
				break;
			}
			num--;
			num2--;
		}
		if (num < 0 || num2 < 0)
		{
			num++;
			num2++;
		}
		if (AncestorElementAt(num) != target.AncestorElementAt(num2))
		{
			num++;
			num2++;
		}
		if (num == 0 && num2 == 0)
		{
			stringBuilder.Append(".");
		}
		else
		{
			for (int j = 0; j < num; j++)
			{
				stringBuilder.Append("..");
				if (j < num - 1)
				{
					stringBuilder.Append("/");
				}
			}
			for (int num3 = num2 - 1; num3 >= 0; num3--)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("/");
				}
				XmlSchemaElement xmlSchemaElement = target.AncestorElementAt(num3) as XmlSchemaElement;
				bool attribute = false;
				string namespaceString;
				string name;
				if (xmlSchemaElement != null)
				{
					namespaceString = xmlSchemaElement.QualifiedName.Namespace;
					name = xmlSchemaElement.QualifiedName.Name;
				}
				else
				{
					XmlSchemaAttribute xmlSchemaAttribute = target.AncestorElementAt(num3) as XmlSchemaAttribute;
					namespaceString = xmlSchemaAttribute.QualifiedName.Namespace;
					name = xmlSchemaAttribute.QualifiedName.Name;
					attribute = true;
				}
				AddStepToXPath(xmlNamespaceManager, stringBuilder, namespaceString, name, attribute, ref currentPrefixId);
			}
		}
		return xPathManager.CreateXPath(stringBuilder.ToString(), xmlNamespaceManager, ConverterLogId.ConverterInvalidXPath, ConverterLogLocation.NoInformation());
	}

	public override bool IsSamePosition(XPathNavigator other)
	{
		if (other is SchemaNavigator schemaNavigator && _schemas == schemaNavigator._schemas && _current == schemaNavigator._current)
		{
			return _ancestors.IsSamePosition(schemaNavigator._ancestors);
		}
		return false;
	}

	public override void MoveToRoot()
	{
		ULS.SendTraceTag(5825622u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "SchemaNavigator.MoveToRoot() called ");
		_current = null;
		_currentAsElement = null;
		_currentAsAttribute = null;
		_ancestors.Clear();
		_itemIndex = -1;
		_itemIsFromWildcardExpansion = null;
		_elements = null;
		_attributes = null;
		_visitedRepeatingTypes.Clear();
	}

	public override bool MoveToParent()
	{
		if (_currentAsElement != null && (_currentAsElement.MaxOccurs > 1m || _currentAsElement.MaxOccurs == -1m) && !_visitedRepeatingTypes.ContainsKey(_current))
		{
			_visitedRepeatingTypes.Add(_current, value: true);
		}
		switch (NodeType)
		{
		case System.Xml.XPath.XPathNodeType.Root:
			return false;
		case System.Xml.XPath.XPathNodeType.Element:
			if (_ancestors.Peek() == null)
			{
				MoveToRoot();
				return true;
			}
			goto case System.Xml.XPath.XPathNodeType.Attribute;
		case System.Xml.XPath.XPathNodeType.Attribute:
			_ancestors.Pop(out _currentAsElement, out _itemIndex, out _elements, out _itemIsFromWildcardExpansion);
			if (_elements == null)
			{
				XmlSchemaElement xmlSchemaElement = _ancestors.Peek();
				if (xmlSchemaElement == null)
				{
					XmlSchemaUtility.GetTopLevelElements(_schemas, _documentElement, out _elements, out _itemIsFromWildcardExpansion);
				}
				else
				{
					XmlSchemaUtility.GetChildElements(_schemas, xmlSchemaElement, out _elements, out _itemIsFromWildcardExpansion);
				}
			}
			_current = _currentAsElement;
			_currentAsAttribute = null;
			_attributes = null;
			if (_elements[_itemIndex] != _currentAsElement)
			{
				throw new InvalidOperationException("The current item is out of sync with the siblings collection.");
			}
			return true;
		default:
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The node type is not recognized: {0}", new object[1] { NodeType }));
		}
	}

	public override bool MoveToFirstChild()
	{
		IList<XmlSchemaElement> elements;
		IList<bool> fromWildcards;
		switch (NodeType)
		{
		case System.Xml.XPath.XPathNodeType.Root:
			XmlSchemaUtility.GetTopLevelElements(_schemas, _documentElement, out elements, out fromWildcards);
			break;
		case System.Xml.XPath.XPathNodeType.Element:
			XmlSchemaUtility.GetChildElements(_schemas, _currentAsElement, out elements, out fromWildcards);
			break;
		default:
			return false;
		}
		if (elements.Count != 0)
		{
			if (SchemaType != null && _recursiveSchemaTypes.ContainsKey(SchemaType))
			{
				_navigationState.NavigationAbortedBecauseOfRecursion = true;
				return false;
			}
			_ancestors.Push(_currentAsElement, _itemIndex, _elements, _itemIsFromWildcardExpansion);
			_itemIndex = 0;
			_itemIsFromWildcardExpansion = fromWildcards;
			_elements = elements;
			_currentAsElement = _elements[_itemIndex];
			_current = _currentAsElement;
			_currentAsAttribute = null;
			_attributes = null;
			return true;
		}
		return false;
	}

	public override bool MoveToFirst()
	{
		if (NodeType == System.Xml.XPath.XPathNodeType.Element)
		{
			_itemIndex = 0;
			_currentAsElement = _elements[_itemIndex];
			_current = _currentAsElement;
			_currentAsAttribute = null;
			return true;
		}
		return false;
	}

	public override bool MoveToNext()
	{
		if (NodeType == System.Xml.XPath.XPathNodeType.Element && _itemIndex < _elements.Count - 1)
		{
			_itemIndex++;
			_currentAsElement = _elements[_itemIndex];
			_current = _currentAsElement;
			return true;
		}
		return false;
	}

	public override bool MoveToPrevious()
	{
		if (NodeType == System.Xml.XPath.XPathNodeType.Element && _itemIndex > 0)
		{
			_itemIndex--;
			_currentAsElement = _elements[_itemIndex];
			_current = _currentAsElement;
			return true;
		}
		return false;
	}

	public override bool MoveToFirstAttribute()
	{
		if (NodeType == System.Xml.XPath.XPathNodeType.Element)
		{
			XmlSchemaUtility.GetAttributes(_schemas, _currentAsElement, out var attributesAndWildcard, out var fromWildcards);
			if (attributesAndWildcard.Count > 0)
			{
				_ancestors.Push(_currentAsElement, _itemIndex, _elements, _itemIsFromWildcardExpansion);
				_attributes = attributesAndWildcard;
				_itemIsFromWildcardExpansion = fromWildcards;
				_itemIndex = 0;
				_currentAsAttribute = _attributes[_itemIndex];
				_current = _currentAsAttribute;
				_currentAsElement = null;
				_elements = null;
				return true;
			}
		}
		return false;
	}

	public override bool MoveToNextAttribute()
	{
		if (NodeType == System.Xml.XPath.XPathNodeType.Attribute && _itemIndex < _attributes.Count - 1)
		{
			_itemIndex++;
			_currentAsAttribute = _attributes[_itemIndex];
			_current = _currentAsAttribute;
			return true;
		}
		return false;
	}

	public override bool MoveTo(XPathNavigator other)
	{
		if (other is SchemaNavigator other2)
		{
			MoveTo(other2);
			return true;
		}
		return false;
	}

	private void MoveTo(SchemaNavigator other)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
		ULS.SendTraceTag(5825623u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Entering SchemaNavigator.MoveTo() called for name: {0} path:{1} ", other.Name, other.ComputePathToRoot(xmlNamespaceManager));
		_schemas = other._schemas;
		_recursiveSchemaTypes = other._recursiveSchemaTypes;
		_navigationState = other._navigationState;
		_current = other._current;
		_currentAsElement = other._currentAsElement;
		_currentAsAttribute = other._currentAsAttribute;
		_ancestors = new Ancestors(other._ancestors);
		_itemIndex = other._itemIndex;
		_elements = ((other._elements != null) ? new List<XmlSchemaElement>(other._elements) : null);
		_attributes = ((other._attributes != null) ? new List<XmlSchemaAttribute>(other._attributes) : null);
		_itemIsFromWildcardExpansion = ((other._itemIsFromWildcardExpansion != null) ? new List<bool>(other._itemIsFromWildcardExpansion) : null);
		_visitedRepeatingTypes = new Dictionary<XmlSchemaObject, bool>(other._visitedRepeatingTypes);
		_domName = other._domName;
		_documentElement = other._documentElement;
		ULS.SendTraceTag(5825624u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Exit Function SchemaNavigator.MoveTo() ");
	}

	public override XPathNavigator Clone()
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
		ULS.SendTraceTag(5825625u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Entering SchemaNavigator.Clone() called for SchemaNavigator hash: {0} path:{1} ", GetHashCode(), ComputePathToRoot(xmlNamespaceManager));
		SchemaNavigator schemaNavigator = new SchemaNavigator();
		schemaNavigator.MoveTo(this);
		ULS.SendTraceTag(5825626u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Exiting SchemaNavigator.Clone() called for SchemaNavigator ");
		return schemaNavigator;
	}

	public override XPathNavigator CreateNavigator()
	{
		return Clone();
	}

	private XmlSchemaObject AncestorElementAt(int index)
	{
		if (index == 0)
		{
			return _current;
		}
		index--;
		return _ancestors[_ancestors.Count - index - 1];
	}

	private int AncestorElementCount()
	{
		return _ancestors.Count + 1;
	}

	public override bool MoveToId(string id)
	{
		throw new NotImplementedException();
	}

	public override object ValueAs(Type type, IXmlNamespaceResolver nsResolver)
	{
		throw new NotSupportedException();
	}

	public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
	{
		throw new NotSupportedException();
	}

	public override bool MoveToNextNamespace(XPathNamespaceScope namespaceScope)
	{
		throw new NotSupportedException();
	}

	public override bool CheckValidity(XmlSchemaSet schemas, ValidationEventHandler validationEventHandler)
	{
		throw new NotSupportedException();
	}

	public override void SetTypedValue(object value)
	{
		throw new NotSupportedException();
	}

	public override XmlWriter InsertBefore()
	{
		throw new NotSupportedException();
	}

	public override XmlWriter CreateAttributes()
	{
		throw new NotSupportedException();
	}

	public override XmlWriter AppendChild()
	{
		throw new NotSupportedException();
	}
}
