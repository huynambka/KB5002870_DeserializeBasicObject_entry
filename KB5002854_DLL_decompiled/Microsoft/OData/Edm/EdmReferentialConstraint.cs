using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData.Edm;

public class EdmReferentialConstraint : IEdmReferentialConstraint
{
	private readonly IEnumerable<EdmReferentialConstraintPropertyPair> propertyPairs;

	public IEnumerable<EdmReferentialConstraintPropertyPair> PropertyPairs => propertyPairs;

	public EdmReferentialConstraint(IEnumerable<EdmReferentialConstraintPropertyPair> propertyPairs)
	{
		EdmUtil.CheckArgumentNull(propertyPairs, "propertyPairs");
		this.propertyPairs = propertyPairs.ToList();
	}

	public static EdmReferentialConstraint Create(IEnumerable<IEdmStructuralProperty> dependentProperties, IEnumerable<IEdmStructuralProperty> principalProperties)
	{
		EdmUtil.CheckArgumentNull(dependentProperties, "dependentProperties");
		EdmUtil.CheckArgumentNull(principalProperties, "principalProperties");
		List<IEdmStructuralProperty> list = new List<IEdmStructuralProperty>(dependentProperties);
		List<IEdmStructuralProperty> principalPropertyList = new List<IEdmStructuralProperty>(principalProperties);
		if (list.Count != principalPropertyList.Count)
		{
			throw new ArgumentException(Strings.Constructable_DependentPropertyCountMustMatchNumberOfPropertiesOnPrincipalType(principalPropertyList.Count, list.Count));
		}
		return new EdmReferentialConstraint(list.Select((IEdmStructuralProperty d, int i) => new EdmReferentialConstraintPropertyPair(d, principalPropertyList[i])));
	}
}
