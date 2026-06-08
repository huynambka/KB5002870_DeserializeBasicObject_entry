using System.Collections;
using System.Xml.XPath;

namespace Microsoft.SharePoint.WebPartPages;

internal class TabularListNavigatorIterator : XPathNodeIterator
{
	private TabularListNavigator _nav;

	private bool _madeFirstMove;

	private int _index;

	private int _count;

	public override XPathNavigator Current
	{
		get
		{
			if (!_madeFirstMove)
			{
				return null;
			}
			return _nav;
		}
	}

	public override int CurrentPosition => _index;

	public override int Count
	{
		get
		{
			if (_count == -1)
			{
				_count = 0;
				TabularListNavigator tabularListNavigator = new TabularListNavigator(_nav);
				if (_madeFirstMove)
				{
					tabularListNavigator.MoveToParent();
				}
				_count = 0;
				if (tabularListNavigator.MoveToFirstChild())
				{
					while (tabularListNavigator.MoveToNext())
					{
						_count++;
					}
				}
			}
			return _count;
		}
	}

	public TabularListNavigatorIterator(TabularListNavigator nav)
	{
		_nav = new TabularListNavigator(nav);
		_count = -1;
	}

	public TabularListNavigatorIterator(TabularListNavigatorIterator flvi)
	{
		_nav = new TabularListNavigator(flvi._nav);
		_madeFirstMove = flvi._madeFirstMove;
		_index = flvi._index;
		_count = flvi._count;
	}

	public override XPathNodeIterator Clone()
	{
		return new TabularListNavigatorIterator(this);
	}

	public override bool MoveNext()
	{
		_index++;
		if (_madeFirstMove)
		{
			return _nav.MoveToNext();
		}
		_madeFirstMove = true;
		return _nav.MoveToFirstChild();
	}

	public override IEnumerator GetEnumerator()
	{
		return _nav._dataEnumeration.GetEnumerator();
	}
}
