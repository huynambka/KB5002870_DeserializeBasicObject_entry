using System.Diagnostics.CodeAnalysis;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public class EdmStructuralProperty : EdmProperty, IEdmStructuralProperty, IEdmProperty, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly string defaultValueString;

	[SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", Justification = "defaultValue might be confused for an IEdmValue.")]
	public string DefaultValueString => defaultValueString;

	public override EdmPropertyKind PropertyKind => EdmPropertyKind.Structural;

	public EdmStructuralProperty(IEdmStructuredType declaringType, string name, IEdmTypeReference type)
		: this(declaringType, name, type, null)
	{
	}

	[SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", MessageId = "string", Justification = "defaultValue might be confused for an IEdmValue.")]
	public EdmStructuralProperty(IEdmStructuredType declaringType, string name, IEdmTypeReference type, string defaultValueString)
		: base(declaringType, name, type)
	{
		this.defaultValueString = defaultValueString;
	}
}
