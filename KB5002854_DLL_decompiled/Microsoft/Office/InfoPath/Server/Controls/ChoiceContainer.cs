using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class ChoiceContainer : ContainerControl
{
	internal static ControlManifest ChoiceContainerManifest = ControlManifest.GetControlManifest("ChoiceContainer");

	internal override ControlManifest ControlManifest => ChoiceContainerManifest;

	internal override JavaScriptMenuGenerator.RenderStyle RenderStyle => JavaScriptMenuGenerator.RenderStyle.Choice;

	internal ChoiceContainer(Solution solution, XslElement element)
		: base(solution, element)
	{
	}

	protected override bool RenderMobileClientViewDataContent(MobileViewGenerationVisitor sender, XPathNavigator context, IRenderContext renderContext, string viewPosition, string currentViewPosition, AspxInfoPathControl aspxControl, MobileXmlFormView hostingForm, MobileControl mobileControl, int appliedConditionalFormatting)
	{
		return false;
	}
}
