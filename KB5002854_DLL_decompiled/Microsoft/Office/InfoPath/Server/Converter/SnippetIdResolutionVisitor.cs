using System.Globalization;
using Microsoft.Office.InfoPath.Server.Binding;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class SnippetIdResolutionVisitor : AspxDepthFirstWalkingVisitor
{
	internal const string SnippetIdAttribute = "SnippetId";

	internal SnippetIdResolutionVisitor()
	{
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl control)
	{
		if (control.Control.SnippetElement == null)
		{
			base.VisitInfoPathControl(control);
			return;
		}
		SnippetElement snippetElement = control.Control.SnippetElement;
		control.Attributes.Add("SnippetId", snippetElement.SerializedId.ToString(CultureInfo.InvariantCulture));
		base.VisitInfoPathControl(control);
	}
}
