using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Xml;

internal sealed class DomChangeTracking
{
	private sealed class ChangeEvent
	{
		private XmlNodeChangedAction _action;

		private XmlNode _node;

		private XmlNode _parent;

		private XmlNode _previous;

		private string _oldValue;

		private static XmlNode PreviousAttribute(XmlAttribute attr)
		{
			XmlAttributeCollection attributes = attr.OwnerElement.Attributes;
			for (int i = 0; i < attributes.Count; i++)
			{
				if (attributes[i] == attr)
				{
					if (i <= 0)
					{
						break;
					}
					return attributes[i - 1];
				}
			}
			return null;
		}

		internal ChangeEvent(XmlNodeChangedEventArgs e)
		{
			_action = e.Action;
			_node = e.Node;
			switch (_action)
			{
			case XmlNodeChangedAction.Remove:
				if (_node is XmlAttribute xmlAttribute)
				{
					_parent = xmlAttribute.OwnerElement;
					_previous = PreviousAttribute(xmlAttribute);
				}
				else
				{
					_parent = _node.ParentNode;
					_previous = _node.PreviousSibling;
				}
				break;
			case XmlNodeChangedAction.Change:
				_oldValue = _node.Value;
				break;
			case XmlNodeChangedAction.Insert:
				break;
			}
		}

		internal void ApplyAfterEvent(XmlNodeChangedEventArgs e)
		{
			switch (_action)
			{
			case XmlNodeChangedAction.Insert:
				if (_node is XmlAttribute xmlAttribute)
				{
					_parent = xmlAttribute.OwnerElement;
				}
				else
				{
					_parent = _node.ParentNode;
				}
				break;
			case XmlNodeChangedAction.Remove:
			case XmlNodeChangedAction.Change:
				break;
			}
		}

		internal void Revert()
		{
			XmlAttribute xmlAttribute = _node as XmlAttribute;
			if (_action == XmlNodeChangedAction.Insert && _node.NodeType == XmlNodeType.Text && _node.Value == "http://www.w3.org/XML/1998/namespace" && _parent.Name == "xmlns:xml")
			{
				return;
			}
			switch (_action)
			{
			case XmlNodeChangedAction.Insert:
				if (xmlAttribute == null)
				{
					_parent.RemoveChild(_node);
				}
				else
				{
					_parent.Attributes.Remove(xmlAttribute);
				}
				break;
			case XmlNodeChangedAction.Remove:
				if (xmlAttribute == null)
				{
					_parent.InsertAfter(_node, _previous);
				}
				else
				{
					_parent.Attributes.InsertAfter(xmlAttribute, _previous as XmlAttribute);
				}
				break;
			case XmlNodeChangedAction.Change:
				_node.Value = _oldValue;
				break;
			}
		}
	}

	private InfoPathXmlDocument _doc;

	private bool _logChanges;

	private List<ChangeEvent> _log;

	private ChangeEvent _partialEvent;

	internal bool TrackChanges
	{
		get
		{
			return _logChanges;
		}
		set
		{
			if (_partialEvent != null && !value)
			{
				_partialEvent = null;
			}
			_logChanges = value;
		}
	}

	internal bool HasChanges => _log.Count != 0;

	internal void BeforeEventHandler(object sender, XmlNodeChangedEventArgs e)
	{
		if (_logChanges)
		{
			_partialEvent = new ChangeEvent(e);
		}
	}

	internal void AfterEventHandler(object sender, XmlNodeChangedEventArgs e)
	{
		if (_logChanges && _partialEvent != null)
		{
			_partialEvent.ApplyAfterEvent(e);
			_log.Add(_partialEvent);
			_partialEvent = null;
		}
	}

	internal DomChangeTracking(InfoPathXmlDocument doc)
	{
		_log = new List<ChangeEvent>();
		_doc = doc;
	}

	internal void AcceptChanges()
	{
		if (!_logChanges)
		{
			throw new InvalidOperationException();
		}
		if (_partialEvent != null)
		{
			throw new InvalidOperationException();
		}
		_log.Clear();
	}

	internal void RejectChanges()
	{
		if (!_logChanges)
		{
			throw new InvalidOperationException();
		}
		using (new DomEvents.EventsEnabled(_doc.DomEvents, enable: false))
		{
			List<ChangeEvent> log = _log;
			_log = new List<ChangeEvent>();
			int count = log.Count;
			while (count-- > 0)
			{
				log[count].Revert();
			}
		}
	}
}
