using System.Collections.Generic;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventTextListMergeDelete : Event
{
	protected enum Arguments
	{
		ContainerId,
		Value,
		PrecedingValue,
		ArgumentCount
	}

	protected string _controlId;

	protected string _value;

	protected string _precedingValue;

	internal override int NumberOfArguments => 3;

	internal override EventType Type => EventType.TextListMergeDelete;

	internal override bool ChangesDocument => true;

	internal EventTextListMergeDelete()
	{
	}

	internal override List<EventBindingInfo> GetEventBindingInfo(BindingServices bindingServices, Dictionary<InfoPathXmlDocument, string> dataObjectDocuments)
	{
		return Event.GetEventBindingInfoFromControl(bindingServices, dataObjectDocuments, _controlId);
	}

	protected override bool TryParseArgument(int argumentIndex, string argument)
	{
		if (argumentIndex < 0 || argumentIndex >= NumberOfArguments)
		{
			return false;
		}
		switch ((Arguments)argumentIndex)
		{
		case Arguments.ContainerId:
			_controlId = argument;
			break;
		case Arguments.Value:
			_value = argument;
			break;
		case Arguments.PrecedingValue:
			_precedingValue = argument;
			break;
		}
		return true;
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		XPathNavigator nodeById = bindingServices.GetNodeById(_controlId);
		nodeById.MoveToPrevious();
		if (nodeById != null)
		{
			EventChange.SetValue(nodeById, _precedingValue + _value);
			nodeById.MoveToNext();
			nodeById.DeleteSelf();
		}
	}
}
