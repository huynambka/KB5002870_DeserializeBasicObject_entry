namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class ModelObjectRenameTableEntry : ModelObjectRenameEntry
{
	private Dimension Dimension;

	public ModelObjectRenameTableEntry(Dimension dimension, string newName, FixUpExpressions fixupExpressions)
		: base(newName, fixupExpressions)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Dimension = dimension;
	}

	public override void DoRename()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Dimension.Rename(base.NewName, base.FixUpExpressions);
	}
}
