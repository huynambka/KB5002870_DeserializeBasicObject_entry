using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using Microsoft.OData.Edm.Csdl;
using Microsoft.OData.Edm.Csdl.CsdlSemantics;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Csdl.Serialization;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;
using Microsoft.OData.Edm.Vocabularies.Community.V1;
using Microsoft.OData.Edm.Vocabularies.V1;

namespace Microsoft.OData.Edm;

public static class ExtensionMethods
{
	internal static class TypeName<T>
	{
		public static readonly string LocalName = typeof(T).ToString().Replace("_", "_____").Replace('.', '_')
			.Replace("[", "")
			.Replace("]", "")
			.Replace(",", "__")
			.Replace("`", "___")
			.Replace("+", "____");
	}

	private const int ContainerExtendsMaxDepth = 100;

	private const string CollectionTypeFormat = "Collection({0})";

	private static readonly IEnumerable<IEdmStructuralProperty> EmptyStructuralProperties = new Collection<IEdmStructuralProperty>();

	private static readonly IEnumerable<IEdmNavigationProperty> EmptyNavigationProperties = new Collection<IEdmNavigationProperty>();

	private static readonly Func<IEdmModel, string, IEdmSchemaType> findType = (IEdmModel model, string qualifiedName) => model.FindDeclaredType(qualifiedName);

	private static readonly Func<IEdmModel, IEdmType, IEnumerable<IEdmOperation>> findBoundOperations = (IEdmModel model, IEdmType bindingType) => model.FindDeclaredBoundOperations(bindingType);

	private static readonly Func<IEdmModel, string, IEdmTerm> findTerm = (IEdmModel model, string qualifiedName) => model.FindDeclaredTerm(qualifiedName);

	private static readonly Func<IEdmModel, string, IEnumerable<IEdmOperation>> findOperations = (IEdmModel model, string qualifiedName) => model.FindDeclaredOperations(qualifiedName);

	private static readonly Func<IEdmModel, string, IEdmEntityContainer> findEntityContainer = (IEdmModel model, string qualifiedName) => (!model.ExistsContainer(qualifiedName)) ? null : model.EntityContainer;

	private static readonly Func<IEnumerable<IEdmOperation>, IEnumerable<IEdmOperation>, IEnumerable<IEdmOperation>> mergeFunctions = (IEnumerable<IEdmOperation> f1, IEnumerable<IEdmOperation> f2) => f1.Concat(f2);

	public static Version GetEdmVersion(this IEdmModel model)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		return model.GetAnnotationValue<Version>(model, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "EdmVersion");
	}

	public static void SetEdmVersion(this IEdmModel model, Version version)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		model.SetAnnotationValue(model, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "EdmVersion", version);
	}

	public static IEdmSchemaType FindType(this IEdmModel model, string qualifiedName)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(qualifiedName, "qualifiedName");
		return model.FindAcrossModels(qualifiedName, findType, RegistrationHelper.CreateAmbiguousTypeBinding);
	}

	public static IEnumerable<IEdmOperation> FindBoundOperations(this IEdmModel model, IEdmType bindingType)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(bindingType, "bindingType");
		return model.FindAcrossModels(bindingType, findBoundOperations, mergeFunctions);
	}

	public static IEnumerable<IEdmOperation> FindBoundOperations(this IEdmModel model, string qualifiedName, IEdmType bindingType)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(qualifiedName, "qualifiedName");
		EdmUtil.CheckArgumentNull(bindingType, "bindingType");
		IEnumerable<IEdmOperation> enumerable = model.FindDeclaredBoundOperations(qualifiedName, bindingType);
		foreach (IEdmModel referencedModel in model.ReferencedModels)
		{
			IEnumerable<IEdmOperation> enumerable2 = referencedModel.FindDeclaredBoundOperations(qualifiedName, bindingType);
			if (enumerable2 != null)
			{
				enumerable = ((enumerable == null) ? enumerable2 : mergeFunctions(enumerable, enumerable2));
			}
		}
		return enumerable;
	}

	public static IEdmTerm FindTerm(this IEdmModel model, string qualifiedName)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(qualifiedName, "qualifiedName");
		return model.FindAcrossModels(qualifiedName, findTerm, RegistrationHelper.CreateAmbiguousTermBinding);
	}

	public static IEnumerable<IEdmOperation> FindOperations(this IEdmModel model, string qualifiedName)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(qualifiedName, "qualifiedName");
		return model.FindAcrossModels(qualifiedName, findOperations, mergeFunctions);
	}

	public static bool ExistsContainer(this IEdmModel model, string containerName)
	{
		if (model.EntityContainer == null)
		{
			return false;
		}
		string b = (model.EntityContainer.Namespace ?? string.Empty) + "." + (containerName ?? string.Empty);
		if (string.Equals(model.EntityContainer.FullName(), b, StringComparison.Ordinal) || string.Equals(model.EntityContainer.FullName(), containerName, StringComparison.Ordinal))
		{
			return true;
		}
		return false;
	}

	public static IEdmEntityContainer FindEntityContainer(this IEdmModel model, string qualifiedName)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(qualifiedName, "qualifiedName");
		return model.FindAcrossModels(qualifiedName, findEntityContainer, RegistrationHelper.CreateAmbiguousEntityContainerBinding);
	}

	public static IEnumerable<IEdmVocabularyAnnotation> FindVocabularyAnnotationsIncludingInheritedAnnotations(this IEdmModel model, IEdmVocabularyAnnotatable element)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		IEnumerable<IEdmVocabularyAnnotation> enumerable = model.FindDeclaredVocabularyAnnotations(element);
		if (element is IEdmStructuredType { BaseType: var baseType })
		{
			while (baseType != null)
			{
				if (baseType is IEdmVocabularyAnnotatable element2)
				{
					enumerable = enumerable.Concat(model.FindDeclaredVocabularyAnnotations(element2));
				}
				baseType = baseType.BaseType;
			}
		}
		return enumerable;
	}

	public static IEnumerable<IEdmVocabularyAnnotation> FindVocabularyAnnotations(this IEdmModel model, IEdmVocabularyAnnotatable element)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		IEnumerable<IEdmVocabularyAnnotation> enumerable = model.FindVocabularyAnnotationsIncludingInheritedAnnotations(element);
		foreach (IEdmModel referencedModel in model.ReferencedModels)
		{
			enumerable = enumerable.Concat(referencedModel.FindVocabularyAnnotationsIncludingInheritedAnnotations(element));
		}
		return enumerable;
	}

	public static IEnumerable<T> FindVocabularyAnnotations<T>(this IEdmModel model, IEdmVocabularyAnnotatable element, IEdmTerm term) where T : IEdmVocabularyAnnotation
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		EdmUtil.CheckArgumentNull(term, "term");
		return model.FindVocabularyAnnotations<T>(element, term, null);
	}

	public static IEnumerable<T> FindVocabularyAnnotations<T>(this IEdmModel model, IEdmVocabularyAnnotatable element, IEdmTerm term, string qualifier) where T : IEdmVocabularyAnnotation
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		EdmUtil.CheckArgumentNull(term, "term");
		List<T> list = null;
		foreach (T item in model.FindVocabularyAnnotations(element).OfType<T>())
		{
			if (item.Term == term && (qualifier == null || qualifier == item.Qualifier))
			{
				if (list == null)
				{
					list = new List<T>();
				}
				list.Add(item);
			}
		}
		return list ?? Enumerable.Empty<T>();
	}

	public static IEnumerable<T> FindVocabularyAnnotations<T>(this IEdmModel model, IEdmVocabularyAnnotatable element, string termName) where T : IEdmVocabularyAnnotation
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		EdmUtil.CheckArgumentNull(termName, "termName");
		return model.FindVocabularyAnnotations<T>(element, termName, null);
	}

	public static IEnumerable<T> FindVocabularyAnnotations<T>(this IEdmModel model, IEdmVocabularyAnnotatable element, string termName, string qualifier) where T : IEdmVocabularyAnnotation
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		EdmUtil.CheckArgumentNull(termName, "termName");
		if (!EdmUtil.TryGetNamespaceNameFromQualifiedName(termName, out var namespaceName, out var name))
		{
			yield break;
		}
		foreach (T annotation in model.FindVocabularyAnnotations(element).OfType<T>())
		{
			T val = annotation;
			IEdmTerm annotationTerm = val.Term;
			if (!(annotationTerm.Namespace == namespaceName) || !(annotationTerm.Name == name))
			{
				continue;
			}
			if (qualifier != null)
			{
				T val2 = annotation;
				if (!(qualifier == val2.Qualifier))
				{
					continue;
				}
			}
			yield return annotation;
		}
	}

	public static IEdmValue GetTermValue(this IEdmModel model, IEdmStructuredValue context, string termName, EdmExpressionEvaluator expressionEvaluator)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(context, "context");
		EdmUtil.CheckArgumentNull(termName, "termName");
		EdmUtil.CheckArgumentNull(expressionEvaluator, "expressionEvaluator");
		return model.GetTermValue(context, context.Type.AsEntity().EntityDefinition(), termName, null, expressionEvaluator.Evaluate);
	}

	public static IEdmValue GetTermValue(this IEdmModel model, IEdmStructuredValue context, string termName, string qualifier, EdmExpressionEvaluator expressionEvaluator)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(context, "context");
		EdmUtil.CheckArgumentNull(termName, "termName");
		EdmUtil.CheckArgumentNull(expressionEvaluator, "expressionEvaluator");
		return model.GetTermValue(context, context.Type.AsEntity().EntityDefinition(), termName, qualifier, expressionEvaluator.Evaluate);
	}

	public static IEdmValue GetTermValue(this IEdmModel model, IEdmStructuredValue context, IEdmTerm term, EdmExpressionEvaluator expressionEvaluator)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(context, "context");
		EdmUtil.CheckArgumentNull(term, "term");
		EdmUtil.CheckArgumentNull(expressionEvaluator, "expressionEvaluator");
		return model.GetTermValue(context, context.Type.AsEntity().EntityDefinition(), term, null, expressionEvaluator.Evaluate);
	}

	public static IEdmValue GetTermValue(this IEdmModel model, IEdmStructuredValue context, IEdmTerm term, string qualifier, EdmExpressionEvaluator expressionEvaluator)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(context, "context");
		EdmUtil.CheckArgumentNull(term, "term");
		EdmUtil.CheckArgumentNull(expressionEvaluator, "expressionEvaluator");
		return model.GetTermValue(context, context.Type.AsEntity().EntityDefinition(), term, qualifier, expressionEvaluator.Evaluate);
	}

	public static T GetTermValue<T>(this IEdmModel model, IEdmStructuredValue context, string termName, EdmToClrEvaluator evaluator)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(context, "context");
		EdmUtil.CheckArgumentNull(termName, "termName");
		EdmUtil.CheckArgumentNull(evaluator, "evaluator");
		return model.GetTermValue(context, context.Type.AsEntity().EntityDefinition(), termName, null, evaluator.EvaluateToClrValue<T>);
	}

	public static T GetTermValue<T>(this IEdmModel model, IEdmStructuredValue context, string termName, string qualifier, EdmToClrEvaluator evaluator)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(context, "context");
		EdmUtil.CheckArgumentNull(termName, "termName");
		EdmUtil.CheckArgumentNull(evaluator, "evaluator");
		return model.GetTermValue(context, context.Type.AsEntity().EntityDefinition(), termName, qualifier, evaluator.EvaluateToClrValue<T>);
	}

	public static T GetTermValue<T>(this IEdmModel model, IEdmStructuredValue context, IEdmTerm term, EdmToClrEvaluator evaluator)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(context, "context");
		EdmUtil.CheckArgumentNull(term, "term");
		EdmUtil.CheckArgumentNull(evaluator, "evaluator");
		return model.GetTermValue(context, context.Type.AsEntity().EntityDefinition(), term, null, evaluator.EvaluateToClrValue<T>);
	}

	public static T GetTermValue<T>(this IEdmModel model, IEdmStructuredValue context, IEdmTerm term, string qualifier, EdmToClrEvaluator evaluator)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(context, "context");
		EdmUtil.CheckArgumentNull(term, "term");
		EdmUtil.CheckArgumentNull(evaluator, "evaluator");
		return model.GetTermValue(context, context.Type.AsEntity().EntityDefinition(), term, qualifier, evaluator.EvaluateToClrValue<T>);
	}

	public static IEdmValue GetTermValue(this IEdmModel model, IEdmVocabularyAnnotatable element, string termName, EdmExpressionEvaluator expressionEvaluator)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		EdmUtil.CheckArgumentNull(termName, "termName");
		EdmUtil.CheckArgumentNull(expressionEvaluator, "evaluator");
		return model.GetTermValue(element, termName, null, expressionEvaluator.Evaluate);
	}

	public static IEdmValue GetTermValue(this IEdmModel model, IEdmVocabularyAnnotatable element, string termName, string qualifier, EdmExpressionEvaluator expressionEvaluator)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		EdmUtil.CheckArgumentNull(termName, "termName");
		EdmUtil.CheckArgumentNull(expressionEvaluator, "evaluator");
		return model.GetTermValue(element, termName, qualifier, expressionEvaluator.Evaluate);
	}

	public static IEdmValue GetTermValue(this IEdmModel model, IEdmVocabularyAnnotatable element, IEdmTerm term, EdmExpressionEvaluator expressionEvaluator)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		EdmUtil.CheckArgumentNull(term, "term");
		EdmUtil.CheckArgumentNull(expressionEvaluator, "evaluator");
		return model.GetTermValue(element, term, null, expressionEvaluator.Evaluate);
	}

	public static IEdmValue GetTermValue(this IEdmModel model, IEdmVocabularyAnnotatable element, IEdmTerm term, string qualifier, EdmExpressionEvaluator expressionEvaluator)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		EdmUtil.CheckArgumentNull(term, "term");
		EdmUtil.CheckArgumentNull(expressionEvaluator, "evaluator");
		return model.GetTermValue(element, term, qualifier, expressionEvaluator.Evaluate);
	}

	public static T GetTermValue<T>(this IEdmModel model, IEdmVocabularyAnnotatable element, string termName, EdmToClrEvaluator evaluator)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		EdmUtil.CheckArgumentNull(termName, "termName");
		EdmUtil.CheckArgumentNull(evaluator, "evaluator");
		return model.GetTermValue(element, termName, null, evaluator.EvaluateToClrValue<T>);
	}

	public static T GetTermValue<T>(this IEdmModel model, IEdmVocabularyAnnotatable element, string termName, string qualifier, EdmToClrEvaluator evaluator)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		EdmUtil.CheckArgumentNull(termName, "termName");
		EdmUtil.CheckArgumentNull(evaluator, "evaluator");
		return model.GetTermValue(element, termName, qualifier, evaluator.EvaluateToClrValue<T>);
	}

	public static T GetTermValue<T>(this IEdmModel model, IEdmVocabularyAnnotatable element, IEdmTerm term, EdmToClrEvaluator evaluator)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		EdmUtil.CheckArgumentNull(term, "term");
		EdmUtil.CheckArgumentNull(evaluator, "evaluator");
		return model.GetTermValue(element, term, null, evaluator.EvaluateToClrValue<T>);
	}

	public static T GetTermValue<T>(this IEdmModel model, IEdmVocabularyAnnotatable element, IEdmTerm term, string qualifier, EdmToClrEvaluator evaluator)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		EdmUtil.CheckArgumentNull(term, "term");
		EdmUtil.CheckArgumentNull(evaluator, "evaluator");
		return model.GetTermValue(element, term, qualifier, evaluator.EvaluateToClrValue<T>);
	}

	public static object GetAnnotationValue(this IEdmModel model, IEdmElement element, string namespaceName, string localName)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		return model.DirectValueAnnotationsManager.GetAnnotationValue(element, namespaceName, localName);
	}

	public static T GetAnnotationValue<T>(this IEdmModel model, IEdmElement element, string namespaceName, string localName) where T : class
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		return AnnotationValue<T>(model.GetAnnotationValue(element, namespaceName, localName));
	}

	public static T GetAnnotationValue<T>(this IEdmModel model, IEdmElement element) where T : class
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		return model.GetAnnotationValue<T>(element, "http://schemas.microsoft.com/ado/2011/04/edm/internal", TypeName<T>.LocalName);
	}

	public static void SetAnnotationValue(this IEdmModel model, IEdmElement element, string namespaceName, string localName, object value)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		model.DirectValueAnnotationsManager.SetAnnotationValue(element, namespaceName, localName, value);
	}

	public static string GetDescriptionAnnotation(this IEdmModel model, IEdmVocabularyAnnotatable target)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(target, "target");
		IEdmVocabularyAnnotation edmVocabularyAnnotation = model.FindVocabularyAnnotations<IEdmVocabularyAnnotation>(target, CoreVocabularyModel.DescriptionTerm).FirstOrDefault();
		if (edmVocabularyAnnotation != null && edmVocabularyAnnotation.Value is IEdmStringConstantExpression edmStringConstantExpression)
		{
			return edmStringConstantExpression.Value;
		}
		return null;
	}

	public static string GetLongDescriptionAnnotation(this IEdmModel model, IEdmVocabularyAnnotatable target)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(target, "target");
		IEdmVocabularyAnnotation edmVocabularyAnnotation = model.FindVocabularyAnnotations<IEdmVocabularyAnnotation>(target, CoreVocabularyModel.LongDescriptionTerm).FirstOrDefault();
		if (edmVocabularyAnnotation != null && edmVocabularyAnnotation.Value is IEdmStringConstantExpression edmStringConstantExpression)
		{
			return edmStringConstantExpression.Value;
		}
		return null;
	}

	public static IEnumerable<IEdmSchemaElement> SchemaElementsAcrossModels(this IEdmModel model)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		IEnumerable<IEdmSchemaElement> first = new IEdmSchemaElement[0];
		foreach (IEdmModel referencedModel in model.ReferencedModels)
		{
			first = first.Concat(referencedModel.SchemaElements);
		}
		return first.Concat(model.SchemaElements);
	}

	public static IEnumerable<IEdmStructuredType> FindAllDerivedTypes(this IEdmModel model, IEdmStructuredType baseType)
	{
		List<IEdmStructuredType> list = new List<IEdmStructuredType>();
		if (baseType is IEdmSchemaElement)
		{
			model.DerivedFrom(baseType, new HashSetInternal<IEdmStructuredType>(), list);
		}
		return list;
	}

	public static void SetAnnotationValue<T>(this IEdmModel model, IEdmElement element, T value) where T : class
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		model.SetAnnotationValue(element, "http://schemas.microsoft.com/ado/2011/04/edm/internal", TypeName<T>.LocalName, value);
	}

	public static object[] GetAnnotationValues(this IEdmModel model, IEnumerable<IEdmDirectValueAnnotationBinding> annotations)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(annotations, "annotations");
		return model.DirectValueAnnotationsManager.GetAnnotationValues(annotations);
	}

	public static void SetAnnotationValues(this IEdmModel model, IEnumerable<IEdmDirectValueAnnotationBinding> annotations)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(annotations, "annotations");
		model.DirectValueAnnotationsManager.SetAnnotationValues(annotations);
	}

	public static IEnumerable<IEdmDirectValueAnnotation> DirectValueAnnotations(this IEdmModel model, IEdmElement element)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		return model.DirectValueAnnotationsManager.GetDirectValueAnnotations(element);
	}

	public static bool TryFindContainerQualifiedEntitySet(this IEdmModel model, string containerQualifiedEntitySetName, out IEdmEntitySet entitySet)
	{
		entitySet = null;
		string containerName = null;
		string containerElementName = null;
		if (containerQualifiedEntitySetName != null && containerQualifiedEntitySetName.IndexOf(".", StringComparison.Ordinal) > -1 && EdmUtil.TryParseContainerQualifiedElementName(containerQualifiedEntitySetName, out containerName, out containerElementName) && model.ExistsContainer(containerName))
		{
			IEdmEntityContainer entityContainer = model.EntityContainer;
			if (entityContainer != null)
			{
				entitySet = entityContainer.FindEntitySetExtended(containerElementName);
			}
		}
		return entitySet != null;
	}

	public static bool TryFindContainerQualifiedSingleton(this IEdmModel model, string containerQualifiedSingletonName, out IEdmSingleton singleton)
	{
		singleton = null;
		string containerName = null;
		string containerElementName = null;
		if (containerQualifiedSingletonName != null && containerQualifiedSingletonName.IndexOf(".", StringComparison.Ordinal) > -1 && EdmUtil.TryParseContainerQualifiedElementName(containerQualifiedSingletonName, out containerName, out containerElementName) && model.ExistsContainer(containerName))
		{
			singleton = model.EntityContainer.FindSingletonExtended(containerElementName);
			if (singleton != null)
			{
				return true;
			}
		}
		return false;
	}

	public static bool TryFindContainerQualifiedOperationImports(this IEdmModel model, string containerQualifiedOperationImportName, out IEnumerable<IEdmOperationImport> operationImports)
	{
		operationImports = null;
		string containerName = null;
		string containerElementName = null;
		if (containerQualifiedOperationImportName.IndexOf(".", StringComparison.Ordinal) > -1 && EdmUtil.TryParseContainerQualifiedElementName(containerQualifiedOperationImportName, out containerName, out containerElementName) && model.ExistsContainer(containerName))
		{
			operationImports = model.EntityContainer.FindOperationImportsExtended(containerElementName);
			if (operationImports != null && operationImports.Count() > 0)
			{
				return true;
			}
		}
		return false;
	}

	public static IEdmEntitySet FindDeclaredEntitySet(this IEdmModel model, string qualifiedName)
	{
		IEdmEntitySet entitySet = null;
		if (!model.TryFindContainerQualifiedEntitySet(qualifiedName, out entitySet))
		{
			IEdmEntityContainer entityContainer = model.EntityContainer;
			if (entityContainer != null)
			{
				return entityContainer.FindEntitySetExtended(qualifiedName);
			}
		}
		return entitySet;
	}

	public static IEdmSingleton FindDeclaredSingleton(this IEdmModel model, string qualifiedName)
	{
		IEdmSingleton singleton = null;
		if (!model.TryFindContainerQualifiedSingleton(qualifiedName, out singleton))
		{
			IEdmEntityContainer entityContainer = model.EntityContainer;
			if (entityContainer != null)
			{
				return entityContainer.FindSingletonExtended(qualifiedName);
			}
		}
		return singleton;
	}

	public static IEdmNavigationSource FindDeclaredNavigationSource(this IEdmModel model, string qualifiedName)
	{
		IEdmEntitySet edmEntitySet = model.FindDeclaredEntitySet(qualifiedName);
		if (edmEntitySet != null)
		{
			return edmEntitySet;
		}
		return model.FindDeclaredSingleton(qualifiedName);
	}

	public static IEnumerable<IEdmOperationImport> FindDeclaredOperationImports(this IEdmModel model, string qualifiedName)
	{
		IEnumerable<IEdmOperationImport> operationImports = null;
		if (!model.TryFindContainerQualifiedOperationImports(qualifiedName, out operationImports))
		{
			IEdmEntityContainer entityContainer = model.EntityContainer;
			if (entityContainer != null)
			{
				return entityContainer.FindOperationImportsExtended(qualifiedName);
			}
		}
		return operationImports;
	}

	public static IPrimitiveValueConverter GetPrimitiveValueConverter(this IEdmModel model, IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(model, "mode");
		if (type == null || !type.IsTypeDefinition())
		{
			return PassThroughPrimitiveValueConverter.Instance;
		}
		return model.GetPrimitiveValueConverter(type.Definition);
	}

	public static void SetPrimitiveValueConverter(this IEdmModel model, IEdmTypeDefinitionReference typeDefinition, IPrimitiveValueConverter converter)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(typeDefinition, "typeDefinition");
		EdmUtil.CheckArgumentNull(converter, "converter");
		model.SetPrimitiveValueConverter(typeDefinition.Definition, converter);
	}

	public static EdmComplexType AddComplexType(this EdmModel model, string namespaceName, string name)
	{
		return model.AddComplexType(namespaceName, name, null, isAbstract: false);
	}

	public static EdmComplexType AddComplexType(this EdmModel model, string namespaceName, string name, IEdmComplexType baseType)
	{
		return model.AddComplexType(namespaceName, name, baseType, isAbstract: false, isOpen: false);
	}

	public static EdmComplexType AddComplexType(this EdmModel model, string namespaceName, string name, IEdmComplexType baseType, bool isAbstract)
	{
		return model.AddComplexType(namespaceName, name, baseType, isAbstract, isOpen: false);
	}

	public static EdmComplexType AddComplexType(this EdmModel model, string namespaceName, string name, IEdmComplexType baseType, bool isAbstract, bool isOpen)
	{
		EdmComplexType edmComplexType = new EdmComplexType(namespaceName, name, baseType, isAbstract, isOpen);
		model.AddElement(edmComplexType);
		return edmComplexType;
	}

	public static EdmEntityType AddEntityType(this EdmModel model, string namespaceName, string name)
	{
		return model.AddEntityType(namespaceName, name, null, isAbstract: false, isOpen: false);
	}

	public static EdmEntityType AddEntityType(this EdmModel model, string namespaceName, string name, IEdmEntityType baseType)
	{
		return model.AddEntityType(namespaceName, name, baseType, isAbstract: false, isOpen: false);
	}

	public static EdmEntityType AddEntityType(this EdmModel model, string namespaceName, string name, IEdmEntityType baseType, bool isAbstract, bool isOpen)
	{
		return model.AddEntityType(namespaceName, name, baseType, isAbstract, isOpen, hasStream: false);
	}

	public static EdmEntityType AddEntityType(this EdmModel model, string namespaceName, string name, IEdmEntityType baseType, bool isAbstract, bool isOpen, bool hasStream)
	{
		EdmEntityType edmEntityType = new EdmEntityType(namespaceName, name, baseType, isAbstract, isOpen, hasStream);
		model.AddElement(edmEntityType);
		return edmEntityType;
	}

	public static EdmEntityContainer AddEntityContainer(this EdmModel model, string namespaceName, string name)
	{
		EdmEntityContainer edmEntityContainer = new EdmEntityContainer(namespaceName, name);
		model.AddElement(edmEntityContainer);
		return edmEntityContainer;
	}

	public static void SetOptimisticConcurrencyAnnotation(this EdmModel model, IEdmEntitySet target, IEnumerable<IEdmStructuralProperty> properties)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(target, "target");
		EdmUtil.CheckArgumentNull(properties, "properties");
		IEdmCollectionExpression value = new EdmCollectionExpression(properties.Select((IEdmStructuralProperty p) => new EdmPropertyPathExpression(p.Name)).ToArray());
		IEdmTerm concurrencyTerm = CoreVocabularyModel.ConcurrencyTerm;
		EdmVocabularyAnnotation edmVocabularyAnnotation = new EdmVocabularyAnnotation(target, concurrencyTerm, value);
		edmVocabularyAnnotation.SetSerializationLocation(model, EdmVocabularyAnnotationSerializationLocation.Inline);
		model.SetVocabularyAnnotation(edmVocabularyAnnotation);
	}

	public static void SetDescriptionAnnotation(this EdmModel model, IEdmVocabularyAnnotatable target, string description)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(target, "target");
		EdmUtil.CheckArgumentNull(description, "description");
		EdmVocabularyAnnotation edmVocabularyAnnotation = new EdmVocabularyAnnotation(target, CoreVocabularyModel.DescriptionTerm, new EdmStringConstant(description));
		edmVocabularyAnnotation.SetSerializationLocation(model, EdmVocabularyAnnotationSerializationLocation.Inline);
		model.SetVocabularyAnnotation(edmVocabularyAnnotation);
	}

	public static void SetLongDescriptionAnnotation(this EdmModel model, IEdmVocabularyAnnotatable target, string description)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(target, "target");
		EdmUtil.CheckArgumentNull(description, "description");
		EdmVocabularyAnnotation edmVocabularyAnnotation = new EdmVocabularyAnnotation(target, CoreVocabularyModel.LongDescriptionTerm, new EdmStringConstant(description));
		edmVocabularyAnnotation.SetSerializationLocation(model, EdmVocabularyAnnotationSerializationLocation.Inline);
		model.SetVocabularyAnnotation(edmVocabularyAnnotation);
	}

	public static void SetChangeTrackingAnnotation(this EdmModel model, IEdmEntityContainer target, bool isSupported)
	{
		model.SetChangeTrackingAnnotationImplementation(target, isSupported, null, null);
	}

	public static void SetChangeTrackingAnnotation(this EdmModel model, IEdmEntitySet target, bool isSupported, IEnumerable<IEdmStructuralProperty> filterableProperties, IEnumerable<IEdmNavigationProperty> expandableProperties)
	{
		model.SetChangeTrackingAnnotationImplementation(target, isSupported, filterableProperties, expandableProperties);
	}

	public static IEdmTypeDefinitionReference GetUInt16(this EdmModel model, string namespaceName, bool isNullable)
	{
		return model.GetUIntImplementation(namespaceName, "UInt16", "Edm.Int32", isNullable);
	}

	public static IEdmTypeDefinitionReference GetUInt32(this EdmModel model, string namespaceName, bool isNullable)
	{
		return model.GetUIntImplementation(namespaceName, "UInt32", "Edm.Int64", isNullable);
	}

	public static IEdmTypeDefinitionReference GetUInt64(this EdmModel model, string namespaceName, bool isNullable)
	{
		return model.GetUIntImplementation(namespaceName, "UInt64", "Edm.Decimal", isNullable);
	}

	public static EdmLocation Location(this IEdmElement item)
	{
		EdmUtil.CheckArgumentNull(item, "item");
		if (!(item is IEdmLocatable { Location: not null } edmLocatable))
		{
			return new ObjectLocation(item);
		}
		return edmLocatable.Location;
	}

	public static IEnumerable<IEdmVocabularyAnnotation> VocabularyAnnotations(this IEdmVocabularyAnnotatable element, IEdmModel model)
	{
		EdmUtil.CheckArgumentNull(element, "element");
		EdmUtil.CheckArgumentNull(model, "model");
		return model.FindVocabularyAnnotations(element);
	}

	public static string FullName(this IEdmSchemaElement element)
	{
		EdmUtil.CheckArgumentNull(element, "element");
		if (element.Name == null)
		{
			return string.Empty;
		}
		if (element.Namespace == null)
		{
			return element.Name;
		}
		return element.Namespace + "." + element.Name;
	}

	public static string ShortQualifiedName(this IEdmSchemaElement element)
	{
		EdmUtil.CheckArgumentNull(element, "element");
		if (element.Namespace != null && element.Namespace.Equals("Edm"))
		{
			return element.Name ?? string.Empty;
		}
		return element.FullName();
	}

	public static IEnumerable<IEdmEntitySet> EntitySets(this IEdmEntityContainer container)
	{
		EdmUtil.CheckArgumentNull(container, "container");
		return container.AllElements().OfType<IEdmEntitySet>();
	}

	public static IEnumerable<IEdmSingleton> Singletons(this IEdmEntityContainer container)
	{
		EdmUtil.CheckArgumentNull(container, "container");
		return container.AllElements().OfType<IEdmSingleton>();
	}

	public static IEnumerable<IEdmOperationImport> OperationImports(this IEdmEntityContainer container)
	{
		EdmUtil.CheckArgumentNull(container, "container");
		return container.AllElements().OfType<IEdmOperationImport>();
	}

	public static EdmTypeKind TypeKind(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.Definition?.TypeKind ?? EdmTypeKind.None;
	}

	public static string FullName(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.Definition.FullTypeName();
	}

	public static string ShortQualifiedName(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (!(type.Definition is IEdmSchemaElement element))
		{
			return null;
		}
		return element.ShortQualifiedName();
	}

	public static string FullTypeName(this IEdmType type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (type is EdmCoreModel.EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType)
		{
			return edmValidCoreModelPrimitiveType.FullName;
		}
		IEdmSchemaElement edmSchemaElement = type as IEdmSchemaElement;
		if (!(type is IEdmCollectionType edmCollectionType))
		{
			return edmSchemaElement?.FullName();
		}
		if (!(edmCollectionType.ElementType.Definition is IEdmSchemaElement element))
		{
			return null;
		}
		return string.Format(CultureInfo.InvariantCulture, "Collection({0})", new object[1] { element.FullName() });
	}

	public static IEdmType AsElementType(this IEdmType type)
	{
		if (!(type is IEdmCollectionType edmCollectionType))
		{
			return type;
		}
		return edmCollectionType.ElementType.Definition;
	}

	public static IEdmPrimitiveType PrimitiveDefinition(this IEdmPrimitiveTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return (IEdmPrimitiveType)type.Definition;
	}

	public static EdmPrimitiveTypeKind PrimitiveKind(this IEdmPrimitiveTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.PrimitiveDefinition()?.PrimitiveKind ?? EdmPrimitiveTypeKind.None;
	}

	public static IEnumerable<IEdmProperty> Properties(this IEdmStructuredType type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (type.BaseType != null)
		{
			foreach (IEdmProperty item in type.BaseType.Properties())
			{
				yield return item;
			}
		}
		if (type.DeclaredProperties == null)
		{
			yield break;
		}
		foreach (IEdmProperty declaredProperty in type.DeclaredProperties)
		{
			yield return declaredProperty;
		}
	}

	public static IEnumerable<IEdmStructuralProperty> DeclaredStructuralProperties(this IEdmStructuredType type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.DeclaredProperties.OfType<IEdmStructuralProperty>();
	}

	public static IEnumerable<IEdmStructuralProperty> StructuralProperties(this IEdmStructuredType type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.Properties().OfType<IEdmStructuralProperty>();
	}

	public static IEdmStructuredType StructuredDefinition(this IEdmStructuredTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return (IEdmStructuredType)type.Definition;
	}

	public static bool IsAbstract(this IEdmStructuredTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.StructuredDefinition().IsAbstract;
	}

	public static bool IsOpen(this IEdmStructuredTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.StructuredDefinition().IsOpen;
	}

	public static IEdmStructuredType BaseType(this IEdmStructuredTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.StructuredDefinition().BaseType;
	}

	public static IEnumerable<IEdmStructuralProperty> DeclaredStructuralProperties(this IEdmStructuredTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.StructuredDefinition().DeclaredStructuralProperties();
	}

	public static IEnumerable<IEdmStructuralProperty> StructuralProperties(this IEdmStructuredTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.StructuredDefinition().StructuralProperties();
	}

	public static IEdmProperty FindProperty(this IEdmStructuredTypeReference type, string name)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		EdmUtil.CheckArgumentNull(name, "name");
		return type.StructuredDefinition().FindProperty(name);
	}

	public static IEnumerable<IEdmNavigationProperty> NavigationProperties(this IEdmStructuredTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.StructuredDefinition().NavigationProperties();
	}

	public static IEnumerable<IEdmNavigationProperty> DeclaredNavigationProperties(this IEdmStructuredTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.StructuredDefinition().DeclaredNavigationProperties();
	}

	public static IEdmNavigationProperty FindNavigationProperty(this IEdmStructuredTypeReference type, string name)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		EdmUtil.CheckArgumentNull(name, "name");
		return type.StructuredDefinition().FindProperty(name) as IEdmNavigationProperty;
	}

	public static IEdmEntityType BaseEntityType(this IEdmEntityType type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.BaseType as IEdmEntityType;
	}

	public static IEdmStructuredType BaseType(this IEdmStructuredType type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.BaseType;
	}

	public static IEnumerable<IEdmNavigationProperty> DeclaredNavigationProperties(this IEdmStructuredType type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.DeclaredProperties.OfType<IEdmNavigationProperty>();
	}

	public static IEnumerable<IEdmNavigationProperty> NavigationProperties(this IEdmStructuredType type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.Properties().OfType<IEdmNavigationProperty>();
	}

	public static IEnumerable<IEdmStructuralProperty> Key(this IEdmEntityType type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		for (IEdmEntityType edmEntityType = type; edmEntityType != null; edmEntityType = edmEntityType.BaseEntityType())
		{
			if (edmEntityType.DeclaredKey != null)
			{
				return edmEntityType.DeclaredKey;
			}
		}
		return Enumerable.Empty<IEdmStructuralProperty>();
	}

	public static IEnumerable<IDictionary<string, IEdmProperty>> GetAlternateKeysAnnotation(this IEdmModel model, IEdmEntityType type)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(type, "type");
		for (IEdmEntityType edmEntityType = type; edmEntityType != null; edmEntityType = edmEntityType.BaseEntityType())
		{
			IEnumerable<IDictionary<string, IEdmProperty>> declaredAlternateKeysForType = GetDeclaredAlternateKeysForType(edmEntityType, model);
			if (declaredAlternateKeysForType != null)
			{
				return declaredAlternateKeysForType;
			}
		}
		return Enumerable.Empty<IDictionary<string, IEdmProperty>>();
	}

	public static void AddAlternateKeyAnnotation(this EdmModel model, IEdmEntityType type, IDictionary<string, IEdmProperty> alternateKey)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(type, "type");
		EdmUtil.CheckArgumentNull(alternateKey, "alternateKey");
		EdmCollectionExpression edmCollectionExpression = null;
		IEdmVocabularyAnnotation edmVocabularyAnnotation = model.FindVocabularyAnnotations<IEdmVocabularyAnnotation>(type, AlternateKeysVocabularyModel.AlternateKeysTerm).FirstOrDefault();
		if (edmVocabularyAnnotation != null)
		{
			edmCollectionExpression = edmVocabularyAnnotation.Value as EdmCollectionExpression;
		}
		List<IEdmExpression> list = ((edmCollectionExpression != null) ? new List<IEdmExpression>(edmCollectionExpression.Elements) : new List<IEdmExpression>());
		List<IEdmExpression> list2 = new List<IEdmExpression>();
		foreach (KeyValuePair<string, IEdmProperty> item3 in alternateKey)
		{
			IEdmRecordExpression item = new EdmRecordExpression(new EdmComplexTypeReference(AlternateKeysVocabularyModel.PropertyRefType, isNullable: false), new EdmPropertyConstructor("Alias", new EdmStringConstant(item3.Key)), new EdmPropertyConstructor("Name", new EdmPropertyPathExpression(item3.Value.Name)));
			list2.Add(item);
		}
		EdmRecordExpression item2 = new EdmRecordExpression(new EdmComplexTypeReference(AlternateKeysVocabularyModel.AlternateKeyType, isNullable: false), new EdmPropertyConstructor("Key", new EdmCollectionExpression(list2)));
		list.Add(item2);
		EdmVocabularyAnnotation edmVocabularyAnnotation2 = new EdmVocabularyAnnotation(type, AlternateKeysVocabularyModel.AlternateKeysTerm, new EdmCollectionExpression(list));
		edmVocabularyAnnotation2.SetSerializationLocation(model, EdmVocabularyAnnotationSerializationLocation.Inline);
		model.SetVocabularyAnnotation(edmVocabularyAnnotation2);
	}

	public static bool HasDeclaredKeyProperty(this IEdmEntityType entityType, IEdmProperty property)
	{
		EdmUtil.CheckArgumentNull(entityType, "entityType");
		EdmUtil.CheckArgumentNull(property, "property");
		while (entityType != null)
		{
			if (entityType.DeclaredKey != null && entityType.DeclaredKey.Any((IEdmStructuralProperty k) => k == property))
			{
				return true;
			}
			entityType = entityType.BaseEntityType();
		}
		return false;
	}

	public static IEdmEntityType EntityDefinition(this IEdmEntityTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return (IEdmEntityType)type.Definition;
	}

	public static IEdmEntityType BaseEntityType(this IEdmEntityTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.EntityDefinition().BaseEntityType();
	}

	public static IEnumerable<IEdmStructuralProperty> Key(this IEdmEntityTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.EntityDefinition().Key();
	}

	public static IEdmComplexType BaseComplexType(this IEdmComplexType type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.BaseType as IEdmComplexType;
	}

	public static IEdmComplexType ComplexDefinition(this IEdmComplexTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return (IEdmComplexType)type.Definition;
	}

	public static IEdmComplexType BaseComplexType(this IEdmComplexTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.ComplexDefinition().BaseComplexType();
	}

	public static IEdmEntityReferenceType EntityReferenceDefinition(this IEdmEntityReferenceTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return (IEdmEntityReferenceType)type.Definition;
	}

	public static IEdmEntityType EntityType(this IEdmEntityReferenceTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.EntityReferenceDefinition().EntityType;
	}

	public static IEdmCollectionType CollectionDefinition(this IEdmCollectionTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return (IEdmCollectionType)type.Definition;
	}

	public static IEdmTypeReference ElementType(this IEdmCollectionTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.CollectionDefinition().ElementType;
	}

	public static IEdmEnumType EnumDefinition(this IEdmEnumTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return (IEdmEnumType)type.Definition;
	}

	public static IEdmTypeDefinition TypeDefinition(this IEdmTypeDefinitionReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return (IEdmTypeDefinition)type.Definition;
	}

	public static EdmMultiplicity TargetMultiplicity(this IEdmNavigationProperty property)
	{
		EdmUtil.CheckArgumentNull(property, "property");
		IEdmTypeReference type = property.Type;
		if (type.IsCollection())
		{
			return EdmMultiplicity.Many;
		}
		if (!type.IsNullable)
		{
			return EdmMultiplicity.One;
		}
		return EdmMultiplicity.ZeroOrOne;
	}

	public static IEdmEntityType ToEntityType(this IEdmNavigationProperty property)
	{
		return property.Type.Definition.AsElementType() as IEdmEntityType;
	}

	public static IEdmStructuredType ToStructuredType(this IEdmTypeReference propertyTypeReference)
	{
		IEdmType definition = propertyTypeReference.Definition;
		if (definition.TypeKind == EdmTypeKind.Collection)
		{
			definition = ((IEdmCollectionType)definition).ElementType.Definition;
		}
		return definition as IEdmStructuredType;
	}

	public static IEdmEntityType DeclaringEntityType(this IEdmNavigationProperty property)
	{
		return (IEdmEntityType)property.DeclaringType;
	}

	public static bool IsPrincipal(this IEdmNavigationProperty navigationProperty)
	{
		if (navigationProperty.ReferentialConstraint == null && navigationProperty.Partner != null)
		{
			return navigationProperty.Partner.ReferentialConstraint != null;
		}
		return false;
	}

	public static IEnumerable<IEdmStructuralProperty> DependentProperties(this IEdmNavigationProperty navigationProperty)
	{
		if (navigationProperty.ReferentialConstraint != null)
		{
			return navigationProperty.ReferentialConstraint.PropertyPairs.Select((EdmReferentialConstraintPropertyPair p) => p.DependentProperty);
		}
		return null;
	}

	public static IEnumerable<IEdmStructuralProperty> PrincipalProperties(this IEdmNavigationProperty navigationProperty)
	{
		if (navigationProperty.ReferentialConstraint != null)
		{
			return navigationProperty.ReferentialConstraint.PropertyPairs.Select((EdmReferentialConstraintPropertyPair p) => p.PrincipalProperty);
		}
		return null;
	}

	public static IEdmTerm Term(this IEdmVocabularyAnnotation annotation)
	{
		EdmUtil.CheckArgumentNull(annotation, "annotation");
		return annotation.Term;
	}

	public static bool TryGetRelativeEntitySetPath(this IEdmOperation operation, IEdmModel model, out IEdmOperationParameter parameter, out Dictionary<IEdmNavigationProperty, IEdmPathExpression> relativeNavigations, out IEdmEntityType lastEntityType, out IEnumerable<EdmError> errors)
	{
		errors = Enumerable.Empty<EdmError>();
		parameter = null;
		relativeNavigations = null;
		lastEntityType = null;
		if (operation.EntitySetPath == null)
		{
			return false;
		}
		Collection<EdmError> collection = (Collection<EdmError>)(errors = new Collection<EdmError>());
		if (!operation.IsBound)
		{
			collection.Add(new EdmError(operation.Location(), EdmErrorCode.OperationCannotHaveEntitySetPathWithUnBoundOperation, Strings.EdmModel_Validator_Semantic_OperationCannotHaveEntitySetPathWithUnBoundOperation(operation.Name)));
		}
		return TryGetRelativeEntitySetPath(operation, collection, operation.EntitySetPath, model, operation.Parameters, out parameter, out relativeNavigations, out lastEntityType);
	}

	public static bool IsActionImport(this IEdmOperationImport operationImport)
	{
		return operationImport.ContainerElementKind == EdmContainerElementKind.ActionImport;
	}

	public static bool IsFunctionImport(this IEdmOperationImport operationImport)
	{
		return operationImport.ContainerElementKind == EdmContainerElementKind.FunctionImport;
	}

	public static bool TryGetStaticEntitySet(this IEdmOperationImport operationImport, IEdmModel model, out IEdmEntitySetBase entitySet)
	{
		if (operationImport.EntitySet is IEdmPathExpression pathExpression)
		{
			return pathExpression.TryGetStaticEntitySet(model, out entitySet);
		}
		entitySet = null;
		return false;
	}

	public static bool TryGetRelativeEntitySetPath(this IEdmOperationImport operationImport, IEdmModel model, out IEdmOperationParameter parameter, out Dictionary<IEdmNavigationProperty, IEdmPathExpression> relativeNavigations, out IEnumerable<EdmError> edmErrors)
	{
		EdmUtil.CheckArgumentNull(operationImport, "operationImport");
		EdmUtil.CheckArgumentNull(model, "model");
		parameter = null;
		relativeNavigations = null;
		edmErrors = new ReadOnlyCollection<EdmError>(new List<EdmError>());
		if (operationImport.EntitySet is IEdmPathExpression pathExpression)
		{
			IEdmEntityType lastEntityType = null;
			Collection<EdmError> collection = new Collection<EdmError>();
			bool result = TryGetRelativeEntitySetPath(operationImport, collection, pathExpression, model, operationImport.Operation.Parameters, out parameter, out relativeNavigations, out lastEntityType);
			edmErrors = new ReadOnlyCollection<EdmError>(collection);
			return result;
		}
		return false;
	}

	public static bool IsAction(this IEdmOperation operation)
	{
		return operation.SchemaElementKind == EdmSchemaElementKind.Action;
	}

	public static bool IsFunction(this IEdmOperation operation)
	{
		return operation.SchemaElementKind == EdmSchemaElementKind.Function;
	}

	public static IEnumerable<IEdmOperation> FilterByName(this IEnumerable<IEdmOperation> operations, bool forceFullyQualifiedNameFilter, string operationName)
	{
		EdmUtil.CheckArgumentNull(operations, "operations");
		EdmUtil.CheckArgumentNull(operationName, "operationName");
		if (forceFullyQualifiedNameFilter || operationName.IndexOf(".", StringComparison.Ordinal) > -1)
		{
			return operations.Where((IEdmOperation o) => o.FullName() == operationName);
		}
		return operations.Where((IEdmOperation o) => o.Name == operationName);
	}

	public static bool HasEquivalentBindingType(this IEdmOperation operation, IEdmType bindingType)
	{
		EdmUtil.CheckArgumentNull(operation, "operation");
		EdmUtil.CheckArgumentNull(bindingType, "bindingType");
		if (!operation.IsBound || !operation.Parameters.Any())
		{
			return false;
		}
		IEdmOperationParameter edmOperationParameter = operation.Parameters.First();
		IEdmType definition = edmOperationParameter.Type.Definition;
		if (definition.TypeKind != bindingType.TypeKind)
		{
			return false;
		}
		if (definition.TypeKind == EdmTypeKind.Collection)
		{
			IEdmCollectionType edmCollectionType = (IEdmCollectionType)definition;
			IEdmCollectionType edmCollectionType2 = (IEdmCollectionType)bindingType;
			return edmCollectionType2.ElementType.Definition.IsOrInheritsFrom(edmCollectionType.ElementType.Definition);
		}
		return bindingType.IsOrInheritsFrom(definition);
	}

	public static IEdmPropertyConstructor FindProperty(this IEdmRecordExpression expression, string name)
	{
		foreach (IEdmPropertyConstructor property in expression.Properties)
		{
			if (property.Name == name)
			{
				return property;
			}
		}
		return null;
	}

	public static EdmNavigationSourceKind NavigationSourceKind(this IEdmNavigationSource navigationSource)
	{
		if (navigationSource is IEdmEntitySet)
		{
			return EdmNavigationSourceKind.EntitySet;
		}
		if (navigationSource is IEdmSingleton)
		{
			return EdmNavigationSourceKind.Singleton;
		}
		if (navigationSource is IEdmContainedEntitySet)
		{
			return EdmNavigationSourceKind.ContainedEntitySet;
		}
		if (navigationSource is IEdmUnknownEntitySet)
		{
			return EdmNavigationSourceKind.UnknownEntitySet;
		}
		return EdmNavigationSourceKind.None;
	}

	public static IEdmEntityType EntityType(this IEdmNavigationSource navigationSource)
	{
		if (navigationSource is IEdmEntitySetBase edmEntitySetBase)
		{
			if (edmEntitySetBase.Type is IEdmCollectionType edmCollectionType)
			{
				return edmCollectionType.ElementType.Definition as IEdmEntityType;
			}
			if (edmEntitySetBase is IEdmUnknownEntitySet edmUnknownEntitySet)
			{
				return edmUnknownEntitySet.Type as IEdmEntityType;
			}
			return null;
		}
		if (navigationSource is IEdmSingleton edmSingleton)
		{
			return edmSingleton.Type as IEdmEntityType;
		}
		return null;
	}

	public static void SetEdmReferences(this IEdmModel model, IEnumerable<IEdmReference> edmReferences)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		model.SetAnnotationValue(model, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "References", edmReferences);
	}

	public static IEnumerable<IEdmReference> GetEdmReferences(this IEdmModel model)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		return (IEnumerable<IEdmReference>)model.GetAnnotationValue(model, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "References");
	}

	public static IEdmPathExpression GetPartnerPath(this IEdmNavigationProperty navigationProperty)
	{
		if (navigationProperty is EdmNavigationProperty edmNavigationProperty)
		{
			return edmNavigationProperty.PartnerPath;
		}
		if (navigationProperty is CsdlSemanticsNavigationProperty csdlSemanticsNavigationProperty)
		{
			return ((CsdlNavigationProperty)csdlSemanticsNavigationProperty.Element).PartnerPath;
		}
		if (navigationProperty.Partner != null)
		{
			return new EdmPathExpression(navigationProperty.Partner.Name);
		}
		return null;
	}

	internal static IEnumerable<IEdmOperation> FindOperationsInModelTree(this CsdlSemanticsModel model, string name)
	{
		return model.FindInModelTree(findOperations, name, mergeFunctions);
	}

	internal static IEdmSchemaType FindTypeInModelTree(this CsdlSemanticsModel model, string name)
	{
		return model.FindInModelTree(findType, name, RegistrationHelper.CreateAmbiguousTypeBinding);
	}

	internal static T FindInModelTree<T>(this CsdlSemanticsModel model, Func<IEdmModel, string, T> finderFunc, string qualifiedName, Func<T, T, T> ambiguousCreator)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(finderFunc, "finderFunc");
		EdmUtil.CheckArgumentNull(qualifiedName, "qualifiedName");
		EdmUtil.CheckArgumentNull(ambiguousCreator, "ambiguousCreator");
		T val = finderFunc(model, qualifiedName);
		if (model.MainModel != null)
		{
			T val2;
			if ((val2 = finderFunc(model.MainModel, qualifiedName)) != null)
			{
				val = ((val == null) ? val2 : ambiguousCreator(val, val2));
			}
			foreach (IEdmModel referencedModel in model.MainModel.ReferencedModels)
			{
				if (referencedModel != EdmCoreModel.Instance && referencedModel != CoreVocabularyModel.Instance && referencedModel != model && (val2 = finderFunc(referencedModel, qualifiedName)) != null)
				{
					val = ((val == null) ? val2 : ambiguousCreator(val, val2));
				}
			}
		}
		foreach (IEdmModel referencedModel2 in model.ReferencedModels)
		{
			T val2 = finderFunc(referencedModel2, qualifiedName);
			if (val2 != null)
			{
				val = ((val == null) ? val2 : ambiguousCreator(val, val2));
			}
		}
		return val;
	}

	internal static bool TryGetRelativeEntitySetPath(IEdmElement element, Collection<EdmError> foundErrors, IEdmPathExpression pathExpression, IEdmModel model, IEnumerable<IEdmOperationParameter> parameters, out IEdmOperationParameter parameter, out Dictionary<IEdmNavigationProperty, IEdmPathExpression> relativeNavigations, out IEdmEntityType lastEntityType)
	{
		parameter = null;
		relativeNavigations = null;
		lastEntityType = null;
		List<string> list = pathExpression.PathSegments.ToList();
		if (list.Count < 1)
		{
			foundErrors.Add(new EdmError(element.Location(), EdmErrorCode.OperationWithInvalidEntitySetPathMissingCompletePath, Strings.EdmModel_Validator_Semantic_InvalidEntitySetPathMissingBindingParameterName("EntitySetPath")));
			return false;
		}
		if (!parameters.Any())
		{
			return false;
		}
		bool result = true;
		string text = list.First();
		parameter = parameters.FirstOrDefault();
		if (parameter.Name != text)
		{
			foundErrors.Add(new EdmError(element.Location(), EdmErrorCode.InvalidPathFirstPathParameterNotMatchingFirstParameterName, Strings.EdmModel_Validator_Semantic_InvalidEntitySetPathWithFirstPathParameterNotMatchingFirstParameterName("EntitySetPath", EdmModelCsdlSchemaWriter.PathAsXml(pathExpression.PathSegments), text, parameter.Name)));
			result = false;
		}
		lastEntityType = parameter.Type.Definition as IEdmEntityType;
		if (lastEntityType == null)
		{
			if (!(parameter.Type is IEdmCollectionTypeReference type) || !type.ElementType().IsEntity())
			{
				foundErrors.Add(new EdmError(element.Location(), EdmErrorCode.InvalidPathWithNonEntityBindingParameter, Strings.EdmModel_Validator_Semantic_InvalidEntitySetPathWithNonEntityBindingParameter("EntitySetPath", EdmModelCsdlSchemaWriter.PathAsXml(pathExpression.PathSegments), text)));
				return false;
			}
			lastEntityType = type.ElementType().Definition as IEdmEntityType;
		}
		Dictionary<IEdmNavigationProperty, IEdmPathExpression> dictionary = new Dictionary<IEdmNavigationProperty, IEdmPathExpression>();
		List<string> list2 = new List<string>();
		foreach (string item in list.Skip(1))
		{
			list2.Add(item);
			if (EdmUtil.IsQualifiedName(item))
			{
				IEdmSchemaType edmSchemaType = model.FindDeclaredType(item);
				if (edmSchemaType == null)
				{
					foundErrors.Add(new EdmError(element.Location(), EdmErrorCode.InvalidPathUnknownTypeCastSegment, Strings.EdmModel_Validator_Semantic_InvalidEntitySetPathUnknownTypeCastSegment("EntitySetPath", EdmModelCsdlSchemaWriter.PathAsXml(pathExpression.PathSegments), item)));
					result = false;
					break;
				}
				if (!(edmSchemaType is IEdmEntityType edmEntityType))
				{
					foundErrors.Add(new EdmError(element.Location(), EdmErrorCode.InvalidPathTypeCastSegmentMustBeEntityType, Strings.EdmModel_Validator_Semantic_InvalidEntitySetPathTypeCastSegmentMustBeEntityType("EntitySetPath", EdmModelCsdlSchemaWriter.PathAsXml(pathExpression.PathSegments), edmSchemaType.FullName())));
					result = false;
					break;
				}
				if (!edmEntityType.IsOrInheritsFrom(lastEntityType))
				{
					foundErrors.Add(new EdmError(element.Location(), EdmErrorCode.InvalidPathInvalidTypeCastSegment, Strings.EdmModel_Validator_Semantic_InvalidEntitySetPathInvalidTypeCastSegment("EntitySetPath", EdmModelCsdlSchemaWriter.PathAsXml(pathExpression.PathSegments), lastEntityType.FullName(), edmEntityType.FullName())));
					result = false;
					break;
				}
				lastEntityType = edmEntityType;
			}
			else
			{
				if (!(lastEntityType.FindProperty(item) is IEdmNavigationProperty edmNavigationProperty))
				{
					foundErrors.Add(new EdmError(element.Location(), EdmErrorCode.InvalidPathUnknownNavigationProperty, Strings.EdmModel_Validator_Semantic_InvalidEntitySetPathUnknownNavigationProperty("EntitySetPath", EdmModelCsdlSchemaWriter.PathAsXml(pathExpression.PathSegments), item)));
					result = false;
					break;
				}
				dictionary[edmNavigationProperty] = new EdmPathExpression(list2);
				if (!edmNavigationProperty.ContainsTarget)
				{
					list2.Clear();
				}
				lastEntityType = edmNavigationProperty.ToEntityType();
			}
		}
		relativeNavigations = dictionary;
		return result;
	}

	internal static IEdmEntityType GetPathSegmentEntityType(IEdmTypeReference segmentType)
	{
		return (segmentType.IsCollection() ? segmentType.AsCollection().ElementType() : segmentType).AsEntity().EntityDefinition();
	}

	internal static IEdmDocumentation GetDocumentation(this IEdmModel model, IEdmElement element)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		return (IEdmDocumentation)model.GetAnnotationValue(element, "http://schemas.microsoft.com/ado/2011/04/edm/documentation", "Documentation");
	}

	internal static void SetDocumentation(this IEdmModel model, IEdmElement element, IEdmDocumentation documentation)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(element, "element");
		model.SetAnnotationValue(element, "http://schemas.microsoft.com/ado/2011/04/edm/documentation", "Documentation", documentation);
	}

	internal static IEnumerable<IEdmEntityContainerElement> AllElements(this IEdmEntityContainer container, int depth = 100)
	{
		if (depth <= 0)
		{
			throw new InvalidOperationException(Strings.Bad_CyclicEntityContainer(container.FullName()));
		}
		if (!(container is CsdlSemanticsEntityContainer { Extends: not null } csdlSemanticsEntityContainer))
		{
			return container.Elements;
		}
		return container.Elements.Concat(csdlSemanticsEntityContainer.Extends.AllElements(depth - 1));
	}

	internal static IEdmEntitySet FindEntitySetExtended(this IEdmEntityContainer container, string qualifiedName)
	{
		return FindInContainerAndExtendsRecursively(container, qualifiedName, (IEdmEntityContainer c, string n) => c.FindEntitySet(n), 100);
	}

	internal static IEdmSingleton FindSingletonExtended(this IEdmEntityContainer container, string qualifiedName)
	{
		return FindInContainerAndExtendsRecursively(container, qualifiedName, (IEdmEntityContainer c, string n) => c.FindSingleton(n), 100);
	}

	internal static IEnumerable<IEdmOperationImport> FindOperationImportsExtended(this IEdmEntityContainer container, string qualifiedName)
	{
		return FindInContainerAndExtendsRecursively(container, qualifiedName, (IEdmEntityContainer c, string n) => c.FindOperationImports(n), 100);
	}

	internal static IPrimitiveValueConverter GetPrimitiveValueConverter(this IEdmModel model, IEdmType typeDefinition)
	{
		IPrimitiveValueConverter annotationValue = model.GetAnnotationValue<IPrimitiveValueConverter>(typeDefinition, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "PrimitiveValueConverterMap");
		if (annotationValue == null)
		{
			return PassThroughPrimitiveValueConverter.Instance;
		}
		return annotationValue;
	}

	internal static void SetPrimitiveValueConverter(this IEdmModel model, IEdmType typeDefinition, IPrimitiveValueConverter converter)
	{
		model.SetAnnotationValue(typeDefinition, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "PrimitiveValueConverterMap", converter);
	}

	internal static bool TryGetStaticEntitySet(this IEdmPathExpression pathExpression, IEdmModel model, out IEdmEntitySetBase entitySet)
	{
		IEnumerator<string> enumerator = pathExpression.PathSegments.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			entitySet = null;
			return false;
		}
		string current = enumerator.Current;
		IEdmEntityContainer edmEntityContainer;
		if (current.Contains("."))
		{
			edmEntityContainer = model.FindEntityContainer(current);
			if (!enumerator.MoveNext())
			{
				entitySet = null;
				return false;
			}
			current = enumerator.Current;
		}
		else
		{
			edmEntityContainer = model.EntityContainer;
		}
		if (edmEntityContainer == null)
		{
			entitySet = null;
			return false;
		}
		IEdmEntitySet edmEntitySet = edmEntityContainer.FindEntitySet(current);
		entitySet = (enumerator.MoveNext() ? null : edmEntitySet);
		return entitySet != null;
	}

	private static IEnumerable<IDictionary<string, IEdmProperty>> GetDeclaredAlternateKeysForType(IEdmEntityType type, IEdmModel model)
	{
		IEdmVocabularyAnnotation edmVocabularyAnnotation = model.FindVocabularyAnnotations<IEdmVocabularyAnnotation>(type, AlternateKeysVocabularyModel.AlternateKeysTerm).FirstOrDefault();
		if (edmVocabularyAnnotation != null)
		{
			List<IDictionary<string, IEdmProperty>> list = new List<IDictionary<string, IEdmProperty>>();
			IEdmCollectionExpression edmCollectionExpression = edmVocabularyAnnotation.Value as IEdmCollectionExpression;
			{
				foreach (IEdmRecordExpression item in edmCollectionExpression.Elements.OfType<IEdmRecordExpression>())
				{
					IEdmPropertyConstructor edmPropertyConstructor = item.Properties.FirstOrDefault((IEdmPropertyConstructor e) => e.Name == "Key");
					if (edmPropertyConstructor == null)
					{
						continue;
					}
					IEdmCollectionExpression edmCollectionExpression2 = edmPropertyConstructor.Value as IEdmCollectionExpression;
					IDictionary<string, IEdmProperty> dictionary = new Dictionary<string, IEdmProperty>();
					foreach (IEdmRecordExpression item2 in edmCollectionExpression2.Elements.OfType<IEdmRecordExpression>())
					{
						IEdmPropertyConstructor edmPropertyConstructor2 = item2.Properties.FirstOrDefault((IEdmPropertyConstructor e) => e.Name == "Alias");
						string value = ((IEdmStringConstantExpression)edmPropertyConstructor2.Value).Value;
						IEdmPropertyConstructor edmPropertyConstructor3 = item2.Properties.FirstOrDefault((IEdmPropertyConstructor e) => e.Name == "Name");
						string name = ((IEdmPathExpression)edmPropertyConstructor3.Value).PathSegments.FirstOrDefault();
						dictionary[value] = type.FindProperty(name);
					}
					if (dictionary.Any())
					{
						list.Add(dictionary);
					}
				}
				return list;
			}
		}
		return null;
	}

	private static T FindAcrossModels<T, TInput>(this IEdmModel model, TInput qualifiedName, Func<IEdmModel, TInput, T> finder, Func<T, T, T> ambiguousCreator)
	{
		T val = finder(model, qualifiedName);
		foreach (IEdmModel referencedModel in model.ReferencedModels)
		{
			T val2 = finder(referencedModel, qualifiedName);
			if (val2 != null)
			{
				val = ((val == null) ? val2 : ambiguousCreator(val, val2));
			}
		}
		return val;
	}

	private static T GetTermValue<T>(this IEdmModel model, IEdmStructuredValue context, IEdmEntityType contextType, IEdmTerm term, string qualifier, Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, T> evaluator)
	{
		IEnumerable<IEdmVocabularyAnnotation> source = model.FindVocabularyAnnotations<IEdmVocabularyAnnotation>(contextType, term, qualifier);
		if (source.Count() != 1)
		{
			throw new InvalidOperationException(Strings.Edm_Evaluator_NoValueAnnotationOnType(contextType.ToTraceString(), term.ToTraceString()));
		}
		return evaluator(source.Single().Value, context, term.Type);
	}

	private static T GetTermValue<T>(this IEdmModel model, IEdmStructuredValue context, IEdmEntityType contextType, string termName, string qualifier, Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, T> evaluator)
	{
		IEnumerable<IEdmVocabularyAnnotation> source = model.FindVocabularyAnnotations<IEdmVocabularyAnnotation>(contextType, termName, qualifier);
		if (source.Count() != 1)
		{
			throw new InvalidOperationException(Strings.Edm_Evaluator_NoValueAnnotationOnType(contextType.ToTraceString(), termName));
		}
		IEdmVocabularyAnnotation edmVocabularyAnnotation = source.Single();
		return evaluator(edmVocabularyAnnotation.Value, context, edmVocabularyAnnotation.Term().Type);
	}

	private static T GetTermValue<T>(this IEdmModel model, IEdmVocabularyAnnotatable element, IEdmTerm term, string qualifier, Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, T> evaluator)
	{
		IEnumerable<IEdmVocabularyAnnotation> source = model.FindVocabularyAnnotations<IEdmVocabularyAnnotation>(element, term, qualifier);
		if (source.Count() != 1)
		{
			throw new InvalidOperationException(Strings.Edm_Evaluator_NoValueAnnotationOnElement(term.ToTraceString()));
		}
		return evaluator(source.Single().Value, null, term.Type);
	}

	private static T GetTermValue<T>(this IEdmModel model, IEdmVocabularyAnnotatable element, string termName, string qualifier, Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, T> evaluator)
	{
		IEnumerable<IEdmVocabularyAnnotation> source = model.FindVocabularyAnnotations<IEdmVocabularyAnnotation>(element, termName, qualifier);
		if (source.Count() != 1)
		{
			throw new InvalidOperationException(Strings.Edm_Evaluator_NoValueAnnotationOnElement(termName));
		}
		IEdmVocabularyAnnotation edmVocabularyAnnotation = source.Single();
		return evaluator(edmVocabularyAnnotation.Value, null, edmVocabularyAnnotation.Term().Type);
	}

	private static T FindInContainerAndExtendsRecursively<T>(IEdmEntityContainer container, string simpleName, Func<IEdmEntityContainer, string, T> finderFunc, int deepth)
	{
		EdmUtil.CheckArgumentNull(container, "container");
		if (deepth <= 0)
		{
			throw new InvalidOperationException(Strings.Bad_CyclicEntityContainer(container.FullName()));
		}
		T val = finderFunc(container, simpleName);
		IEnumerable<IEdmOperationImport> enumerable = val as IEnumerable<IEdmOperationImport>;
		if ((val == null || (enumerable != null && !enumerable.Any())) && container is CsdlSemanticsEntityContainer { Extends: not null } csdlSemanticsEntityContainer)
		{
			return FindInContainerAndExtendsRecursively(csdlSemanticsEntityContainer.Extends, simpleName, finderFunc, --deepth);
		}
		return val;
	}

	private static T AnnotationValue<T>(object annotation) where T : class
	{
		if (annotation != null)
		{
			if (annotation is T result)
			{
				return result;
			}
			IEdmValue edmValue = annotation as IEdmValue;
			throw new InvalidOperationException(Strings.Annotations_TypeMismatch(annotation.GetType().Name, typeof(T).Name));
		}
		return null;
	}

	private static void DerivedFrom(this IEdmModel model, IEdmStructuredType baseType, HashSetInternal<IEdmStructuredType> visited, List<IEdmStructuredType> derivedTypes)
	{
		if (!visited.Add(baseType))
		{
			return;
		}
		IEnumerable<IEdmStructuredType> enumerable = model.FindDirectlyDerivedTypes(baseType);
		if (enumerable != null && enumerable.Any())
		{
			foreach (IEdmStructuredType item in enumerable)
			{
				derivedTypes.Add(item);
				model.DerivedFrom(item, visited, derivedTypes);
			}
		}
		foreach (IEdmModel referencedModel in model.ReferencedModels)
		{
			enumerable = referencedModel.FindDirectlyDerivedTypes(baseType);
			if (enumerable == null || !enumerable.Any())
			{
				continue;
			}
			foreach (IEdmStructuredType item2 in enumerable)
			{
				derivedTypes.Add(item2);
				model.DerivedFrom(item2, visited, derivedTypes);
			}
		}
	}

	private static void SetChangeTrackingAnnotationImplementation(this EdmModel model, IEdmVocabularyAnnotatable target, bool isSupported, IEnumerable<IEdmStructuralProperty> filterableProperties, IEnumerable<IEdmNavigationProperty> expandableProperties)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(target, "target");
		if (filterableProperties == null)
		{
			filterableProperties = EmptyStructuralProperties;
		}
		if (expandableProperties == null)
		{
			expandableProperties = EmptyNavigationProperties;
		}
		List<IEdmPropertyConstructor> list = new List<IEdmPropertyConstructor>();
		list.Add(new EdmPropertyConstructor("Supported", new EdmBooleanConstant(isSupported)));
		list.Add(new EdmPropertyConstructor("FilterableProperties", new EdmCollectionExpression(filterableProperties.Select((IEdmStructuralProperty p) => new EdmPropertyPathExpression(p.Name)).ToArray())));
		list.Add(new EdmPropertyConstructor("ExpandableProperties", new EdmCollectionExpression(expandableProperties.Select((IEdmNavigationProperty p) => new EdmNavigationPropertyPathExpression(p.Name)).ToArray())));
		IList<IEdmPropertyConstructor> properties = list;
		IEdmRecordExpression value = new EdmRecordExpression(properties);
		IEdmTerm changeTrackingTerm = CapabilitiesVocabularyModel.ChangeTrackingTerm;
		EdmVocabularyAnnotation edmVocabularyAnnotation = new EdmVocabularyAnnotation(target, changeTrackingTerm, value);
		edmVocabularyAnnotation.SetSerializationLocation(model, EdmVocabularyAnnotationSerializationLocation.Inline);
		model.SetVocabularyAnnotation(edmVocabularyAnnotation);
	}

	private static IEdmTypeDefinitionReference GetUIntImplementation(this EdmModel model, string namespaceName, string name, string underlyingType, bool isNullable)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(namespaceName, "namespaceName");
		string qualifiedName = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { namespaceName, name });
		IEdmTypeDefinition edmTypeDefinition = model.FindDeclaredType(qualifiedName) as IEdmTypeDefinition;
		if (edmTypeDefinition == null)
		{
			edmTypeDefinition = new EdmTypeDefinition(namespaceName, name, EdmCoreModel.Instance.GetPrimitiveTypeKind(underlyingType));
			model.AddElement(edmTypeDefinition);
			model.SetPrimitiveValueConverter(edmTypeDefinition, DefaultPrimitiveValueConverter.Instance);
		}
		return new EdmTypeDefinitionReference(edmTypeDefinition, isNullable);
	}
}
