using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsSchema : CsdlSemanticsElement, IEdmCheckable
{
	private readonly CsdlSemanticsModel model;

	private readonly CsdlSchema schema;

	private readonly Cache<CsdlSemanticsSchema, IEnumerable<IEdmSchemaType>> typesCache = new Cache<CsdlSemanticsSchema, IEnumerable<IEdmSchemaType>>();

	private static readonly Func<CsdlSemanticsSchema, IEnumerable<IEdmSchemaType>> ComputeTypesFunc = (CsdlSemanticsSchema me) => me.ComputeTypes();

	private readonly Cache<CsdlSemanticsSchema, IEnumerable<IEdmOperation>> operationsCache = new Cache<CsdlSemanticsSchema, IEnumerable<IEdmOperation>>();

	private static readonly Func<CsdlSemanticsSchema, IEnumerable<IEdmOperation>> ComputeFunctionsFunc = (CsdlSemanticsSchema me) => me.ComputeOperations();

	private readonly Cache<CsdlSemanticsSchema, IEnumerable<IEdmEntityContainer>> entityContainersCache = new Cache<CsdlSemanticsSchema, IEnumerable<IEdmEntityContainer>>();

	private static readonly Func<CsdlSemanticsSchema, IEnumerable<IEdmEntityContainer>> ComputeEntityContainersFunc = (CsdlSemanticsSchema me) => me.ComputeEntityContainers();

	private readonly Cache<CsdlSemanticsSchema, IEnumerable<IEdmTerm>> termsCache = new Cache<CsdlSemanticsSchema, IEnumerable<IEdmTerm>>();

	private static readonly Func<CsdlSemanticsSchema, IEnumerable<IEdmTerm>> ComputeTermsFunc = (CsdlSemanticsSchema me) => me.ComputeTerms();

	private readonly Cache<CsdlSemanticsSchema, Dictionary<string, object>> labeledExpressionsCache = new Cache<CsdlSemanticsSchema, Dictionary<string, object>>();

	private static readonly Func<CsdlSemanticsSchema, Dictionary<string, object>> ComputeLabeledExpressionsFunc = (CsdlSemanticsSchema me) => me.ComputeLabeledExpressions();

	private readonly Dictionary<CsdlLabeledExpression, IEdmLabeledExpression> semanticsLabeledElements = new Dictionary<CsdlLabeledExpression, IEdmLabeledExpression>();

	private readonly Dictionary<List<CsdlLabeledExpression>, IEdmLabeledExpression> ambiguousLabeledExpressions = new Dictionary<List<CsdlLabeledExpression>, IEdmLabeledExpression>();

	public override CsdlSemanticsModel Model => model;

	public override CsdlElement Element => schema;

	public IEnumerable<IEdmSchemaType> Types => typesCache.GetValue(this, ComputeTypesFunc, null);

	public IEnumerable<IEdmOperation> Operations => operationsCache.GetValue(this, ComputeFunctionsFunc, null);

	public IEnumerable<IEdmTerm> Terms => termsCache.GetValue(this, ComputeTermsFunc, null);

	public IEnumerable<IEdmEntityContainer> EntityContainers => entityContainersCache.GetValue(this, ComputeEntityContainersFunc, null);

	public string Namespace => schema.Namespace;

	public IEnumerable<EdmError> Errors => Enumerable.Empty<EdmError>();

	private Dictionary<string, object> LabeledExpressions => labeledExpressionsCache.GetValue(this, ComputeLabeledExpressionsFunc, null);

	public CsdlSemanticsSchema(CsdlSemanticsModel model, CsdlSchema schema)
		: base(schema)
	{
		this.model = model;
		this.schema = schema;
	}

	public IEnumerable<IEdmOperation> FindOperations(string name)
	{
		return FindSchemaElement(name, ExtensionMethods.FindOperationsInModelTree);
	}

	public IEdmSchemaType FindType(string name)
	{
		return FindSchemaElement(name, ExtensionMethods.FindTypeInModelTree);
	}

	public IEdmTerm FindTerm(string name)
	{
		return FindSchemaElement(name, FindTerm);
	}

	public IEdmEntityContainer FindEntityContainer(string name)
	{
		return FindSchemaElement(name, FindEntityContainer);
	}

	public T FindSchemaElement<T>(string name, Func<CsdlSemanticsModel, string, T> modelFinder)
	{
		string text = ReplaceAlias(name);
		if (text == null)
		{
			text = name;
		}
		return modelFinder(model, text);
	}

	public string UnresolvedName(string qualifiedName)
	{
		if (qualifiedName == null)
		{
			return null;
		}
		return ReplaceAlias(qualifiedName) ?? qualifiedName;
	}

	public IEdmLabeledExpression FindLabeledElement(string label, IEdmEntityType bindingContext)
	{
		if (LabeledExpressions.TryGetValue(label, out var value))
		{
			if (value is CsdlLabeledExpression labeledElement)
			{
				return WrapLabeledElement(labeledElement, bindingContext);
			}
			return WrapLabeledElementList((List<CsdlLabeledExpression>)value, bindingContext);
		}
		return null;
	}

	public IEdmLabeledExpression WrapLabeledElement(CsdlLabeledExpression labeledElement, IEdmEntityType bindingContext)
	{
		if (!semanticsLabeledElements.TryGetValue(labeledElement, out var value))
		{
			value = new CsdlSemanticsLabeledExpression(labeledElement.Label, labeledElement.Element, bindingContext, this);
			semanticsLabeledElements[labeledElement] = value;
		}
		return value;
	}

	internal string ReplaceAlias(string name)
	{
		return model.ReplaceAlias(name);
	}

	private static IEdmTerm FindTerm(IEdmModel model, string name)
	{
		return model.FindTerm(name);
	}

	private static IEdmEntityContainer FindEntityContainer(IEdmModel model, string name)
	{
		return model.FindEntityContainer(name);
	}

	private static void AddLabeledExpressions(CsdlExpressionBase expression, Dictionary<string, object> result)
	{
		if (expression == null)
		{
			return;
		}
		switch (expression.ExpressionKind)
		{
		case EdmExpressionKind.Labeled:
		{
			CsdlLabeledExpression csdlLabeledExpression = (CsdlLabeledExpression)expression;
			string label = csdlLabeledExpression.Label;
			if (result.TryGetValue(label, out var value))
			{
				List<CsdlLabeledExpression> list = value as List<CsdlLabeledExpression>;
				if (list == null)
				{
					list = new List<CsdlLabeledExpression>();
					list.Add((CsdlLabeledExpression)value);
					result[label] = list;
				}
				list.Add(csdlLabeledExpression);
			}
			else
			{
				result[label] = csdlLabeledExpression;
			}
			AddLabeledExpressions(csdlLabeledExpression.Element, result);
			break;
		}
		case EdmExpressionKind.Collection:
		{
			foreach (CsdlExpressionBase elementValue in ((CsdlCollectionExpression)expression).ElementValues)
			{
				AddLabeledExpressions(elementValue, result);
			}
			break;
		}
		case EdmExpressionKind.FunctionApplication:
		{
			foreach (CsdlExpressionBase argument in ((CsdlApplyExpression)expression).Arguments)
			{
				AddLabeledExpressions(argument, result);
			}
			break;
		}
		case EdmExpressionKind.Record:
		{
			foreach (CsdlPropertyValue propertyValue in ((CsdlRecordExpression)expression).PropertyValues)
			{
				AddLabeledExpressions(propertyValue.Expression, result);
			}
			break;
		}
		case EdmExpressionKind.If:
		{
			CsdlIfExpression csdlIfExpression = (CsdlIfExpression)expression;
			AddLabeledExpressions(csdlIfExpression.Test, result);
			AddLabeledExpressions(csdlIfExpression.IfTrue, result);
			AddLabeledExpressions(csdlIfExpression.IfFalse, result);
			break;
		}
		case EdmExpressionKind.IsType:
			AddLabeledExpressions(((CsdlIsTypeExpression)expression).Operand, result);
			break;
		case EdmExpressionKind.Cast:
			AddLabeledExpressions(((CsdlCastExpression)expression).Operand, result);
			break;
		case EdmExpressionKind.Path:
		case EdmExpressionKind.LabeledExpressionReference:
			break;
		}
	}

	private static void AddLabeledExpressions(IEnumerable<CsdlAnnotation> annotations, Dictionary<string, object> result)
	{
		foreach (CsdlAnnotation annotation in annotations)
		{
			if (annotation != null)
			{
				AddLabeledExpressions(annotation.Expression, result);
			}
		}
	}

	private IEdmLabeledExpression WrapLabeledElementList(List<CsdlLabeledExpression> labeledExpressions, IEdmEntityType bindingContext)
	{
		if (!ambiguousLabeledExpressions.TryGetValue(labeledExpressions, out var value))
		{
			foreach (CsdlLabeledExpression labeledExpression in labeledExpressions)
			{
				IEdmLabeledExpression edmLabeledExpression = WrapLabeledElement(labeledExpression, bindingContext);
				value = ((value == null) ? edmLabeledExpression : new AmbiguousLabeledExpressionBinding(value, edmLabeledExpression));
			}
			ambiguousLabeledExpressions[labeledExpressions] = value;
		}
		return value;
	}

	private IEnumerable<IEdmTerm> ComputeTerms()
	{
		List<IEdmTerm> list = new List<IEdmTerm>();
		foreach (CsdlTerm term in schema.Terms)
		{
			list.Add(new CsdlSemanticsTerm(this, term));
		}
		return list;
	}

	private IEnumerable<IEdmEntityContainer> ComputeEntityContainers()
	{
		List<IEdmEntityContainer> list = new List<IEdmEntityContainer>();
		foreach (CsdlEntityContainer entityContainer in schema.EntityContainers)
		{
			list.Add(new CsdlSemanticsEntityContainer(this, entityContainer));
		}
		return list;
	}

	private IEnumerable<IEdmOperation> ComputeOperations()
	{
		List<IEdmOperation> list = new List<IEdmOperation>();
		foreach (CsdlOperation operation in schema.Operations)
		{
			if (operation is CsdlAction action)
			{
				list.Add(new CsdlSemanticsAction(this, action));
				continue;
			}
			CsdlFunction function = operation as CsdlFunction;
			list.Add(new CsdlSemanticsFunction(this, function));
		}
		return list;
	}

	private IEnumerable<IEdmSchemaType> ComputeTypes()
	{
		List<IEdmSchemaType> list = new List<IEdmSchemaType>();
		foreach (CsdlTypeDefinition typeDefinition in schema.TypeDefinitions)
		{
			CsdlSemanticsTypeDefinitionDefinition csdlSemanticsTypeDefinitionDefinition = new CsdlSemanticsTypeDefinitionDefinition(this, typeDefinition);
			AttachDefaultPrimitiveValueConverter(typeDefinition, csdlSemanticsTypeDefinitionDefinition);
			list.Add(csdlSemanticsTypeDefinitionDefinition);
		}
		foreach (CsdlStructuredType structuredType in schema.StructuredTypes)
		{
			if (structuredType is CsdlEntityType entity)
			{
				list.Add(new CsdlSemanticsEntityTypeDefinition(this, entity));
			}
			else if (structuredType is CsdlComplexType complex)
			{
				list.Add(new CsdlSemanticsComplexTypeDefinition(this, complex));
			}
		}
		foreach (CsdlEnumType enumType in schema.EnumTypes)
		{
			list.Add(new CsdlSemanticsEnumTypeDefinition(this, enumType));
		}
		return list;
	}

	private void AttachDefaultPrimitiveValueConverter(CsdlTypeDefinition typeDefinition, IEdmTypeDefinition edmTypeDefinition)
	{
		string strA;
		switch (typeDefinition.Name)
		{
		default:
			return;
		case "UInt16":
			strA = "Edm.Int32";
			break;
		case "UInt32":
			strA = "Edm.Int64";
			break;
		case "UInt64":
			strA = "Edm.Decimal";
			break;
		}
		if (string.CompareOrdinal(strA, typeDefinition.UnderlyingTypeName) == 0)
		{
			Model.SetPrimitiveValueConverter(edmTypeDefinition, DefaultPrimitiveValueConverter.Instance);
		}
	}

	private Dictionary<string, object> ComputeLabeledExpressions()
	{
		Dictionary<string, object> result = new Dictionary<string, object>();
		foreach (CsdlAnnotations outOfLineAnnotation in schema.OutOfLineAnnotations)
		{
			AddLabeledExpressions(outOfLineAnnotation.Annotations, result);
		}
		foreach (CsdlStructuredType structuredType in schema.StructuredTypes)
		{
			AddLabeledExpressions(structuredType.VocabularyAnnotations, result);
			foreach (CsdlProperty structuralProperty in structuredType.StructuralProperties)
			{
				AddLabeledExpressions(structuralProperty.VocabularyAnnotations, result);
			}
		}
		foreach (CsdlOperation operation in schema.Operations)
		{
			AddLabeledExpressions(operation.VocabularyAnnotations, result);
			foreach (CsdlOperationParameter parameter in operation.Parameters)
			{
				AddLabeledExpressions(parameter.VocabularyAnnotations, result);
			}
		}
		foreach (CsdlTerm term in schema.Terms)
		{
			AddLabeledExpressions(term.VocabularyAnnotations, result);
		}
		foreach (CsdlEntityContainer entityContainer in schema.EntityContainers)
		{
			AddLabeledExpressions(entityContainer.VocabularyAnnotations, result);
			foreach (CsdlEntitySet entitySet in entityContainer.EntitySets)
			{
				AddLabeledExpressions(entitySet.VocabularyAnnotations, result);
			}
			foreach (CsdlOperationImport operationImport in entityContainer.OperationImports)
			{
				AddLabeledExpressions(operationImport.VocabularyAnnotations, result);
				foreach (CsdlOperationParameter parameter2 in operationImport.Parameters)
				{
					AddLabeledExpressions(parameter2.VocabularyAnnotations, result);
				}
			}
		}
		return result;
	}
}
