namespace Microsoft.OData.Edm;

public class EdmNavigationPropertyBinding : IEdmNavigationPropertyBinding
{
	private IEdmNavigationProperty navigationProperty;

	private IEdmNavigationSource target;

	private IEdmPathExpression path;

	public IEdmNavigationProperty NavigationProperty => navigationProperty;

	public IEdmNavigationSource Target => target;

	public IEdmPathExpression Path => path;

	public EdmNavigationPropertyBinding(IEdmNavigationProperty navigationProperty, IEdmNavigationSource target)
	{
		this.navigationProperty = navigationProperty;
		this.target = target;
		path = new EdmPathExpression((navigationProperty == null) ? string.Empty : navigationProperty.Name);
	}

	public EdmNavigationPropertyBinding(IEdmNavigationProperty navigationProperty, IEdmNavigationSource target, IEdmPathExpression bindingPath)
	{
		this.navigationProperty = navigationProperty;
		this.target = target;
		path = bindingPath;
	}
}
