namespace Microsoft.AnalysisServices;

internal class MiningModelBody : ProcessableMajorObjectBody
{
	public string algorithm;

	public AlgorithmParameterCollection parameters = new AlgorithmParameterCollection();

	public TranslationCollection translations;

	public MiningModelColumnCollection columns;

	public bool allowDrillThrough;

	public MiningModelPermissionCollection permissions;

	public int language;

	public string collation;

	public string filter;

	public FoldingParameters foldingParameters;

	public MiningModelBody(MiningModel parent)
		: base((ProcessableMajorObject)(object)parent)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		translations = new TranslationCollection((ModelComponent)(object)parent);
		columns = new MiningModelColumnCollection(parent);
		permissions = new MiningModelPermissionCollection(parent);
	}
}
