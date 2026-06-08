namespace Microsoft.AnalysisServices;

internal class CubeBody : ProcessableMajorObjectBody
{
	public ProactiveCaching proactiveCaching;

	public int language;

	public string collation;

	public TranslationCollection translations;

	public CubeDimensionCollection dimensions;

	public CubePermissionCollection cubePermissions;

	public PerspectiveCollection perspectives;

	public string defaultMeasure;

	public bool visible = true;

	public MeasureGroupCollection measureGroups;

	public MdxScriptCollection mdxScripts;

	public DataSourceViewBinding source;

	public string aggregationPrefix;

	public int processingPriority;

	public StorageMode storageMode;

	public ProcessingMode processingMode;

	public KpiCollection kpis;

	public ErrorConfiguration errorConfiguration;

	public ActionCollection actions;

	public string storageLocation;

	public long estimatedRows;

	public ScriptCacheProcessingMode scriptCacheProcessingMode;

	public ScriptErrorHandlingMode scriptErrorHandlingMode;

	public CubeBody(Cube parent)
		: base((ProcessableMajorObject)(object)parent)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		kpis = new KpiCollection(parent);
		measureGroups = new MeasureGroupCollection(parent);
		mdxScripts = new MdxScriptCollection(parent);
		translations = new TranslationCollection((ModelComponent)(object)parent);
		dimensions = new CubeDimensionCollection(parent);
		perspectives = new PerspectiveCollection(parent);
		cubePermissions = new CubePermissionCollection(parent);
		actions = new ActionCollection(parent);
	}
}
