using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.InfoPath.Server.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class XmlNotificationManager
{
	private enum XmlEventType
	{
		Changing,
		Validating,
		Changed
	}

	private enum Pass
	{
		FirstPassDeletes,
		SecondPassInsertsAndChanges
	}

	private const int MaxReentrantCalls = 17;

	private XmlEventsHost _externalXmlEventsManager;

	private Document _document;

	private int _reentracyCount;

	private bool _enableExternalEvents;

	private bool _listeningEnabled;

	private EventHandler<DomEvents.DomEventArgs> _afterHandler;

	private Dictionary<InfoPathXmlDocument, DataObject> _attachedDocuments;

	private static readonly Pass[] passes = new Pass[2]
	{
		Pass.FirstPassDeletes,
		Pass.SecondPassInsertsAndChanges
	};

	internal bool EnableExternalEvents
	{
		get
		{
			return _enableExternalEvents;
		}
		set
		{
			_enableExternalEvents = value;
		}
	}

	internal XmlNotificationManager(XmlEventsHost externalXmlEventsManager, Document currentDocument)
	{
		_externalXmlEventsManager = externalXmlEventsManager;
		_document = currentDocument;
		_attachedDocuments = new Dictionary<InfoPathXmlDocument, DataObject>();
		_afterHandler = NodeChangedHandler;
		Connect();
		_enableExternalEvents = true;
		_listeningEnabled = true;
	}

	internal void Connect()
	{
		DataObject dataObject = _document.DataObjects[""];
		AttachDocument(dataObject);
	}

	internal void Disconnect()
	{
		if (_attachedDocuments == null)
		{
			return;
		}
		foreach (DataObject value in _attachedDocuments.Values)
		{
			DetachDocument(value);
		}
		_attachedDocuments.Clear();
	}

	internal void AttachDocument(DataObject dataObject)
	{
		if (!IsAttached(dataObject))
		{
			InfoPathXmlDocument xml = dataObject.Xml;
			_attachedDocuments.Add(xml, dataObject);
			xml.DomEvents.AfterChangeListeners += _afterHandler;
			SimpleXPathTracker simpleXPathTracker = xml.DomEvents.SimpleXPathTracker;
			if (simpleXPathTracker == null && dataObject.SolutionDataObject.SimpleXPathTracker.Enabled)
			{
				simpleXPathTracker = new SimpleXPathTracker(dataObject.SolutionDataObject.SimpleXPathTracker, xml);
				xml.DomEvents.SimpleXPathTracker = simpleXPathTracker;
			}
		}
	}

	internal void DetachDocument(DataObject dataObject)
	{
		if (IsAttached(dataObject))
		{
			InfoPathXmlDocument xml = dataObject.Xml;
			xml.DomEvents.AfterChangeListeners -= _afterHandler;
			_attachedDocuments.Remove(xml);
		}
	}

	internal bool IsAttached(DataObject dataObject)
	{
		return _attachedDocuments.ContainsValue(dataObject);
	}

	internal void ValidateOnLoad(XmlDocument document)
	{
		XPathNavigator xPathNavigator = document.CreateNavigator();
		xPathNavigator.MoveToRoot();
		List<DomEvents.DomEventInfo> list = new List<DomEvents.DomEventInfo>(1);
		list.Add(new DomEvents.DomEventInfo(document, new XmlNodeChangedEventArgs(document, null, null, null, null, XmlNodeChangedAction.Insert), DomEvents.AtomicEvent.Event.Unspecified));
		DataObject dataObject = _attachedDocuments[(InfoPathXmlDocument)document];
		List<SortedList> list2 = BuildNotifiersList(dataObject, list, validateOnLoad: true);
		SortedList sortedList = list2[0];
		using (new InfoPathXmlDocument.ReadOnly(document, readOnly: true))
		{
			for (int num = sortedList.Count - 1; num >= 0; num--)
			{
				List<EventDescriptor> list3 = sortedList.GetByIndex(num) as List<EventDescriptor>;
				foreach (EventDescriptor item in list3)
				{
					XmlEventArgsHost args = null;
					switch (item.Destination)
					{
					case EventDescriptor.DestinationType.InternalClient:
						args = new XmlEventArgsInternal((XmlOperation)0, item.Site, undoRedo: false, item.XPathSelection, _document);
						break;
					case EventDescriptor.DestinationType.ExternalClient:
						continue;
					}
					item.EventSource.FireChangingEvent(item.Site, args);
				}
			}
			for (int num2 = sortedList.Count - 1; num2 >= 0; num2--)
			{
				List<EventDescriptor> list4 = sortedList.GetByIndex(num2) as List<EventDescriptor>;
				foreach (EventDescriptor item2 in list4)
				{
					XmlValidatingEventArgsHost xmlValidatingEventArgsHost = null;
					switch (item2.Destination)
					{
					case EventDescriptor.DestinationType.ExternalClient:
						xmlValidatingEventArgsHost = new XmlValidatingEventArgsHost((XmlOperation)0, item2.Site, undoRedo: false, item2.XPathSelection, _document);
						break;
					case EventDescriptor.DestinationType.InternalClient:
						xmlValidatingEventArgsHost = new ValidatingEventArgsInternal((XmlOperation)0, item2.Site, undoRedo: false, item2.XPathSelection, _document);
						break;
					}
					PrepareErrorBoardForCodeErrors((XmlEventArgs)(object)xmlValidatingEventArgsHost);
					item2.EventSource.FireValidatingEvent(item2.Site, xmlValidatingEventArgsHost, _document.UserMessages);
				}
			}
		}
		for (int num3 = sortedList.Count - 1; num3 >= 0; num3--)
		{
			List<EventDescriptor> list5 = sortedList.GetByIndex(num3) as List<EventDescriptor>;
			foreach (EventDescriptor item3 in list5)
			{
				XmlEventArgsHost args2 = null;
				switch (item3.Destination)
				{
				case EventDescriptor.DestinationType.InternalClient:
					args2 = new XmlEventArgsInternal((XmlOperation)0, item3.Site, undoRedo: false, item3.XPathSelection, _document);
					break;
				case EventDescriptor.DestinationType.ExternalClient:
					continue;
				}
				item3.EventSource.FireChangedEvent(item3.Site, args2, _document);
			}
		}
	}

	private void NodeChangedHandler(object sender, DomEvents.DomEventArgs e)
	{
		InfoPathXmlDocument document = e.Document;
		List<DomEvents.DomEventInfo> changes = e.Changes;
		if (!_listeningEnabled || _document.IsDocumentInMode(DocumentMode.VersionUpgrade))
		{
			return;
		}
		try
		{
			_reentracyCount++;
			if (_reentracyCount > 17)
			{
				Monitoring.LogEventTag(1831892072u, MonitoringEvent.IpfsBusinessLogicExceededReentrantCount, _document.Solution);
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.MaxReentrantCalls);
			}
			DataObject dataObject = _attachedDocuments[document];
			if (dataObject == null)
			{
				ULS.SendTraceTag(1831892074u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "Unknown auxdom");
			}
			if (!dataObject.IsAuxDom)
			{
				foreach (DomEvents.DomEventInfo item in changes)
				{
					DoSchemaValidation(item.EventArgs);
				}
			}
			else if (_attachedDocuments.ContainsKey(e.Document))
			{
				_document.DataAdapters[dataObject.Name].DataChangedThisPostback = true;
			}
			FireEvents(dataObject, changes);
		}
		catch (ValidationException)
		{
			_document.RejectChanges();
			throw;
		}
		finally
		{
			_reentracyCount--;
		}
	}

	private List<SortedList> BuildNotifiersList(DataObject dataObject, List<DomEvents.DomEventInfo> changes, bool validateOnLoad)
	{
		List<SortedList> list = new List<SortedList>(changes.Count);
		List<SortedList> list2 = new List<SortedList>(changes.Count);
		bool flag = false;
		foreach (DomEvents.DomEventInfo change in changes)
		{
			if (change.EventArgs.Action == XmlNodeChangedAction.Remove)
			{
				flag = true;
			}
			list.Add(null);
			list2.Add(null);
		}
		try
		{
			for (int i = 0; i < passes.Length; i++)
			{
				if (passes[i] == Pass.FirstPassDeletes)
				{
					if (!flag)
					{
						continue;
					}
					try
					{
						_listeningEnabled = false;
						dataObject.Xml.DomChangeTracking.RejectChanges();
					}
					finally
					{
						_listeningEnabled = true;
					}
				}
				for (int j = 0; j < changes.Count; j++)
				{
					DomEvents.DomEventInfo domEventInfo = changes[j];
					if ((passes[i] == Pass.FirstPassDeletes && domEventInfo.EventArgs.Action != XmlNodeChangedAction.Remove) || (passes[i] == Pass.SecondPassInsertsAndChanges && domEventInfo.EventArgs.Action == XmlNodeChangedAction.Remove))
					{
						continue;
					}
					XPathNavigator nodeChanged = domEventInfo.EventArgs.Node.CreateNavigator();
					bool includeDescendants = domEventInfo.EventArgs.Action != XmlNodeChangedAction.Change;
					SortedList sortedList = new SortedList(GenericUtils.NavigatorComparer);
					SortedList sortedList2 = new SortedList(GenericUtils.NavigatorComparer);
					if (domEventInfo.EventArgs.Action != XmlNodeChangedAction.Change || !(((domEventInfo.EventArgs.OldValue != null) ? domEventInfo.EventArgs.OldValue : string.Empty) == ((domEventInfo.EventArgs.NewValue != null) ? domEventInfo.EventArgs.NewValue : string.Empty)) || domEventInfo.AtomicEventType == DomEvents.AtomicEvent.Event.InnerXml)
					{
						InfoPathXmlDocument xml = dataObject.Xml;
						XPathNavigator xPathNavigator = xml.CreateNavigator();
						xPathNavigator.MoveToRoot();
						foreach (KeyValuePair<ParsedXPath, XmlEventInternal> subscriber in dataObject.SolutionDataObject.InternalXmlEventsManagerBefore.Subscribers)
						{
							BuildOneNotifiersEntry(dataObject, xml, subscriber.Key, xPathNavigator, validateOnLoad, includeDescendants, nodeChanged, subscriber.Value, domEventInfo, sortedList, EventDescriptor.DestinationType.InternalClient);
						}
						foreach (KeyValuePair<ParsedXPath, XmlEventInternal> subscriber2 in dataObject.SolutionDataObject.InternalXmlEventsManagerAfter.Subscribers)
						{
							BuildOneNotifiersEntry(dataObject, xml, subscriber2.Key, xPathNavigator, validateOnLoad, includeDescendants, nodeChanged, subscriber2.Value, domEventInfo, sortedList2, EventDescriptor.DestinationType.InternalClient);
						}
						foreach (KeyValuePair<ParsedXPath, XmlEventExternal> externalOMSubscriber in dataObject.SolutionDataObject.ExternalOMSubscribers)
						{
							BuildOneNotifiersEntry(dataObject, xml, externalOMSubscriber.Key, xPathNavigator, validateOnLoad, includeDescendants, nodeChanged, externalOMSubscriber.Value, domEventInfo, sortedList2, EventDescriptor.DestinationType.ExternalClient);
						}
					}
					list[j] = sortedList;
					list2[j] = sortedList2;
				}
				bool flag2 = passes[i] == Pass.FirstPassDeletes;
				if (!validateOnLoad)
				{
					FireEventsToListeners(dataObject, changes, list, flag2);
				}
				for (int k = 0; k < list.Count; k++)
				{
					list[k] = null;
				}
				if (flag2 && flag)
				{
					flag = false;
					try
					{
						_listeningEnabled = false;
						dataObject.Xml.DomChangeTracking.RejectChanges();
					}
					finally
					{
						_listeningEnabled = true;
					}
				}
			}
			return list2;
		}
		finally
		{
			if (flag)
			{
				_listeningEnabled = false;
				try
				{
					dataObject.Xml.DomChangeTracking.RejectChanges();
				}
				finally
				{
					_listeningEnabled = true;
				}
			}
		}
	}

	private static void BuildOneNotifiersEntry(DataObject dataObject, InfoPathXmlDocument dom, ParsedXPath xPathEntry, XPathNavigator root, bool validateOnLoad, bool includeDescendants, XPathNavigator nodeChanged, XmlEventHostBase subscriberValue, DomEvents.DomEventInfo change, SortedList notifiers, EventDescriptor.DestinationType destination)
	{
		SimpleXPathTracker simpleXPathTracker = dom.DomEvents.SimpleXPathTracker;
		if (simpleXPathTracker == null && dataObject.SolutionDataObject.SimpleXPathTracker.Enabled)
		{
			simpleXPathTracker = new SimpleXPathTracker(dataObject.SolutionDataObject.SimpleXPathTracker, dom);
			dom.DomEvents.SimpleXPathTracker = simpleXPathTracker;
		}
		if (simpleXPathTracker != null && simpleXPathTracker.Select(xPathEntry, out var results))
		{
			foreach (XPathNavigator item in results)
			{
				if (validateOnLoad || (includeDescendants && nodeChanged.IsDescendant(item)) || nodeChanged.IsSamePosition(item) || item.IsDescendant(nodeChanged))
				{
					CreateEntry(dom, xPathEntry, validateOnLoad, nodeChanged, subscriberValue, change, notifiers, destination, item);
				}
			}
			return;
		}
		XPathNodeIterator xPathNodeIterator = root.Select(xPathEntry.ExpressionClone);
		while (xPathNodeIterator.MoveNext())
		{
			XPathNavigator current2 = xPathNodeIterator.Current;
			if (validateOnLoad || (includeDescendants && nodeChanged.IsDescendant(current2)) || nodeChanged.IsSamePosition(current2) || current2.IsDescendant(nodeChanged))
			{
				CreateEntry(dom, xPathEntry, validateOnLoad, nodeChanged, subscriberValue, change, notifiers, destination, current2);
			}
		}
	}

	private static void CreateEntry(InfoPathXmlDocument dom, ParsedXPath xPathEntry, bool validateOnLoad, XPathNavigator nodeChanged, XmlEventHostBase subscriberValue, DomEvents.DomEventInfo change, SortedList notifiers, EventDescriptor.DestinationType destination, XPathNavigator current)
	{
		XPathNavigator xPathNavigator = dom.CreateNavigator();
		xPathNavigator.MoveTo(validateOnLoad ? current : nodeChanged);
		EventDescriptor item = new EventDescriptor(subscriberValue, xPathNavigator, change.EventArgs, xPathEntry.ExpressionClone, destination);
		if (!notifiers.ContainsKey(current))
		{
			List<EventDescriptor> list = new List<EventDescriptor>();
			list.Add(item);
			notifiers.Add(current.Clone(), list);
		}
		else
		{
			List<EventDescriptor> list2 = (List<EventDescriptor>)notifiers[current];
			list2.Add(item);
		}
	}

	private void DoSchemaValidation(XmlNodeChangedEventArgs e)
	{
		switch (e.Action)
		{
		case XmlNodeChangedAction.Remove:
			SchemaValidation.Validate(_document, e.OldParent.CreateNavigator(), (XmlOperation)2);
			break;
		case XmlNodeChangedAction.Insert:
			SchemaValidation.Validate(_document, e.NewParent.CreateNavigator(), (XmlOperation)1);
			break;
		case XmlNodeChangedAction.Change:
			SchemaValidation.Validate(_document, e.Node.CreateNavigator(), (XmlOperation)4);
			break;
		}
	}

	private void FireEvents(DataObject dataObject, List<DomEvents.DomEventInfo> changes)
	{
		List<SortedList> notifiersForChanges = BuildNotifiersList(dataObject, changes, validateOnLoad: false);
		FireEventsToListeners(dataObject, changes, notifiersForChanges, duringBeforePass: false);
	}

	private void FireEventsToListeners(DataObject dataObject, List<DomEvents.DomEventInfo> changes, List<SortedList> notifiersForChanges, bool duringBeforePass)
	{
		bool flag = false;
		bool showException = false;
		string exceptionMessage = string.Empty;
		using (new InfoPathXmlDocument.ReadOnly(_document.MainXml, readOnly: true))
		{
			if (_enableExternalEvents)
			{
				for (int i = 0; i < changes.Count; i++)
				{
					if (flag)
					{
						break;
					}
					DomEvents.DomEventInfo domEventInfo = changes[i];
					SortedList sortedList = notifiersForChanges[i];
					if (sortedList != null)
					{
						flag = !FireChangingEvents(domEventInfo.EventArgs, domEventInfo.EventArgs.Node.CreateNavigator(), sortedList, out showException, out exceptionMessage);
					}
				}
			}
		}
		if (flag)
		{
			if (duringBeforePass)
			{
				_document.AcceptChanges();
			}
			else
			{
				_document.RejectChanges();
			}
			if (showException)
			{
				throw new SignatureException(exceptionMessage);
			}
			return;
		}
		if (!dataObject.IsAuxDom)
		{
			using (new InfoPathXmlDocument.ReadOnly(_document.MainXml, readOnly: true))
			{
				if (_enableExternalEvents)
				{
					for (int j = 0; j < changes.Count; j++)
					{
						DomEvents.DomEventInfo domEventInfo2 = changes[j];
						SortedList sortedList2 = notifiersForChanges[j];
						if (sortedList2 != null)
						{
							FireValidatingEvents(domEventInfo2.EventArgs.Node.CreateNavigator(), sortedList2);
						}
					}
				}
			}
		}
		if (!duringBeforePass)
		{
			_document.AcceptChanges();
		}
		if (!_enableExternalEvents)
		{
			return;
		}
		int num = 0;
		while (num < changes.Count)
		{
			DomEvents.DomEventInfo domEventInfo3 = changes[num];
			SortedList sortedList3 = notifiersForChanges[num++];
			if (sortedList3 != null)
			{
				FireChangedEvents(domEventInfo3.EventArgs.Node.CreateNavigator(), sortedList3);
			}
		}
	}

	private bool FireChangingEvents(XmlNodeChangedEventArgs e, XPathNavigator nodeChanged, SortedList notifiers, out bool showException, out string exceptionMessage)
	{
		XPathNavigator xPathNavigator = nodeChanged.Clone();
		bool flag = false;
		showException = false;
		exceptionMessage = string.Empty;
		if (nodeChanged.NodeType == System.Xml.XPath.XPathNodeType.Element || nodeChanged.NodeType == System.Xml.XPath.XPathNodeType.Attribute)
		{
			if (e.Action == XmlNodeChangedAction.Insert)
			{
				xPathNavigator.MoveToParent();
				flag = InfoPathNodeMetadata.GetIsSigned(xPathNavigator);
			}
			if (InfoPathNodeMetadata.GetIsSigned(nodeChanged) || flag)
			{
				showException = true;
				Dictionary<string, string> namedProperties = InfoPathNodeMetadata.GetNamedProperties(nodeChanged, forceCreate: false);
				if (namedProperties == null || string.IsNullOrEmpty(namedProperties["IsValidSignature"]))
				{
					exceptionMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CannotChangeSignedNode);
					return false;
				}
				showException = false;
			}
		}
		return FireEventHelper(nodeChanged, notifiers, XmlEventType.Changing, internalListenersOnly: true);
	}

	private void FireValidatingEvents(XPathNavigator nodeChanged, SortedList notifiers)
	{
		FireEventHelper(nodeChanged, notifiers, XmlEventType.Validating, internalListenersOnly: false);
	}

	private void FireChangedEvents(XPathNavigator nodeChanged, SortedList notifiers)
	{
		FireEventHelper(nodeChanged, notifiers, XmlEventType.Changed, internalListenersOnly: false);
	}

	private bool FireEventHelper(XPathNavigator nodeChanged, SortedList notifiers, XmlEventType eventType, bool internalListenersOnly)
	{
		int num = notifiers.Count - 1;
		int num2 = 0;
		while (num >= 0)
		{
			List<EventDescriptor> list = notifiers.GetByIndex(num) as List<EventDescriptor>;
			XPathNavigator site = notifiers.GetKey(num) as XPathNavigator;
			if (_document.CurrentSessionTerminated)
			{
				break;
			}
			while (num2 < list.Count)
			{
				EventDescriptor eventDescriptor = list[num2++];
				if (_document.CurrentSessionTerminated)
				{
					break;
				}
				if (internalListenersOnly && eventDescriptor.Destination != EventDescriptor.DestinationType.InternalClient)
				{
					continue;
				}
				XmlNodeChangedEventArgs e = eventDescriptor.XmlEventArgs as XmlNodeChangedEventArgs;
				XmlEventArgs e2 = CreateEventArgs(e, site, eventDescriptor.XPathSelection, eventType, eventDescriptor.Destination);
				switch (eventType)
				{
				case XmlEventType.Changing:
					eventDescriptor.EventSource.FireChangingEvent(nodeChanged, (XmlEventArgsHost)(object)e2);
					if (((CancellableXmlEventArgsInternal)(object)e2).Cancel)
					{
						return false;
					}
					break;
				case XmlEventType.Validating:
					PrepareErrorBoardForCodeErrors(e2);
					eventDescriptor.EventSource.FireValidatingEvent(nodeChanged, (XmlValidatingEventArgsHost)(object)e2, _document.UserMessages);
					break;
				case XmlEventType.Changed:
					eventDescriptor.EventSource.FireChangedEvent(nodeChanged, (XmlEventArgsHost)(object)e2, _document);
					break;
				}
			}
			num--;
			num2 = 0;
		}
		return true;
	}

	private XmlEventArgs CreateEventArgs(XmlNodeChangedEventArgs e, XPathNavigator site, XPathExpression xPathMatch, XmlEventType eventType, EventDescriptor.DestinationType destination)
	{
		XmlEventArgs result = null;
		switch (eventType)
		{
		case XmlEventType.Changing:
			switch (destination)
			{
			case EventDescriptor.DestinationType.InternalClient:
				result = (XmlEventArgs)(object)new CancellableXmlEventArgsInternal(e, site, xPathMatch, _document);
				break;
			}
			break;
		case XmlEventType.Validating:
			switch (destination)
			{
			case EventDescriptor.DestinationType.ExternalClient:
				result = (XmlEventArgs)(object)new XmlValidatingEventArgsHost(e, site, xPathMatch, _document);
				break;
			case EventDescriptor.DestinationType.InternalClient:
				result = (XmlEventArgs)(object)new ValidatingEventArgsInternal(e, site, xPathMatch, _document);
				break;
			}
			break;
		case XmlEventType.Changed:
			switch (destination)
			{
			case EventDescriptor.DestinationType.ExternalClient:
				result = (XmlEventArgs)(object)new XmlEventArgsHost(e, site, xPathMatch, _document);
				break;
			case EventDescriptor.DestinationType.InternalClient:
				result = (XmlEventArgs)(object)new XmlEventArgsInternal(e, site, xPathMatch, _document);
				break;
			}
			break;
		}
		return result;
	}

	private void PrepareErrorBoardForCodeErrors(XmlEventArgs xmlEventArgs)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)xmlEventArgs.Operation != 2)
		{
			_document.ErrorBoard.RemoveCodeValidationErrors(XPathNavigatorHost.UnWrap(xmlEventArgs.Site), xmlEventArgs.Match.Expression);
		}
	}
}
