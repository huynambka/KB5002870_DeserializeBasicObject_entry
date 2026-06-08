using System.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class XsltCommandArgumentNodeIterator : XPathNodeIterator
{
	private XPathNavigator[] _nodesArray;

	private int _current;

	public override XPathNavigator Current
	{
		get
		{
			if (_current < Count)
			{
				return _nodesArray[_current];
			}
			return null;
		}
	}

	public override int CurrentPosition => _current;

	public override int Count => _nodesArray.Length;

	internal XsltCommandArgumentNodeIterator(XPathNavigator[] nodesArray)
	{
		_nodesArray = nodesArray;
		_current = -1;
	}

	internal XsltCommandArgumentNodeIterator(XPathNavigator[] nodesArray, int current)
	{
		_nodesArray = new XPathNavigator[nodesArray.Length];
		for (int i = 0; i < nodesArray.Length; i++)
		{
			_nodesArray[i] = nodesArray[i].Clone();
		}
		_current = current;
	}

	public override XPathNodeIterator Clone()
	{
		return new XsltCommandArgumentNodeIterator(_nodesArray, _current);
	}

	public override bool MoveNext()
	{
		if (_current + 1 >= Count)
		{
			return false;
		}
		_current++;
		return true;
	}
}
