using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public class EdmEntityType : EdmStructuredType, IEdmEntityType, IEdmStructuredType, IEdmSchemaType, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmType, IEdmElement
{
	private readonly string namespaceName;

	private readonly string name;

	private readonly bool hasStream;

	private List<IEdmStructuralProperty> declaredKey;

	public virtual IEnumerable<IEdmStructuralProperty> DeclaredKey => declaredKey;

	public EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.TypeDefinition;

	public string Namespace => namespaceName;

	public string Name => name;

	public override EdmTypeKind TypeKind => EdmTypeKind.Entity;

	public bool HasStream
	{
		get
		{
			if (!hasStream)
			{
				if (base.BaseType != null)
				{
					return this.BaseEntityType().HasStream;
				}
				return false;
			}
			return true;
		}
	}

	public EdmEntityType(string namespaceName, string name)
		: this(namespaceName, name, null, isAbstract: false, isOpen: false)
	{
	}

	public EdmEntityType(string namespaceName, string name, IEdmEntityType baseType)
		: this(namespaceName, name, baseType, isAbstract: false, isOpen: false)
	{
	}

	public EdmEntityType(string namespaceName, string name, IEdmEntityType baseType, bool isAbstract, bool isOpen)
		: this(namespaceName, name, baseType, isAbstract, isOpen, hasStream: false)
	{
	}

	public EdmEntityType(string namespaceName, string name, IEdmEntityType baseType, bool isAbstract, bool isOpen, bool hasStream)
		: base(isAbstract, isOpen, baseType)
	{
		EdmUtil.CheckArgumentNull(namespaceName, "namespaceName");
		EdmUtil.CheckArgumentNull(name, "name");
		this.namespaceName = namespaceName;
		this.name = name;
		this.hasStream = hasStream;
	}

	public void AddKeys(params IEdmStructuralProperty[] keyProperties)
	{
		AddKeys((IEnumerable<IEdmStructuralProperty>)keyProperties);
	}

	public void AddKeys(IEnumerable<IEdmStructuralProperty> keyProperties)
	{
		EdmUtil.CheckArgumentNull(keyProperties, "keyProperties");
		foreach (IEdmStructuralProperty keyProperty in keyProperties)
		{
			if (declaredKey == null)
			{
				declaredKey = new List<IEdmStructuralProperty>();
			}
			declaredKey.Add(keyProperty);
		}
	}

	public EdmNavigationProperty AddBidirectionalNavigation(EdmNavigationPropertyInfo propertyInfo, EdmNavigationPropertyInfo partnerInfo)
	{
		EdmUtil.CheckArgumentNull(propertyInfo, "propertyInfo");
		EdmUtil.CheckArgumentNull(propertyInfo.Target, "propertyInfo.Target");
		if (!(propertyInfo.Target is EdmEntityType edmEntityType))
		{
			throw new ArgumentException("propertyInfo.Target", Strings.Constructable_TargetMustBeStock(typeof(EdmEntityType).FullName));
		}
		EdmNavigationProperty edmNavigationProperty = EdmNavigationProperty.CreateNavigationPropertyWithPartner(propertyInfo, FixUpDefaultPartnerInfo(propertyInfo, partnerInfo));
		AddProperty(edmNavigationProperty);
		edmEntityType.AddProperty(edmNavigationProperty.Partner);
		return edmNavigationProperty;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
	public void SetNavigationPropertyPartner(EdmNavigationProperty navigationProperty, IEdmPathExpression navigationPropertyPath, EdmNavigationProperty partnerNavigationProperty, IEdmPathExpression partnerNavigationPropertyPath)
	{
		navigationProperty.SetPartner(partnerNavigationProperty, partnerNavigationPropertyPath);
		if (partnerNavigationProperty.DeclaringType is IEdmEntityType)
		{
			partnerNavigationProperty.SetPartner(navigationProperty, navigationPropertyPath);
		}
	}

	private EdmNavigationPropertyInfo FixUpDefaultPartnerInfo(EdmNavigationPropertyInfo propertyInfo, EdmNavigationPropertyInfo partnerInfo)
	{
		EdmNavigationPropertyInfo edmNavigationPropertyInfo = null;
		if (partnerInfo == null)
		{
			partnerInfo = (edmNavigationPropertyInfo = new EdmNavigationPropertyInfo());
		}
		if (partnerInfo.Name == null)
		{
			if (edmNavigationPropertyInfo == null)
			{
				edmNavigationPropertyInfo = partnerInfo.Clone();
			}
			edmNavigationPropertyInfo.Name = (propertyInfo.Name ?? string.Empty) + "Partner";
		}
		if (partnerInfo.Target == null)
		{
			if (edmNavigationPropertyInfo == null)
			{
				edmNavigationPropertyInfo = partnerInfo.Clone();
			}
			edmNavigationPropertyInfo.Target = this;
		}
		if (partnerInfo.TargetMultiplicity == EdmMultiplicity.Unknown)
		{
			if (edmNavigationPropertyInfo == null)
			{
				edmNavigationPropertyInfo = partnerInfo.Clone();
			}
			edmNavigationPropertyInfo.TargetMultiplicity = EdmMultiplicity.ZeroOrOne;
		}
		return edmNavigationPropertyInfo ?? partnerInfo;
	}
}
