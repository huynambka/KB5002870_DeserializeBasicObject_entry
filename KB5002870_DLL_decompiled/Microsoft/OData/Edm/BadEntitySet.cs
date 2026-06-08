using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal class BadEntitySet : BadElement, IEdmEntitySet, IEdmEntitySetBase, IEdmNavigationSource, IEdmEntityContainerElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly string name;

	private readonly IEdmEntityContainer container;

	public string Name => name;

	public EdmContainerElementKind ContainerElementKind => EdmContainerElementKind.EntitySet;

	public IEdmEntityContainer Container => container;

	public IEnumerable<IEdmNavigationPropertyBinding> NavigationPropertyBindings => Enumerable.Empty<IEdmNavigationPropertyBinding>();

	public IEdmPathExpression Path => null;

	public IEdmType Type => new EdmCollectionType(new EdmEntityTypeReference(new BadEntityType(string.Empty, base.Errors), isNullable: false));

	public BadEntitySet(string name, IEdmEntityContainer container, IEnumerable<EdmError> errors)
		: base(errors)
	{
		this.name = name ?? string.Empty;
		this.container = container;
	}

	public IEdmNavigationSource FindNavigationTarget(IEdmNavigationProperty property)
	{
		return null;
	}

	public IEdmNavigationSource FindNavigationTarget(IEdmNavigationProperty navigationProperty, IEdmPathExpression bindingPath)
	{
		return null;
	}

	public IEnumerable<IEdmNavigationPropertyBinding> FindNavigationPropertyBindings(IEdmNavigationProperty navigationProperty)
	{
		return null;
	}
}
