using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;

namespace Microsoft.Office.InfoPath.Server.Xml;

internal sealed class DomEvents
{
	internal class DomEventArgs : EventArgs
	{
		private InfoPathXmlDocument _doc;

		private List<DomEventInfo> _changes;

		internal InfoPathXmlDocument Document => _doc;

		internal List<DomEventInfo> Changes => _changes;

		internal DomEventArgs(InfoPathXmlDocument doc, List<DomEventInfo> changes)
		{
			_doc = doc;
			_changes = changes;
		}
	}

	internal sealed class DomEventInfo
	{
		private object _sender;

		private XmlNodeChangedEventArgs _eventArgs;

		private AtomicEvent.Event _atomicOpType;

		internal object Sender => _sender;

		internal XmlNodeChangedEventArgs EventArgs => _eventArgs;

		internal AtomicEvent.Event AtomicEventType => _atomicOpType;

		internal DomEventInfo(object sender, XmlNodeChangedEventArgs e, AtomicEvent.Event atomicOpType)
		{
			_sender = sender;
			_eventArgs = e;
			_atomicOpType = atomicOpType;
		}
	}

	internal sealed class EventsEnabled : IDisposable
	{
		private DomEvents _domEvents;

		private bool _oldEnable;

		internal EventsEnabled(DomEvents domEvents, bool enable)
		{
			_domEvents = domEvents;
			_oldEnable = domEvents._enable;
			domEvents._enable = enable;
		}

		void IDisposable.Dispose()
		{
			_domEvents._enable = _oldEnable;
		}
	}

	internal sealed class AtomicEvent : IDisposable
	{
		internal enum Event
		{
			Unspecified,
			InnerXml,
			SetValue
		}

		private DomEvents _domEvents;

		internal AtomicEvent(DomEvents domEvents)
			: this(domEvents, Event.Unspecified)
		{
		}

		internal AtomicEvent(DomEvents domEvents, Event ev)
		{
			_domEvents = domEvents;
			if (_domEvents._deferEvents == 0)
			{
				_domEvents._event = ev;
			}
			_domEvents._deferEvents++;
		}

		void IDisposable.Dispose()
		{
			_domEvents._deferEvents--;
			if (_domEvents._deferEvents == 0)
			{
				_domEvents._event = Event.Unspecified;
				_domEvents._noResynthesis = false;
				try
				{
					_domEvents.FireQueuedEvents();
				}
				finally
				{
					_domEvents.ClearAtomicOverrides();
				}
			}
		}
	}

	private InfoPathXmlDocument _doc;

	private DomChangeTracking _domChangeTracking;

	private XmlNodeChangedEventHandler _beforeHandler;

	private XmlNodeChangedEventHandler _afterHandler;

	private bool _enable;

	private int _deferEvents;

	private List<DomEventInfo> _events;

	private AtomicEvent.Event _event;

	private XmlNodeChangedEventArgs _beforeEventArgs;

	private string _beforeAtomicLeafValue;

	private bool _noResynthesis;

	private MyNullable<string> _newValueOverride;

	private MyNullable<string> _oldValueOverride;

	private SimpleXPathTracker _xpathTracker;

	internal string NewValueOverride
	{
		set
		{
			if (_deferEvents == 0)
			{
				throw new InvalidOperationException();
			}
			_newValueOverride.Value = value;
		}
	}

	internal SimpleXPathTracker SimpleXPathTracker
	{
		get
		{
			return _xpathTracker;
		}
		set
		{
			_xpathTracker = value;
		}
	}

	internal event EventHandler<DomEventArgs> AfterChangeListeners;

	private void BeforeEventHandler(object sender, XmlNodeChangedEventArgs e)
	{
		_doc.ThrowIfReadOnly(e.Node);
		try
		{
			_domChangeTracking.BeforeEventHandler(sender, e);
			_beforeEventArgs = null;
			_beforeAtomicLeafValue = null;
			if (e.Node != null && e.Node.NodeType == XmlNodeType.Text)
			{
				switch (e.Action)
				{
				case XmlNodeChangedAction.Remove:
				case XmlNodeChangedAction.Change:
					if (e.OldParent != null)
					{
						_beforeAtomicLeafValue = e.OldParent.InnerText;
					}
					break;
				case XmlNodeChangedAction.Insert:
					if (e.NewParent != null)
					{
						_beforeAtomicLeafValue = e.NewParent.InnerText;
					}
					break;
				}
			}
		}
		finally
		{
			_beforeEventArgs = e;
		}
		if (_xpathTracker != null)
		{
			_xpathTracker.BeforeEventHandler(sender, e);
		}
	}

	private void ClearAtomicOverrides()
	{
		_newValueOverride.Clear();
		_oldValueOverride.Clear();
	}

	private static bool IsDescendant(XmlNode root, XmlNode possibleDescendant)
	{
		for (XmlNode xmlNode = possibleDescendant; xmlNode != null; xmlNode = ((xmlNode.NodeType != XmlNodeType.Attribute) ? xmlNode.ParentNode : ((XmlAttribute)xmlNode).OwnerElement))
		{
			if (xmlNode == root)
			{
				return true;
			}
		}
		return false;
	}

	private static bool ContainsChildElements(XmlNode root)
	{
		foreach (XmlNode childNode in root.ChildNodes)
		{
			if (childNode.NodeType == XmlNodeType.Element || childNode.NodeType == XmlNodeType.Comment || childNode.NodeType == XmlNodeType.ProcessingInstruction)
			{
				return true;
			}
		}
		return false;
	}

	private static bool ContainsAtMostOneTextNode(XmlNode root)
	{
		bool flag = false;
		foreach (XmlNode childNode in root.ChildNodes)
		{
			if (childNode.NodeType == XmlNodeType.Text)
			{
				if (flag)
				{
					return false;
				}
				flag = true;
			}
		}
		return true;
	}

	private void AfterEventHandler(object sender, XmlNodeChangedEventArgs e)
	{
		bool flag = false;
		if (_xpathTracker != null)
		{
			_xpathTracker.AfterEventHandler(sender, e);
		}
		XmlNode xmlNode = e.Node;
		XmlNode oldParent = e.OldParent;
		XmlNode newParent = e.NewParent;
		string text = e.OldValue;
		string text2 = e.NewValue;
		XmlNodeChangedAction xmlNodeChangedAction = e.Action;
		try
		{
			_domChangeTracking.AfterEventHandler(sender, e);
			e = null;
			if (xmlNode is XmlAttribute xmlAttribute && "http://www.w3.org/2000/xmlns/" == xmlAttribute.NamespaceURI)
			{
				flag = true;
			}
			switch (xmlNodeChangedAction)
			{
			case XmlNodeChangedAction.Remove:
				if (!IsDescendant(_doc, oldParent))
				{
					flag = true;
				}
				break;
			case XmlNodeChangedAction.Insert:
				if (!IsDescendant(_doc, newParent))
				{
					flag = true;
				}
				break;
			case XmlNodeChangedAction.Change:
				if (_doc != xmlNode && (xmlNode.ParentNode == null || !IsDescendant(_doc, xmlNode.ParentNode)))
				{
					flag = true;
				}
				break;
			}
			if (!flag && xmlNode != null)
			{
				if (xmlNodeChangedAction == XmlNodeChangedAction.Remove)
				{
					text2 = null;
				}
				switch (xmlNode.NodeType)
				{
				case XmlNodeType.Text:
				{
					bool flag2 = false;
					if (!_noResynthesis)
					{
						switch (xmlNodeChangedAction)
						{
						case XmlNodeChangedAction.Remove:
							flag2 = !ContainsChildElements(oldParent) && ContainsAtMostOneTextNode(oldParent);
							break;
						case XmlNodeChangedAction.Insert:
						case XmlNodeChangedAction.Change:
							flag2 = !ContainsChildElements(newParent) && ContainsAtMostOneTextNode(newParent);
							break;
						}
						if (_deferEvents != 0)
						{
							_noResynthesis = _noResynthesis || !flag2;
						}
					}
					if (flag2)
					{
						string text3 = null;
						switch (xmlNodeChangedAction)
						{
						case XmlNodeChangedAction.Remove:
							text3 = oldParent.InnerText;
							break;
						case XmlNodeChangedAction.Insert:
						case XmlNodeChangedAction.Change:
							text3 = newParent.InnerText;
							break;
						}
						xmlNode = ((xmlNode.ParentNode != null) ? xmlNode.ParentNode : oldParent);
						text = _beforeAtomicLeafValue;
						text2 = text3;
						xmlNodeChangedAction = XmlNodeChangedAction.Change;
					}
					else
					{
						switch (xmlNodeChangedAction)
						{
						case XmlNodeChangedAction.Remove:
							text = xmlNode.InnerText;
							break;
						}
					}
					break;
				}
				case XmlNodeType.CDATA:
					xmlNode = xmlNode.ParentNode;
					break;
				case XmlNodeType.ProcessingInstruction:
				case XmlNodeType.Comment:
					if (_deferEvents != 0)
					{
						_noResynthesis = true;
					}
					break;
				case XmlNodeType.Whitespace:
					if (_event == AtomicEvent.Event.SetValue && !ContainsChildElements(oldParent))
					{
						flag = true;
					}
					break;
				}
				if (xmlNodeChangedAction == XmlNodeChangedAction.Remove && _deferEvents != 0 && _noResynthesis)
				{
					_oldValueOverride.Value = text;
				}
			}
		}
		finally
		{
			_beforeEventArgs = null;
			_beforeAtomicLeafValue = null;
		}
		if (_enable && !flag)
		{
			if (xmlNodeChangedAction == XmlNodeChangedAction.Insert)
			{
				text = null;
			}
			XmlNodeChangedEventArgs e2 = new XmlNodeChangedEventArgs(xmlNode, oldParent, newParent, _oldValueOverride.HasValue ? _oldValueOverride.Value : text, _newValueOverride.HasValue ? _newValueOverride.Value : text2, xmlNodeChangedAction);
			DomEventInfo item = new DomEventInfo(sender, e2, _event);
			_events.Add(item);
			if (_deferEvents == 0)
			{
				FireQueuedEvents();
			}
		}
	}

	private void FireQueuedEvents()
	{
		List<DomEventInfo> events = _events;
		_events = new List<DomEventInfo>();
		if (this.AfterChangeListeners != null)
		{
			InfoPathXmlDocument.InternalBehaviorPermitted internalBehaviorPermitted = new InfoPathXmlDocument.InternalBehaviorPermitted(_doc, permitInternalBehavior: false);
			try
			{
				this.AfterChangeListeners(_doc, new DomEventArgs(_doc, events));
			}
			finally
			{
				((IDisposable)internalBehaviorPermitted).Dispose();
			}
		}
	}

	internal DomEvents(InfoPathXmlDocument doc, DomChangeTracking domChangeTracking)
	{
		_doc = doc;
		_domChangeTracking = domChangeTracking;
		_enable = true;
		_beforeHandler = BeforeEventHandler;
		_afterHandler = AfterEventHandler;
		doc.NodeChanging += _beforeHandler;
		doc.NodeChanged += _afterHandler;
		doc.NodeInserting += _beforeHandler;
		doc.NodeInserted += _afterHandler;
		doc.NodeRemoving += _beforeHandler;
		doc.NodeRemoved += _afterHandler;
		_events = new List<DomEventInfo>();
		_newValueOverride = new MyNullable<string>();
		_oldValueOverride = new MyNullable<string>();
	}

	internal void Disconnect()
	{
		_doc.NodeChanging -= _beforeHandler;
		_doc.NodeChanged -= _afterHandler;
		_doc.NodeInserting -= _beforeHandler;
		_doc.NodeInserted -= _afterHandler;
		_doc.NodeRemoving -= _beforeHandler;
		_doc.NodeRemoved -= _afterHandler;
		_doc = null;
	}
}
