namespace Microsoft.AnalysisServices.Turtle;

public sealed class ModelAnnotationCollection : AnnotationCollection<Model>
{
	internal ModelAnnotationCollection(Model parent)
		: base(parent)
	{
	}
}
