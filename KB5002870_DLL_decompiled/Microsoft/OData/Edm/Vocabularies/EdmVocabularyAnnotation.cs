namespace Microsoft.OData.Edm.Vocabularies;

public class EdmVocabularyAnnotation : EdmElement, IEdmVocabularyAnnotation, IEdmElement
{
	private readonly IEdmVocabularyAnnotatable target;

	private readonly IEdmTerm term;

	private readonly string qualifier;

	private readonly IEdmExpression value;

	public IEdmVocabularyAnnotatable Target => target;

	public IEdmTerm Term => term;

	public string Qualifier => qualifier;

	public IEdmExpression Value => value;

	public EdmVocabularyAnnotation(IEdmVocabularyAnnotatable target, IEdmTerm term, IEdmExpression value)
		: this(target, term, null, value)
	{
	}

	public EdmVocabularyAnnotation(IEdmVocabularyAnnotatable target, IEdmTerm term, string qualifier, IEdmExpression value)
	{
		EdmUtil.CheckArgumentNull(target, "target");
		EdmUtil.CheckArgumentNull(term, "term");
		EdmUtil.CheckArgumentNull(value, "value");
		this.target = target;
		this.term = term;
		this.qualifier = qualifier;
		this.value = value;
	}
}
