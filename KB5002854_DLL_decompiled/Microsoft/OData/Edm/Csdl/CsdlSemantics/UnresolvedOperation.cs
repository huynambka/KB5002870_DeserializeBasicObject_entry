using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class UnresolvedOperation : BadElement, IEdmOperation, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement, IUnresolvedElement
{
	private readonly string namespaceName;

	private readonly string name;

	private readonly IEdmTypeReference returnType;

	public string Namespace => namespaceName;

	public string Name => name;

	public IEdmTypeReference ReturnType => returnType;

	public IEnumerable<IEdmOperationParameter> Parameters => Enumerable.Empty<IEdmOperationParameter>();

	public bool IsBound => false;

	public IEdmPathExpression EntitySetPath => null;

	public EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.None;

	public UnresolvedOperation(string qualifiedName, string errorMessage, EdmLocation location)
		: base(new EdmError[1]
		{
			new EdmError(location, EdmErrorCode.BadUnresolvedOperation, errorMessage)
		})
	{
		qualifiedName = qualifiedName ?? string.Empty;
		EdmUtil.TryGetNamespaceNameFromQualifiedName(qualifiedName, out namespaceName, out name);
		returnType = new BadTypeReference(new BadType(base.Errors), isNullable: true);
	}

	public IEdmOperationParameter FindParameter(string name)
	{
		return null;
	}
}
