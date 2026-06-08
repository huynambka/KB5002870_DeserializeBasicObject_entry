namespace Microsoft.AnalysisServices;

internal class DimensionBody : ProcessableMajorObjectBody
{
	public ProactiveCaching proactiveCaching;

	public Binding source;

	public string miningModelID;

	public DimensionType type;

	public UnknownMemberBehavior unknownMember = UnknownMemberBehavior.None;

	public ErrorConfiguration errorConfiguration;

	public DimensionStorageMode storageMode;

	public DimensionStorageMode currentStorageMode;

	public bool writeEnabled;

	public int processingPriority;

	public DimensionPermissionCollection dimensionPermissions;

	public string dependsOnDimensionID;

	public int language;

	public string collation;

	public string unknownMemberName;

	public TranslationCollection unknownMemberTranslations;

	public ProcessingMode processingMode;

	public TranslationCollection translations;

	public DimensionAttributeCollection attributes;

	public string attributeAllMemberName;

	public TranslationCollection attributeAllMemberTranslations;

	public HierarchyCollection hierarchies;

	public MdxMissingMemberMode mdxMissingMemberMode;

	public ProcessingGroup processingGroup;

	public ProcessingRecommendation processingRecommendation;

	public int stringStoresCompatibilityLevel = 1050;

	public int currentStringStoresCompatibilityLevel = 1050;

	public ProcessingState processingState;

	public RelationshipCollection relationships;

	public DimensionBody(Dimension parent)
		: base((ProcessableMajorObject)(object)parent)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		dimensionPermissions = new DimensionPermissionCollection(parent);
		unknownMemberTranslations = new TranslationCollection((ModelComponent)(object)parent);
		translations = new TranslationCollection((ModelComponent)(object)parent);
		attributes = new DimensionAttributeCollection(parent);
		attributeAllMemberTranslations = new TranslationCollection((ModelComponent)(object)parent);
		hierarchies = new HierarchyCollection(parent);
		relationships = new RelationshipCollection(parent);
	}
}
