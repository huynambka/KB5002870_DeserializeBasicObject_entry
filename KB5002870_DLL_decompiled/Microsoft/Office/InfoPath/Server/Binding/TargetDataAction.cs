namespace Microsoft.Office.InfoPath.Server.Binding;

internal abstract class TargetDataAction : DataAction
{
	protected string _expressionId;

	internal TargetDataAction(string expressionId)
	{
		_expressionId = expressionId;
	}
}
