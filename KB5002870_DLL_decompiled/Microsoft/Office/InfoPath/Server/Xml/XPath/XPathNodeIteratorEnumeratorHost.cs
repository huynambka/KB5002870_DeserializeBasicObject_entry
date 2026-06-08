using System.Collections;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.Xml.XPath;

internal sealed class XPathNodeIteratorEnumeratorHost : IEnumerator
{
	private Solution _solution;

	private IEnumerator _inner;

	object IEnumerator.Current => XPathNavigatorHost.Wrap((XPathNavigator)_inner.Current, _solution);

	internal XPathNodeIteratorEnumeratorHost(IEnumerator inner, Solution solution)
	{
		_inner = inner;
		_solution = solution;
	}

	internal static XPathNodeIteratorEnumeratorHost Wrap(IEnumerator inner, Solution solution)
	{
		if (inner == null)
		{
			return null;
		}
		return new XPathNodeIteratorEnumeratorHost(inner, solution);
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
