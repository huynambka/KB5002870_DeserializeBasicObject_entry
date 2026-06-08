using System;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventClick : Event
{
	private enum Arguments
	{
		ButtonId,
		ContainerId,
		Unused,
		ArgumentCount
	}

	private string _buttonId;

	private string _containerId;

	internal override int NumberOfArguments => 3;

	internal override EventType Type => EventType.Click;

	internal override bool ChangesDocument => true;

	internal string ButtonId => _buttonId;

	internal string ContainerId => _containerId;

	internal EventClick()
	{
	}

	internal EventClick(string buttonId, string containerId)
	{
		if (string.IsNullOrEmpty(buttonId) || string.IsNullOrEmpty(containerId))
		{
			throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InvalidEventClickArguments));
		}
		_buttonId = buttonId;
		_containerId = containerId;
	}

	protected override bool TryParseArgument(int argumentIndex, string argument)
	{
		if (argumentIndex < 0 || argumentIndex >= NumberOfArguments)
		{
			return false;
		}
		switch ((Arguments)argumentIndex)
		{
		case Arguments.ButtonId:
			_buttonId = argument;
			break;
		case Arguments.ContainerId:
			_containerId = argument;
			break;
		}
		return true;
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		Buttons buttons = document.CurrentView.Buttons;
		if (!buttons.TryGetValue(_buttonId, out var value))
		{
			throw new InfoPathControlNotFoundException();
		}
		XPathNavigator container = bindingServices.CreateNavigator(bindingServices.GetNodeById(_containerId));
		value.Click(document, container);
	}

	internal bool ValidateIfButtonRoundTrips(Document document)
	{
		Buttons buttons = document.CurrentView.Buttons;
		PostbackReason buttonPostbackReason;
		if (buttons.TryGetValue(_buttonId, out var value))
		{
			return value.RequiresRoundTrip(document.Solution, out buttonPostbackReason);
		}
		return false;
	}
}
