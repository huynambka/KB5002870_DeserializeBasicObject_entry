namespace Cobalt;

public class RequestDependency : IDiagnosticDumpable
{
	private readonly Request _dependentOn;

	private readonly Error _resultTrigger;

	private readonly bool _triggerOnErrorIsFound;

	public bool TriggerOnErrorIsFound => _triggerOnErrorIsFound;

	public Request DependentOn => _dependentOn;

	public Error ResultTrigger => _resultTrigger;

	public FormattedString DiagnosticDumpName => "RequestDependency";

	public RequestDependency(Request dependentOn, Error resultTrigger, bool triggerOnErrorIsFound = true)
	{
		_dependentOn = dependentOn;
		_resultTrigger = resultTrigger;
		_triggerOnErrorIsFound = triggerOnErrorIsFound;
	}

	public static RequestDependency CreateOrderingOnlyDependency(Request dependentOn)
	{
		NoOpRequest noOpRequest = new NoOpRequest();
		dependentOn.RequestBatch.AddRequest(noOpRequest);
		noOpRequest.AddDependency(new RequestDependency(dependentOn, null), RequestDependencyType.Or);
		noOpRequest.AddDependency(new RequestDependency(dependentOn, null, triggerOnErrorIsFound: false), RequestDependencyType.Or);
		return new RequestDependency(noOpRequest, new Error(ErrorValue.RequestDependencyNotSatisfied), triggerOnErrorIsFound: false);
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("TriggerOnErrorIsFound", TriggerOnErrorIsFound);
		if (ResultTrigger == null)
		{
			diagnosticDumpTable.AddRow("ResultTrigger", "Success");
		}
		else
		{
			diagnosticDumpTable.AddRow("ResultTrigger", ResultTrigger);
		}
		return diagnosticDumpTable;
	}
}
