using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal class AmbiguousSingletonBinding : AmbiguousBinding<IEdmSingleton>, IEdmSingleton, IEdmEntityContainerElement, IEdmVocabularyAnnotatable, IEdmNavigationSource, IEdmNamedElement, IEdmElement
{
	public IEdmType Type => new BadEntityType(string.Empty, base.Errors);

	public EdmContainerElementKind ContainerElementKind => EdmContainerElementKind.Singleton;

	public IEdmEntityContainer Container => base.Bindings.FirstOrDefault()?.Container;

	public IEdmPathExpression Path => null;

	public IEnumerable<IEdmNavigationPropertyBinding> NavigationPropertyBindings => Enumerable.Empty<IEdmNavigationPropertyBinding>();

	public AmbiguousSingletonBinding(IEdmSingleton first, IEdmSingleton second)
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
