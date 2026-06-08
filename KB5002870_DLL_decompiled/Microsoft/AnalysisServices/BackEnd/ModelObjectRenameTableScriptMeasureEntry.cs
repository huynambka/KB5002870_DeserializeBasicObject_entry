namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class ModelObjectRenameTableScriptMeasureEntry : ModelObjectRenameEntry
{
	private Dimension Dimension;

	private string ScriptMeasureName;

	public ModelObjectRenameTableScriptMeasureEntry(Dimension dimension, string scriptMeasureName, string newScriptMeasure, FixUpExpressions fixupExpressions)
		: base(newScriptMeasure, fixupExpressions)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Dimension = dimension;
		ScriptMeasureName = scriptMeasureName;
	}

	public override void DoRename()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Dimension.RenameScriptMeasure(ScriptMeasureName, base.NewName, base.FixUpExpressions);
	}
}
