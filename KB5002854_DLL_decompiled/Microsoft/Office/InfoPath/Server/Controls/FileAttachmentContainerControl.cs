using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class FileAttachmentContainerControl : ContainerControl
{
	private const string FileAttachmentTemplateName = "FileAttachmentContainer_Template";

	private const string FileAttachmentPrintTemplateName = "FileAttachmentContainer_PrintTemplate";

	internal static ControlManifest FileAttachmentContainerControlManifest = ControlManifest.GetControlManifest("FileAttachmentContainerControl");

	internal override ControlManifest ControlManifest => FileAttachmentContainerControlManifest;

	internal override bool MapControl => false;

	internal override JavaScriptMenuGenerator.RenderStyle RenderStyle => JavaScriptMenuGenerator.RenderStyle.FileAttachment;

	internal override bool HasMenuItems => !base.SnippetElement.ChildSnippetElements[0].BaseControl.DisableEditing;

	internal override bool UseTitleInWrappingElements => false;

	internal FileAttachmentContainerControl(Solution solution, XslElement element)
		: base(solution, element, "FileAttachmentContainer_Template", "FileAttachmentContainer_PrintTemplate")
	{
	}

	protected override string GenerateValueForProcessing(ControlViewData controlViewData)
	{
		return "";
	}

	protected override string ProcessXmlValueForControl(string xmlValue)
	{
		return "";
	}

	internal override bool GetIsWrappingHtmlElementBlock()
	{
		return false;
	}

	internal override bool TryGetWidgetTabIndexFromSnippet(out int tabIndex)
	{
		if (base.SnippetElement.ChildSnippetElements[0].BaseControl is FileAttachment { TabIndex: not null } fileAttachment)
		{
			tabIndex = fileAttachment.TabIndex.Value;
			return true;
		}
		tabIndex = 0;
		return false;
	}
}
