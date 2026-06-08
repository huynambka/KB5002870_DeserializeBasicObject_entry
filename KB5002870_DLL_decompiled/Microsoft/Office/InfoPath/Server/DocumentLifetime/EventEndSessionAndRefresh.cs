using System;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventEndSessionAndRefresh : Event
{
	private enum Arguments
	{
		RemoveOldSession,
		Unused2,
		Unused3,
		ArgumentCount
	}

	private bool _removeOldSession;

	internal override int NumberOfArguments => 3;

	internal override EventType Type => EventType.EndSessionAndRefresh;

	internal override bool ChangesDocument => false;

	internal EventEndSessionAndRefresh()
	{
	}

	protected override bool TryParseArgument(int argumentIndex, string argument)
	{
		if (argumentIndex < 0 || argumentIndex >= NumberOfArguments)
		{
			return false;
		}
		if (argumentIndex == 0)
		{
			_removeOldSession = argument.Equals("1", StringComparison.Ordinal);
		}
		return true;
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		if (_removeOldSession)
		{
			document.AbandonCurrentSession(shouldCloseimmediately: false);
			document.UserMessages.AddRefreshMessage();
		}
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSSESSIONSSTARTAGAINAFTERWARNING);
	}
}
