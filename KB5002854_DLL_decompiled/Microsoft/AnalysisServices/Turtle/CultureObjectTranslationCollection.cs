namespace Microsoft.AnalysisServices.Turtle;

public sealed class CultureObjectTranslationCollection : ObjectCollection<Culture, ObjectTranslation>
{
	internal CultureObjectTranslationCollection(Culture parent)
		: base(parent)
	{
	}
}
