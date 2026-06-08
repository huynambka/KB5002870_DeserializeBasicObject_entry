using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal abstract class XmlEventHostBase : XmlEvent
{
	internal abstract void FireChangingEvent(XPathNavigator sender, XmlEventArgsHost args);

	internal abstract void FireValidatingEvent(XPathNavigator sender, XmlValidatingEventArgsHost args, UserMessages userMessages);

	internal abstract void FireChangedEvent(XPathNavigator sender, XmlEventArgsHost args, Document document);
}
