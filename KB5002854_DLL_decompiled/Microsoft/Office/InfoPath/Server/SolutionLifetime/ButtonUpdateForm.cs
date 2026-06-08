using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ButtonUpdateForm : Button
{
	internal ButtonUpdateForm(EnhancedBinaryReader reader)
		: base(reader)
	{
	}

	internal sealed override KnownButtonTypes GetButtonType()
	{
		return KnownButtonTypes.ButtonUpdateForm;
	}

	internal ButtonUpdateForm(string id)
		: base(id)
	{
	}

	internal override void Click(Document document, XPathNavigator container)
	{
	}

	internal override bool RequiresRoundTrip(Solution solution, out PostbackReason buttonPostbackReason)
	{
		buttonPostbackReason = PostbackReason.ButtonUpdateForm;
		return true;
	}
}
