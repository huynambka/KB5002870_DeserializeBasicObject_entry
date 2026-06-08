using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal class BadNavigationProperty : BadElement, IEdmNavigationProperty, IEdmProperty, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly string name;

	private readonly IEdmStructuredType declaringType;

	private readonly Cache<BadNavigationProperty, IEdmTypeReference> type = new Cache<BadNavigationProperty, IEdmTypeReference>();

	private static readonly Func<BadNavigationProperty, IEdmTypeReference> ComputeTypeFunc = (BadNavigationProperty me) => me.ComputeType();

	public string Name => name;

	public IEdmStructuredType DeclaringType => declaringType;

	public IEdmTypeReference Type => type.GetValue(this, ComputeTypeFunc, null);

	public string DefaultValueString => null;

	public EdmPropertyKind PropertyKind => EdmPropertyKind.None;

	public IEdmNavigationProperty Partner => null;

	public EdmOnDeleteAction OnDelete => EdmOnDeleteAction.None;

	public IEdmReferentialConstraint ReferentialConstraint => null;

	public bool ContainsTarget => false;

	public BadNavigationProperty(IEdmStructuredType declaringType, string name, IEnumerable<EdmError> errors)
		: base(errors)
	{
		this.name = name ?? string.Empty;
		this.declaringType = declaringType;
	}

	public override string ToString()
	{
		EdmError edmError = base.Errors.FirstOrDefault();
		return string.Concat(edmError.ErrorCode, ":", this.ToTraceString());
	}

	private IEdmTypeReference ComputeType()
	{
		return new BadTypeReference(new BadType(base.Errors), isNullable: true);
	}
}
