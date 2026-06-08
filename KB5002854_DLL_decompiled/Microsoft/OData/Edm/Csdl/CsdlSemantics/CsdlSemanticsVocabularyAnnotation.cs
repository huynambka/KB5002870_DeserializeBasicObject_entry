using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsVocabularyAnnotation : CsdlSemanticsElement, IEdmVocabularyAnnotation, IEdmElement, IEdmCheckable
{
	protected readonly CsdlAnnotation Annotation;

	private readonly CsdlSemanticsSchema schema;

	private readonly string qualifier;

	private readonly IEdmVocabularyAnnotatable targetContext;

	private readonly CsdlSemanticsAnnotations annotationsContext;

	private readonly Cache<CsdlSemanticsVocabularyAnnotation, IEdmExpression> valueCache = new Cache<CsdlSemanticsVocabularyAnnotation, IEdmExpression>();

	private static readonly Func<CsdlSemanticsVocabularyAnnotation, IEdmExpression> ComputeValueFunc = (CsdlSemanticsVocabularyAnnotation me) => me.ComputeValue();

	private readonly Cache<CsdlSemanticsVocabularyAnnotation, IEdmTerm> termCache = new Cache<CsdlSemanticsVocabularyAnnotation, IEdmTerm>();

	private static readonly Func<CsdlSemanticsVocabularyAnnotation, IEdmTerm> ComputeTermFunc = (CsdlSemanticsVocabularyAnnotation me) => me.ComputeTerm();

	private readonly Cache<CsdlSemanticsVocabularyAnnotation, IEdmVocabularyAnnotatable> targetCache = new Cache<CsdlSemanticsVocabularyAnnotation, IEdmVocabularyAnnotatable>();

	private static readonly Func<CsdlSemanticsVocabularyAnnotation, IEdmVocabularyAnnotatable> ComputeTargetFunc = (CsdlSemanticsVocabularyAnnotation me) => me.ComputeTarget();

	public CsdlSemanticsSchema Schema => schema;

	public override CsdlElement Element => Annotation;

	public string Qualifier => qualifier;

	public override CsdlSemanticsModel Model => schema.Model;

	public IEdmTerm Term => termCache.GetValue(this, ComputeTermFunc, null);

	public IEdmVocabularyAnnotatable Target => targetCache.GetValue(this, ComputeTargetFunc, null);

	public IEnumerable<EdmError> Errors
	{
		get
		{
			if (Term is IUnresolvedElement)
			{
				return Term.Errors();
			}
			if (Target is IUnresolvedElement)
			{
				return Target.Errors();
			}
			return Enumerable.Empty<EdmError>();
		}
	}

	public IEdmEntityType TargetBindingContext
	{
		get
		{
			IEdmVocabularyAnnotatable target = Target;
			IEdmEntityType edmEntityType = target as IEdmEntityType;
			if (edmEntityType == null && target is IEdmNavigationSource navigationSource)
			{
				edmEntityType = navigationSource.EntityType();
			}
			return edmEntityType;
		}
	}

	public IEdmExpression Value => valueCache.GetValue(this, ComputeValueFunc, null);

	public CsdlSemanticsVocabularyAnnotation(CsdlSemanticsSchema schema, IEdmVocabularyAnnotatable targetContext, CsdlSemanticsAnnotations annotationsContext, CsdlAnnotation annotation, string qualifier)
		: base(annotation)
	{
		this.schema = schema;
		Annotation = annotation;
		this.qualifier = qualifier ?? annotation.Qualifier;
		this.targetContext = targetContext;
		this.annotationsContext = annotationsContext;
	}

	protected IEdmTerm ComputeTerm()
	{
		return Schema.FindTerm(Annotation.Term) ?? new UnresolvedVocabularyTerm(Schema.UnresolvedName(Annotation.Term));
	}

	private IEdmExpression ComputeValue()
	{
		return CsdlSemanticsModel.WrapExpression(Annotation.Expression, TargetBindingContext, Schema);
	}

	private IEdmVocabularyAnnotatable ComputeTarget()
	{
		if (targetContext != null)
		{
			return targetContext;
		}
		string target = annotationsContext.Annotations.Target;
		string[] array = target.Split('/');
		switch (array.Count())
		{
		case 1:
		{
			string text4 = array[0];
			IEdmSchemaType edmSchemaType = schema.FindType(text4);
			if (edmSchemaType != null)
			{
				return edmSchemaType;
			}
			IEdmTerm edmTerm = schema.FindTerm(text4);
			if (edmTerm != null)
			{
				return edmTerm;
			}
			IEdmOperation edmOperation = FindParameterizedOperation(text4, Schema.FindOperations, CreateAmbiguousOperation);
			if (edmOperation != null)
			{
				return edmOperation;
			}
			IEdmEntityContainer edmEntityContainer = schema.FindEntityContainer(text4);
			if (edmEntityContainer != null)
			{
				return edmEntityContainer;
			}
			return new UnresolvedType(Schema.UnresolvedName(array[0]), base.Location);
		}
		case 2:
		{
			IEdmEntityContainer edmEntityContainer = schema.FindEntityContainer(array[0]);
			if (edmEntityContainer != null)
			{
				IEdmEntityContainerElement edmEntityContainerElement = edmEntityContainer.FindEntitySetExtended(array[1]);
				if (edmEntityContainerElement != null)
				{
					return edmEntityContainerElement;
				}
				IEdmOperationImport edmOperationImport2 = FindParameterizedOperationImport(array[1], edmEntityContainer.FindOperationImportsExtended, CreateAmbiguousOperationImport);
				if (edmOperationImport2 != null)
				{
					return edmOperationImport2;
				}
				return new UnresolvedEntitySet(array[1], edmEntityContainer, base.Location);
			}
			if (schema.FindType(array[0]) is IEdmStructuredType edmStructuredType)
			{
				IEdmProperty edmProperty = edmStructuredType.FindProperty(array[1]);
				if (edmProperty != null)
				{
					return edmProperty;
				}
				return new UnresolvedProperty(edmStructuredType, array[1], base.Location);
			}
			IEdmOperation edmOperation2 = FindParameterizedOperation(array[0], Schema.FindOperations, CreateAmbiguousOperation);
			if (edmOperation2 != null)
			{
				IEdmOperationParameter edmOperationParameter2 = edmOperation2.FindParameter(array[1]);
				if (edmOperationParameter2 != null)
				{
					return edmOperationParameter2;
				}
				return new UnresolvedParameter(edmOperation2, array[1], base.Location);
			}
			return new UnresolvedProperty(new UnresolvedEntityType(Schema.UnresolvedName(array[0]), base.Location), array[1], base.Location);
		}
		case 3:
		{
			string text = array[0];
			string text2 = array[1];
			string name = array[2];
			IEdmEntityContainer edmEntityContainer = Model.FindEntityContainer(text);
			if (edmEntityContainer != null)
			{
				IEdmOperationImport edmOperationImport = FindParameterizedOperationImport(text2, edmEntityContainer.FindOperationImportsExtended, CreateAmbiguousOperationImport);
				if (edmOperationImport != null)
				{
					IEdmOperationParameter edmOperationParameter = edmOperationImport.Operation.FindParameter(name);
					if (edmOperationParameter != null)
					{
						return edmOperationParameter;
					}
					return new UnresolvedParameter(edmOperationImport.Operation, name, base.Location);
				}
			}
			string text3 = text + "/" + text2;
			UnresolvedOperation declaringOperation = new UnresolvedOperation(text3, Strings.Bad_UnresolvedOperation(text3), base.Location);
			return new UnresolvedParameter(declaringOperation, name, base.Location);
		}
		default:
			return new BadElement(new EdmError[1]
			{
				new EdmError(base.Location, EdmErrorCode.ImpossibleAnnotationsTarget, Strings.CsdlSemantics_ImpossibleAnnotationsTarget(target))
			});
		}
	}

	private IEdmOperationImport FindParameterizedOperationImport(string parameterizedName, Func<string, IEnumerable<IEdmOperationImport>> findFunctions, Func<IEnumerable<IEdmOperationImport>, IEdmOperationImport> ambiguityCreator)
	{
		IEnumerable<IEdmOperationImport> enumerable = findFunctions(parameterizedName);
		if (enumerable.Count() == 0)
		{
			return null;
		}
		if (enumerable.Count() == 1)
		{
			return enumerable.First();
		}
		return ambiguityCreator(enumerable);
	}

	private IEdmOperation FindParameterizedOperation(string parameterizedName, Func<string, IEnumerable<IEdmOperation>> findFunctions, Func<IEnumerable<IEdmOperation>, IEdmOperation> ambiguityCreator)
	{
		int num = parameterizedName.IndexOf('(');
		int num2 = parameterizedName.LastIndexOf(')');
		if (num < 0)
		{
			return null;
		}
		string arg = parameterizedName.Substring(0, num);
		string[] parameters = parameterizedName.Substring(num + 1, num2 - (num + 1)).Split(new string[1] { ", " }, StringSplitOptions.RemoveEmptyEntries);
		IEnumerable<IEdmOperation> enumerable = FindParameterizedOperationFromList(findFunctions(arg).Cast<IEdmOperation>(), parameters);
		if (enumerable.Count() == 0)
		{
			return null;
		}
		if (enumerable.Count() == 1)
		{
			return enumerable.First();
		}
		return ambiguityCreator(enumerable);
	}

	private IEdmOperationImport CreateAmbiguousOperationImport(IEnumerable<IEdmOperationImport> operations)
	{
		IEnumerator<IEdmOperationImport> enumerator = operations.GetEnumerator();
		enumerator.MoveNext();
		IEdmOperationImport current = enumerator.Current;
		enumerator.MoveNext();
		IEdmOperationImport current2 = enumerator.Current;
		AmbiguousOperationImportBinding ambiguousOperationImportBinding = new AmbiguousOperationImportBinding(current, current2);
		while (enumerator.MoveNext())
		{
			ambiguousOperationImportBinding.AddBinding(enumerator.Current);
		}
		return ambiguousOperationImportBinding;
	}

	private IEdmOperation CreateAmbiguousOperation(IEnumerable<IEdmOperation> operations)
	{
		IEnumerator<IEdmOperation> enumerator = operations.GetEnumerator();
		enumerator.MoveNext();
		IEdmOperation current = enumerator.Current;
		enumerator.MoveNext();
		IEdmOperation current2 = enumerator.Current;
		AmbiguousOperationBinding ambiguousOperationBinding = new AmbiguousOperationBinding(current, current2);
		while (enumerator.MoveNext())
		{
			ambiguousOperationBinding.AddBinding(enumerator.Current);
		}
		return ambiguousOperationBinding;
	}

	private IEnumerable<IEdmOperation> FindParameterizedOperationFromList(IEnumerable<IEdmOperation> operations, string[] parameters)
	{
		List<IEdmOperation> list = new List<IEdmOperation>();
		foreach (IEdmOperation operation in operations)
		{
			if (operation.Parameters.Count() != parameters.Count())
			{
				continue;
			}
			bool flag = true;
			IEnumerator<string> enumerator2 = ((IEnumerable<string>)parameters).GetEnumerator();
			foreach (IEdmOperationParameter parameter in operation.Parameters)
			{
				enumerator2.MoveNext();
				string[] array = enumerator2.Current.Split('(', ')');
				flag = array[0] switch
				{
					"Collection" => parameter.Type.IsCollection() && Schema.FindType(array[1]).IsEquivalentTo(parameter.Type.AsCollection().ElementType().Definition), 
					"Ref" => parameter.Type.IsEntityReference() && Schema.FindType(array[1]).IsEquivalentTo(parameter.Type.AsEntityReference().EntityType()), 
					_ => EdmCoreModel.Instance.FindDeclaredType(enumerator2.Current).IsEquivalentTo(parameter.Type.Definition) || Schema.FindType(enumerator2.Current).IsEquivalentTo(parameter.Type.Definition), 
				};
				if (!flag)
				{
					break;
				}
			}
			if (flag)
			{
				list.Add(operation);
			}
		}
		return list;
	}
}
