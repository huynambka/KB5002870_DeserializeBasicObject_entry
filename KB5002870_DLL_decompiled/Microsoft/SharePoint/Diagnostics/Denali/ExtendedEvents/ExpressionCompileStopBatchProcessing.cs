namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ExpressionCompileStopBatchProcessing : SqlDenaliExtendedEvent
{
	public override string EventName => "sqlserver.expression_compile_stop_batch_processing";

	public override void SetData(int id, string value)
	{
	}
}
