using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class MathFunctionIterator : XPathNodeIterator
{
	private List<XPathNavigator> _items;

	private int _index;

	public override XPathNavigator Current
	{
		get
		{
			if (_index < 0 || _index >= _items.Count)
			{
				return null;
			}
			return _items[_index].Clone();
		}
	}

	public override int CurrentPosition => _index + 1;

	public override int Count => _items.Count;

	internal MathFunctionIterator(List<XPathNavigator> items)
	{
		_items = items;
		_index = -1;
	}

	internal MathFunctionIterator(List<XPathNavigator> items, int index)
	{
		_items = new List<XPathNavigator>(items.Count);
		for (int i = 0; i < items.Count; i++)
		{
			_items.Add(items[i].Clone());
		}
		_index = index;
	}

	internal static XPathNodeIterator CreateEmpty()
	{
		return new MathFunctionIterator(new List<XPathNavigator>(0));
	}

	internal static XPathNodeIterator CreateOnValue(string value, XPathNavigator context)
	{
		XmlDocument xmlDocument;
		if (context is IGetXmlDocument getXmlDocument)
		{
			xmlDocument = getXmlDocument.OwningDocument;
		}
		else
		{
			context = context.Clone();
			context.MoveToRoot();
			xmlDocument = (XmlDocument)context.UnderlyingObject;
		}
		XmlDocumentFragment xmlDocumentFragment = xmlDocument.CreateDocumentFragment();
		XPathNavigator xPathNavigator = GenericUtils.AppendChild(xmlDocumentFragment.CreateNavigator(), "<a/>");
		xPathNavigator.SetValue(value);
		xPathNavigator.MoveToFirstChild();
		xPathNavigator.Clone().DeleteSelf();
		List<XPathNavigator> list = new List<XPathNavigator>(1);
		list.Add(xPathNavigator);
		return new MathFunctionIterator(list);
	}

	public override XPathNodeIterator Clone()
	{
		return new MathFunctionIterator(_items, _index);
	}

	public override bool MoveNext()
	{
		if (_index + 1 < _items.Count)
		{
			_index++;
			return true;
		}
		return false;
	}
}
