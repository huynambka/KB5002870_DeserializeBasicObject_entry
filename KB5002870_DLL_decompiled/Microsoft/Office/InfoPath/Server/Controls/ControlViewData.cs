using System.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal struct ControlViewData
{
	internal string UnformattedValue;

	internal string FormattedValue;

	internal XPathNavigator SelectedValue;

	internal bool Unbound;

	internal bool Disabled;

	internal bool Signed;

	internal int RuntimeMultipleBinding;

	internal ControlViewDataExpando Expando;
}
