using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class OptionalContainer : ContainerControl
{
	internal static ControlManifest OptionalContainerManifest = ControlManifest.GetControlManifest("OptionalContainer");

	internal override ControlManifest ControlManifest => OptionalContainerManifest;

	internal override JavaScriptMenuGenerator.RenderStyle RenderStyle => JavaScriptMenuGenerator.RenderStyle.Optional;

	internal override bool HasMenuItems
	{
		get
		{
			SnippetElement parent = base.SnippetElement.Parent;
			if (parent.XmlToEdit != null)
			{
				return parent.XmlToEdit.Length > 0;
			}
			return false;
		}
	}

	internal OptionalContainer(Solution solution, XslElement element)
		: base(solution, element)
	{
	}

	protected override bool RenderMobileClientViewDataContent(MobileViewGenerationVisitor sender, XPathNavigator context, IRenderContext renderContext, string viewPosition, string currentViewPosition, AspxInfoPathControl aspxControl, MobileXmlFormView hostingForm, MobileControl mobileControl, int appliedConditionalFormatting)
	{
		return false;
	}
}
