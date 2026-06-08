using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.Xml.XPath;

internal sealed class XPathNavigatorHost : XPathNavigator, IXPathNavigable, ICloneable
{
	private Solution _solution;

	private InfoPathXPathNavigator _inner;

	public override XmlNameTable NameTable => _inner.NameTable;

	public override XmlSchemaType XmlType => _inner.XmlType;

	public override string Value => _inner.Value;

	public override object TypedValue => _inner.Value;

	public override Type ValueType => _inner.ValueType;

	public override bool ValueAsBoolean => _inner.ValueAsBoolean;

	public override DateTime ValueAsDateTime => _inner.ValueAsDateTime;

	public override double ValueAsDouble => _inner.ValueAsDouble;

	public override int ValueAsInt => _inner.ValueAsInt;

	public override long ValueAsLong => _inner.ValueAsLong;

	public override XPathNodeType NodeType => _inner.NodeType;

	public override string LocalName => _inner.LocalName;

	public override string Name => _inner.Name;

	public override string NamespaceURI => _inner.NamespaceURI;

	public override string Prefix => _inner.Prefix;

	public override string BaseURI => _inner.BaseURI;

	public override bool IsEmptyElement => _inner.IsEmptyElement;

	public override string XmlLang => _inner.XmlLang;

	public override object UnderlyingObject => null;

	public override bool HasAttributes => _inner.HasAttributes;

	public override bool HasChildren => _inner.HasChildren;

	public override IXmlSchemaInfo SchemaInfo => null;

	public override bool CanEdit => _inner.CanEdit;

	public override string OuterXml
	{
		get
		{
			return _inner.OuterXml;
		}
		set
		{
			OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
			{
				_inner.OuterXml = value;
			});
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
			Document parentDocument = _inner.OwningDocument.GetParentDocument();
			OMSecurityContext.ExecuteOMCall(parentDocument, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
			{
				_inner.InnerXml = value;
			});
		}
	}

	internal XPathNavigatorHost(XPathNavigator inner, Solution soln)
	{
		_solution = soln;
		_inner = inner as InfoPathXPathNavigator;
	}

	internal static XPathNavigatorHost Wrap(XPathNavigator inner, Solution soln)
	{
		if (inner == null)
		{
			return null;
		}
		if (inner is XPathNavigatorHost result)
		{
			return result;
		}
		return new XPathNavigatorHost(inner, soln);
	}

	internal static XPathNavigator UnWrap(XPathNavigator outer)
	{
		if (!(outer is XPathNavigatorHost xPathNavigatorHost))
		{
			return outer;
		}
		return xPathNavigatorHost._inner;
	}

	internal static object WrapUnknownObject(object unknown, Solution soln)
	{
		if (unknown is string || unknown is double || unknown is bool)
		{
			return unknown;
		}
		if (unknown is XPathNodeIterator xPathNodeIterator)
		{
			if (xPathNodeIterator is XPathNodeIteratorHost)
			{
				return xPathNodeIterator;
			}
			return XPathNodeIteratorHost.Wrap(xPathNodeIterator, soln);
		}
		if (unknown is XPathNavigator xPathNavigator)
		{
			if (unknown is XPathNavigatorHost)
			{
				return xPathNavigator;
			}
			return Wrap(xPathNavigator, soln);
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
		return _inner.ValueAs(returnType);
	}

	public override object ValueAs(Type returnType, IXmlNamespaceResolver nsResolver)
	{
		return _inner.ValueAs(returnType, nsResolver);
	}

	public override void SetValue(string value)
	{
		Document parentDocument = _inner.OwningDocument.GetParentDocument();
		OMSecurityContext.ExecuteOMCall(parentDocument, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.SetValue(value);
		});
	}

	public override void SetTypedValue(object value)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.SetTypedValue(value);
		});
	}

	public override XPathNavigator Clone()
	{
		XPathNavigator navigator = null;
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			navigator = Wrap(_inner.Clone(), _solution);
		});
		return navigator;
	}

	public override XmlReader ReadSubtree()
	{
		XmlReader reader = null;
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			reader = _inner.ReadSubtree();
		});
		return reader;
	}

	public override void WriteSubtree(XmlWriter writer)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteSubtree(writer);
		});
	}

	public override string GetAttribute(string localName, string namespaceURI)
	{
		string attributeValue = string.Empty;
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			attributeValue = _inner.GetAttribute(localName, namespaceURI);
		});
		return attributeValue;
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
		string namespaceValue = string.Empty;
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			namespaceValue = _inner.GetNamespace(name);
		});
		return namespaceValue;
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
		XPathNavigatorHost xPathNavigatorHost = other as XPathNavigatorHost;
		return _inner.MoveTo((xPathNavigatorHost != null) ? xPathNavigatorHost._inner : other);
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
		XPathNavigatorHost xPathNavigatorHost = end as XPathNavigatorHost;
		return _inner.MoveToFollowing(localName, namespaceURI, (xPathNavigatorHost != null) ? xPathNavigatorHost._inner : end);
	}

	public override bool MoveToFollowing(XPathNodeType type)
	{
		return _inner.MoveToFollowing(type);
	}

	public override bool MoveToFollowing(XPathNodeType type, XPathNavigator end)
	{
		XPathNavigatorHost xPathNavigatorHost = end as XPathNavigatorHost;
		return _inner.MoveToFollowing(type, (xPathNavigatorHost != null) ? xPathNavigatorHost._inner : end);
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
		XPathNavigatorHost xPathNavigatorHost = other as XPathNavigatorHost;
		return _inner.IsSamePosition((xPathNavigatorHost != null) ? xPathNavigatorHost._inner : other);
	}

	public override bool IsDescendant(XPathNavigator other)
	{
		XPathNavigatorHost xPathNavigatorHost = other as XPathNavigatorHost;
		return _inner.IsDescendant((xPathNavigatorHost != null) ? xPathNavigatorHost._inner : other);
	}

	public override XmlNodeOrder ComparePosition(XPathNavigator other)
	{
		XPathNavigatorHost xPathNavigatorHost = other as XPathNavigatorHost;
		return _inner.ComparePosition((xPathNavigatorHost != null) ? xPathNavigatorHost._inner : other);
	}

	public override bool CheckValidity(XmlSchemaSet schemas, ValidationEventHandler validationEventHandler)
	{
		throw new NotSupportedException();
	}

	public override XPathExpression Compile(string xpath)
	{
		return _inner.Compile(xpath);
	}

	public override XPathNavigator SelectSingleNode(string xpath)
	{
		return Wrap(_inner.SelectSingleNode(xpath), _solution);
	}

	public override XPathNavigator SelectSingleNode(string xpath, IXmlNamespaceResolver resolver)
	{
		return Wrap(_inner.SelectSingleNode(xpath, resolver), _solution);
	}

	public override XPathNavigator SelectSingleNode(XPathExpression expression)
	{
		return Wrap(_inner.SelectSingleNode(expression), _solution);
	}

	public override XPathNodeIterator Select(string xpath)
	{
		return XPathNodeIteratorHost.Wrap(_inner.Select(xpath), _solution);
	}

	public override XPathNodeIterator Select(string xpath, IXmlNamespaceResolver resolver)
	{
		return XPathNodeIteratorHost.Wrap(_inner.Select(xpath, resolver), _solution);
	}

	public override XPathNodeIterator Select(XPathExpression expr)
	{
		return XPathNodeIteratorHost.Wrap(_inner.Select(expr), _solution);
	}

	public override object Evaluate(string xpath)
	{
		return WrapUnknownObject(_inner.Evaluate(xpath), _solution);
	}

	public override object Evaluate(string xpath, IXmlNamespaceResolver resolver)
	{
		return WrapUnknownObject(_inner.Evaluate(xpath, resolver), _solution);
	}

	public override object Evaluate(XPathExpression expr)
	{
		return WrapUnknownObject(_inner.Evaluate(expr), _solution);
	}

	public override object Evaluate(XPathExpression expr, XPathNodeIterator context)
	{
		return WrapUnknownObject(_inner.Evaluate(expr, context), _solution);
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
		return XPathNodeIteratorHost.Wrap(_inner.SelectChildren(type), _solution);
	}

	public override XPathNodeIterator SelectChildren(string name, string namespaceURI)
	{
		return XPathNodeIteratorHost.Wrap(_inner.SelectChildren(name, namespaceURI), _solution);
	}

	public override XPathNodeIterator SelectAncestors(XPathNodeType type, bool matchSelf)
	{
		return XPathNodeIteratorHost.Wrap(_inner.SelectAncestors(type, matchSelf), _solution);
	}

	public override XPathNodeIterator SelectAncestors(string name, string namespaceURI, bool matchSelf)
	{
		return XPathNodeIteratorHost.Wrap(_inner.SelectAncestors(name, namespaceURI, matchSelf), _solution);
	}

	public override XPathNodeIterator SelectDescendants(XPathNodeType type, bool matchSelf)
	{
		return XPathNodeIteratorHost.Wrap(_inner.SelectDescendants(type, matchSelf), _solution);
	}

	public override XPathNodeIterator SelectDescendants(string name, string namespaceURI, bool matchSelf)
	{
		return XPathNodeIteratorHost.Wrap(_inner.SelectDescendants(name, namespaceURI, matchSelf), _solution);
	}

	public override XmlWriter PrependChild()
	{
		XmlWriter writer = null;
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			writer = XmlWriterHost.Wrap(_inner.PrependChild(), _solution);
		});
		return writer;
	}

	public override XmlWriter AppendChild()
	{
		XmlWriter writer = null;
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			writer = XmlWriterHost.Wrap(_inner.AppendChild(), _solution);
		});
		return writer;
	}

	public override XmlWriter InsertAfter()
	{
		XmlWriter writer = null;
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			writer = XmlWriterHost.Wrap(_inner.InsertAfter(), _solution);
		});
		return writer;
	}

	public override XmlWriter InsertBefore()
	{
		XmlWriterHost writer = null;
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			writer = XmlWriterHost.Wrap(_inner.InsertBefore(), _solution);
		});
		return writer;
	}

	public override XmlWriter CreateAttributes()
	{
		XmlWriter writer = null;
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			writer = XmlWriterHost.Wrap(_inner.CreateAttributes(), _solution);
		});
		return writer;
	}

	public override XmlWriter ReplaceRange(XPathNavigator lastSiblingToReplace)
	{
		XPathNavigatorHost wrappedNavigator = lastSiblingToReplace as XPathNavigatorHost;
		XmlWriter writer = null;
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			writer = XmlWriterHost.Wrap(_inner.ReplaceRange((wrappedNavigator != null) ? wrappedNavigator._inner : lastSiblingToReplace), _solution);
		});
		return writer;
	}

	public override void ReplaceSelf(XmlReader reader)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.ReplaceSelf(reader);
		});
	}

	public override void ReplaceSelf(string newNode)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.ReplaceSelf(newNode);
		});
	}

	public override void ReplaceSelf(XPathNavigator newNode)
	{
		XPathNavigatorHost wrappedNavigator = newNode as XPathNavigatorHost;
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.ReplaceSelf((wrappedNavigator != null) ? wrappedNavigator._inner : newNode);
		});
	}

	public override void AppendChild(string newChild)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.AppendChild(newChild);
		});
	}

	public override void AppendChild(XmlReader newChild)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.AppendChild(newChild);
		});
	}

	public override void AppendChild(XPathNavigator newChild)
	{
		XPathNavigatorHost wrappedNavigator = newChild as XPathNavigatorHost;
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.AppendChild((wrappedNavigator != null) ? wrappedNavigator._inner : newChild);
		});
	}

	public override void PrependChild(string newChild)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.PrependChild(newChild);
		});
	}

	public override void PrependChild(XmlReader newChild)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.PrependChild(newChild);
		});
	}

	public override void PrependChild(XPathNavigator newChild)
	{
		XPathNavigatorHost wrappedNavigator = newChild as XPathNavigatorHost;
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.PrependChild((wrappedNavigator != null) ? wrappedNavigator._inner : newChild);
		});
	}

	public override void InsertBefore(string newSibling)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.InsertBefore(newSibling);
		});
	}

	public override void InsertBefore(XmlReader newSibling)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.InsertBefore(newSibling);
		});
	}

	public override void InsertBefore(XPathNavigator newSibling)
	{
		XPathNavigatorHost wrappedNavigator = newSibling as XPathNavigatorHost;
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.InsertBefore((wrappedNavigator != null) ? wrappedNavigator._inner : newSibling);
		});
	}

	public override void InsertAfter(string newSibling)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.InsertAfter(newSibling);
		});
	}

	public override void InsertAfter(XmlReader newSibling)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.InsertAfter(newSibling);
		});
	}

	public override void InsertAfter(XPathNavigator newSibling)
	{
		XPathNavigatorHost wrappedNavigator = newSibling as XPathNavigatorHost;
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.InsertAfter((wrappedNavigator != null) ? wrappedNavigator._inner : newSibling);
		});
	}

	public override void DeleteRange(XPathNavigator lastSiblingToDelete)
	{
		XPathNavigatorHost wrappedNavigator = lastSiblingToDelete as XPathNavigatorHost;
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.DeleteRange((wrappedNavigator != null) ? wrappedNavigator._inner : lastSiblingToDelete);
		});
	}

	public override void DeleteSelf()
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.DeleteSelf();
		});
	}

	public override void PrependChildElement(string prefix, string localName, string namespaceURI, string value)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.PrependChildElement(prefix, localName, namespaceURI, value);
		});
	}

	public override void AppendChildElement(string prefix, string localName, string namespaceURI, string value)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.AppendChildElement(prefix, localName, namespaceURI, value);
		});
	}

	public override void InsertElementBefore(string prefix, string localName, string namespaceURI, string value)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.InsertElementBefore(prefix, localName, namespaceURI, value);
		});
	}

	public override void InsertElementAfter(string prefix, string localName, string namespaceURI, string value)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.InsertElementAfter(prefix, localName, namespaceURI, value);
		});
	}

	public override void CreateAttribute(string prefix, string localName, string namespaceURI, string value)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.CreateAttribute(prefix, localName, namespaceURI, value);
		});
	}
}
