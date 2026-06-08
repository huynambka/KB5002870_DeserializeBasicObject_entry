using System;

namespace Microsoft.AnalysisServices;

public sealed class ScriptInfo
{
	private MajorObject obj;

	private ScriptAction action;

	private ScriptOptions options;

	private bool scriptDependents;

	public MajorObject Object => obj;

	public ScriptAction Action => action;

	public ScriptOptions Options => options;

	public bool ScriptDependents => scriptDependents;

	public ScriptInfo(MajorObject obj, ScriptAction action, ScriptOptions options, bool scriptDependents)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (obj is Server)
		{
			throw new ArgumentOutOfRangeException("obj", SR.ScriptInfo_InvalidObjectType);
		}
		if (action == ScriptAction.Delete && options != ScriptOptions.Default)
		{
			throw new ArgumentOutOfRangeException("options", options, SR.ScriptInfo_OptionsIncompatibleWithDeleteAction);
		}
		if ((options & ScriptOptions.ExcludePartitions) != ScriptOptions.Default && !(obj is Database) && !(obj is Cube) && !(obj is MeasureGroup))
		{
			throw new ArgumentOutOfRangeException("options", options, SR.ScriptInfo_OptionExcludePartitionsNotApplicable);
		}
		if ((options & ScriptOptions.ExcludePermissions) != ScriptOptions.Default && !(obj is Database) && !(obj is Dimension) && !(obj is Cube) && !(obj is MiningStructure) && !(obj is MiningModel))
		{
			throw new ArgumentOutOfRangeException("options", options, SR.ScriptInfo_OptionExcludePermissionsNotApplicable);
		}
		this.obj = obj;
		this.action = action;
		this.options = options;
		this.scriptDependents = scriptDependents;
	}
}
