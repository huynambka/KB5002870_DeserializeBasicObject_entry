namespace Microsoft.AnalysisServices.Tabular;

public sealed class ModelRoleMemberAnnotationCollection : NamedMetadataObjectCollection<Annotation, ModelRoleMember>
{
	public ModelRoleMemberAnnotationCollection(ModelRoleMember parent)
		: base(ObjectType.Annotation, parent)
	{
	}

	internal ModelRoleMemberAnnotationCollection(ModelRoleMember parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Annotation, parent, comparerInfo)
	{
	}
}
