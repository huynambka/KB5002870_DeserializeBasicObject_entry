using System;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class UnresolvedParameter : BadElement, IEdmOperationParameter, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement, IUnresolvedElement
{
	private readonly Cache<UnresolvedParameter, IEdmTypeReference> type = new Cache<UnresolvedParameter, IEdmTypeReference>();

	private static readonly Func<UnresolvedParameter, IEdmTypeReference> ComputeTypeFunc = (UnresolvedParameter me) => me.ComputeType();

	public string Name { get; private set; }

	public IEdmTypeReference Type => type.GetValue(this, ComputeTypeFunc, null);

	public IEdmOperation DeclaringOperation { get; private set; }

	public UnresolvedParameter(IEdmOperation declaringOperation, string name, EdmLocation location)
		: base(new EdmError[1]
		{
			new EdmError(location, EdmErrorCode.BadUnresolvedParameter, Strings.Bad_UnresolvedParameter(name))
		})
	{
		Name = name ?? string.Empty;
		DeclaringOperation = declaringOperation;
	}

	private IEdmTypeReference ComputeType()
	{
		return new BadTypeReference(new BadType(base.Errors), isNullable: true);
	}
}
