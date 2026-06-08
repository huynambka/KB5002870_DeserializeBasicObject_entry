using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.Xml.XPath;

internal sealed class InfoPathXPathNavigator : XPathNavigator, ICloneable, IXPathNavigable, IInfoPathNodeMetadata, IHasXmlNode, IGetXmlDocument
{
	private InfoPathXmlDocument _doc;

	private XPathNavigator _inner;

	public InfoPathNodeMetadata Metadata
	{
		get
		{
			return _doc.GetNodeMetadata((XmlNode)_inner.UnderlyingObject);
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public bool Exists => _doc.ExistsNodeMetadata((XmlNode)_inner.UnderlyingObject);

	public InfoPathXmlDocument OwningDocument => _doc;

	public override XmlNameTable NameTable => _inner.NameTable;

	public override XmlSchemaType XmlType => _inner.XmlType;

	public override string Value => _inner.Value;

	public override object TypedValue
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override Type ValueType => _inner.ValueType;

	public override bool ValueAsBoolean
	{
		get
		{
			using (new InfoPathXmlDocument.EnableHideSchemaInfo(_doc, hideSchemaInfo: true))
			{
				return _inner.ValueAsBoolean;
			}
		}
	}

	public override DateTime ValueAsDateTime
	{
		get
		{
			using (new InfoPathXmlDocument.EnableHideSchemaInfo(_doc, hideSchemaInfo: true))
			{
				return _inner.ValueAsDateTime;
			}
		}
	}

	public override double ValueAsDouble
	{
		get
		{
			using (new InfoPathXmlDocument.EnableHideSchemaInfo(_doc, hideSchemaInfo: true))
			{
				return _inner.ValueAsDouble;
			}
		}
	}

	public override int ValueAsInt
	{
		get
		{
			using (new InfoPathXmlDocument.EnableHideSchemaInfo(_doc, hideSchemaInfo: true))
			{
				return _inner.ValueAsInt;
			}
		}
	}

	public override long ValueAsLong
	{
		get
		{
			using (new InfoPathXmlDocument.EnableHideSchemaInfo(_doc, hideSchemaInfo: true))
			{
				return _inner.ValueAsLong;
			}
		}
	}

	public override XPathNodeType NodeType => _inner.NodeType;

	public override string LocalName => _inner.LocalName;

	public override string Name => _inner.Name;

	public override string NamespaceURI => _inner.NamespaceURI;

	public override string Prefix => _inner.Prefix;

	public override string BaseURI => _inner.BaseURI;

	public override bool IsEmptyElement => _inner.IsEmptyElement;

	public override string XmlLang => _inner.XmlLang;

	public override object UnderlyingObject
	{
		get
		{
			if (_doc.PermitInternalBehavior)
			{
				return _inner.UnderlyingObject;
			}
			return null;
		}
	}

	public override bool HasAttributes => _inner.HasAttributes;

	public override bool HasChildren => _inner.HasChildren;

	public override IXmlSchemaInfo SchemaInfo
	{
		get
		{
			if (_doc.PermitInternalBehavior)
			{
				return _inner.SchemaInfo;
			}
			return null;
		}
	}

	public override bool CanEdit => !_doc.IsReadOnly;

	public override string OuterXml
	{
		get
		{
			return _inner.OuterXml;
		}
		set
		{
			_doc.ThrowIfReadOnly(this);
			XPathNavigator other = Clone();
			try
			{
				using (new DomEvents.AtomicEvent(_doc.DomEvents))
				{
					_inner.OuterXml = value;
				}
			}
			catch (ValidationException)
			{
				MoveTo(other);
				throw;
			}
		}
	}

	public override string InnerXml
	{
		get
		{
			return _inner.InnerXml;
		}
		set
		{
			_doc.ThrowIfReadOnly(this);
			using (new DomEvents.AtomicEvent(_doc.DomEvents, DomEvents.AtomicEvent.Event.InnerXml))
			{
				if (value != null && value.Length != 0 && (NodeType == XPathNodeType.Root || NodeType == XPathNodeType.Element) && HasChildren)
				{
					XmlReader reader = CreateContextReader(value, fromCurrentNode: false);
					XPathNavigator xPathNavigator = CreateNavigator();
					xPathNavigator.MoveToFirstChild();
					XPathNavigator xPathNavigator2 = xPathNavigator.CreateNavigator();
					while (xPathNavigator2.MoveToNext())
					{
					}
					using XmlWriter xmlWriter = xPathNavigator.ReplaceRange(xPathNavigator2);
					xmlWriter.WriteNode(reader, defattr: false);
					return;
				}
				_inner.InnerXml = value;
			}
		}
	}

	internal InfoPathXPathNavigator(XPathNavigator inner, InfoPathXmlDocument doc)
	{
		_inner = inner;
		_doc = doc;
	}

	internal static InfoPathXPathNavigator Wrap(XPathNavigator inner, InfoPathXmlDocument doc)
	{
		if (inner == null)
		{
			return null;
		}
		if (inner is InfoPathXPathNavigator result)
		{
			return result;
		}
		return new InfoPathXPathNavigator(inner, doc);
	}

	internal static object WrapUnknownObject(object unknown, InfoPathXmlDocument doc)
	{
		if (unknown is string || unknown is double || unknown is bool)
		{
			return unknown;
		}
		if (unknown is XPathNodeIterator xPathNodeIterator)
		{
			if (xPathNodeIterator is InfoPathXPathNodeIterator)
			{
				return xPathNodeIterator;
			}
			return InfoPathXPathNodeIterator.Wrap(xPathNodeIterator, doc);
		}
		if (unknown is XPathNavigator xPathNavigator)
		{
			if (unknown is InfoPathXPathNavigator)
			{
				return xPathNavigator;
			}
			return Wrap(xPathNavigator, doc);
		}
		return unknown;
	}

	public override string ToString()
	{
		return _inner.ToString();
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	XPathNavigator IXPathNavigable.CreateNavigator()
	{
		return Clone();
	}

	XmlNode IHasXmlNode.GetNode()
	{
		if (_doc.PermitInternalBehavior)
		{
			return ((IHasXmlNode)_inner).GetNode();
		}
		throw new NotSupportedException();
	}

	public override string LookupNamespace(string prefix)
	{
		return _inner.LookupNamespace(prefix);
	}

	public override string LookupPrefix(string namespaceURI)
	{
		return _inner.LookupPrefix(namespaceURI);
	}

	public override IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
	{
		return _inner.GetNamespacesInScope(scope);
	}

	public override object ValueAs(Type returnType)
	{
		using (new InfoPathXmlDocument.EnableHideSchemaInfo(_doc, hideSchemaInfo: true))
		{
			return _inner.ValueAs(returnType);
		}
	}

	public override object ValueAs(Type returnType, IXmlNamespaceResolver nsResolver)
	{
		using (new InfoPathXmlDocument.EnableHideSchemaInfo(_doc, hideSchemaInfo: true))
		{
			return _inner.ValueAs(returnType, nsResolver);
		}
	}

	public override void SetValue(string value)
	{
		_doc.ThrowIfReadOnly(this);
		using (new DomEvents.AtomicEvent(_doc.DomEvents, DomEvents.AtomicEvent.Event.SetValue))
		{
			_doc.DomEvents.NewValueOverride = value;
			_inner.SetValue(value);
		}
	}

	public override void SetTypedValue(object value)
	{
		throw new NotImplementedException();
	}

	public override XPathNavigator Clone()
	{
		return Wrap(_inner.Clone(), _doc);
	}

	public override XmlReader ReadSubtree()
	{
		return _inner.ReadSubtree();
	}

	public override void WriteSubtree(XmlWriter writer)
	{
		_doc.ThrowIfReadOnly(this);
		_inner.WriteSubtree(XmlWriterHost.UnWrap(writer));
	}

	public override string GetAttribute(string localName, string namespaceURI)
	{
		return _inner.GetAttribute(localName, namespaceURI);
	}

	public override bool MoveToAttribute(string localName, string namespaceURI)
	{
		return _inner.MoveToAttribute(localName, namespaceURI);
	}

	public override bool MoveToFirstAttribute()
	{
		return _inner.MoveToFirstAttribute();
	}

	public override bool MoveToNextAttribute()
	{
		return _inner.MoveToNextAttribute();
	}

	public override string GetNamespace(string name)
	{
		return _inner.GetNamespace(name);
	}

	public override bool MoveToNamespace(string name)
	{
		return _inner.MoveToNamespace(name);
	}

	public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
	{
		return _inner.MoveToFirstNamespace(namespaceScope);
	}

	public override bool MoveToNextNamespace(XPathNamespaceScope namespaceScope)
	{
		return _inner.MoveToNextNamespace(namespaceScope);
	}

	public override bool MoveToNext()
	{
		return _inner.MoveToNext();
	}

	public override bool MoveToPrevious()
	{
		return _inner.MoveToPrevious();
	}

	public override bool MoveToFirst()
	{
		return _inner.MoveToFirst();
	}

	public override bool MoveToFirstChild()
	{
		return _inner.MoveToFirstChild();
	}

	public override bool MoveToParent()
	{
		return _inner.MoveToParent();
	}

	public override void MoveToRoot()
	{
		_inner.MoveToRoot();
	}

	public override bool MoveTo(XPathNavigator other)
	{
		if (!(other is InfoPathXPathNavigator infoPathXPathNavigator))
		{
			return false;
		}
		return _inner.MoveTo(infoPathXPathNavigator._inner);
	}

	public override bool MoveToId(string id)
	{
		return _inner.MoveToId(id);
	}

	public override bool MoveToChild(string localName, string namespaceURI)
	{
		return _inner.MoveToChild(localName, namespaceURI);
	}

	public override bool MoveToChild(XPathNodeType type)
	{
		return _inner.MoveToChild(type);
	}

	public override bool MoveToFollowing(string localName, string namespaceURI)
	{
		return _inner.MoveToFollowing(localName, namespaceURI);
	}

	public override bool MoveToFollowing(string localName, string namespaceURI, XPathNavigator end)
	{
		if (!(end is InfoPathXPathNavigator infoPathXPathNavigator))
		{
			return false;
		}
		return _inner.MoveToFollowing(localName, namespaceURI, infoPathXPathNavigator._inner);
	}

	public override bool MoveToFollowing(XPathNodeType type)
	{
		return _inner.MoveToFollowing(type);
	}

	public override bool MoveToFollowing(XPathNodeType type, XPathNavigator end)
	{
		if (!(end is InfoPathXPathNavigator infoPathXPathNavigator))
		{
			return false;
		}
		return _inner.MoveToFollowing(type, infoPathXPathNavigator._inner);
	}

	public override bool MoveToNext(string localName, string namespaceURI)
	{
		return _inner.MoveToNext(localName, namespaceURI);
	}

	public override bool MoveToNext(XPathNodeType type)
	{
		return _inner.MoveToNext(type);
	}

	public override bool IsSamePosition(XPathNavigator other)
	{
		if (!(other is InfoPathXPathNavigator infoPathXPathNavigator))
		{
			return false;
		}
		return _inner.IsSamePosition(infoPathXPathNavigator._inner);
	}

	public override bool IsDescendant(XPathNavigator nav)
	{
		if (!(nav is InfoPathXPathNavigator infoPathXPathNavigator))
		{
			return false;
		}
		return _inner.IsDescendant(infoPathXPathNavigator._inner);
	}

	public override XmlNodeOrder ComparePosition(XPathNavigator nav)
	{
		if (!(nav is InfoPathXPathNavigator infoPathXPathNavigator))
		{
			return XmlNodeOrder.Unknown;
		}
		return _inner.ComparePosition(infoPathXPathNavigator._inner);
	}

	public override bool CheckValidity(XmlSchemaSet schemas, ValidationEventHandler validationEventHandler)
	{
		if (_doc.PermitInternalBehavior)
		{
			return _inner.CheckValidity(schemas, validationEventHandler);
		}
		throw new NotSupportedException();
	}

	public override XPathExpression Compile(string xpath)
	{
		return _inner.Compile(xpath);
	}

	public override XPathNavigator SelectSingleNode(string xpath)
	{
		return Wrap(_inner.SelectSingleNode(xpath), _doc);
	}

	public override XPathNavigator SelectSingleNode(string xpath, IXmlNamespaceResolver resolver)
	{
		return Wrap(_inner.SelectSingleNode(xpath, resolver), _doc);
	}

	public override XPathNavigator SelectSingleNode(XPathExpression expression)
	{
		return Wrap(_inner.SelectSingleNode(expression), _doc);
	}

	public override XPathNodeIterator Select(string xpath)
	{
		return InfoPathXPathNodeIterator.Wrap(_inner.Select(xpath), _doc);
	}

	public override XPathNodeIterator Select(string xpath, IXmlNamespaceResolver resolver)
	{
		return InfoPathXPathNodeIterator.Wrap(_inner.Select(xpath, resolver), _doc);
	}

	public override XPathNodeIterator Select(XPathExpression expr)
	{
		return InfoPathXPathNodeIterator.Wrap(_inner.Select(expr), _doc);
	}

	public override object Evaluate(string xpath)
	{
		return WrapUnknownObject(_inner.Evaluate(xpath), _doc);
	}

	public override object Evaluate(string xpath, IXmlNamespaceResolver resolver)
	{
		return WrapUnknownObject(_inner.Evaluate(xpath, resolver), _doc);
	}

	public override object Evaluate(XPathExpression expr)
	{
		return WrapUnknownObject(_inner.Evaluate(expr), _doc);
	}

	public override object Evaluate(XPathExpression expr, XPathNodeIterator context)
	{
		return WrapUnknownObject(_inner.Evaluate(expr, context), _doc);
	}

	public override bool Matches(XPathExpression expr)
	{
		return _inner.Matches(expr);
	}

	public override bool Matches(string xpath)
	{
		return _inner.Matches(xpath);
	}

	public override XPathNodeIterator SelectChildren(XPathNodeType type)
	{
		return InfoPathXPathNodeIterator.Wrap(_inner.SelectChildren(type), _doc);
	}

	public override XPathNodeIterator SelectChildren(string name, string namespaceURI)
	{
		return InfoPathXPathNodeIterator.Wrap(_inner.SelectChildren(name, namespaceURI), _doc);
	}

	public override XPathNodeIterator SelectAncestors(XPathNodeType type, bool matchSelf)
	{
		return InfoPathXPathNodeIterator.Wrap(_inner.SelectAncestors(type, matchSelf), _doc);
	}

	public override XPathNodeIterator SelectAncestors(string name, string namespaceURI, bool matchSelf)
	{
		return InfoPathXPathNodeIterator.Wrap(_inner.SelectAncestors(name, namespaceURI, matchSelf), _doc);
	}

	public override XPathNodeIterator SelectDescendants(XPathNodeType type, bool matchSelf)
	{
		return InfoPathXPathNodeIterator.Wrap(_inner.SelectDescendants(type, matchSelf), _doc);
	}

	public override XPathNodeIterator SelectDescendants(string name, string namespaceURI, bool matchSelf)
	{
		return InfoPathXPathNodeIterator.Wrap(_inner.SelectDescendants(name, namespaceURI, matchSelf), _doc);
	}

	public override XmlWriter PrependChild()
	{
		_doc.ThrowIfReadOnly(this);
		return InfoPathXmlWriter.Wrap(_inner.PrependChild(), _doc);
	}

	public override XmlWriter AppendChild()
	{
		_doc.ThrowIfReadOnly(this);
		return InfoPathXmlWriter.Wrap(_inner.AppendChild(), _doc);
	}

	public override XmlWriter InsertAfter()
	{
		_doc.ThrowIfReadOnly(this);
		return InfoPathXmlWriter.Wrap(_inner.InsertAfter(), _doc);
	}

	public override XmlWriter InsertBefore()
	{
		_doc.ThrowIfReadOnly(this);
		return InfoPathXmlWriter.Wrap(_inner.InsertBefore(), _doc);
	}

	public override XmlWriter CreateAttributes()
	{
		_doc.ThrowIfReadOnly(this);
		return InfoPathXmlWriter.Wrap(_inner.CreateAttributes(), _doc);
	}

	public override XmlWriter ReplaceRange(XPathNavigator lastSiblingToReplace)
	{
		_doc.ThrowIfReadOnly(this);
		XPathNavigator other = Clone();
		try
		{
			using (new DomEvents.AtomicEvent(_doc.DomEvents))
			{
				InfoPathXPathNavigator infoPathXPathNavigator = lastSiblingToReplace as InfoPathXPathNavigator;
				return InfoPathXmlWriter.Wrap(_inner.ReplaceRange((infoPathXPathNavigator != null) ? infoPathXPathNavigator._inner : lastSiblingToReplace), _doc);
			}
		}
		catch (ValidationException)
		{
			MoveTo(other);
			throw;
		}
	}

	public override void ReplaceSelf(XmlReader reader)
	{
		_doc.ThrowIfReadOnly(this);
		XPathNavigator other = Clone();
		try
		{
			using (new DomEvents.AtomicEvent(_doc.DomEvents))
			{
				_inner.ReplaceSelf(reader);
			}
		}
		catch (ValidationException)
		{
			MoveTo(other);
			throw;
		}
	}

	public override void ReplaceSelf(string newNode)
	{
		_doc.ThrowIfReadOnly(this);
		XPathNavigator other = Clone();
		try
		{
			using (new DomEvents.AtomicEvent(_doc.DomEvents))
			{
				_inner.ReplaceSelf(newNode);
			}
		}
		catch (ValidationException)
		{
			MoveTo(other);
			throw;
		}
	}

	public override void ReplaceSelf(XPathNavigator newNode)
	{
		_doc.ThrowIfReadOnly(this);
		XPathNavigator other = Clone();
		try
		{
			using (new DomEvents.AtomicEvent(_doc.DomEvents))
			{
				_inner.ReplaceSelf(newNode);
			}
		}
		catch (ValidationException)
		{
			MoveTo(other);
			throw;
		}
	}

	private XmlReader CreateContextReader(string xml, bool fromCurrentNode)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		XPathNavigator xPathNavigator = CreateNavigator();
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(NameTable);
		if (!fromCurrentNode)
		{
			xPathNavigator.MoveToParent();
		}
		if (xPathNavigator.MoveToFirstNamespace(XPathNamespaceScope.All))
		{
			do
			{
				xmlNamespaceManager.AddNamespace(xPathNavigator.LocalName, xPathNavigator.Value);
			}
			while (xPathNavigator.MoveToNextNamespace(XPathNamespaceScope.All));
		}
		XmlParserContext context = new XmlParserContext(NameTable, xmlNamespaceManager, null, XmlSpace.Default);
		XmlTextReader xmlTextReader = new XmlTextReader(xml, XmlNodeType.Element, context);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
		return xmlTextReader;
	}

	public override void AppendChild(string newChild)
	{
		_doc.ThrowIfReadOnly(this);
		_inner.AppendChild(newChild);
	}

	public override void AppendChild(XmlReader newChild)
	{
		_doc.ThrowIfReadOnly(this);
		_inner.AppendChild(newChild);
	}

	public override void AppendChild(XPathNavigator newChild)
	{
		_doc.ThrowIfReadOnly(this);
		_inner.AppendChild(newChild);
	}

	public override void PrependChild(string newChild)
	{
		_doc.ThrowIfReadOnly(this);
		_inner.PrependChild(newChild);
	}

	public override void PrependChild(XmlReader newChild)
	{
		_doc.ThrowIfReadOnly(this);
		_inner.PrependChild(newChild);
	}

	public override void PrependChild(XPathNavigator newChild)
	{
		_doc.ThrowIfReadOnly(this);
		_inner.PrependChild(newChild);
	}

	public override void InsertBefore(string newSibling)
	{
		_doc.ThrowIfReadOnly(this);
		_inner.InsertBefore(newSibling);
	}

	public override void InsertBefore(XmlReader newSibling)
	{
		_doc.ThrowIfReadOnly(this);
		_inner.InsertBefore(newSibling);
	}

	public override void InsertBefore(XPathNavigator newSibling)
	{
		_doc.ThrowIfReadOnly(this);
		_inner.InsertBefore(newSibling);
	}

	public override void InsertAfter(string newSibling)
	{
		_doc.ThrowIfReadOnly(this);
		_inner.InsertAfter(newSibling);
	}

	public override void InsertAfter(XmlReader newSibling)
	{
		_doc.ThrowIfReadOnly(this);
		_inner.InsertAfter(newSibling);
	}

	public override void InsertAfter(XPathNavigator newSibling)
	{
		_doc.ThrowIfReadOnly(this);
		_inner.InsertAfter(newSibling);
	}

	public override void DeleteRange(XPathNavigator lastSiblingToDelete)
	{
		_doc.ThrowIfReadOnly(this);
		using (new DomEvents.AtomicEvent(_doc.DomEvents))
		{
			InfoPathXPathNavigator infoPathXPathNavigator = lastSiblingToDelete as InfoPathXPathNavigator;
			_inner.DeleteRange((infoPathXPathNavigator != null) ? infoPathXPathNavigator._inner : lastSiblingToDelete);
		}
	}

	public override void DeleteSelf()
	{
		_doc.ThrowIfReadOnly(this);
		_inner.DeleteSelf();
	}

	public override void PrependChildElement(string prefix, string localName, string namespaceURI, string value)
	{
		_doc.ThrowIfReadOnly(this);
		_inner.PrependChildElement(prefix, localName, namespaceURI, value);
	}

	public override void AppendChildElement(string prefix, string localName, string namespaceURI, string value)
	{
		_doc.ThrowIfReadOnly(this);
		_inner.AppendChildElement(prefix, localName, namespaceURI, value);
	}

	public override void InsertElementBefore(string prefix, string localName, string namespaceURI, string value)
	{
		_doc.ThrowIfReadOnly(this);
		_inner.InsertElementBefore(prefix, localName, namespaceURI, value);
	}

	public override void InsertElementAfter(string prefix, string localName, string namespaceURI, string value)
	{
		_doc.ThrowIfReadOnly(this);
		_inner.InsertElementAfter(prefix, localName, namespaceURI, value);
	}

	public override void CreateAttribute(string prefix, string localName, string namespaceURI, string value)
	{
		_doc.ThrowIfReadOnly(this);
		_inner.CreateAttribute(prefix, localName, namespaceURI, value);
	}
}
