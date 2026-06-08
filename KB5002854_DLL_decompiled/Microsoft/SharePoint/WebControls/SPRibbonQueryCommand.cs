namespace Microsoft.SharePoint.WebControls;

public sealed class SPRibbonQueryCommand : SPRibbonCommand
{
	public SPRibbonQueryCommand(string commandId, bool state)
		: this(commandId, state, null)
	{
	}

	public SPRibbonQueryCommand(string commandId, bool state, string enabledStatement)
		: base(commandId, null, enabledStatement)
	{
		base.HandlerStatement = "properties.On = " + (state ? "true" : "false");
	}
}
