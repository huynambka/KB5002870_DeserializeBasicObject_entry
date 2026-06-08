using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class LinkedPicture : PictureControl
{
	internal static ControlManifest LinkedPictureControlManifest = ControlManifest.GetControlManifest("LinkedPicture");

	internal override ControlManifest ControlManifest => LinkedPictureControlManifest;

	internal LinkedPicture(Solution solution, XslElement element)
		: base(solution, element)
	{
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		LinkedPicture linkedPicture = new LinkedPicture(solution, element);
		linkedPicture.Initialize(element, currentView, solution);
		XslAttribute attribute = element.GetAttribute("binding_secondary", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute != null)
		{
			linkedPicture.DynamicTitleXPath = solution.XPathManager.CreateXPath(attribute.GetValue(), element.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedControls, ConverterLogLocation.Create(element));
		}
		currentView.ConverterData.CalculatedControls.Add(linkedPicture);
		return linkedPicture;
	}
}
