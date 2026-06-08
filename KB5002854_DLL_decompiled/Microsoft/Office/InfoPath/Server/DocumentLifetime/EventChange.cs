using System;
using System.Collections.Generic;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventChange : Event
{
	private enum Arguments
	{
		ControlId,
		RespectCSA,
		NewValue,
		ArgumentCount
	}

	protected string _controlId;

	protected string _newValue;

	protected bool _respectCSA;

	internal override int NumberOfArguments => 3;

	internal override EventType Type => EventType.Change;

	internal string ControlId => _controlId;

	internal override bool ChangesDocument => true;

	internal EventChange()
	{
	}

	internal EventChange(string controlId, string newValue)
	{
		if (string.IsNullOrEmpty(controlId))
		{
			throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InvalidEventChangeArguments));
		}
		_controlId = controlId;
		_newValue = newValue;
	}

	protected override bool TryParseArgument(int argumentIndex, string argument)
	{
		if (argumentIndex < 0 || argumentIndex >= NumberOfArguments)
		{
			return false;
		}
		switch ((Arguments)argumentIndex)
		{
		case Arguments.ControlId:
			_controlId = argument;
			break;
		case Arguments.NewValue:
			_newValue = argument;
			break;
		case Arguments.RespectCSA:
			_respectCSA = argument.Equals("1", StringComparison.Ordinal);
			break;
		}
		return true;
	}

	internal override List<EventBindingInfo> GetEventBindingInfo(BindingServices bindingServices, Dictionary<InfoPathXmlDocument, string> dataObjectDocuments)
	{
		return Event.GetEventBindingInfoFromControl(bindingServices, dataObjectDocuments, _controlId);
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		XPathNavigator nodeById = bindingServices.GetNodeById(_controlId);
		XPathNavigator editableNode = bindingServices.CreateNavigator(nodeById);
		SnippetElement snippetElementById = bindingServices.GetSnippetElementById(_controlId);
		if (snippetElementById != null && snippetElementById.FormattingInfo != null && !_respectCSA)
		{
			string text = snippetElementById.FormattingInfo.Unformat(_newValue);
			if (GenericUtils.IsDatatypeValid(snippetElementById, text))
			{
				if (snippetElementById.FormattingInfo is DateFormattingInfo { DataType: DateFormattingInfo.Mode.DateTime } dateFormattingInfo && !DateFormattingInfo.IsIso8601DateTime(_newValue))
				{
					text = dateFormattingInfo.AdjustValueForDateTimeNode(nodeById.Value, text);
				}
				_newValue = text;
			}
		}
		SetValue(editableNode, _newValue);
	}

	internal static void SetValue(XPathNavigator editableNode, string newValue)
	{
		if (!string.IsNullOrEmpty(newValue))
		{
			XmlUtils.RemoveXsiNil(editableNode);
			editableNode.SetValue(newValue);
			return;
		}
		if (editableNode.NodeType == XPathNodeType.Attribute)
		{
			editableNode.SetValue(string.Empty);
			return;
		}
		if (editableNode is InfoPathXPathNavigator infoPathXPathNavigator)
		{
			DomEvents domEvents = infoPathXPathNavigator.OwningDocument.DomEvents;
			using (new DomEvents.AtomicEvent(domEvents, DomEvents.AtomicEvent.Event.SetValue))
			{
				domEvents.NewValueOverride = newValue;
			}
		}
		XPathNavigator xPathNavigator = editableNode.Clone();
		if (xPathNavigator.MoveToFirstChild())
		{
			XPathNavigator xPathNavigator2 = xPathNavigator.Clone();
			while (xPathNavigator2.MoveToNext())
			{
			}
			xPathNavigator.DeleteRange(xPathNavigator2);
		}
		if (editableNode.NodeType != XPathNodeType.Element)
		{
			return;
		}
		InfoPathXmlDocument.InternalBehaviorPermitted internalBehaviorPermitted = new InfoPathXmlDocument.InternalBehaviorPermitted(((IGetXmlDocument)editableNode).OwningDocument, permitInternalBehavior: true);
		try
		{
			SetToNilIfAppropriate(editableNode);
		}
		finally
		{
			((IDisposable)internalBehaviorPermitted).Dispose();
		}
	}

	private static void SetToNilIfAppropriate(XPathNavigator element)
	{
		if (element.NodeType == XPathNodeType.Element && string.IsNullOrEmpty(element.Value) && (!(element is InfoPathXPathNavigator infoPathXPathNavigator) || infoPathXPathNavigator.OwningDocument.Schemas == null || infoPathXPathNavigator.OwningDocument.Schemas.Count != 0))
		{
			XmlUtils.AddXsiNilToElementIfNillable(element);
		}
	}
}
