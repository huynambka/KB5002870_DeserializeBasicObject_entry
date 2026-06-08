using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class UnresolvedVocabularyTerm : EdmElement, IEdmTerm, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement, IUnresolvedElement
{
	private class UnresolvedTermTypeReference : IEdmTypeReference, IEdmElement
	{
		private class UnresolvedTermType : IEdmType, IEdmElement
		{
			public EdmTypeKind TypeKind => EdmTypeKind.None;
		}

		private readonly UnresolvedTermType definition = new UnresolvedTermType();

		public bool IsNullable => false;

		public IEdmType Definition => definition;
	}

	private readonly UnresolvedTermTypeReference type = new UnresolvedTermTypeReference();

	private readonly string namespaceName;

	private readonly string name;

	private readonly string appliesTo;

	private readonly string defaultValue;

	public string Namespace => namespaceName;

	public string Name => name;

	public EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.Term;

	public IEdmTypeReference Type => type;

	public string AppliesTo => appliesTo;

	public string DefaultValue => defaultValue;

	public UnresolvedVocabularyTerm(string qualifiedName)
	{
		qualifiedName = qualifiedName ?? string.Empty;
		EdmUtil.TryGetNamespaceNameFromQualifiedName(qualifiedName, out namespaceName, out name);
	}
}
