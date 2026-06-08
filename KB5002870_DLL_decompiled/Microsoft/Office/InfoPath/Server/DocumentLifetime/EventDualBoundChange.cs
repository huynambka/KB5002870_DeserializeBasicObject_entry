using System.Collections.Generic;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventDualBoundChange : Event
{
	private enum Arguments
	{
		ControlId,
		NewValuePrimary,
		NewValueSecondary,
		ArgumentCount
	}

	protected string _controlId;

	protected string _newValuePrimary;

	protected string _newValueSecondary;

	internal override int NumberOfArguments => 3;

	internal override EventType Type => EventType.Change;

	internal override bool ChangesDocument => true;

	internal EventDualBoundChange()
	{
	}

	internal override List<EventBindingInfo> GetEventBindingInfo(BindingServices bindingServices, Dictionary<InfoPathXmlDocument, string> dataObjectDocuments)
	{
		List<EventBindingInfo> list = new List<EventBindingInfo>();
		XPathNavigator nodeById = bindingServices.GetNodeById(_controlId);
		list.Add(new EventBindingInfo(nodeById, dataObjectDocuments));
		XPathNavigator nodeById2 = bindingServices.GetNodeById(_controlId + "_Secondary");
		list.Add(new EventBindingInfo(nodeById2, dataObjectDocuments));
		return list;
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
		case Arguments.NewValuePrimary:
			_newValuePrimary = argument;
			break;
		case Arguments.NewValueSecondary:
			_newValueSecondary = argument;
			break;
		}
		return true;
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		SetValue(bindingServices, _controlId, _newValuePrimary);
		SetValue(bindingServices, _controlId + "_Secondary", _newValueSecondary);
	}

	private static void SetValue(BindingServices bindingServices, string controlBindingId, string value)
	{
		XPathNavigator xPathNavigator;
		try
		{
			xPathNavigator = bindingServices.GetNodeById(controlBindingId);
		}
		catch (InfoPathControlNotFoundException)
		{
			xPathNavigator = null;
		}
		if (xPathNavigator != null)
		{
			XPathNavigator editableNode = bindingServices.CreateNavigator(xPathNavigator);
			EventChange.SetValue(editableNode, value);
		}
	}
}
