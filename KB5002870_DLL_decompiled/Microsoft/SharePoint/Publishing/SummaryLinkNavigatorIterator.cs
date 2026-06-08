using System.Collections;
using System.Xml.XPath;

namespace Microsoft.SharePoint.Publishing;

internal class SummaryLinkNavigatorIterator : XPathNodeIterator
{
	private SummaryLinkNavigator navigator;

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
					SummaryLinkNavigator summaryLinkNavigator = new SummaryLinkNavigator(navigator);
					if (madeFirstMove)
					{
						summaryLinkNavigator.MoveToParent();
					}
					count = 0;
					if (summaryLinkNavigator.MoveToFirstChild())
					{
						while (summaryLinkNavigator.MoveToNext())
						{
							count++;
						}
					}
				}
				return count;
			}
		}
	}

	public SummaryLinkNavigatorIterator(SummaryLinkNavigator nav)
	{
		navigator = new SummaryLinkNavigator(nav);
		count = -1;
	}

	public SummaryLinkNavigatorIterator(SummaryLinkNavigatorIterator flvi)
	{
		navigator = new SummaryLinkNavigator(flvi.navigator);
		madeFirstMove = flvi.madeFirstMove;
		index = flvi.index;
		count = flvi.count;
	}

	public override XPathNodeIterator Clone()
	{
		return new SummaryLinkNavigatorIterator(this);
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
		return navigator.summaryLinks.GetEnumerator();
	}
}
