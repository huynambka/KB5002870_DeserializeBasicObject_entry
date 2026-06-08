namespace Microsoft.AnalysisServices.Tabular;

public sealed class ModelRoleAnnotationCollection : NamedMetadataObjectCollection<Annotation, ModelRole>
{
	public ModelRoleAnnotationCollection(ModelRole parent)
		: base(ObjectType.Annotation, parent)
	{
	}

	internal ModelRoleAnnotationCollection(ModelRole parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Annotation, parent, comparerInfo)
	{
	}
}
