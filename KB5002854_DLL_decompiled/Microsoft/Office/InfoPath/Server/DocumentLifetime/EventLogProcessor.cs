using System.Collections.Generic;
using System.Globalization;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventLogProcessor
{
	internal enum MapSnippetMode
	{
		UseStableIds,
		UseClientMappings
	}

	private Document _document;

	private EventLog _eventLog;

	private BindingServices _bindingServices;

	private XPathNavigator _documentRoot;

	private SnippetTree _snippet;

	private bool _validEventLog = true;

	internal bool ValidSoFar => _validEventLog;

	internal EventLogProcessor(Document document, EventLog eventLog, BindingServices bindingServices)
	{
		_document = document;
		_eventLog = eventLog;
		_bindingServices = bindingServices;
		_documentRoot = _document.MainXml.CreateNavigator();
		_snippet = document.CurrentView.Snippet;
	}

	internal static void BuildBindingMap(BindingServices bindingServices, SnippetTree snippet, XPathNavigator documentRoot, Document document)
	{
		SnippetElement snippetElement = snippet.ChildSnippetElements[0];
		XPathNodeIterator xPathNodeIterator = bindingServices.SelectNodes(documentRoot, snippetElement.BindingXPath);
		xPathNodeIterator.MoveNext();
		bindingServices.MapControl("V1", xPathNodeIterator.Current, snippetElement);
		SnippetElement snippetElement2 = snippetElement.ChildSnippetElements[0];
		MapSnippet(bindingServices, "V1" + "_" + snippetElement2.Id + 1, snippetElement2, xPathNodeIterator.Current, document, MapSnippetMode.UseStableIds);
	}

	internal void ExecuteLog(int expectedEventLogID)
	{
		BuildBindingMap(_bindingServices, _snippet, _documentRoot, _document);
		ValidateEventLog();
		if (_document.NumberOfPostbacks == 0)
		{
			PostbackSQMData.OnDocumentEditingSessionBegin();
		}
		_document.NumberOfPostbacks++;
		PostbackSQMData.ProcessPostbackSqm(_eventLog);
		int num = 0;
		while (num < _eventLog.Events.Count && _validEventLog)
		{
			Event obj = _eventLog.Events[num++];
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain && EventLog.IsMainProcessOnlyEvent(obj))
			{
				continue;
			}
			_document.CalculationsState.ResetStateOnEvent();
			_document.RulesState.ResetStateOnEvent();
			EventType type = obj.Type;
			if (type == EventType.StartEventLog)
			{
				EventLogStart eventLogStart = (EventLogStart)obj;
				_validEventLog = StartEventLog(eventLogStart.EventLogId, expectedEventLogID, _eventLog.Events);
				if (_validEventLog)
				{
					obj.PlayEvent(_document, _bindingServices, this);
					if (_eventLog.AfterStartEventLogCallback != null)
					{
						_eventLog.AfterStartEventLogCallback();
					}
				}
				else
				{
					ULS.SendTraceTag(1831891049u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Event log misatch: Client EventLodID: {0}, Server EventLogID: {1}", eventLogStart.EventLogId.ToString(CultureInfo.InstalledUICulture), expectedEventLogID.ToString(CultureInfo.InstalledUICulture));
				}
			}
			else
			{
				obj.PlayEvent(_document, _bindingServices, this);
				if (_eventLog.AfterViewSwitchEventCallback != null)
				{
					_eventLog.AfterViewSwitchEventCallback();
				}
			}
		}
		_document.CalculationsState.ResetStateOnEvent();
		_document.RulesState.ResetStateOnEvent();
	}

	private void ValidateEventLog()
	{
		EventType? eventType = null;
		_validEventLog = false;
		if (!(_eventLog.Events[0] is EventLogStart))
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.BadEventLog);
		}
		foreach (Event @event in _eventLog.Events)
		{
			if (eventType.HasValue)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ButtonEventNotFinalEventInEventLog);
			}
			if (@event.Type != EventType.Click && @event.Type != EventType.Close && @event.Type != EventType.DeleteListItem && @event.Type != EventType.EndSessionAndRefresh && @event.Type != EventType.Print && @event.Type != EventType.Save && @event.Type != EventType.ShowDialog && @event.Type != EventType.Submit && @event.Type != EventType.SwitchView)
			{
				continue;
			}
			if (@event.Type == EventType.Click)
			{
				EventClick eventClick = (EventClick)@event;
				if (eventClick.ValidateIfButtonRoundTrips(_document) && !_eventLog.ContainsCustomControlEvents)
				{
					eventType = @event.Type;
				}
			}
			else
			{
				eventType = @event.Type;
			}
		}
		_validEventLog = true;
	}

	internal void MapSnippetDynamically(string baseName, SnippetElement snippetElement, XPathNavigator contextNode)
	{
		MapSnippet(_bindingServices, baseName, snippetElement, contextNode, _document, MapSnippetMode.UseClientMappings);
	}

	internal static void MapSnippet(BindingServices bindingServices, string baseName, SnippetElement snippetElement, XPathNavigator contextNode, Document document, MapSnippetMode mappingMode)
	{
		bindingServices.MapControl(baseName, contextNode, snippetElement);
		foreach (SnippetElement childSnippetElement in snippetElement.ChildSnippetElements)
		{
			if (childSnippetElement.Type == SnippetEntryType.Unbindable || (childSnippetElement.BindingXPath == null && childSnippetElement.Type != SnippetEntryType.VirtualCollection))
			{
				continue;
			}
			switch (childSnippetElement.Type)
			{
			case SnippetEntryType.Single:
			{
				XPathNavigator xPathNavigator3 = bindingServices.SelectSingleNode(contextNode, childSnippetElement.BindingXPath);
				string baseName4 = baseName + "_" + childSnippetElement.Id;
				if (xPathNavigator3 != null)
				{
					MapSnippet(bindingServices, baseName4, childSnippetElement, xPathNavigator3, document, mappingMode);
				}
				MapSecondaryBinding(bindingServices, baseName4, childSnippetElement, contextNode);
				break;
			}
			case SnippetEntryType.SingleCollection:
			case SnippetEntryType.VirtualCollection:
			{
				XPathNavigator xPathNavigator2 = ((childSnippetElement.Type != SnippetEntryType.SingleCollection) ? contextNode.Clone() : bindingServices.SelectSingleNode(contextNode, childSnippetElement.BindingXPath));
				string text2 = baseName + "_" + childSnippetElement.Id;
				bindingServices.MapControl(text2, xPathNavigator2, childSnippetElement);
				SnippetElement snippetElement3 = childSnippetElement.ChildSnippetElements[0];
				string baseName3 = text2 + "_" + snippetElement3.Id + "1";
				MapSnippet(bindingServices, baseName3, snippetElement3, xPathNavigator2, document, mappingMode);
				break;
			}
			case SnippetEntryType.Repeating:
			{
				XPathNavigator xPathNavigator = bindingServices.SelectSingleNode(contextNode, childSnippetElement.BindingXPath);
				if (xPathNavigator == null && (childSnippetElement.XmlToEdit.Length != 1 || childSnippetElement.XmlToEdit[0].Component != XmlToEdit.ComponentType.TextList))
				{
					break;
				}
				int num = 1;
				string text = baseName + "_" + childSnippetElement.Id;
				bindingServices.MapControl(text, contextNode, childSnippetElement);
				if (childSnippetElement.ItemBindingXPath != null)
				{
					XPathNodeIterator xPathNodeIterator = bindingServices.SelectNodes(contextNode, childSnippetElement.ItemBindingXPath);
					SnippetElement snippetElement2 = childSnippetElement.ChildSnippetElements[0];
					while (xPathNodeIterator.MoveNext())
					{
						int num2 = ((mappingMode == MapSnippetMode.UseStableIds) ? document.GetStableId(xPathNodeIterator.Current) : num++);
						string baseName2 = text + "_" + snippetElement2.Id + num2.ToString(CultureInfo.InvariantCulture);
						MapSnippet(bindingServices, baseName2, snippetElement2, xPathNodeIterator.Current, document, mappingMode);
					}
				}
				break;
			}
			default:
				throw new InfoPathException("Unsupported snippet type");
			}
		}
	}

	private static void MapSecondaryBinding(BindingServices bindingServices, string baseName, SnippetElement snippetElement, XPathNavigator contextNode)
	{
		ParsedXPath secondaryBindingXPath = GetSecondaryBindingXPath(snippetElement.BaseControl);
		if (secondaryBindingXPath != null)
		{
			XPathNavigator xPathNavigator = bindingServices.SelectSingleNode(contextNode, secondaryBindingXPath);
			if (xPathNavigator != null)
			{
				bindingServices.MapControl(baseName + "_Secondary", xPathNavigator, snippetElement);
			}
		}
	}

	private static ParsedXPath GetSecondaryBindingXPath(BaseControl control)
	{
		if (control is HyperlinkBox hyperlinkBox)
		{
			return hyperlinkBox.DynamicSecondaryXPath;
		}
		if (control is LinkedPicture linkedPicture)
		{
			return linkedPicture.DynamicTitleXPath;
		}
		return null;
	}

	private static bool StartEventLog(int eventLogId, int expectedEventLogId, List<Event> events)
	{
		bool flag = eventLogId == expectedEventLogId;
		if (!flag && events.Count >= 2 && events[1] is EventSwitchView && eventLogId < expectedEventLogId)
		{
			flag = true;
		}
		return flag;
	}
}
