using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventSubmit : Event
{
	private enum Arguments
	{
		Unused1,
		Unused2,
		Unused3,
		ArgumentCount
	}

	internal override int NumberOfArguments => 3;

	internal override EventType Type => EventType.Submit;

	internal override bool ChangesDocument => false;

	internal EventSubmit()
	{
	}

	protected override bool TryParseArgument(int argumentIndex, string argument)
	{
		if (argumentIndex < 0 || argumentIndex >= NumberOfArguments)
		{
			return false;
		}
		return true;
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		try
		{
			if (document.OnAfterSubmit != OnAfterSubmit.OpenNew)
			{
				document.UserMessages.OverrideErrorOnSubmit = true;
			}
			document.ExecuteDefaultSubmitAction();
			document.WasSavedOrSubmitted = true;
		}
		catch (DataAdapterException ex)
		{
			if (document.DataAdapters.Count > 0)
			{
				document.UserMessages.OverrideErrorOnSubmit = false;
				throw;
			}
			ULS.SendTraceTag(1831892585u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Ignoring Submit failure {0}", ex.ToString());
		}
	}
}
