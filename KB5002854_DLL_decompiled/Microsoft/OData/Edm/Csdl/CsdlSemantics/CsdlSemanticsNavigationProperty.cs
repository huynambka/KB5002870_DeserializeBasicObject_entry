using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsNavigationProperty : CsdlSemanticsElement, IEdmNavigationProperty, IEdmProperty, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement, IEdmCheckable
{
	private readonly CsdlNavigationProperty navigationProperty;

	private readonly CsdlSemanticsStructuredTypeDefinition declaringType;

	private readonly Cache<CsdlSemanticsNavigationProperty, IEdmTypeReference> typeCache = new Cache<CsdlSemanticsNavigationProperty, IEdmTypeReference>();

	private static readonly Func<CsdlSemanticsNavigationProperty, IEdmTypeReference> ComputeTypeFunc = (CsdlSemanticsNavigationProperty me) => me.ComputeType();

	private readonly Cache<CsdlSemanticsNavigationProperty, IEdmNavigationProperty> partnerCache = new Cache<CsdlSemanticsNavigationProperty, IEdmNavigationProperty>();

	private static readonly Func<CsdlSemanticsNavigationProperty, IEdmNavigationProperty> ComputePartnerFunc = (CsdlSemanticsNavigationProperty me) => me.ComputePartner();

	private readonly Cache<CsdlSemanticsNavigationProperty, IEdmReferentialConstraint> referentialConstraintCache = new Cache<CsdlSemanticsNavigationProperty, IEdmReferentialConstraint>();

	private static readonly Func<CsdlSemanticsNavigationProperty, IEdmReferentialConstraint> ComputeReferentialConstraintFunc = (CsdlSemanticsNavigationProperty me) => me.ComputeReferentialConstraint();

	private readonly Cache<CsdlSemanticsNavigationProperty, IEdmEntityType> targetEntityTypeCache = new Cache<CsdlSemanticsNavigationProperty, IEdmEntityType>();

	private static readonly Func<CsdlSemanticsNavigationProperty, IEdmEntityType> ComputeTargetEntityTypeFunc = (CsdlSemanticsNavigationProperty me) => me.ComputeTargetEntityType();

	private readonly Cache<CsdlSemanticsNavigationProperty, IEnumerable<EdmError>> errorsCache = new Cache<CsdlSemanticsNavigationProperty, IEnumerable<EdmError>>();

	private static readonly Func<CsdlSemanticsNavigationProperty, IEnumerable<EdmError>> ComputeErrorsFunc = (CsdlSemanticsNavigationProperty me) => me.ComputeErrors();

	public override CsdlSemanticsModel Model => declaringType.Model;

	public override CsdlElement Element => navigationProperty;

	public string Name => navigationProperty.Name;

	public EdmOnDeleteAction OnDelete
	{
		get
		{
			if (navigationProperty.OnDelete == null)
			{
				return EdmOnDeleteAction.None;
			}
			return navigationProperty.OnDelete.Action;
		}
	}

	public IEdmStructuredType DeclaringType => declaringType;

	public bool ContainsTarget => navigationProperty.ContainsTarget;

	public IEdmTypeReference Type => typeCache.GetValue(this, ComputeTypeFunc, null);

	public EdmPropertyKind PropertyKind => EdmPropertyKind.Navigation;

	public IEdmNavigationProperty Partner => partnerCache.GetValue(this, ComputePartnerFunc, (CsdlSemanticsNavigationProperty cycle) => (IEdmNavigationProperty)null);

	public IEnumerable<EdmError> Errors => errorsCache.GetValue(this, ComputeErrorsFunc, null);

	public IEdmReferentialConstraint ReferentialConstraint => referentialConstraintCache.GetValue(this, ComputeReferentialConstraintFunc, null);

	private IEdmEntityType TargetEntityType => targetEntityTypeCache.GetValue(this, ComputeTargetEntityTypeFunc, null);

	public CsdlSemanticsNavigationProperty(CsdlSemanticsStructuredTypeDefinition declaringType, CsdlNavigationProperty navigationProperty)
		: base(navigationProperty)
	{
		this.declaringType = declaringType;
		this.navigationProperty = navigationProperty;
	}

	internal static IEdmNavigationProperty ResolvePartnerPath(IEdmEntityType type, IEdmPathExpression path, IEdmModel model)
	{
		IEdmStructuredType edmStructuredType = type;
		IEdmProperty edmProperty = null;
		foreach (string pathSegment in path.PathSegments)
		{
			if (edmStructuredType == null)
			{
				return null;
			}
			if (pathSegment.IndexOf('.') < 0)
			{
				edmProperty = edmStructuredType.FindProperty(pathSegment);
				if (edmProperty == null)
				{
					return null;
				}
				edmStructuredType = edmProperty.Type.Definition.AsElementType() as IEdmStructuredType;
				continue;
			}
			IEdmSchemaType edmSchemaType = model.FindDeclaredType(pathSegment);
			if (edmSchemaType == null || !edmSchemaType.IsOrInheritsFrom(edmStructuredType))
			{
				return null;
			}
			edmStructuredType = edmSchemaType as IEdmStructuredType;
			edmProperty = null;
		}
		if (edmProperty == null)
		{
			return null;
		}
		return edmProperty as IEdmNavigationProperty;
	}

	protected override IEnumerable<IEdmVocabularyAnnotation> ComputeInlineVocabularyAnnotations()
	{
		return Model.WrapInlineVocabularyAnnotations(this, declaringType.Context);
	}

	private IEdmEntityType ComputeTargetEntityType()
	{
		IEdmType definition = Type.Definition;
		if (definition.TypeKind == EdmTypeKind.Collection)
		{
			definition = ((IEdmCollectionType)definition).ElementType.Definition;
		}
		return (IEdmEntityType)definition;
	}

	private IEdmNavigationProperty ComputePartner()
	{
		IEdmPathExpression partnerPath = navigationProperty.PartnerPath;
		IEdmEntityType targetEntityType = TargetEntityType;
		if (partnerPath != null)
		{
			return ResolvePartnerPath(targetEntityType, partnerPath, Model) ?? new UnresolvedNavigationPropertyPath(targetEntityType, partnerPath.Path, base.Location);
		}
		foreach (IEdmNavigationProperty item in targetEntityType.NavigationProperties())
		{
			if (item != this && item.Partner == this)
			{
				return item;
			}
		}
		return null;
	}

	private IEdmTypeReference ComputeType()
	{
		string text = navigationProperty.Type;
		bool flag;
		if (text.StartsWith("Collection(", StringComparison.Ordinal) && text.EndsWith(")", StringComparison.Ordinal))
		{
			flag = true;
			text = text.Substring("Collection(".Length, text.Length - "Collection(".Length - 1);
		}
		else
		{
			flag = false;
		}
		IEdmEntityType edmEntityType = declaringType.Context.FindType(text) as IEdmEntityType;
		if (edmEntityType == null)
		{
			edmEntityType = new UnresolvedEntityType(text, base.Location);
		}
		bool isNullable = !flag && (navigationProperty.Nullable ?? true);
		IEdmEntityTypeReference edmEntityTypeReference = new EdmEntityTypeReference(edmEntityType, isNullable);
		if (flag)
		{
			return new EdmCollectionTypeReference(new EdmCollectionType(edmEntityTypeReference));
		}
		return edmEntityTypeReference;
	}

	private IEdmReferentialConstraint ComputeReferentialConstraint()
	{
		if (navigationProperty.ReferentialConstraints.Any())
		{
			return new EdmReferentialConstraint(navigationProperty.ReferentialConstraints.Select(ComputeReferentialConstraintPropertyPair));
		}
		return null;
	}

	private EdmReferentialConstraintPropertyPair ComputeReferentialConstraintPropertyPair(CsdlReferentialConstraint csdlConstraint)
	{
		IEdmStructuralProperty dependentProperty = (declaringType.FindProperty(csdlConstraint.PropertyName) as IEdmStructuralProperty) ?? new UnresolvedProperty(declaringType, csdlConstraint.PropertyName, csdlConstraint.Location);
		IEdmStructuralProperty principalProperty = (TargetEntityType.FindProperty(csdlConstraint.ReferencedPropertyName) as IEdmStructuralProperty) ?? new UnresolvedProperty(this.ToEntityType(), csdlConstraint.ReferencedPropertyName, csdlConstraint.Location);
		return new EdmReferentialConstraintPropertyPair(dependentProperty, principalProperty);
	}

	private IEnumerable<EdmError> ComputeErrors()
	{
		List<EdmError> list = null;
		if (Type.IsCollection() && navigationProperty.Nullable.HasValue)
		{
			list = CsdlSemanticsElement.AllocateAndAdd(list, new EdmError(base.Location, EdmErrorCode.NavigationPropertyWithCollectionTypeCannotHaveNullableAttribute, Strings.CsdlParser_CannotSpecifyNullableAttributeForNavigationPropertyWithCollectionType));
		}
		if (TargetEntityType is BadEntityType badEntityType)
		{
			list = CsdlSemanticsElement.AllocateAndAdd(list, badEntityType.Errors);
		}
		return list ?? Enumerable.Empty<EdmError>();
	}
}
