using System.Collections.Generic;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal struct EventBindingInfo
{
	private XPathNavigator _eventXPath;

	private ParsedXPath _eventParsedXPath;

	private string _dataObjectName;

	internal XPathNavigator EventXPath => _eventXPath;

	internal ParsedXPath EventParsedXPath => _eventParsedXPath;

	internal string DataObjectName => _dataObjectName;

	internal EventBindingInfo(XPathNavigator eventNavigatorNode, Dictionary<InfoPathXmlDocument, string> dataObjectDocuments)
	{
		_eventParsedXPath = null;
		_eventXPath = eventNavigatorNode.Clone();
		_dataObjectName = dataObjectDocuments[((IGetXmlDocument)eventNavigatorNode).OwningDocument];
	}

	internal EventBindingInfo(XPathNavigator eventNavigatorNode, XmlToEdit xmlToEdit, Dictionary<InfoPathXmlDocument, string> dataObjectDocuments)
	{
		_dataObjectName = dataObjectDocuments[((IGetXmlDocument)eventNavigatorNode).OwningDocument];
		_eventXPath = null;
		if (xmlToEdit == null)
		{
			_eventParsedXPath = null;
		}
		else
		{
			_eventParsedXPath = xmlToEdit.ItemXPath;
		}
	}
}
