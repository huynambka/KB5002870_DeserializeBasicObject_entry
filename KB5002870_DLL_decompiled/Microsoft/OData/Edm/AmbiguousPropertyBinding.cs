using System;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal class AmbiguousPropertyBinding : AmbiguousBinding<IEdmProperty>, IEdmProperty, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly IEdmStructuredType declaringType;

	private readonly Cache<AmbiguousPropertyBinding, IEdmTypeReference> type = new Cache<AmbiguousPropertyBinding, IEdmTypeReference>();

	private static readonly Func<AmbiguousPropertyBinding, IEdmTypeReference> ComputeTypeFunc = (AmbiguousPropertyBinding me) => me.ComputeType();

	public EdmPropertyKind PropertyKind => EdmPropertyKind.None;

	public IEdmTypeReference Type => type.GetValue(this, ComputeTypeFunc, null);

	public IEdmStructuredType DeclaringType => declaringType;

	public AmbiguousPropertyBinding(IEdmStructuredType declaringType, IEdmProperty first, IEdmProperty second)
		: base(first, second)
	{
		this.declaringType = declaringType;
	}

	private IEdmTypeReference ComputeType()
	{
		return new BadTypeReference(new BadType(base.Errors), isNullable: true);
	}
}
