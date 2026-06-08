using System.Runtime.CompilerServices;
using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Query.Validators;

public class FilterQueryValidator
{
	private int _currentAnyAllExpressionDepth;

	private int _currentNodeCount;

	private readonly DefaultQuerySettings _defaultQuerySettings;

	private IEdmProperty _property;

	private IEdmStructuredType _structuredType;

	private IEdmModel _model;

	public FilterQueryValidator(DefaultQuerySettings defaultQuerySettings)
	{
		_defaultQuerySettings = defaultQuerySettings;
	}

	public virtual void Validate(FilterQueryOption filterQueryOption, ODataValidationSettings settings)
	{
		if (filterQueryOption == null)
		{
			throw Error.ArgumentNull("filterQueryOption");
		}
		if (settings == null)
		{
			throw Error.ArgumentNull("settings");
		}
		if (filterQueryOption.Context.Path != null)
		{
			_property = filterQueryOption.Context.TargetProperty;
			_structuredType = filterQueryOption.Context.TargetStructuredType;
		}
		Validate(filterQueryOption.FilterClause, settings, filterQueryOption.Context.Model);
	}

	public virtual void Validate(FilterClause filterClause, ODataValidationSettings settings, IEdmModel model)
	{
		_currentAnyAllExpressionDepth = 0;
		_currentNodeCount = 0;
		_model = model;
		ValidateQueryNode((QueryNode)(object)filterClause.Expression, settings);
	}

	internal virtual void Validate(IEdmProperty property, IEdmStructuredType structuredType, FilterClause filterClause, ODataValidationSettings settings, IEdmModel model)
	{
		_property = property;
		_structuredType = structuredType;
		Validate(filterClause, settings, model);
	}

	public virtual void ValidateAllNode(AllNode allNode, ODataValidationSettings settings)
	{
		if (allNode == null)
		{
			throw Error.ArgumentNull("allNode");
		}
		if (settings == null)
		{
			throw Error.ArgumentNull("settings");
		}
		ValidateFunction("all", settings);
		EnterLambda(settings);
		try
		{
			ValidateQueryNode((QueryNode)(object)((LambdaNode)allNode).Source, settings);
			ValidateQueryNode((QueryNode)(object)((LambdaNode)allNode).Body, settings);
		}
		finally
		{
			ExitLambda();
		}
	}

	public virtual void ValidateAnyNode(AnyNode anyNode, ODataValidationSettings settings)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		if (anyNode == null)
		{
			throw Error.ArgumentNull("anyNode");
		}
		if (settings == null)
		{
			throw Error.ArgumentNull("settings");
		}
		ValidateFunction("any", settings);
		EnterLambda(settings);
		try
		{
			ValidateQueryNode((QueryNode)(object)((LambdaNode)anyNode).Source, settings);
			if (((LambdaNode)anyNode).Body != null && (int)((QueryNode)((LambdaNode)anyNode).Body).Kind != 1)
			{
				ValidateQueryNode((QueryNode)(object)((LambdaNode)anyNode).Body, settings);
			}
		}
		finally
		{
			ExitLambda();
		}
	}

	public virtual void ValidateBinaryOperatorNode(BinaryOperatorNode binaryOperatorNode, ODataValidationSettings settings)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected I4, but got Unknown
		if (binaryOperatorNode == null)
		{
			throw Error.ArgumentNull("binaryOperatorNode");
		}
		if (settings == null)
		{
			throw Error.ArgumentNull("settings");
		}
		BinaryOperatorKind operatorKind = binaryOperatorNode.OperatorKind;
		switch ((int)operatorKind)
		{
		case 0:
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
		case 6:
		case 7:
		case 13:
			ValidateLogicalOperator(binaryOperatorNode, settings);
			break;
		default:
			ValidateArithmeticOperator(binaryOperatorNode, settings);
			break;
		}
	}

	public virtual void ValidateLogicalOperator(BinaryOperatorNode binaryNode, ODataValidationSettings settings)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (binaryNode == null)
		{
			throw Error.ArgumentNull("binaryNode");
		}
		if (settings == null)
		{
			throw Error.ArgumentNull("settings");
		}
		AllowedLogicalOperators allowedLogicalOperators = ToLogicalOperator(binaryNode);
		if ((settings.AllowedLogicalOperators & allowedLogicalOperators) != allowedLogicalOperators)
		{
			throw new ODataException(Error.Format(SRResources.NotAllowedLogicalOperator, allowedLogicalOperators, "AllowedLogicalOperators"));
		}
		ValidateQueryNode((QueryNode)(object)binaryNode.Left, settings);
		ValidateQueryNode((QueryNode)(object)binaryNode.Right, settings);
	}

	public virtual void ValidateArithmeticOperator(BinaryOperatorNode binaryNode, ODataValidationSettings settings)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (binaryNode == null)
		{
			throw Error.ArgumentNull("binaryNode");
		}
		if (settings == null)
		{
			throw Error.ArgumentNull("settings");
		}
		AllowedArithmeticOperators allowedArithmeticOperators = ToArithmeticOperator(binaryNode);
		if ((settings.AllowedArithmeticOperators & allowedArithmeticOperators) != allowedArithmeticOperators)
		{
			throw new ODataException(Error.Format(SRResources.NotAllowedArithmeticOperator, allowedArithmeticOperators, "AllowedArithmeticOperators"));
		}
		ValidateQueryNode((QueryNode)(object)binaryNode.Left, settings);
		ValidateQueryNode((QueryNode)(object)binaryNode.Right, settings);
	}

	public virtual void ValidateConstantNode(ConstantNode constantNode, ODataValidationSettings settings)
	{
		if (constantNode == null)
		{
			throw Error.ArgumentNull("constantNode");
		}
		if (settings == null)
		{
			throw Error.ArgumentNull("settings");
		}
	}

	public virtual void ValidateConvertNode(ConvertNode convertNode, ODataValidationSettings settings)
	{
		if (convertNode == null)
		{
			throw Error.ArgumentNull("convertNode");
		}
		if (settings == null)
		{
			throw Error.ArgumentNull("settings");
		}
		ValidateQueryNode((QueryNode)(object)convertNode.Source, settings);
	}

	public virtual void ValidateNavigationPropertyNode(QueryNode sourceNode, IEdmNavigationProperty navigationProperty, ODataValidationSettings settings)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (settings == null)
		{
			throw Error.ArgumentNull("settings");
		}
		if (EdmLibHelpers.IsNotFilterable((IEdmProperty)(object)navigationProperty, _property, _structuredType, _model, _defaultQuerySettings.EnableFilter))
		{
			throw new ODataException(Error.Format(SRResources.NotFilterablePropertyUsedInFilter, ((IEdmNamedElement)navigationProperty).Name));
		}
		if (sourceNode != null)
		{
			ValidateQueryNode(sourceNode, settings);
		}
	}

	public virtual void ValidateRangeVariable(RangeVariable rangeVariable, ODataValidationSettings settings)
	{
		if (rangeVariable == null)
		{
			throw Error.ArgumentNull("rangeVariable");
		}
		if (settings == null)
		{
			throw Error.ArgumentNull("settings");
		}
	}

	public virtual void ValidateSingleValuePropertyAccessNode(SingleValuePropertyAccessNode propertyAccessNode, ODataValidationSettings settings)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Invalid comparison between Unknown and I4
		if (propertyAccessNode == null)
		{
			throw Error.ArgumentNull("propertyAccessNode");
		}
		if (settings == null)
		{
			throw Error.ArgumentNull("settings");
		}
		IEdmProperty property = propertyAccessNode.Property;
		bool flag = false;
		if (propertyAccessNode.Source != null)
		{
			if ((int)((QueryNode)propertyAccessNode.Source).Kind == 11)
			{
				SingleValueNode source = propertyAccessNode.Source;
				SingleNavigationNode val = (SingleNavigationNode)(object)((source is SingleNavigationNode) ? source : null);
				flag = EdmLibHelpers.IsNotFilterable(property, (IEdmProperty)(object)val.NavigationProperty, (IEdmStructuredType)(object)ExtensionMethods.ToEntityType(val.NavigationProperty), _model, _defaultQuerySettings.EnableFilter);
			}
			else if ((int)((QueryNode)propertyAccessNode.Source).Kind == 27)
			{
				SingleValueNode source2 = propertyAccessNode.Source;
				SingleComplexNode val2 = (SingleComplexNode)(object)((source2 is SingleComplexNode) ? source2 : null);
				flag = EdmLibHelpers.IsNotFilterable(property, val2.Property, property.DeclaringType, _model, _defaultQuerySettings.EnableFilter);
			}
			else
			{
				flag = EdmLibHelpers.IsNotFilterable(property, _property, _structuredType, _model, _defaultQuerySettings.EnableFilter);
			}
		}
		if (flag)
		{
			throw new ODataException(Error.Format(SRResources.NotFilterablePropertyUsedInFilter, ((IEdmNamedElement)property).Name));
		}
		ValidateQueryNode((QueryNode)(object)propertyAccessNode.Source, settings);
	}

	public virtual void ValidateSingleComplexNode(SingleComplexNode singleComplexNode, ODataValidationSettings settings)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (singleComplexNode == null)
		{
			throw Error.ArgumentNull("singleComplexNode");
		}
		if (settings == null)
		{
			throw Error.ArgumentNull("settings");
		}
		IEdmProperty property = singleComplexNode.Property;
		if (EdmLibHelpers.IsNotFilterable(property, _property, _structuredType, _model, _defaultQuerySettings.EnableFilter))
		{
			throw new ODataException(Error.Format(SRResources.NotFilterablePropertyUsedInFilter, ((IEdmNamedElement)property).Name));
		}
		ValidateQueryNode((QueryNode)(object)singleComplexNode.Source, settings);
	}

	public virtual void ValidateCollectionPropertyAccessNode(CollectionPropertyAccessNode propertyAccessNode, ODataValidationSettings settings)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (propertyAccessNode == null)
		{
			throw Error.ArgumentNull("propertyAccessNode");
		}
		if (settings == null)
		{
			throw Error.ArgumentNull("settings");
		}
		IEdmProperty property = propertyAccessNode.Property;
		if (EdmLibHelpers.IsNotFilterable(property, _property, _structuredType, _model, _defaultQuerySettings.EnableFilter))
		{
			throw new ODataException(Error.Format(SRResources.NotFilterablePropertyUsedInFilter, ((IEdmNamedElement)property).Name));
		}
		ValidateQueryNode((QueryNode)(object)propertyAccessNode.Source, settings);
	}

	public virtual void ValidateCollectionComplexNode(CollectionComplexNode collectionComplexNode, ODataValidationSettings settings)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (collectionComplexNode == null)
		{
			throw Error.ArgumentNull("collectionComplexNode");
		}
		if (settings == null)
		{
			throw Error.ArgumentNull("settings");
		}
		IEdmProperty property = collectionComplexNode.Property;
		if (EdmLibHelpers.IsNotFilterable(property, _property, _structuredType, _model, _defaultQuerySettings.EnableFilter))
		{
			throw new ODataException(Error.Format(SRResources.NotFilterablePropertyUsedInFilter, ((IEdmNamedElement)property).Name));
		}
		ValidateQueryNode((QueryNode)(object)collectionComplexNode.Source, settings);
	}

	public virtual void ValidateSingleValueFunctionCallNode(SingleValueFunctionCallNode node, ODataValidationSettings settings)
	{
		if (node == null)
		{
			throw Error.ArgumentNull("node");
		}
		if (settings == null)
		{
			throw Error.ArgumentNull("settings");
		}
		ValidateFunction(node.Name, settings);
		foreach (QueryNode parameter in node.Parameters)
		{
			ValidateQueryNode(parameter, settings);
		}
	}

	public virtual void ValidateSingleResourceFunctionCallNode(SingleResourceFunctionCallNode node, ODataValidationSettings settings)
	{
		if (node == null)
		{
			throw Error.ArgumentNull("node");
		}
		if (settings == null)
		{
			throw Error.ArgumentNull("settings");
		}
		ValidateFunction(node.Name, settings);
		foreach (QueryNode parameter in node.Parameters)
		{
			ValidateQueryNode(parameter, settings);
		}
	}

	public virtual void ValidateUnaryOperatorNode(UnaryOperatorNode unaryOperatorNode, ODataValidationSettings settings)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		ValidateQueryNode((QueryNode)(object)unaryOperatorNode.Operand, settings);
		UnaryOperatorKind operatorKind = unaryOperatorNode.OperatorKind;
		switch ((int)operatorKind)
		{
		case 0:
		case 1:
			if ((settings.AllowedLogicalOperators & AllowedLogicalOperators.Not) != AllowedLogicalOperators.Not)
			{
				throw new ODataException(Error.Format(SRResources.NotAllowedLogicalOperator, unaryOperatorNode.OperatorKind, "AllowedLogicalOperators"));
			}
			break;
		default:
			throw Error.NotSupported(SRResources.UnaryNodeValidationNotSupported, unaryOperatorNode.OperatorKind, typeof(FilterQueryValidator).Name);
		}
	}

	public virtual void ValidateQueryNode(QueryNode node, ODataValidationSettings settings)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		SingleValueNode val = (SingleValueNode)(object)((node is SingleValueNode) ? node : null);
		CollectionNode val2 = (CollectionNode)(object)((node is CollectionNode) ? node : null);
		IncrementNodeCount(settings);
		if (val != null)
		{
			ValidateSingleValueNode(val, settings);
		}
		else if (val2 != null)
		{
			ValidateCollectionNode(val2, settings);
		}
	}

	public virtual void ValidateCollectionResourceCastNode(CollectionResourceCastNode collectionResourceCastNode, ODataValidationSettings settings)
	{
		if (collectionResourceCastNode == null)
		{
			throw Error.ArgumentNull("collectionResourceCastNode");
		}
		ValidateQueryNode((QueryNode)(object)collectionResourceCastNode.Source, settings);
	}

	public virtual void ValidateSingleResourceCastNode(SingleResourceCastNode singleResourceCastNode, ODataValidationSettings settings)
	{
		if (singleResourceCastNode == null)
		{
			throw Error.ArgumentNull("singleResourceCastNode");
		}
		ValidateQueryNode((QueryNode)(object)singleResourceCastNode.Source, settings);
	}

	internal static FilterQueryValidator GetFilterQueryValidator(ODataQueryContext context)
	{
		if (context == null)
		{
			return new FilterQueryValidator(new DefaultQuerySettings());
		}
		if (context.RequestContainer != null)
		{
			return ServiceProviderServiceExtensions.GetRequiredService<FilterQueryValidator>(context.RequestContainer);
		}
		return new FilterQueryValidator(context.DefaultQuerySettings);
	}

	private void EnterLambda(ODataValidationSettings validationSettings)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (_currentAnyAllExpressionDepth >= validationSettings.MaxAnyAllExpressionDepth)
		{
			throw new ODataException(Error.Format(SRResources.MaxAnyAllExpressionLimitExceeded, validationSettings.MaxAnyAllExpressionDepth, "MaxAnyAllExpressionDepth"));
		}
		_currentAnyAllExpressionDepth++;
	}

	private void ExitLambda()
	{
		_currentAnyAllExpressionDepth--;
	}

	private void IncrementNodeCount(ODataValidationSettings validationSettings)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (_currentNodeCount >= validationSettings.MaxNodeCount)
		{
			throw new ODataException(Error.Format(SRResources.MaxNodeLimitExceeded, validationSettings.MaxNodeCount, "MaxNodeCount"));
		}
		_currentNodeCount++;
	}

	private void ValidateCollectionNode(CollectionNode node, ODataValidationSettings settings)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected I4, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected I4, but got Unknown
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		QueryNodeKind kind = ((QueryNode)node).Kind;
		if ((int)kind <= 10)
		{
			if ((int)kind == 7)
			{
				CollectionPropertyAccessNode propertyAccessNode = (CollectionPropertyAccessNode)(object)((node is CollectionPropertyAccessNode) ? node : null);
				ValidateCollectionPropertyAccessNode(propertyAccessNode, settings);
				return;
			}
			if ((int)kind == 10)
			{
				CollectionNavigationNode val = (CollectionNavigationNode)(object)((node is CollectionNavigationNode) ? node : null);
				ValidateNavigationPropertyNode((QueryNode)(object)val.Source, val.NavigationProperty, settings);
				return;
			}
		}
		else
		{
			switch (kind - 15)
			{
			default:
				switch (kind - 25)
				{
				case 1:
				{
					CollectionComplexNode collectionComplexNode = (CollectionComplexNode)(object)((node is CollectionComplexNode) ? node : null);
					ValidateCollectionComplexNode(collectionComplexNode, settings);
					return;
				}
				}
				break;
			case 0:
				ValidateCollectionResourceCastNode((CollectionResourceCastNode)(object)((node is CollectionResourceCastNode) ? node : null), settings);
				return;
			case 1:
			case 2:
			case 3:
			case 4:
				break;
			}
		}
		throw Error.NotSupported(SRResources.QueryNodeValidationNotSupported, ((QueryNode)node).Kind, typeof(FilterQueryValidator).Name);
	}

	private void ValidateSingleValueNode(SingleValueNode node, ODataValidationSettings settings)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected I4, but got Unknown
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected O, but got Unknown
		QueryNodeKind kind = ((QueryNode)node).Kind;
		switch (kind - 1)
		{
		case 3:
			ValidateBinaryOperatorNode((BinaryOperatorNode)(object)((node is BinaryOperatorNode) ? node : null), settings);
			break;
		case 0:
			ValidateConstantNode((ConstantNode)(object)((node is ConstantNode) ? node : null), settings);
			break;
		case 1:
			ValidateConvertNode((ConvertNode)(object)((node is ConvertNode) ? node : null), settings);
			break;
		case 15:
			ValidateRangeVariable((RangeVariable)(object)((ResourceRangeVariableReferenceNode)((node is ResourceRangeVariableReferenceNode) ? node : null)).RangeVariable, settings);
			break;
		case 2:
			ValidateRangeVariable((RangeVariable)(object)((NonResourceRangeVariableReferenceNode)((node is NonResourceRangeVariableReferenceNode) ? node : null)).RangeVariable, settings);
			break;
		case 5:
			ValidateSingleValuePropertyAccessNode((SingleValuePropertyAccessNode)(object)((node is SingleValuePropertyAccessNode) ? node : null), settings);
			break;
		case 26:
			ValidateSingleComplexNode((SingleComplexNode)(object)((node is SingleComplexNode) ? node : null), settings);
			break;
		case 4:
			ValidateUnaryOperatorNode((UnaryOperatorNode)(object)((node is UnaryOperatorNode) ? node : null), settings);
			break;
		case 7:
			ValidateSingleValueFunctionCallNode((SingleValueFunctionCallNode)(object)((node is SingleValueFunctionCallNode) ? node : null), settings);
			break;
		case 16:
			ValidateSingleResourceFunctionCallNode((SingleResourceFunctionCallNode)node, settings);
			break;
		case 10:
		{
			SingleNavigationNode val = (SingleNavigationNode)(object)((node is SingleNavigationNode) ? node : null);
			ValidateNavigationPropertyNode((QueryNode)(object)val.Source, val.NavigationProperty, settings);
			break;
		}
		case 12:
			ValidateSingleResourceCastNode((SingleResourceCastNode)(object)((node is SingleResourceCastNode) ? node : null), settings);
			break;
		case 8:
			ValidateAnyNode((AnyNode)(object)((node is AnyNode) ? node : null), settings);
			break;
		case 13:
			ValidateAllNode((AllNode)(object)((node is AllNode) ? node : null), settings);
			break;
		default:
			throw Error.NotSupported(SRResources.QueryNodeValidationNotSupported, ((QueryNode)node).Kind, typeof(FilterQueryValidator).Name);
		case 11:
			break;
		}
	}

	private static void ValidateFunction(string functionName, ODataValidationSettings settings)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		AllowedFunctions allowedFunctions = ToODataFunction(functionName);
		if ((settings.AllowedFunctions & allowedFunctions) != allowedFunctions)
		{
			throw new ODataException(Error.Format(SRResources.NotAllowedFunction, functionName, "AllowedFunctions"));
		}
	}

	private static AllowedFunctions ToODataFunction(string functionName)
	{
		AllowedFunctions result = AllowedFunctions.None;
		switch (functionName)
		{
		case "any":
			result = AllowedFunctions.Any;
			break;
		case "all":
			result = AllowedFunctions.All;
			break;
		case "cast":
			result = AllowedFunctions.Cast;
			break;
		case "ceiling":
			result = AllowedFunctions.Ceiling;
			break;
		case "concat":
			result = AllowedFunctions.Concat;
			break;
		case "contains":
			result = AllowedFunctions.Contains;
			break;
		case "day":
			result = AllowedFunctions.Day;
			break;
		case "endswith":
			result = AllowedFunctions.EndsWith;
			break;
		case "floor":
			result = AllowedFunctions.Floor;
			break;
		case "hour":
			result = AllowedFunctions.Hour;
			break;
		case "indexof":
			result = AllowedFunctions.IndexOf;
			break;
		case "isof":
			result = AllowedFunctions.IsOf;
			break;
		case "length":
			result = AllowedFunctions.Length;
			break;
		case "minute":
			result = AllowedFunctions.Minute;
			break;
		case "month":
			result = AllowedFunctions.Month;
			break;
		case "round":
			result = AllowedFunctions.Round;
			break;
		case "second":
			result = AllowedFunctions.Second;
			break;
		case "startswith":
			result = AllowedFunctions.StartsWith;
			break;
		case "substring":
			result = AllowedFunctions.Substring;
			break;
		case "tolower":
			result = AllowedFunctions.ToLower;
			break;
		case "toupper":
			result = AllowedFunctions.ToUpper;
			break;
		case "trim":
			result = AllowedFunctions.Trim;
			break;
		case "year":
			result = AllowedFunctions.Year;
			break;
		case "date":
			result = AllowedFunctions.Date;
			break;
		case "time":
			result = AllowedFunctions.Time;
			break;
		case "fractionalseconds":
			result = AllowedFunctions.FractionalSeconds;
			break;
		}
		return result;
	}

	private static AllowedLogicalOperators ToLogicalOperator(BinaryOperatorNode binaryNode)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected I4, but got Unknown
		AllowedLogicalOperators result = AllowedLogicalOperators.None;
		BinaryOperatorKind operatorKind = binaryNode.OperatorKind;
		switch ((int)operatorKind)
		{
		case 2:
			result = AllowedLogicalOperators.Equal;
			break;
		case 3:
			result = AllowedLogicalOperators.NotEqual;
			break;
		case 1:
			result = AllowedLogicalOperators.And;
			break;
		case 4:
			result = AllowedLogicalOperators.GreaterThan;
			break;
		case 5:
			result = AllowedLogicalOperators.GreaterThanOrEqual;
			break;
		case 6:
			result = AllowedLogicalOperators.LessThan;
			break;
		case 7:
			result = AllowedLogicalOperators.LessThanOrEqual;
			break;
		case 0:
			result = AllowedLogicalOperators.Or;
			break;
		case 13:
			result = AllowedLogicalOperators.Has;
			break;
		}
		return result;
	}

	private static AllowedArithmeticOperators ToArithmeticOperator(BinaryOperatorNode binaryNode)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected I4, but got Unknown
		AllowedArithmeticOperators result = AllowedArithmeticOperators.None;
		BinaryOperatorKind operatorKind = binaryNode.OperatorKind;
		switch (operatorKind - 8)
		{
		case 0:
			result = AllowedArithmeticOperators.Add;
			break;
		case 3:
			result = AllowedArithmeticOperators.Divide;
			break;
		case 4:
			result = AllowedArithmeticOperators.Modulo;
			break;
		case 2:
			result = AllowedArithmeticOperators.Multiply;
			break;
		case 1:
			result = AllowedArithmeticOperators.Subtract;
			break;
		}
		return result;
	}
}
