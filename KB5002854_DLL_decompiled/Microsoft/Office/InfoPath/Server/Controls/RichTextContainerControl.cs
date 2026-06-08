using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class RichTextContainerControl : ContainerControl
{
	private const string RichTextTemplateName = "RichTextContainer_Template";

	private const string RichTextPrintTemplateName = "RichTextContainer_PrintTemplate";

	internal static ControlManifest RichTextContainerControlManifest = ControlManifest.GetControlManifest("RichTextContainerControl");

	internal override ControlManifest ControlManifest => RichTextContainerControlManifest;

	internal override bool MapControl => false;

	internal override JavaScriptMenuGenerator.RenderStyle RenderStyle => JavaScriptMenuGenerator.RenderStyle.RichText;

	internal RichTextContainerControl(Solution solution, XslElement element)
		: base(solution, element, "RichTextContainer_Template", "RichTextContainer_PrintTemplate")
	{
	}

	internal override bool TryGetWidgetTabIndexFromSnippet(out int tabIndex)
	{
		if (base.SnippetElement.ChildSnippetElements[0].BaseControl is RichTextBox { TabIndex: not null } richTextBox)
		{
			tabIndex = richTextBox.TabIndex.Value;
			return true;
		}
		tabIndex = 0;
		return false;
	}
}
