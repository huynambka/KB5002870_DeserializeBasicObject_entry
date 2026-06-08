using System.Collections.Generic;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class MultipleBindingState
{
	private int _currentRuntimeMultipleBindingClass;

	private Dictionary<int, List<Tuple2<XPathNavigator, int>>> _multipleBindingClasses;

	private int _singleControlCounter;

	internal MultipleBindingState()
	{
		_multipleBindingClasses = new Dictionary<int, List<Tuple2<XPathNavigator, int>>>();
	}

	internal int GetSingleControlCounter()
	{
		return _singleControlCounter++;
	}

	internal int GetMultipleBindingClassId(XPathNavigator xPathNavigator)
	{
		int hashCode = XPathNavigator.NavigatorComparer.GetHashCode(xPathNavigator);
		if (_multipleBindingClasses.TryGetValue(hashCode, out var value))
		{
			foreach (Tuple2<XPathNavigator, int> item in value)
			{
				if (item.First.IsSamePosition(xPathNavigator))
				{
					return item.Second;
				}
			}
			_currentRuntimeMultipleBindingClass++;
			value.Add(new Tuple2<XPathNavigator, int>(xPathNavigator, _currentRuntimeMultipleBindingClass));
			return _currentRuntimeMultipleBindingClass;
		}
		value = new List<Tuple2<XPathNavigator, int>>();
		_currentRuntimeMultipleBindingClass++;
		value.Add(new Tuple2<XPathNavigator, int>(xPathNavigator, _currentRuntimeMultipleBindingClass));
		_multipleBindingClasses[hashCode] = value;
		return _currentRuntimeMultipleBindingClass;
	}
}
