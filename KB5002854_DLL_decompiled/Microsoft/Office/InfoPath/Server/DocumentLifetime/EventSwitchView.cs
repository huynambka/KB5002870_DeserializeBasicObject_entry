using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventSwitchView : Event
{
	private enum Arguments
	{
		Unused1,
		Unused2,
		ViewName,
		ArgumentCount
	}

	private string _viewName;

	internal override int NumberOfArguments => 3;

	internal override EventType Type => EventType.SwitchView;

	internal string ViewName
	{
		set
		{
			_viewName = value;
		}
	}

	internal override bool ChangesDocument => false;

	internal EventSwitchView()
	{
	}

	protected override bool TryParseArgument(int argumentIndex, string argument)
	{
		if (argumentIndex < 0 || argumentIndex >= NumberOfArguments)
		{
			return false;
		}
		if (argumentIndex == 2)
		{
			_viewName = argument;
		}
		return true;
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		if (document.Solution.Views.TryGetValue(_viewName, out var value))
		{
			document.CurrentView = value;
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSVIEWSWITCHMANUAL);
			return;
		}
		throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ViewSwitchNoSuchView, _viewName);
	}
}
