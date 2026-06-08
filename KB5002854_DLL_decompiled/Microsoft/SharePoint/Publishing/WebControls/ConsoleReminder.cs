namespace Microsoft.SharePoint.Publishing.WebControls;

internal sealed class ConsoleReminder
{
	private ConsoleNode providedAction;

	public ConsoleNode Action => providedAction;

	private ConsoleReminder()
	{
		providedAction = new ConsoleNode();
	}

	public ConsoleReminder(ConsoleNode action)
	{
		providedAction = action;
	}
}
