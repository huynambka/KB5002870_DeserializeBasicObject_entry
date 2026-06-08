using System;
using System.Collections;
using System.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.Xml.XPath;

internal sealed class InfoPathXPathNodeIterator : XPathNodeIterator, ICloneable, IEnumerable
{
	private InfoPathXmlDocument _doc;

	private XPathNodeIterator _inner;

	public override XPathNavigator Current => InfoPathXPathNavigator.Wrap(_inner.Current, _doc);

	public override int CurrentPosition => _inner.CurrentPosition;

	public override int Count => _inner.Count;

	internal InfoPathXPathNodeIterator(XPathNodeIterator inner, InfoPathXmlDocument doc)
	{
		_inner = inner;
		_doc = doc;
	}

	internal static InfoPathXPathNodeIterator Wrap(XPathNodeIterator inner, InfoPathXmlDocument doc)
	{
		if (inner == null)
		{
			return null;
		}
		return new InfoPathXPathNodeIterator(inner, doc);
	}

	public override string ToString()
	{
		return _inner.ToString();
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return InfoPathXPathNodeIteratorEnumerator.Wrap(((IEnumerable)_inner).GetEnumerator(), _doc);
	}

	public override XPathNodeIterator Clone()
	{
		return Wrap(_inner.Clone(), _doc);
	}

	public override bool MoveNext()
	{
		return _inner.MoveNext();
	}

	public override IEnumerator GetEnumerator()
	{
		return InfoPathXPathNodeIteratorEnumerator.Wrap(_inner.GetEnumerator(), _doc);
	}
}
