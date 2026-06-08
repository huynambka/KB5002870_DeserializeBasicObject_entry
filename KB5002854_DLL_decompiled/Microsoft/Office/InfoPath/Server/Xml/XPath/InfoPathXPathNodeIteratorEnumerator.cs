using System.Collections;
using System.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.Xml.XPath;

internal sealed class InfoPathXPathNodeIteratorEnumerator : IEnumerator
{
	private InfoPathXmlDocument _doc;

	private IEnumerator _inner;

	object IEnumerator.Current => InfoPathXPathNavigator.Wrap((XPathNavigator)_inner.Current, _doc);

	internal InfoPathXPathNodeIteratorEnumerator(IEnumerator inner, InfoPathXmlDocument doc)
	{
		_inner = inner;
		_doc = doc;
	}

	internal static InfoPathXPathNodeIteratorEnumerator Wrap(IEnumerator inner, InfoPathXmlDocument doc)
	{
		if (inner == null)
		{
			return null;
		}
		return new InfoPathXPathNodeIteratorEnumerator(inner, doc);
	}

	bool IEnumerator.MoveNext()
	{
		return _inner.MoveNext();
	}

	void IEnumerator.Reset()
	{
		_inner.Reset();
	}
}
