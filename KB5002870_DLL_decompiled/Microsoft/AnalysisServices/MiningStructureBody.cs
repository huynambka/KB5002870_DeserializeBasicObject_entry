namespace Microsoft.AnalysisServices;

internal class MiningStructureBody : ProcessableMajorObjectBody
{
	public Binding source;

	public TranslationCollection translations;

	public int language;

	public string collation;

	public MiningStructureColumnCollection columns;

	public MiningModelCollection miningModels;

	public MiningStructurePermissionCollection permissions;

	public ErrorConfiguration errorConfiguration;

	public MiningStructureCacheMode cacheMode;

	public int holdoutMaxPercent;

	public long holdoutMaxCases;

	public long holdoutSeed;

	public long holdoutActualSize;

	public MiningStructureBody(MiningStructure parent)
		: base((ProcessableMajorObject)(object)parent)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		translations = new TranslationCollection((ModelComponent)(object)parent);
		columns = new MiningStructureColumnCollection(parent);
		miningModels = new MiningModelCollection(parent);
		permissions = new MiningStructurePermissionCollection(parent);
	}
}
