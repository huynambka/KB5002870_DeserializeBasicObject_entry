using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal class BadProperty : BadElement, IEdmStructuralProperty, IEdmProperty, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly string name;

	private readonly IEdmStructuredType declaringType;

	private readonly Cache<BadProperty, IEdmTypeReference> type = new Cache<BadProperty, IEdmTypeReference>();

	private static readonly Func<BadProperty, IEdmTypeReference> ComputeTypeFunc = (BadProperty me) => me.ComputeType();

	public string Name => name;

	public IEdmStructuredType DeclaringType => declaringType;

	public IEdmTypeReference Type => type.GetValue(this, ComputeTypeFunc, null);

	public string DefaultValueString => null;

	public EdmPropertyKind PropertyKind => EdmPropertyKind.None;

	public BadProperty(IEdmStructuredType declaringType, string name, IEnumerable<EdmError> errors)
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
