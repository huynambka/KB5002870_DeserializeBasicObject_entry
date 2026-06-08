using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsEntityTypeDefinition : CsdlSemanticsStructuredTypeDefinition, IEdmEntityType, IEdmStructuredType, IEdmSchemaType, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmType, IEdmElement
{
	private readonly CsdlEntityType entity;

	private readonly Cache<CsdlSemanticsEntityTypeDefinition, IEdmEntityType> baseTypeCache = new Cache<CsdlSemanticsEntityTypeDefinition, IEdmEntityType>();

	private static readonly Func<CsdlSemanticsEntityTypeDefinition, IEdmEntityType> ComputeBaseTypeFunc = (CsdlSemanticsEntityTypeDefinition me) => me.ComputeBaseType();

	private static readonly Func<CsdlSemanticsEntityTypeDefinition, IEdmEntityType> OnCycleBaseTypeFunc = (CsdlSemanticsEntityTypeDefinition me) => new CyclicEntityType(me.GetCyclicBaseTypeName(me.entity.BaseTypeName), me.Location);

	private readonly Cache<CsdlSemanticsEntityTypeDefinition, IEnumerable<IEdmStructuralProperty>> declaredKeyCache = new Cache<CsdlSemanticsEntityTypeDefinition, IEnumerable<IEdmStructuralProperty>>();

	private static readonly Func<CsdlSemanticsEntityTypeDefinition, IEnumerable<IEdmStructuralProperty>> ComputeDeclaredKeyFunc = (CsdlSemanticsEntityTypeDefinition me) => me.ComputeDeclaredKey();

	public override IEdmStructuredType BaseType => baseTypeCache.GetValue(this, ComputeBaseTypeFunc, OnCycleBaseTypeFunc);

	public override EdmTypeKind TypeKind => EdmTypeKind.Entity;

	public string Name => entity.Name;

	public override bool IsAbstract => entity.IsAbstract;

	public override bool IsOpen => entity.IsOpen;

	public bool HasStream => entity.HasStream;

	public IEnumerable<IEdmStructuralProperty> DeclaredKey => declaredKeyCache.GetValue(this, ComputeDeclaredKeyFunc, null);

	protected override CsdlStructuredType MyStructured => entity;

	public CsdlSemanticsEntityTypeDefinition(CsdlSemanticsSchema context, CsdlEntityType entity)
		: base(context, entity)
	{
		this.entity = entity;
	}

	private IEdmEntityType ComputeBaseType()
	{
		if (entity.BaseTypeName != null)
		{
			IEdmEntityType edmEntityType = base.Context.FindType(entity.BaseTypeName) as IEdmEntityType;
			_ = edmEntityType?.BaseType;
			return edmEntityType ?? new UnresolvedEntityType(base.Context.UnresolvedName(entity.BaseTypeName), base.Location);
		}
		return null;
	}

	private IEnumerable<IEdmStructuralProperty> ComputeDeclaredKey()
	{
		if (entity.Key != null)
		{
			List<IEdmStructuralProperty> list = new List<IEdmStructuralProperty>();
			{
				foreach (CsdlPropertyReference keyProperty in entity.Key.Properties)
				{
					if (FindProperty(keyProperty.PropertyName) is IEdmStructuralProperty item)
					{
						list.Add(item);
					}
					else if (base.DeclaredProperties.FirstOrDefault((IEdmProperty p) => p.Name == keyProperty.PropertyName) is IEdmStructuralProperty item2)
					{
						list.Add(item2);
					}
					else
					{
						list.Add(new UnresolvedProperty(this, keyProperty.PropertyName, base.Location));
					}
				}
				return list;
			}
		}
		return null;
	}
}
