using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal class AmbiguousEntitySetBinding : AmbiguousBinding<IEdmEntitySet>, IEdmEntitySet, IEdmEntitySetBase, IEdmNavigationSource, IEdmEntityContainerElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	public EdmContainerElementKind ContainerElementKind => EdmContainerElementKind.EntitySet;

	public IEdmEntityContainer Container => base.Bindings.FirstOrDefault()?.Container;

	public IEdmPathExpression Path => null;

	public IEdmType Type => new EdmCollectionType(new EdmEntityTypeReference(new BadEntityType(string.Empty, base.Errors), isNullable: false));

	public IEnumerable<IEdmNavigationPropertyBinding> NavigationPropertyBindings => Enumerable.Empty<IEdmNavigationPropertyBinding>();

	public AmbiguousEntitySetBinding(IEdmEntitySet first, IEdmEntitySet second)
		: base(first, second)
	{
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
