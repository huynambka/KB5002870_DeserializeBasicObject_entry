namespace Microsoft.AnalysisServices.Streaming.OnPremise.Tasks;

internal abstract class ScheduleInsertionScope
{
	private BaseTask originalTaskToInsert;

	protected BaseTask OriginalTaskToInsert => originalTaskToInsert;

	public abstract BaseTask TaskToInsert { get; }

	public ScheduleInsertionScope(BaseTask taskToInsert)
	{
		originalTaskToInsert = taskToInsert;
	}

	public abstract BaseTask Process(BaseTask task);
}
