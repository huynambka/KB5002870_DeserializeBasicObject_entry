using System.Collections.Generic;

namespace Microsoft.OData.Edm;

public interface IEdmNavigationSource : IEdmNamedElement, IEdmElement
{
	IEnumerable<IEdmNavigationPropertyBinding> NavigationPropertyBindings { get; }

	IEdmPathExpression Path { get; }

	IEdmType Type { get; }

	IEdmNavigationSource FindNavigationTarget(IEdmNavigationProperty navigationProperty);

	IEdmNavigationSource FindNavigationTarget(IEdmNavigationProperty navigationProperty, IEdmPathExpression bindingPath);

	IEnumerable<IEdmNavigationPropertyBinding> FindNavigationPropertyBindings(IEdmNavigationProperty navigationProperty);
}
