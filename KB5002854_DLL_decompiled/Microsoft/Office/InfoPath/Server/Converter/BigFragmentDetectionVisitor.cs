using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class BigFragmentDetectionVisitor : AspxDepthFirstWalkingVisitor
{
	internal BigFragmentDetectionVisitor()
	{
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl control)
	{
		if (control.Control != null)
		{
			SnippetElement snippetElement = control.Control.SnippetElement;
			XmlToEdit[] xmlToEdit = snippetElement.XmlToEdit;
			XmlToEdit[] array = xmlToEdit;
			foreach (XmlToEdit xmlToEdit2 in array)
			{
				bool flag = false;
				foreach (Fragment fragment in xmlToEdit2.Fragments)
				{
					if (IsBigFragment(fragment))
					{
						snippetElement.SetRoundtripModelToRequired(PostbackReason.BigFragment);
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
		}
		base.VisitInfoPathControl(control);
	}

	private static bool IsBigFragment(Fragment fragment)
	{
		XPathNavigator fragmentXmlNode = fragment.GetFragmentXmlNode();
		XPathNavigator xPathNavigator = fragment.InnerFragmentXmlNode.Clone();
		if (!xPathNavigator.IsSamePosition(fragmentXmlNode))
		{
			XPathNavigator xPathNavigator2 = xPathNavigator.Clone();
			while (xPathNavigator2.MoveToPrevious())
			{
				if (!(xPathNavigator2.Name == xPathNavigator.Name) || !(xPathNavigator2.NamespaceURI == xPathNavigator.NamespaceURI))
				{
					return true;
				}
			}
			xPathNavigator2 = xPathNavigator.Clone();
			while (xPathNavigator2.MoveToNext())
			{
				if (!(xPathNavigator2.Name == xPathNavigator.Name) || !(xPathNavigator2.NamespaceURI == xPathNavigator.NamespaceURI))
				{
					return true;
				}
			}
			if (!xPathNavigator.MoveToParent())
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.GenericCorruptXsn);
			}
		}
		while (!xPathNavigator.IsSamePosition(fragmentXmlNode))
		{
			if (xPathNavigator.MoveToPrevious())
			{
				return true;
			}
			if (xPathNavigator.MoveToNext())
			{
				return true;
			}
			if (!xPathNavigator.MoveToParent())
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.GenericCorruptXsn);
			}
		}
		return false;
	}
}
