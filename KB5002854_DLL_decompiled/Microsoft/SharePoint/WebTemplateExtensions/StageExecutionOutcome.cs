namespace Microsoft.SharePoint.WebTemplateExtensions;

internal class StageExecutionOutcome
{
	public enum Outcomes
	{
		Success,
		Failed,
		NoOp,
		SucceededWithException
	}

	public Outcomes Outcome;

	public string Text;

	public StageExecutionOutcome(Outcomes outcome)
	{
		Outcome = outcome;
	}

	public StageExecutionOutcome(Outcomes outcome, string text)
		: this(outcome)
	{
		Text = text;
	}
}
