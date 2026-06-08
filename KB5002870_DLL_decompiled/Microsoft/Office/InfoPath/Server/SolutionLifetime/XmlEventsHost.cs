using System;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class XmlEventsHost : XmlEvents, IBinarySerializable
{
	private EventManagerHost _eventsManager;

	private WeakReference _solution;

	private Solution Solution => (Solution)_solution.Target;

	private static Document CurrentDocument
	{
		get
		{
			if (GlobalStorage.HasFormId && Document.XmlForm is XmlFormHost { MainDocument: not null } xmlFormHost)
			{
				return xmlFormHost.MainDocument;
			}
			return null;
		}
	}

	public override XmlEvent this[string xpath]
	{
		get
		{
			Document currentDocument = CurrentDocument;
			if (currentDocument != null)
			{
				XmlFormHost.EnsureDocumentIsNotHostRestricted(currentDocument);
			}
			return ((XmlEvents)this)[xpath, ""];
		}
	}

	public override XmlEvent this[string xpath, string dataObjectName]
	{
		get
		{
			ParsedXPath parsedXPath = null;
			Document currentDocument = CurrentDocument;
			if (currentDocument != null)
			{
				XmlFormHost.EnsureDocumentIsNotHostRestricted(currentDocument);
			}
			if (!Solution.DataObjects.TryGetValue(dataObjectName, out var value))
			{
				throw OMExceptionManager.CreateInvalidDataObjectException(dataObjectName);
			}
			if (!value.ExternalOMUniqueXPathMappings.ContainsKey(xpath))
			{
				bool flag = false;
				if (!GlobalStorage.GetItem<bool>(GlobalItems.IsConversionInProgress))
				{
					throw OMExceptionManager.CreateEventHookupDifferentThanConversionException(xpath);
				}
				if (_eventsManager.AllowEventsHookup)
				{
					OMExceptionManager.ExecuteOMCallWithExceptions(delegate
					{
						parsedXPath = Solution.XPathManager.CreateXPath(xpath, Solution.XPathManager.XsfBasedNamespaceManager, ConverterLogId.ConverterXPathParsingFailedBusinessLogic, ConverterLogLocation.NoInformation());
					}, OMExceptionManager.XPathConversionExceptionFilter);
					if (!parsedXPath.IsXmlEventListenable)
					{
						throw OMExceptionManager.CreateInvalidXPathException(xpath);
					}
					value.ExternalOMSubscribers.Add(parsedXPath, new XmlEventExternal(_eventsManager, value.Solution, value.IsAuxDom));
					value.ExternalOMUniqueXPathMappings.Add(xpath, parsedXPath);
					value.SimpleXPathTracker.Add(parsedXPath);
					flag = true;
				}
				if (!flag)
				{
					throw OMExceptionManager.CreateEventBindingException("");
				}
			}
			else
			{
				parsedXPath = value.ExternalOMUniqueXPathMappings[xpath];
			}
			return (XmlEvent)(object)value.ExternalOMSubscribers[parsedXPath];
		}
	}

	internal DataObjects DataObjects => Solution.DataObjects;

	internal XmlEventsHost(EventManagerHost eventsManager, Solution solution)
	{
		_solution = new WeakReference(solution);
		_eventsManager = eventsManager;
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
	}
}
