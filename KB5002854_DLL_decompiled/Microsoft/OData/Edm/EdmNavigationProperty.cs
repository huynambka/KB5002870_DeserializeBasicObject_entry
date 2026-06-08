using System;
using System.Collections.Generic;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public sealed class EdmNavigationProperty : EdmProperty, IEdmNavigationProperty, IEdmProperty, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly IEdmReferentialConstraint referentialConstraint;

	private readonly bool containsTarget;

	private readonly EdmOnDeleteAction onDelete;

	private IEdmNavigationProperty partner;

	public override EdmPropertyKind PropertyKind => EdmPropertyKind.Navigation;

	public bool ContainsTarget => containsTarget;

	public IEdmReferentialConstraint ReferentialConstraint => referentialConstraint;

	public EdmOnDeleteAction OnDelete => onDelete;

	public IEdmNavigationProperty Partner => partner;

	internal IEdmPathExpression PartnerPath { get; private set; }

	private EdmNavigationProperty(IEdmStructuredType declaringType, string name, IEdmTypeReference type, IEnumerable<IEdmStructuralProperty> dependentProperties, IEnumerable<IEdmStructuralProperty> principalProperties, bool containsTarget, EdmOnDeleteAction onDelete)
		: base(declaringType, name, type)
	{
		this.containsTarget = containsTarget;
		this.onDelete = onDelete;
		if (dependentProperties != null)
		{
			referentialConstraint = EdmReferentialConstraint.Create(dependentProperties, principalProperties);
		}
	}

	public static EdmNavigationProperty CreateNavigationProperty(IEdmStructuredType declaringType, EdmNavigationPropertyInfo propertyInfo)
	{
		EdmUtil.CheckArgumentNull(propertyInfo, "propertyInfo");
		EdmUtil.CheckArgumentNull(propertyInfo.Name, "propertyInfo.Name");
		EdmUtil.CheckArgumentNull(propertyInfo.Target, "propertyInfo.Target");
		return new EdmNavigationProperty(declaringType, propertyInfo.Name, CreateNavigationPropertyType(propertyInfo.Target, propertyInfo.TargetMultiplicity, "propertyInfo.TargetMultiplicity"), propertyInfo.DependentProperties, propertyInfo.PrincipalProperties, propertyInfo.ContainsTarget, propertyInfo.OnDelete);
	}

	public static EdmNavigationProperty CreateNavigationPropertyWithPartner(EdmNavigationPropertyInfo propertyInfo, EdmNavigationPropertyInfo partnerInfo)
	{
		EdmUtil.CheckArgumentNull(propertyInfo, "propertyInfo");
		EdmUtil.CheckArgumentNull(propertyInfo.Name, "propertyInfo.Name");
		EdmUtil.CheckArgumentNull(propertyInfo.Target, "propertyInfo.Target");
		EdmUtil.CheckArgumentNull(partnerInfo, "partnerInfo");
		EdmUtil.CheckArgumentNull(partnerInfo.Name, "partnerInfo.Name");
		EdmUtil.CheckArgumentNull(partnerInfo.Target, "partnerInfo.Target");
		EdmNavigationProperty edmNavigationProperty = new EdmNavigationProperty(partnerInfo.Target, propertyInfo.Name, CreateNavigationPropertyType(propertyInfo.Target, propertyInfo.TargetMultiplicity, "propertyInfo.TargetMultiplicity"), propertyInfo.DependentProperties, propertyInfo.PrincipalProperties, propertyInfo.ContainsTarget, propertyInfo.OnDelete);
		EdmNavigationProperty edmNavigationProperty2 = new EdmNavigationProperty(propertyInfo.Target, partnerInfo.Name, CreateNavigationPropertyType(partnerInfo.Target, partnerInfo.TargetMultiplicity, "partnerInfo.TargetMultiplicity"), partnerInfo.DependentProperties, partnerInfo.PrincipalProperties, partnerInfo.ContainsTarget, partnerInfo.OnDelete);
		edmNavigationProperty.SetPartner(edmNavigationProperty2, new EdmPathExpression(edmNavigationProperty2.Name));
		edmNavigationProperty2.SetPartner(edmNavigationProperty, new EdmPathExpression(edmNavigationProperty.Name));
		return edmNavigationProperty;
	}

	public static EdmNavigationProperty CreateNavigationPropertyWithPartner(string propertyName, IEdmTypeReference propertyType, IEnumerable<IEdmStructuralProperty> dependentProperties, IEnumerable<IEdmStructuralProperty> principalProperties, bool containsTarget, EdmOnDeleteAction onDelete, string partnerPropertyName, IEdmTypeReference partnerPropertyType, IEnumerable<IEdmStructuralProperty> partnerDependentProperties, IEnumerable<IEdmStructuralProperty> partnerPrincipalProperties, bool partnerContainsTarget, EdmOnDeleteAction partnerOnDelete)
	{
		EdmUtil.CheckArgumentNull(propertyName, "propertyName");
		EdmUtil.CheckArgumentNull(propertyType, "propertyType");
		EdmUtil.CheckArgumentNull(partnerPropertyName, "partnerPropertyName");
		EdmUtil.CheckArgumentNull(partnerPropertyType, "partnerPropertyType");
		IEdmEntityType entityType = GetEntityType(partnerPropertyType);
		if (entityType == null)
		{
			throw new ArgumentException(Strings.Constructable_EntityTypeOrCollectionOfEntityTypeExpected, "partnerPropertyType");
		}
		IEdmEntityType entityType2 = GetEntityType(propertyType);
		if (entityType2 == null)
		{
			throw new ArgumentException(Strings.Constructable_EntityTypeOrCollectionOfEntityTypeExpected, "propertyType");
		}
		EdmNavigationProperty edmNavigationProperty = new EdmNavigationProperty(entityType, propertyName, propertyType, dependentProperties, principalProperties, containsTarget, onDelete);
		EdmNavigationProperty edmNavigationProperty2 = new EdmNavigationProperty(entityType2, partnerPropertyName, partnerPropertyType, partnerDependentProperties, partnerPrincipalProperties, partnerContainsTarget, partnerOnDelete);
		edmNavigationProperty.SetPartner(edmNavigationProperty2, new EdmPathExpression(edmNavigationProperty2.Name));
		edmNavigationProperty2.SetPartner(edmNavigationProperty, new EdmPathExpression(edmNavigationProperty.Name));
		return edmNavigationProperty;
	}

	internal void SetPartner(IEdmNavigationProperty navigationProperty, IEdmPathExpression navigationPropertyPath)
	{
		partner = navigationProperty;
		PartnerPath = navigationPropertyPath;
	}

	private static IEdmEntityType GetEntityType(IEdmTypeReference type)
	{
		IEdmEntityType result = null;
		if (type.IsEntity())
		{
			result = (IEdmEntityType)type.Definition;
		}
		else if (type.IsCollection())
		{
			type = ((IEdmCollectionType)type.Definition).ElementType;
			if (type.IsEntity())
			{
				result = (IEdmEntityType)type.Definition;
			}
		}
		return result;
	}

	private static IEdmTypeReference CreateNavigationPropertyType(IEdmEntityType entityType, EdmMultiplicity multiplicity, string multiplicityParameterName)
	{
		return multiplicity switch
		{
			EdmMultiplicity.ZeroOrOne => new EdmEntityTypeReference(entityType, isNullable: true), 
			EdmMultiplicity.One => new EdmEntityTypeReference(entityType, isNullable: false), 
			EdmMultiplicity.Many => EdmCoreModel.GetCollection(new EdmEntityTypeReference(entityType, isNullable: false)), 
			_ => throw new ArgumentOutOfRangeException(multiplicityParameterName, Strings.UnknownEnumVal_Multiplicity(multiplicity)), 
		};
	}
}
