using System.Collections;
using System.Xml.XPath;

namespace Microsoft.SharePoint.Publishing;

internal class StringDataTableXPathIterator : XPathNodeIterator
{
	private StringDataTableXPathNavigator navigator;

	private bool madeFirstMove;

	private int index;

	private int count;

	public override XPathNavigator Current
	{
		get
		{
			if (!madeFirstMove)
			{
				return null;
			}
			return navigator;
		}
	}

	public override int CurrentPosition => index;

	public override int Count
	{
		get
		{
			checked
			{
				if (count == -1)
				{
					count = 0;
					StringDataTableXPathNavigator stringDataTableXPathNavigator = new StringDataTableXPathNavigator(navigator);
					if (madeFirstMove)
					{
						stringDataTableXPathNavigator.MoveToParent();
					}
					count = 0;
					if (stringDataTableXPathNavigator.MoveToFirstChild())
					{
						while (stringDataTableXPathNavigator.MoveToNext())
						{
							count++;
						}
					}
				}
				return count;
			}
		}
	}

	public StringDataTableXPathIterator(StringDataTableXPathNavigator nav)
	{
		navigator = new StringDataTableXPathNavigator(nav);
		count = -1;
	}

	public StringDataTableXPathIterator(StringDataTableXPathIterator flvi)
	{
		navigator = new StringDataTableXPathNavigator(flvi.navigator);
		madeFirstMove = flvi.madeFirstMove;
		index = flvi.index;
		count = flvi.count;
	}

	public override XPathNodeIterator Clone()
	{
		return new StringDataTableXPathIterator(this);
	}

	public override bool MoveNext()
	{
		checked
		{
			index++;
			if (madeFirstMove)
			{
				return navigator.MoveToNext();
			}
			madeFirstMove = true;
			return navigator.MoveToFirstChild();
		}
	}

	public override IEnumerator GetEnumerator()
	{
		return navigator.datatable.Rows.GetEnumerator();
	}
}
