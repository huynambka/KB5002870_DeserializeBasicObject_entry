using System.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.Binding;

internal interface IBindingContextContainer
{
	XPathNavigator ChildXmlContext { get; }
}
