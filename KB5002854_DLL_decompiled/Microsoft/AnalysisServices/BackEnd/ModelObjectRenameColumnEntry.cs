namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class ModelObjectRenameColumnEntry : ModelObjectRenameEntry
{
	private DimensionAttribute DimensionAttribute;

	public ModelObjectRenameColumnEntry(DimensionAttribute dimensionAttribute, string newName, FixUpExpressions fixupExpressions)
		: base(newName, fixupExpressions)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		DimensionAttribute = dimensionAttribute;
	}

	public override void DoRename()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		DimensionAttribute.Rename(base.NewName, base.FixUpExpressions);
	}
}
