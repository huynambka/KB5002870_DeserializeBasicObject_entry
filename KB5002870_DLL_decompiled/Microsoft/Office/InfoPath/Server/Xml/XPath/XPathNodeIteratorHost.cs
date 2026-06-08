using System;
using System.Collections;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.Xml.XPath;

internal sealed class XPathNodeIteratorHost : XPathNodeIterator, ICloneable, IEnumerable
{
	private Solution _solution;

	private InfoPathXPathNodeIterator _inner;

	public override XPathNavigator Current => XPathNavigatorHost.Wrap(_inner.Current, _solution);

	public override int CurrentPosition => _inner.CurrentPosition;

	public override int Count => _inner.Count;

	internal XPathNodeIteratorHost(XPathNodeIterator inner, Solution solution)
	{
		_inner = inner as InfoPathXPathNodeIterator;
		_solution = solution;
	}

	internal static XPathNodeIteratorHost Wrap(XPathNodeIterator inner, Solution solution)
	{
		if (inner == null)
		{
			return null;
		}
		if (inner is XPathNodeIteratorHost result)
		{
			return result;
		}
		return new XPathNodeIteratorHost(inner, solution);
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
		return XPathNodeIteratorEnumeratorHost.Wrap(((IEnumerable)_inner).GetEnumerator(), _solution);
	}

	public override XPathNodeIterator Clone()
	{
		return Wrap(_inner.Clone(), _solution);
	}

	public override bool MoveNext()
	{
		return _inner.MoveNext();
	}

	public override IEnumerator GetEnumerator()
	{
		return XPathNodeIteratorEnumeratorHost.Wrap(_inner.GetEnumerator(), _solution);
	}
}
