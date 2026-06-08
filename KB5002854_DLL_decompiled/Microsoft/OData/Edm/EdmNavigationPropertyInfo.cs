using System.Collections.Generic;

namespace Microsoft.OData.Edm;

public sealed class EdmNavigationPropertyInfo
{
	public string Name { get; set; }

	public IEdmEntityType Target { get; set; }

	public EdmMultiplicity TargetMultiplicity { get; set; }

	public IEnumerable<IEdmStructuralProperty> DependentProperties { get; set; }

	public IEnumerable<IEdmStructuralProperty> PrincipalProperties { get; set; }

	public bool ContainsTarget { get; set; }

	public EdmOnDeleteAction OnDelete { get; set; }

	public EdmNavigationPropertyInfo Clone()
	{
		EdmNavigationPropertyInfo edmNavigationPropertyInfo = new EdmNavigationPropertyInfo();
		edmNavigationPropertyInfo.Name = Name;
		edmNavigationPropertyInfo.Target = Target;
		edmNavigationPropertyInfo.TargetMultiplicity = TargetMultiplicity;
		edmNavigationPropertyInfo.DependentProperties = DependentProperties;
		edmNavigationPropertyInfo.PrincipalProperties = PrincipalProperties;
		edmNavigationPropertyInfo.ContainsTarget = ContainsTarget;
		edmNavigationPropertyInfo.OnDelete = OnDelete;
		return edmNavigationPropertyInfo;
	}
}
