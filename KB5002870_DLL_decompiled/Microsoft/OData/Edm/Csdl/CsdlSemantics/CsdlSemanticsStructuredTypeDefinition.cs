using System;
using System.Collections.Generic;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal abstract class CsdlSemanticsStructuredTypeDefinition : CsdlSemanticsTypeDefinition, IEdmStructuredType, IEdmType, IEdmElement
{
	private readonly CsdlSemanticsSchema context;

	private readonly Cache<CsdlSemanticsStructuredTypeDefinition, List<IEdmProperty>> declaredPropertiesCache = new Cache<CsdlSemanticsStructuredTypeDefinition, List<IEdmProperty>>();

	private static readonly Func<CsdlSemanticsStructuredTypeDefinition, List<IEdmProperty>> ComputeDeclaredPropertiesFunc = (CsdlSemanticsStructuredTypeDefinition me) => me.ComputeDeclaredProperties();

	private readonly Cache<CsdlSemanticsStructuredTypeDefinition, IDictionary<string, IEdmProperty>> propertiesDictionaryCache = new Cache<CsdlSemanticsStructuredTypeDefinition, IDictionary<string, IEdmProperty>>();

	private static readonly Func<CsdlSemanticsStructuredTypeDefinition, IDictionary<string, IEdmProperty>> ComputePropertiesDictionaryFunc = (CsdlSemanticsStructuredTypeDefinition me) => me.ComputePropertiesDictionary();

	public virtual bool IsAbstract => false;

	public virtual bool IsOpen => false;

	public abstract IEdmStructuredType BaseType { get; }

	public override CsdlElement Element => MyStructured;

	public override CsdlSemanticsModel Model => context.Model;

	public string Namespace => context.Namespace;

	public CsdlSemanticsSchema Context => context;

	public IEnumerable<IEdmProperty> DeclaredProperties => declaredPropertiesCache.GetValue(this, ComputeDeclaredPropertiesFunc, null);

	protected abstract CsdlStructuredType MyStructured { get; }

	private IDictionary<string, IEdmProperty> PropertiesDictionary => propertiesDictionaryCache.GetValue(this, ComputePropertiesDictionaryFunc, null);

	protected CsdlSemanticsStructuredTypeDefinition(CsdlSemanticsSchema context, CsdlStructuredType type)
		: base(type)
	{
		this.context = context;
	}

	public IEdmProperty FindProperty(string name)
	{
		PropertiesDictionary.TryGetValue(name, out var value);
		return value;
	}

	protected List<IEdmProperty> ComputeDeclaredProperties()
	{
		List<IEdmProperty> list = new List<IEdmProperty>();
		foreach (CsdlProperty structuralProperty in MyStructured.StructuralProperties)
		{
			list.Add(new CsdlSemanticsProperty(this, structuralProperty));
		}
		foreach (CsdlNavigationProperty navigationProperty in MyStructured.NavigationProperties)
		{
			list.Add(new CsdlSemanticsNavigationProperty(this, navigationProperty));
		}
		return list;
	}

	protected string GetCyclicBaseTypeName(string baseTypeName)
	{
		IEdmSchemaType edmSchemaType = context.FindType(baseTypeName);
		if (edmSchemaType == null)
		{
			return baseTypeName;
		}
		return edmSchemaType.FullName();
	}

	protected override IEnumerable<IEdmVocabularyAnnotation> ComputeInlineVocabularyAnnotations()
	{
		return Model.WrapInlineVocabularyAnnotations(this, context);
	}

	private IDictionary<string, IEdmProperty> ComputePropertiesDictionary()
	{
		Dictionary<string, IEdmProperty> dictionary = new Dictionary<string, IEdmProperty>();
		foreach (IEdmProperty item in this.Properties())
		{
			RegistrationHelper.RegisterProperty(item, item.Name, dictionary);
		}
		return dictionary;
	}
}
