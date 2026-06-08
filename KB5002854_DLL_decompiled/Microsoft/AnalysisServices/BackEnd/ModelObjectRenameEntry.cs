namespace Microsoft.AnalysisServices.BackEnd;

internal abstract class ModelObjectRenameEntry
{
	protected string NewName { get; private set; }

	protected FixUpExpressions FixUpExpressions { get; private set; }

	public ModelObjectRenameEntry(string newName, FixUpExpressions fixupExpressions)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		FixUpExpressions = fixupExpressions;
		NewName = newName;
	}

	public abstract void DoRename();
}
