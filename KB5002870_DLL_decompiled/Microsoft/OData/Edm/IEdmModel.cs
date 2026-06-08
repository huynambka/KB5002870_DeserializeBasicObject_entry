using System.Collections.Generic;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public interface IEdmModel : IEdmElement
{
	IEnumerable<IEdmSchemaElement> SchemaElements { get; }

	IEnumerable<IEdmVocabularyAnnotation> VocabularyAnnotations { get; }

	IEnumerable<IEdmModel> ReferencedModels { get; }

	IEnumerable<string> DeclaredNamespaces { get; }

	IEdmDirectValueAnnotationsManager DirectValueAnnotationsManager { get; }

	IEdmEntityContainer EntityContainer { get; }

	IEdmSchemaType FindDeclaredType(string qualifiedName);

	IEnumerable<IEdmOperation> FindDeclaredBoundOperations(IEdmType bindingType);

	IEnumerable<IEdmOperation> FindDeclaredBoundOperations(string qualifiedName, IEdmType bindingType);

	IEnumerable<IEdmOperation> FindDeclaredOperations(string qualifiedName);

	IEdmTerm FindDeclaredTerm(string qualifiedName);

	IEnumerable<IEdmVocabularyAnnotation> FindDeclaredVocabularyAnnotations(IEdmVocabularyAnnotatable element);

	IEnumerable<IEdmStructuredType> FindDirectlyDerivedTypes(IEdmStructuredType baseType);
}
