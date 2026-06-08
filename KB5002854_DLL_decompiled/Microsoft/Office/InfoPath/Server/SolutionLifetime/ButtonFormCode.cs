using System.Collections.Generic;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ButtonFormCode : Button
{
	private enum RoundTripStatus
	{
		Unknown,
		Required,
		NotNeeded
	}

	private List<int> _buttonRuleSets;

	private RoundTripStatus _requiresRoundtrip;

	internal List<int> ButtonRuleSets => _buttonRuleSets;

	internal ButtonFormCode(EnhancedBinaryReader reader)
		: base(reader)
	{
		_buttonRuleSets = new List<int>();
		reader.ReadList(_buttonRuleSets);
		_requiresRoundtrip = (RoundTripStatus)reader.ReadInt32();
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.WriteList(_buttonRuleSets);
		writer.Write((int)_requiresRoundtrip);
	}

	internal sealed override KnownButtonTypes GetButtonType()
	{
		return KnownButtonTypes.ButtonFormCode;
	}

	internal ButtonFormCode(string id)
		: base(id)
	{
		_buttonRuleSets = new List<int>();
	}

	internal override void Click(Document document, XPathNavigator container)
	{
		for (int i = 0; i < _buttonRuleSets.Count; i++)
		{
			int index = _buttonRuleSets[i];
			document.Solution.Rules.RuleSets[index].EvaluateExpression(document, container);
		}
		ControlEventsHost controls = ((EventManager)document.Solution.EventsManager).ControlEvents as ControlEventsHost;
		if (controls != null && controls.Subscribers.Contains(base.Id))
		{
			OMExceptionManager.CallFormCodeWithExceptionHandling(document.UserMessages, delegate
			{
				ButtonClickedEventArgsHost args = new ButtonClickedEventArgsHost(container, base.Id, document.Solution);
				((ButtonEventHost)((ControlEvents)controls)[base.Id]).FireClickedEvent(document, (ClickedEventArgs)(object)args);
			});
		}
	}

	internal override bool RequiresRoundTrip(Solution solution, out PostbackReason buttonPostbackReason)
	{
		buttonPostbackReason = PostbackReason.ButtonFormCode;
		if (_requiresRoundtrip == RoundTripStatus.Unknown)
		{
			ControlEventsHost controlEventsHost = ((EventManager)solution.EventsManager).ControlEvents as ControlEventsHost;
			_requiresRoundtrip = ((controlEventsHost != null && controlEventsHost.Subscribers.Contains(base.Id)) ? RoundTripStatus.Required : RoundTripStatus.NotNeeded);
		}
		return _requiresRoundtrip == RoundTripStatus.Required;
	}
}
