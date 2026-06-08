using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ButtonSubmit : Button
{
	internal ButtonSubmit(EnhancedBinaryReader reader)
		: base(reader)
	{
	}

	internal sealed override KnownButtonTypes GetButtonType()
	{
		return KnownButtonTypes.ButtonSubmit;
	}

	internal ButtonSubmit(string id)
		: base(id)
	{
	}

	internal override void Click(Document document, XPathNavigator container)
	{
		document.ExecuteDefaultSubmitAction();
		document.WasSavedOrSubmitted = true;
	}

	internal override bool RequiresRoundTrip(Solution solution, out PostbackReason buttonPostbackReason)
	{
		buttonPostbackReason = PostbackReason.ButtonSubmit;
		return true;
	}
}
