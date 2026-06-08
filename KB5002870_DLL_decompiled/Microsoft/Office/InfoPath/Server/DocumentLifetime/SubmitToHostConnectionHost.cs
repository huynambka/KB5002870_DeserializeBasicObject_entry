using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class SubmitToHostConnectionHost : SubmitToHostConnection
{
	private AdapterSubmitToHost _adapterSubmitToHost;

	public override string Name => _adapterSubmitToHost.Name;

	internal SubmitToHostConnectionHost(AdapterSubmitToHost adapterSubmitToHost)
	{
		_adapterSubmitToHost = adapterSubmitToHost;
	}

	public override void Execute()
	{
		OMSecurityContext.ExecuteOMCall(_adapterSubmitToHost.Document.Solution, SecurityLevel.Domain, delegate
		{
			_adapterSubmitToHost.Execute();
		});
	}
}
