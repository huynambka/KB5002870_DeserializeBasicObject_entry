using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsEntityContainer : CsdlSemanticsElement, IEdmEntityContainer, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement, IEdmCheckable
{
	private readonly CsdlEntityContainer entityContainer;

	private readonly CsdlSemanticsSchema context;

	private readonly Cache<CsdlSemanticsEntityContainer, IEnumerable<IEdmEntityContainerElement>> elementsCache = new Cache<CsdlSemanticsEntityContainer, IEnumerable<IEdmEntityContainerElement>>();

	private static readonly Func<CsdlSemanticsEntityContainer, IEnumerable<IEdmEntityContainerElement>> ComputeElementsFunc = (CsdlSemanticsEntityContainer me) => me.ComputeElements();

	private readonly Cache<CsdlSemanticsEntityContainer, Dictionary<string, IEdmEntitySet>> entitySetDictionaryCache = new Cache<CsdlSemanticsEntityContainer, Dictionary<string, IEdmEntitySet>>();

	private static readonly Func<CsdlSemanticsEntityContainer, Dictionary<string, IEdmEntitySet>> ComputeEntitySetDictionaryFunc = (CsdlSemanticsEntityContainer me) => me.ComputeEntitySetDictionary();

	private readonly Cache<CsdlSemanticsEntityContainer, Dictionary<string, IEdmSingleton>> singletonDictionaryCache = new Cache<CsdlSemanticsEntityContainer, Dictionary<string, IEdmSingleton>>();

	private static readonly Func<CsdlSemanticsEntityContainer, Dictionary<string, IEdmSingleton>> ComputeSingletonDictionaryFunc = (CsdlSemanticsEntityContainer me) => me.ComputeSingletonDictionary();

	private readonly Cache<CsdlSemanticsEntityContainer, Dictionary<string, object>> operationImportsDictionaryCache = new Cache<CsdlSemanticsEntityContainer, Dictionary<string, object>>();

	private static readonly Func<CsdlSemanticsEntityContainer, Dictionary<string, object>> ComputeOperationImportsDictionaryFunc = (CsdlSemanticsEntityContainer me) => me.ComputeOperationImportsDictionary();

	private readonly Cache<CsdlSemanticsEntityContainer, IEnumerable<EdmError>> errorsCache = new Cache<CsdlSemanticsEntityContainer, IEnumerable<EdmError>>();

	private static readonly Func<CsdlSemanticsEntityContainer, IEnumerable<EdmError>> ComputeErrorsFunc = (CsdlSemanticsEntityContainer me) => me.ComputeErrors();

	private readonly Cache<CsdlSemanticsEntityContainer, IEdmEntityContainer> extendsCache = new Cache<CsdlSemanticsEntityContainer, IEdmEntityContainer>();

	private static readonly Func<CsdlSemanticsEntityContainer, IEdmEntityContainer> ComputeExtendsFunc = (CsdlSemanticsEntityContainer me) => me.ComputeExtends();

	private static readonly Func<CsdlSemanticsEntityContainer, IEdmEntityContainer> OnCycleExtendsFunc = (CsdlSemanticsEntityContainer me) => new CyclicEntityContainer(me.entityContainer.Extends, me.Location);

	public EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.EntityContainer;

	public override CsdlSemanticsModel Model => context.Model;

	public IEnumerable<IEdmEntityContainerElement> Elements => elementsCache.GetValue(this, ComputeElementsFunc, null);

	public string Namespace => context.Namespace;

	public string Name => entityContainer.Name;

	public IEnumerable<EdmError> Errors => errorsCache.GetValue(this, ComputeErrorsFunc, null);

	public override CsdlElement Element => entityContainer;

	internal CsdlSemanticsSchema Context => context;

	internal IEdmEntityContainer Extends => extendsCache.GetValue(this, ComputeExtendsFunc, OnCycleExtendsFunc);

	private Dictionary<string, IEdmEntitySet> EntitySetDictionary => entitySetDictionaryCache.GetValue(this, ComputeEntitySetDictionaryFunc, null);

	private Dictionary<string, IEdmSingleton> SingletonDictionary => singletonDictionaryCache.GetValue(this, ComputeSingletonDictionaryFunc, null);

	private Dictionary<string, object> OperationImportsDictionary => operationImportsDictionaryCache.GetValue(this, ComputeOperationImportsDictionaryFunc, null);

	public CsdlSemanticsEntityContainer(CsdlSemanticsSchema context, CsdlEntityContainer entityContainer)
		: base(entityContainer)
	{
		this.context = context;
		this.entityContainer = entityContainer;
	}

	public IEdmEntitySet FindEntitySet(string name)
	{
		if (!EntitySetDictionary.TryGetValue(name, out var value))
		{
			return null;
		}
		return value;
	}

	public IEdmSingleton FindSingleton(string name)
	{
		if (!SingletonDictionary.TryGetValue(name, out var value))
		{
			return null;
		}
		return value;
	}

	public IEnumerable<IEdmOperationImport> FindOperationImports(string operationName)
	{
		if (OperationImportsDictionary.TryGetValue(operationName, out var value))
		{
			if (value is List<IEdmOperationImport> result)
			{
				return result;
			}
			return new IEdmOperationImport[1] { (IEdmOperationImport)value };
		}
		return Enumerable.Empty<IEdmOperationImport>();
	}

	protected override IEnumerable<IEdmVocabularyAnnotation> ComputeInlineVocabularyAnnotations()
	{
		return Model.WrapInlineVocabularyAnnotations(this, Context);
	}

	private IEnumerable<IEdmEntityContainerElement> ComputeElements()
	{
		List<IEdmEntityContainerElement> list = new List<IEdmEntityContainerElement>();
		foreach (CsdlEntitySet entitySet in entityContainer.EntitySets)
		{
			CsdlSemanticsEntitySet item = new CsdlSemanticsEntitySet(this, entitySet);
			list.Add(item);
		}
		foreach (CsdlSingleton singleton in entityContainer.Singletons)
		{
			CsdlSemanticsSingleton item2 = new CsdlSemanticsSingleton(this, singleton);
			list.Add(item2);
		}
		foreach (CsdlOperationImport operationImport in entityContainer.OperationImports)
		{
			AddOperationImport(operationImport, list);
		}
		return list;
	}

	private void AddOperationImport(CsdlOperationImport operationImport, List<IEdmEntityContainerElement> elements)
	{
		CsdlFunctionImport csdlFunctionImport = operationImport as CsdlFunctionImport;
		CsdlActionImport actionImport = operationImport as CsdlActionImport;
		CsdlSemanticsOperationImport csdlSemanticsOperationImport = null;
		EdmSchemaElementKind filterKind = EdmSchemaElementKind.Action;
		if (csdlFunctionImport != null)
		{
			filterKind = EdmSchemaElementKind.Function;
		}
		IEnumerable<IEdmOperation> enumerable = from o in context.FindOperations(operationImport.SchemaOperationQualifiedTypeName)
			where o.SchemaElementKind == filterKind && !o.IsBound
			select o;
		int num = 0;
		foreach (IEdmOperation item in enumerable)
		{
			csdlSemanticsOperationImport = ((csdlFunctionImport == null) ? ((CsdlSemanticsOperationImport)new CsdlSemanticsActionImport(this, actionImport, (IEdmAction)item)) : ((CsdlSemanticsOperationImport)new CsdlSemanticsFunctionImport(this, csdlFunctionImport, (IEdmFunction)item)));
			num++;
			elements.Add(csdlSemanticsOperationImport);
		}
		if (num == 0)
		{
			if (filterKind == EdmSchemaElementKind.Action)
			{
				UnresolvedAction backingAction = new UnresolvedAction(operationImport.SchemaOperationQualifiedTypeName, Strings.Bad_UnresolvedOperation(operationImport.SchemaOperationQualifiedTypeName), operationImport.Location);
				csdlSemanticsOperationImport = new CsdlSemanticsActionImport(this, actionImport, backingAction);
			}
			else
			{
				UnresolvedFunction backingfunction = new UnresolvedFunction(operationImport.SchemaOperationQualifiedTypeName, Strings.Bad_UnresolvedOperation(operationImport.SchemaOperationQualifiedTypeName), operationImport.Location);
				csdlSemanticsOperationImport = new CsdlSemanticsFunctionImport(this, csdlFunctionImport, backingfunction);
			}
			elements.Add(csdlSemanticsOperationImport);
		}
	}

	private IEnumerable<EdmError> ComputeErrors()
	{
		List<EdmError> list = new List<EdmError>();
		if (Extends != null && Extends.IsBad())
		{
			list.AddRange(((IEdmCheckable)Extends).Errors);
		}
		return list;
	}

	private Dictionary<string, IEdmEntitySet> ComputeEntitySetDictionary()
	{
		Dictionary<string, IEdmEntitySet> dictionary = new Dictionary<string, IEdmEntitySet>();
		foreach (IEdmEntitySet item in Elements.OfType<IEdmEntitySet>())
		{
			RegistrationHelper.AddElement(item, item.Name, dictionary, RegistrationHelper.CreateAmbiguousEntitySetBinding);
		}
		return dictionary;
	}

	private Dictionary<string, IEdmSingleton> ComputeSingletonDictionary()
	{
		Dictionary<string, IEdmSingleton> dictionary = new Dictionary<string, IEdmSingleton>();
		foreach (IEdmSingleton item in Elements.OfType<IEdmSingleton>())
		{
			RegistrationHelper.AddElement(item, item.Name, dictionary, RegistrationHelper.CreateAmbiguousSingletonBinding);
		}
		return dictionary;
	}

	private Dictionary<string, object> ComputeOperationImportsDictionary()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (IEdmOperationImport item in Elements.OfType<IEdmOperationImport>())
		{
			RegistrationHelper.AddOperationImport(item, item.Name, dictionary);
		}
		return dictionary;
	}

	private IEdmEntityContainer ComputeExtends()
	{
		string extends = entityContainer.Extends;
		if (extends != null)
		{
			IEdmEntityContainer edmEntityContainer = Context.FindEntityContainer(extends);
			return edmEntityContainer ?? new UnresolvedEntityContainer(entityContainer.Extends, base.Location);
		}
		return null;
	}
}
