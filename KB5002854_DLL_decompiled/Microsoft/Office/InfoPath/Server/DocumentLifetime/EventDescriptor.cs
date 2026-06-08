using System;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class EventDescriptor
{
	internal enum DestinationType
	{
		InternalClient,
		ExternalClient
	}

	private XmlEventHostBase _xmlEvent;

	private XPathNavigator _site;

	private EventArgs _args;

	private XPathExpression _xpath;

	private DestinationType _destination;

	internal XmlEventHostBase EventSource => _xmlEvent;

	internal XPathNavigator Site => _site;

	internal EventArgs XmlEventArgs => _args;

	internal XPathExpression XPathSelection => _xpath;

	internal DestinationType Destination => _destination;

	internal EventDescriptor(XmlEventHostBase eventSource, XPathNavigator nodeToNotify, EventArgs args, XPathExpression xpath, DestinationType destination)
	{
		_xmlEvent = eventSource;
		_site = nodeToNotify;
		_args = args;
		_xpath = xpath;
		_destination = destination;
	}
}
