using System;
using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class XmlEventsInternal
{
	private DataObject _dataObject;

	private Dictionary<string, ParsedXPath> _uniqueXPathMappings;

	private Dictionary<ParsedXPath, XmlEventInternal> _subscribersList;

	public XmlEventInternal this[string xpath]
	{
		get
		{
			if (!_uniqueXPathMappings.TryGetValue(xpath, out var value))
			{
				value = _dataObject.Solution.XPathManager.CreateXPath(xpath, _dataObject.Solution.XPathManager.XsfBasedNamespaceManager, ConverterLogId.ConverterXPathParsingFailedBusinessLogic, ConverterLogLocation.NoInformation());
				_subscribersList.Add(value, new XmlEventInternal());
				_uniqueXPathMappings.Add(xpath, value);
				_dataObject.SimpleXPathTracker.Add(value);
			}
			return _subscribersList[value];
		}
	}

	public XmlEventInternal this[int tokenId]
	{
		get
		{
			ParsedXPath parsedXPath = null;
			parsedXPath = _dataObject.Solution.XPathManager.DeserializeParsedXPathFromToken(tokenId);
			string expressionString = parsedXPath.ExpressionString;
			if (!_uniqueXPathMappings.TryGetValue(expressionString, out var value))
			{
				_subscribersList.Add(parsedXPath, new XmlEventInternal());
				_uniqueXPathMappings.Add(expressionString, parsedXPath);
				_dataObject.SimpleXPathTracker.Add(parsedXPath);
			}
			else
			{
				parsedXPath = value;
			}
			return _subscribersList[parsedXPath];
		}
	}

	internal Dictionary<ParsedXPath, XmlEventInternal> Subscribers => _subscribersList;

	internal XmlEventsInternal(DataObject dataObject)
	{
		_dataObject = dataObject;
		_uniqueXPathMappings = new Dictionary<string, ParsedXPath>(StringComparer.Ordinal);
		_subscribersList = new Dictionary<ParsedXPath, XmlEventInternal>();
	}
}
