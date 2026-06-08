using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class Base64FragmentDetectionVisitors : ControlTreeVisitor
{
	private Base64NodeNamesTable _base64Nodes;

	internal Base64FragmentDetectionVisitors(Solution solution)
	{
		_base64Nodes = solution.Base64NodeNames;
	}

	internal override void VisitCollectionControl(CollectionControl control)
	{
		base.VisitCollectionControl(control);
		CheckSnippetForBase64NodesInFragment(control.SnippetElement);
	}

	private void CheckSnippetForBase64NodesInFragment(SnippetElement snippetElement)
	{
		XmlToEdit[] xmlToEdit = snippetElement.XmlToEdit;
		foreach (XmlToEdit xmlToEdit2 in xmlToEdit)
		{
			foreach (Fragment fragment in xmlToEdit2.Fragments)
			{
				if (IsPotentialBase64Fragment(fragment))
				{
					snippetElement.SetRoundtripModelToRequired(PostbackReason.BigFragment);
					return;
				}
			}
		}
	}

	private bool IsPotentialBase64Fragment(Fragment fragment)
	{
		return XmlUtils.TraverseNodes(fragment.GetFragmentXmlNode(), (XPathNavigator node) => !string.IsNullOrEmpty(node.Value) && _base64Nodes.Contains(node.LocalName, node.NamespaceURI));
	}
}
