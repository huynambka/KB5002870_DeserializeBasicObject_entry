using System.Collections.Generic;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal abstract class Event
{
	internal enum EventArgumentIndexType
	{
		EventSourceID1,
		EventSourceID2,
		EventResult
	}

	internal const int EventTypeCount = 36;

	internal const char EntrySeperator = ' ';

	internal const char FieldSeperator = ';';

	private char[] _seperators = new char[2] { ' ', ';' };

	internal abstract int NumberOfArguments { get; }

	internal abstract EventType Type { get; }

	internal abstract bool ChangesDocument { get; }

	internal virtual List<EventBindingInfo> GetEventBindingInfo(BindingServices bindingServices, Dictionary<InfoPathXmlDocument, string> dataObjectDocuments)
	{
		return null;
	}

	internal static List<EventBindingInfo> GetEventBindingInfoFromControl(BindingServices bindingServices, Dictionary<InfoPathXmlDocument, string> dataObjectDocuments, string controlId)
	{
		List<EventBindingInfo> list = new List<EventBindingInfo>();
		XPathNavigator nodeById = bindingServices.GetNodeById(controlId);
		list.Add(new EventBindingInfo(nodeById, dataObjectDocuments));
		return list;
	}

	internal static List<EventBindingInfo> GetEventBindingInfoFromSnippet(BindingServices bindingServices, Dictionary<InfoPathXmlDocument, string> dataObjectDocuments, string controlId, bool returnBindingNode)
	{
		List<EventBindingInfo> list = new List<EventBindingInfo>();
		XPathNavigator nodeById = bindingServices.GetNodeById(controlId);
		SnippetElement snippetElementById = bindingServices.GetSnippetElementById(controlId);
		if (snippetElementById.XmlToEdit != null && snippetElementById.XmlToEdit.Length == 1)
		{
			list.Add(new EventBindingInfo(nodeById, snippetElementById.XmlToEdit[0], dataObjectDocuments));
		}
		else
		{
			if (!returnBindingNode)
			{
				return null;
			}
			list.Add(new EventBindingInfo(nodeById, dataObjectDocuments));
		}
		return list;
	}

	internal bool TryParse(string eventLog, int startIndex, out int newStartIndex)
	{
		newStartIndex = startIndex;
		for (int i = 0; i < NumberOfArguments; i++)
		{
			if (startIndex >= eventLog.Length)
			{
				return false;
			}
			newStartIndex = eventLog.IndexOfAny(_seperators, startIndex);
			if (newStartIndex == -1 || ((i != NumberOfArguments - 1 || eventLog[newStartIndex] != ' ') && eventLog[newStartIndex] != ';'))
			{
				return false;
			}
			string text = eventLog.Substring(startIndex, newStartIndex - startIndex);
			if (i == 0 || i == 1 || i == 2)
			{
				text = HttpEncodingUtility.UrlPathDecode(text);
			}
			if (TryParseArgument(i, text))
			{
				newStartIndex++;
				startIndex = newStartIndex;
				continue;
			}
			return false;
		}
		if (eventLog[startIndex - 1] != ' ')
		{
			return false;
		}
		return true;
	}

	protected abstract bool TryParseArgument(int argumentIndex, string argument);

	internal void PlayEvent(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		document.Dirty = document.Dirty || ChangesDocument;
		Play(document, bindingServices, eventLogProcessor);
	}

	internal abstract void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor);
}
