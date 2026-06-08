using System;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class XmlUtils
{
	internal const string AttributeNameNil = "nil";

	internal static void RemoveXsiNil(XPathNavigator node)
	{
		XPathNavigator xPathNavigator = node.CreateNavigator();
		if (xPathNavigator.MoveToAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance"))
		{
			xPathNavigator.DeleteSelf();
		}
	}

	internal static void AddXsiNilToElementIfNillable(XPathNavigator element)
	{
		if (SchemaValidation.IsNillable(element))
		{
			XPathNavigator xPathNavigator = element.CreateNavigator();
			if (xPathNavigator.MoveToAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance"))
			{
				xPathNavigator.SetValue("true");
			}
			else
			{
				element.CreateAttribute("xsi", "nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
			}
		}
	}

	internal static bool TraverseNodes(XPathNavigator root, Predicate<XPathNavigator> action)
	{
		XPathNavigator xPathNavigator = root.Clone();
		do
		{
			if (action(xPathNavigator))
			{
				return true;
			}
			if (!xPathNavigator.MoveToFirstAttribute())
			{
				continue;
			}
			do
			{
				if (action(xPathNavigator))
				{
					return true;
				}
			}
			while (xPathNavigator.MoveToNextAttribute());
			xPathNavigator.MoveToParent();
		}
		while (xPathNavigator.MoveToFollowing(XPathNodeType.Element));
		return false;
	}
}
