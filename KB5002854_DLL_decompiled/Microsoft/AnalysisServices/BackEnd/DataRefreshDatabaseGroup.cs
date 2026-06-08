namespace Microsoft.AnalysisServices.BackEnd;

public class DataRefreshDatabaseGroup
{
	private DataModelingSandbox sandbox;

	private ProcessType processType;

	public DataModelingSandbox Sandbox => sandbox;

	public string DatabaseName => sandbox.DatabaseName;

	public ProcessType ProcessType => processType;

	public DataRefreshDatabaseGroup(DataModelingSandbox sandbox, ProcessType processType)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		this.sandbox = sandbox;
		this.processType = processType;
	}
}
