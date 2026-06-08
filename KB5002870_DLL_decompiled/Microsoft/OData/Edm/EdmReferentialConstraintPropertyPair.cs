namespace Microsoft.OData.Edm;

public class EdmReferentialConstraintPropertyPair
{
	public IEdmStructuralProperty DependentProperty { get; private set; }

	public IEdmStructuralProperty PrincipalProperty { get; private set; }

	public EdmReferentialConstraintPropertyPair(IEdmStructuralProperty dependentProperty, IEdmStructuralProperty principalProperty)
	{
		EdmUtil.CheckArgumentNull(dependentProperty, "dependentProperty");
		EdmUtil.CheckArgumentNull(principalProperty, "principalProperty");
		DependentProperty = dependentProperty;
		PrincipalProperty = principalProperty;
	}
}
