using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class ChoiceGroupContainer : ContainerControl
{
	internal static ControlManifest ChoiceGroupContainerManifest = ControlManifest.GetControlManifest("ChoiceGroupContainer");

	internal override ControlManifest ControlManifest => ChoiceGroupContainerManifest;

	internal ChoiceGroupContainer(Solution solution, XslElement element)
		: base(solution, element)
	{
	}

	protected override void RenderClientViewDataContainerContent(XPathNavigator context, IRenderContext renderContext, ScriptWriter writer)
	{
		if (base.SnippetElement.MultipleBindingClass == -1)
		{
			writer.WriteValue("-1");
		}
		else
		{
			writer.WriteValue(renderContext.MultipleBindingState.GetMultipleBindingClassId(context));
		}
	}

	protected override bool RenderMobileClientViewDataContent(MobileViewGenerationVisitor sender, XPathNavigator context, IRenderContext renderContext, string viewPosition, string currentViewPosition, AspxInfoPathControl aspxControl, MobileXmlFormView hostingForm, MobileControl mobileControl, int appliedConditionalFormatting)
	{
		return false;
	}

	internal override bool TryGetWidgetTabIndexFromSnippet(out int tabIndex)
	{
		tabIndex = -1;
		return true;
	}
}
