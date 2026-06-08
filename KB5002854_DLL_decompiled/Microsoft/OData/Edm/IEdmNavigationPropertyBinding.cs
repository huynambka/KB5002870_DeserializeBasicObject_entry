namespace Microsoft.OData.Edm;

public interface IEdmNavigationPropertyBinding
{
	IEdmNavigationProperty NavigationProperty { get; }

	IEdmNavigationSource Target { get; }

	IEdmPathExpression Path { get; }
}
