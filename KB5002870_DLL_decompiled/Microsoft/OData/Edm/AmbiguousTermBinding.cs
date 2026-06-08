using System;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal class AmbiguousTermBinding : AmbiguousBinding<IEdmTerm>, IEdmTerm, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly IEdmTerm first;

	private readonly Cache<AmbiguousTermBinding, IEdmTypeReference> type = new Cache<AmbiguousTermBinding, IEdmTypeReference>();

	private static readonly Func<AmbiguousTermBinding, IEdmTypeReference> ComputeTypeFunc = (AmbiguousTermBinding me) => me.ComputeType();

	private readonly string appliesTo;

	private readonly string defaultValue;

	public EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.Term;

	public string Namespace => first.Namespace ?? string.Empty;

	public IEdmTypeReference Type => type.GetValue(this, ComputeTypeFunc, null);

	public string AppliesTo => appliesTo;

	public string DefaultValue => defaultValue;

	public AmbiguousTermBinding(IEdmTerm first, IEdmTerm second)
		: base(first, second)
	{
		this.first = first;
	}

	private IEdmTypeReference ComputeType()
	{
		return new BadTypeReference(new BadType(base.Errors), isNullable: true);
	}
}
