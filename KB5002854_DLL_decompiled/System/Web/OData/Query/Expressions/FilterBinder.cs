using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Web.Http;
using System.Web.Http.Dispatcher;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Query.Expressions;

public class FilterBinder : ExpressionBinderBase
{
	private const string ODataItParameterName = "$it";

	private static readonly string _dictionaryStringObjectIndexerName = typeof(Dictionary<string, object>).GetDefaultMembers()[0].Name;

	private Stack<Dictionary<string, ParameterExpression>> _parametersStack = new Stack<Dictionary<string, ParameterExpression>>();

	private Dictionary<string, ParameterExpression> _lambdaParameters;

	private Type _filterType;

	public FilterBinder(IServiceProvider requestContainer)
		: base(requestContainer)
	{
	}

	internal static Expression Bind(FilterClause filterClause, Type filterType, IServiceProvider requestContainer)
	{
		if (filterClause == null)
		{
			throw Error.ArgumentNull("filterClause");
		}
		if (filterType == null)
		{
			throw Error.ArgumentNull("filterType");
		}
		if (requestContainer == null)
		{
			throw Error.ArgumentNull("requestContainer");
		}
		FilterBinder requiredService = ServiceProviderServiceExtensions.GetRequiredService<FilterBinder>(requestContainer);
		requiredService._filterType = filterType;
		return BindFilterClause(requiredService, filterClause, filterType);
	}

	internal static LambdaExpression Bind(OrderByClause orderBy, Type elementType, IServiceProvider requestContainer)
	{
		FilterBinder requiredService = ServiceProviderServiceExtensions.GetRequiredService<FilterBinder>(requestContainer);
		requiredService._filterType = elementType;
		return BindOrderByClause(requiredService, orderBy, elementType);
	}

	private FilterBinder(IEdmModel model, IAssembliesResolver assembliesResolver, ODataQuerySettings querySettings, Type filterType)
		: base(model, assembliesResolver, querySettings)
	{
		_filterType = filterType;
	}

	internal static Expression<Func<TEntityType, bool>> Bind<TEntityType>(FilterClause filterClause, IEdmModel model, IAssembliesResolver assembliesResolver, ODataQuerySettings querySettings)
	{
		return Bind(filterClause, typeof(TEntityType), model, assembliesResolver, querySettings) as Expression<Func<TEntityType, bool>>;
	}

	internal static Expression Bind(FilterClause filterClause, Type filterType, IEdmModel model, IAssembliesResolver assembliesResolver, ODataQuerySettings querySettings)
	{
		if (filterClause == null)
		{
			throw Error.ArgumentNull("filterClause");
		}
		if (filterType == null)
		{
			throw Error.ArgumentNull("filterType");
		}
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		FilterBinder binder = new FilterBinder(model, assembliesResolver, querySettings, filterType);
		return BindFilterClause(binder, filterClause, filterType);
	}

	private static LambdaExpression BindFilterClause(FilterBinder binder, FilterClause filterClause, Type filterType)
	{
		LambdaExpression lambdaExpression = binder.BindExpression(filterClause.Expression, filterClause.RangeVariable, filterType);
		lambdaExpression = Expression.Lambda(binder.ApplyNullPropagationForFilterBody(lambdaExpression.Body), lambdaExpression.Parameters);
		Type type = typeof(Func<, >).MakeGenericType(filterType, typeof(bool));
		if (lambdaExpression.Type != type)
		{
			throw Error.Argument("filterType", SRResources.CannotCastFilter, lambdaExpression.Type.FullName, type.FullName);
		}
		return lambdaExpression;
	}

	private static LambdaExpression BindOrderByClause(FilterBinder binder, OrderByClause orderBy, Type elementType)
	{
		return binder.BindExpression(orderBy.Expression, orderBy.RangeVariable, elementType);
	}

	public virtual Expression Bind(QueryNode node)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected I4, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected I4, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected I4, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		RuntimeHelpers.EnsureSufficientExecutionStack();
		CollectionNode val = (CollectionNode)(object)((node is CollectionNode) ? node : null);
		SingleValueNode val2 = (SingleValueNode)(object)((node is SingleValueNode) ? node : null);
		if (val != null)
		{
			QueryNodeKind kind = node.Kind;
			if ((int)kind <= 10)
			{
				if ((int)kind == 7)
				{
					return BindCollectionPropertyAccessNode((CollectionPropertyAccessNode)(object)((node is CollectionPropertyAccessNode) ? node : null));
				}
				if ((int)kind == 10)
				{
					CollectionNavigationNode val3 = (CollectionNavigationNode)(object)((node is CollectionNavigationNode) ? node : null);
					return BindNavigationPropertyNode((QueryNode)(object)val3.Source, val3.NavigationProperty);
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
						return BindCollectionComplexNode((CollectionComplexNode)(object)((node is CollectionComplexNode) ? node : null));
					}
					break;
				case 0:
					return BindCollectionResourceCastNode((CollectionResourceCastNode)(object)((node is CollectionResourceCastNode) ? node : null));
				case 1:
				case 2:
				case 3:
				case 4:
					break;
				}
			}
			throw Error.NotSupported(SRResources.QueryNodeBindingNotSupported, node.Kind, typeof(FilterBinder).Name);
		}
		if (val2 != null)
		{
			QueryNodeKind kind2 = node.Kind;
			switch (kind2 - 1)
			{
			case 3:
				return BindBinaryOperatorNode((BinaryOperatorNode)(object)((node is BinaryOperatorNode) ? node : null));
			case 0:
				return BindConstantNode((ConstantNode)(object)((node is ConstantNode) ? node : null));
			case 1:
				return BindConvertNode((ConvertNode)(object)((node is ConvertNode) ? node : null));
			case 15:
				return BindRangeVariable((RangeVariable)(object)((ResourceRangeVariableReferenceNode)((node is ResourceRangeVariableReferenceNode) ? node : null)).RangeVariable);
			case 2:
				return BindRangeVariable((RangeVariable)(object)((NonResourceRangeVariableReferenceNode)((node is NonResourceRangeVariableReferenceNode) ? node : null)).RangeVariable);
			case 5:
				return BindPropertyAccessQueryNode((SingleValuePropertyAccessNode)(object)((node is SingleValuePropertyAccessNode) ? node : null));
			case 26:
				return BindSingleComplexNode((SingleComplexNode)(object)((node is SingleComplexNode) ? node : null));
			case 11:
				return BindDynamicPropertyAccessQueryNode((SingleValueOpenPropertyAccessNode)(object)((node is SingleValueOpenPropertyAccessNode) ? node : null));
			case 4:
				return BindUnaryOperatorNode((UnaryOperatorNode)(object)((node is UnaryOperatorNode) ? node : null));
			case 7:
				return BindSingleValueFunctionCallNode((SingleValueFunctionCallNode)(object)((node is SingleValueFunctionCallNode) ? node : null));
			case 10:
			{
				SingleNavigationNode val4 = (SingleNavigationNode)(object)((node is SingleNavigationNode) ? node : null);
				return BindNavigationPropertyNode((QueryNode)(object)val4.Source, val4.NavigationProperty);
			}
			case 8:
				return BindAnyNode((AnyNode)(object)((node is AnyNode) ? node : null));
			case 13:
				return BindAllNode((AllNode)(object)((node is AllNode) ? node : null));
			case 12:
				return BindSingleResourceCastNode((SingleResourceCastNode)(object)((node is SingleResourceCastNode) ? node : null));
			case 16:
				return BindSingleResourceFunctionCallNode((SingleResourceFunctionCallNode)(object)((node is SingleResourceFunctionCallNode) ? node : null));
			default:
				throw Error.NotSupported(SRResources.QueryNodeBindingNotSupported, node.Kind, typeof(FilterBinder).Name);
			}
		}
		throw Error.NotSupported(SRResources.QueryNodeBindingNotSupported, node.Kind, typeof(FilterBinder).Name);
	}

	public virtual Expression BindDynamicPropertyAccessQueryNode(SingleValueOpenPropertyAccessNode openNode)
	{
		if (EdmLibHelpers.IsDynamicTypeWrapper(_filterType))
		{
			return Expression.Property(Bind((QueryNode)(object)openNode.Source), openNode.Name);
		}
		PropertyInfo dynamicPropertyContainer = GetDynamicPropertyContainer(openNode);
		Expression expression = BindPropertyAccessExpression(openNode, dynamicPropertyContainer);
		IndexExpression ifTrue = Expression.Property(expression, _dictionaryStringObjectIndexerName, Expression.Constant(openNode.Name));
		MethodCallExpression methodCallExpression = Expression.Call(expression, expression.Type.GetMethod("ContainsKey"), Expression.Constant(openNode.Name));
		ConstantExpression ifFalse = Expression.Constant(null);
		if (base.QuerySettings.HandleNullPropagation == HandleNullPropagationOption.True)
		{
			BinaryExpression left = Expression.NotEqual(expression, Expression.Constant(null));
			BinaryExpression test = Expression.AndAlso(left, methodCallExpression);
			return Expression.Condition(test, ifTrue, ifFalse);
		}
		return Expression.Condition(methodCallExpression, ifTrue, ifFalse);
	}

	private Expression BindPropertyAccessExpression(SingleValueOpenPropertyAccessNode openNode, PropertyInfo prop)
	{
		Expression expression = Bind((QueryNode)(object)openNode.Source);
		if (base.QuerySettings.HandleNullPropagation == HandleNullPropagationOption.True && ExpressionBinderBase.IsNullable(expression.Type) && expression != _lambdaParameters["$it"])
		{
			return Expression.Property(RemoveInnerNullPropagation(expression), prop.Name);
		}
		return Expression.Property(expression, prop.Name);
	}

	private PropertyInfo GetDynamicPropertyContainer(SingleValueOpenPropertyAccessNode openNode)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		IEdmTypeReference typeReference = openNode.Source.TypeReference;
		IEdmStructuredType edmType;
		if (EdmTypeSemantics.IsEntity(typeReference))
		{
			edmType = (IEdmStructuredType)(object)ExtensionMethods.EntityDefinition(EdmTypeSemantics.AsEntity(typeReference));
		}
		else
		{
			if (!EdmTypeSemantics.IsComplex(typeReference))
			{
				throw Error.NotSupported(SRResources.QueryNodeBindingNotSupported, ((QueryNode)openNode).Kind, typeof(FilterBinder).Name);
			}
			edmType = (IEdmStructuredType)(object)ExtensionMethods.ComplexDefinition(EdmTypeSemantics.AsComplex(typeReference));
		}
		return EdmLibHelpers.GetDynamicPropertyDictionary(edmType, base.Model);
	}

	public virtual Expression BindSingleResourceFunctionCallNode(SingleResourceFunctionCallNode node)
	{
		string name;
		if ((name = node.Name) != null && name == "cast")
		{
			return BindSingleResourceCastFunctionCall(node);
		}
		throw Error.NotSupported(SRResources.ODataFunctionNotSupported, node.Name);
	}

	private Expression BindSingleResourceCastFunctionCall(SingleResourceFunctionCallNode node)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Expression[] array = BindArguments(node.Parameters);
		string text = (string)((ConstantNode)node.Parameters.Last()).Value;
		IEdmType val = (IEdmType)(object)ExtensionMethods.FindType(base.Model, text);
		Type type = null;
		if (val != null)
		{
			type = EdmLibHelpers.GetClrType(val.ToEdmTypeReference(isNullable: false), base.Model);
		}
		if (array[0].Type == type)
		{
			return array[0];
		}
		return ExpressionBinderBase.NullConstant;
	}

	public virtual Expression BindSingleResourceCastNode(SingleResourceCastNode node)
	{
		IEdmStructuredTypeReference structuredTypeReference = ((SingleResourceNode)node).StructuredTypeReference;
		Type clrType = EdmLibHelpers.GetClrType((IEdmTypeReference)(object)structuredTypeReference, base.Model);
		Expression expression = BindCastSourceNode((QueryNode)(object)node.Source);
		return Expression.TypeAs(expression, clrType);
	}

	public virtual Expression BindCollectionResourceCastNode(CollectionResourceCastNode node)
	{
		IEdmStructuredTypeReference itemStructuredType = ((CollectionResourceNode)node).ItemStructuredType;
		Type clrType = EdmLibHelpers.GetClrType((IEdmTypeReference)(object)itemStructuredType, base.Model);
		Expression source = BindCastSourceNode((QueryNode)(object)node.Source);
		return OfType(source, clrType);
	}

	private Expression BindCastSourceNode(QueryNode sourceNode)
	{
		if (sourceNode == null)
		{
			return _lambdaParameters["$it"];
		}
		return Bind(sourceNode);
	}

	private static Expression OfType(Expression source, Type elementType)
	{
		if (ExpressionBinderBase.IsIQueryable(source.Type))
		{
			return Expression.Call(null, ExpressionHelperMethods.QueryableOfType.MakeGenericMethod(elementType), source);
		}
		return Expression.Call(null, ExpressionHelperMethods.EnumerableOfType.MakeGenericMethod(elementType), source);
	}

	public virtual Expression BindNavigationPropertyNode(QueryNode sourceNode, IEdmNavigationProperty navigationProperty)
	{
		Expression source = ((sourceNode != null) ? Bind(sourceNode) : _lambdaParameters["$it"]);
		return CreatePropertyAccessExpression(source, (IEdmProperty)(object)navigationProperty);
	}

	public virtual Expression BindBinaryOperatorNode(BinaryOperatorNode binaryOperatorNode)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Expression expression = Bind((QueryNode)(object)binaryOperatorNode.Left);
		Expression expression2 = Bind((QueryNode)(object)binaryOperatorNode.Right);
		if (base.QuerySettings.HandleNullPropagation == HandleNullPropagationOption.True && (ExpressionBinderBase.IsNullable(expression.Type) || ExpressionBinderBase.IsNullable(expression2.Type)))
		{
			expression = ExpressionBinderBase.ToNullable(expression);
			expression2 = ExpressionBinderBase.ToNullable(expression2);
			bool liftToNull = true;
			if (expression == ExpressionBinderBase.NullConstant || expression2 == ExpressionBinderBase.NullConstant)
			{
				liftToNull = false;
			}
			return CreateBinaryExpression(binaryOperatorNode.OperatorKind, expression, expression2, liftToNull);
		}
		return CreateBinaryExpression(binaryOperatorNode.OperatorKind, expression, expression2, liftToNull: false);
	}

	public virtual Expression BindConstantNode(ConstantNode constantNode)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		if (constantNode.Value == null)
		{
			return ExpressionBinderBase.NullConstant;
		}
		Type type = EdmLibHelpers.GetClrType(((SingleValueNode)constantNode).TypeReference, base.Model, base.AssembliesResolver);
		object obj = constantNode.Value;
		if (((SingleValueNode)constantNode).TypeReference != null && EdmTypeSemantics.IsEnum(((SingleValueNode)constantNode).TypeReference))
		{
			ODataEnumValue val = (ODataEnumValue)obj;
			string value = val.Value;
			type = Nullable.GetUnderlyingType(type) ?? type;
			obj = Enum.Parse(type, value);
		}
		if (((SingleValueNode)constantNode).TypeReference != null && ((SingleValueNode)constantNode).TypeReference.IsNullable && (EdmTypeSemantics.IsDate(((SingleValueNode)constantNode).TypeReference) || EdmTypeSemantics.IsTimeOfDay(((SingleValueNode)constantNode).TypeReference)))
		{
			type = Nullable.GetUnderlyingType(type) ?? type;
		}
		if (base.QuerySettings.EnableConstantParameterization)
		{
			return LinqParameterContainer.Parameterize(type, obj);
		}
		return Expression.Constant(obj, type);
	}

	public virtual Expression BindConvertNode(ConvertNode convertNode)
	{
		Expression source = Bind((QueryNode)(object)convertNode.Source);
		return CreateConvertExpression(convertNode, source);
	}

	private LambdaExpression BindExpression(SingleValueNode expression, RangeVariable rangeVariable, Type elementType)
	{
		ParameterExpression parameterExpression = Expression.Parameter(elementType, rangeVariable.Name);
		_lambdaParameters = new Dictionary<string, ParameterExpression>();
		_lambdaParameters.Add(rangeVariable.Name, parameterExpression);
		Expression body = Bind((QueryNode)(object)expression);
		return Expression.Lambda(body, parameterExpression);
	}

	private Expression ApplyNullPropagationForFilterBody(Expression body)
	{
		if (ExpressionBinderBase.IsNullable(body.Type))
		{
			body = ((base.QuerySettings.HandleNullPropagation != HandleNullPropagationOption.True) ? ((Expression)Expression.Convert(body, typeof(bool))) : ((Expression)Expression.Equal(body, Expression.Constant(true, typeof(bool?)), liftToNull: false, null)));
		}
		return body;
	}

	public virtual Expression BindRangeVariable(RangeVariable rangeVariable)
	{
		ParameterExpression source = _lambdaParameters[rangeVariable.Name];
		return ConvertNonStandardPrimitives(source);
	}

	public virtual Expression BindCollectionPropertyAccessNode(CollectionPropertyAccessNode propertyAccessNode)
	{
		Expression source = Bind((QueryNode)(object)propertyAccessNode.Source);
		return CreatePropertyAccessExpression(source, propertyAccessNode.Property);
	}

	public virtual Expression BindCollectionComplexNode(CollectionComplexNode collectionComplexNode)
	{
		Expression source = Bind((QueryNode)(object)collectionComplexNode.Source);
		return CreatePropertyAccessExpression(source, collectionComplexNode.Property);
	}

	public virtual Expression BindPropertyAccessQueryNode(SingleValuePropertyAccessNode propertyAccessNode)
	{
		Expression source = Bind((QueryNode)(object)propertyAccessNode.Source);
		return CreatePropertyAccessExpression(source, propertyAccessNode.Property);
	}

	public virtual Expression BindSingleComplexNode(SingleComplexNode singleComplexNode)
	{
		Expression source = Bind((QueryNode)(object)singleComplexNode.Source);
		return CreatePropertyAccessExpression(source, singleComplexNode.Property);
	}

	private Expression CreatePropertyAccessExpression(Expression source, IEdmProperty property)
	{
		string clrPropertyName = EdmLibHelpers.GetClrPropertyName(property, base.Model);
		if (base.QuerySettings.HandleNullPropagation == HandleNullPropagationOption.True && ExpressionBinderBase.IsNullable(source.Type) && source != _lambdaParameters["$it"])
		{
			Expression source2 = Expression.Property(RemoveInnerNullPropagation(source), clrPropertyName);
			Expression expression = ExpressionBinderBase.ToNullable(ConvertNonStandardPrimitives(source2));
			return Expression.Condition(Expression.Equal(source, ExpressionBinderBase.NullConstant), Expression.Constant(null, expression.Type), expression);
		}
		return ConvertNonStandardPrimitives(Expression.Property(source, clrPropertyName));
	}

	public virtual Expression BindUnaryOperatorNode(UnaryOperatorNode unaryOperatorNode)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Expression expression = Bind((QueryNode)(object)unaryOperatorNode.Operand);
		UnaryOperatorKind operatorKind = unaryOperatorNode.OperatorKind;
		return (int)operatorKind switch
		{
			0 => Expression.Negate(expression), 
			1 => Expression.Not(expression), 
			_ => throw Error.NotSupported(SRResources.QueryNodeBindingNotSupported, ((QueryNode)unaryOperatorNode).Kind, typeof(FilterBinder).Name), 
		};
	}

	public virtual Expression BindSingleValueFunctionCallNode(SingleValueFunctionCallNode node)
	{
		switch (node.Name)
		{
		case "startswith":
			return BindStartsWith(node);
		case "endswith":
			return BindEndsWith(node);
		case "contains":
			return BindContains(node);
		case "substring":
			return BindSubstring(node);
		case "length":
			return BindLength(node);
		case "indexof":
			return BindIndexOf(node);
		case "tolower":
			return BindToLower(node);
		case "toupper":
			return BindToUpper(node);
		case "trim":
			return BindTrim(node);
		case "concat":
			return BindConcat(node);
		case "year":
		case "month":
		case "day":
			return BindDateRelatedProperty(node);
		case "hour":
		case "minute":
		case "second":
			return BindTimeRelatedProperty(node);
		case "fractionalseconds":
			return BindFractionalSeconds(node);
		case "round":
			return BindRound(node);
		case "floor":
			return BindFloor(node);
		case "ceiling":
			return BindCeiling(node);
		case "cast":
			return BindCastSingleValue(node);
		case "isof":
			return BindIsOf(node);
		case "date":
			return BindDate(node);
		case "time":
			return BindTime(node);
		default:
		{
			Expression expression = BindCustomMethodExpressionOrNull(node);
			if (expression != null)
			{
				return expression;
			}
			throw new NotImplementedException(Error.Format(SRResources.ODataFunctionNotSupported, node.Name));
		}
		}
	}

	private Expression BindCastSingleValue(SingleValueFunctionCallNode node)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Expression[] array = BindArguments(node.Parameters);
		Expression expression = ((array.Length == 1) ? _lambdaParameters["$it"] : array[0]);
		string text = (string)((ConstantNode)node.Parameters.Last()).Value;
		IEdmType val = (IEdmType)(object)ExtensionMethods.FindType(base.Model, text);
		Type type = null;
		if (val != null)
		{
			IEdmTypeReference val2 = val.ToEdmTypeReference(isNullable: false);
			type = EdmLibHelpers.GetClrType(val2, base.Model);
			if (expression != ExpressionBinderBase.NullConstant)
			{
				if (expression.Type == type)
				{
					return expression;
				}
				if ((!EdmTypeSemantics.IsPrimitive(val2) && !EdmTypeSemantics.IsEnum(val2)) || (EdmLibHelpers.GetEdmPrimitiveTypeOrNull(expression.Type) == null && !TypeHelper.IsEnum(expression.Type)))
				{
					return ExpressionBinderBase.NullConstant;
				}
			}
		}
		if (type == null || expression == ExpressionBinderBase.NullConstant)
		{
			return ExpressionBinderBase.NullConstant;
		}
		if (type == typeof(string))
		{
			return BindCastToStringType(expression);
		}
		if (TypeHelper.IsEnum(type))
		{
			return BindCastToEnumType(expression.Type, type, node.Parameters.First(), array.Length);
		}
		if (expression.Type.IsNullable() && !type.IsNullable())
		{
			type = typeof(Nullable<>).MakeGenericType(type);
		}
		try
		{
			return Expression.Convert(expression, type);
		}
		catch (InvalidOperationException)
		{
			return ExpressionBinderBase.NullConstant;
		}
	}

	private static Expression BindCastToStringType(Expression source)
	{
		if (source.Type.IsGenericType && source.Type.GetGenericTypeDefinition() == typeof(Nullable<>))
		{
			return Expression.Condition(ifTrue: Expression.Call((!TypeHelper.IsEnum(source.Type)) ? ((Expression)Expression.Property(source, "Value")) : ((Expression)Expression.Convert(Expression.Property(source, "Value"), Enum.GetUnderlyingType(TypeHelper.GetUnderlyingTypeOrSelf(source.Type)))), "ToString", (Type[])null, (Expression[])null), test: Expression.Property(source, "HasValue"), ifFalse: Expression.Constant(null, typeof(string)));
		}
		Expression instance = (TypeHelper.IsEnum(source.Type) ? Expression.Convert(source, Enum.GetUnderlyingType(source.Type)) : source);
		return Expression.Call(instance, "ToString", (Type[])null, (Expression[])null);
	}

	private Expression BindCastToEnumType(Type sourceType, Type targetClrType, QueryNode firstParameter, int parameterLength)
	{
		Type underlyingTypeOrSelf = TypeHelper.GetUnderlyingTypeOrSelf(targetClrType);
		ConstantNode val = (ConstantNode)(object)((firstParameter is ConstantNode) ? firstParameter : null);
		if (parameterLength == 1 || val == null || sourceType != typeof(string))
		{
			return ExpressionBinderBase.NullConstant;
		}
		object[] array = new object[2]
		{
			val.Value,
			Enum.ToObject(underlyingTypeOrSelf, 0)
		};
		if ((bool)ExpressionBinderBase.EnumTryParseMethod.MakeGenericMethod(underlyingTypeOrSelf).Invoke(null, array))
		{
			if (base.QuerySettings.EnableConstantParameterization)
			{
				return LinqParameterContainer.Parameterize(targetClrType, array[1]);
			}
			return Expression.Constant(array[1], targetClrType);
		}
		return ExpressionBinderBase.NullConstant;
	}

	private Expression BindIsOf(SingleValueFunctionCallNode node)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Expression[] array = BindArguments(node.Parameters);
		Expression expression = ((array.Length == 1) ? _lambdaParameters["$it"] : array[0]);
		if (expression == ExpressionBinderBase.NullConstant)
		{
			return ExpressionBinderBase.FalseConstant;
		}
		string text = (string)((ConstantNode)node.Parameters.Last()).Value;
		IEdmType val = (IEdmType)(object)ExtensionMethods.FindType(base.Model, text);
		Type type = null;
		if (val != null)
		{
			IEdmTypeReference edmTypeReference = val.ToEdmTypeReference(isNullable: false);
			type = EdmLibHelpers.GetClrType(edmTypeReference, base.Model);
		}
		if (type == null)
		{
			return ExpressionBinderBase.FalseConstant;
		}
		bool flag = EdmLibHelpers.GetEdmPrimitiveTypeOrNull(expression.Type) != null || TypeHelper.IsEnum(expression.Type);
		bool flag2 = EdmLibHelpers.GetEdmPrimitiveTypeOrNull(type) != null || TypeHelper.IsEnum(type);
		if (flag && flag2 && expression.Type.IsNullable())
		{
			type = type.ToNullable();
		}
		return Expression.Condition(Expression.TypeIs(expression, type), ExpressionBinderBase.TrueConstant, ExpressionBinderBase.FalseConstant);
	}

	private Expression BindCeiling(SingleValueFunctionCallNode node)
	{
		Expression[] array = BindArguments(node.Parameters);
		MethodInfo member = (ExpressionBinderBase.IsType<double>(array[0].Type) ? ClrCanonicalFunctions.CeilingOfDouble : ClrCanonicalFunctions.CeilingOfDecimal);
		return MakeFunctionCall(member, array);
	}

	private Expression BindFloor(SingleValueFunctionCallNode node)
	{
		Expression[] array = BindArguments(node.Parameters);
		MethodInfo member = (ExpressionBinderBase.IsType<double>(array[0].Type) ? ClrCanonicalFunctions.FloorOfDouble : ClrCanonicalFunctions.FloorOfDecimal);
		return MakeFunctionCall(member, array);
	}

	private Expression BindRound(SingleValueFunctionCallNode node)
	{
		Expression[] array = BindArguments(node.Parameters);
		MethodInfo member = (ExpressionBinderBase.IsType<double>(array[0].Type) ? ClrCanonicalFunctions.RoundOfDouble : ClrCanonicalFunctions.RoundOfDecimal);
		return MakeFunctionCall(member, array);
	}

	private Expression BindDate(SingleValueFunctionCallNode node)
	{
		Expression[] array = BindArguments(node.Parameters);
		return array[0];
	}

	private Expression BindTime(SingleValueFunctionCallNode node)
	{
		Expression[] array = BindArguments(node.Parameters);
		return array[0];
	}

	private Expression BindFractionalSeconds(SingleValueFunctionCallNode node)
	{
		Expression[] array = BindArguments(node.Parameters);
		Expression expression = array[0];
		PropertyInfo propertyInfo = (ExpressionBinderBase.IsTimeOfDay(expression.Type) ? ClrCanonicalFunctions.TimeOfDayProperties["millisecond"] : (ExpressionBinderBase.IsDateTime(expression.Type) ? ClrCanonicalFunctions.DateTimeProperties["millisecond"] : ((!ExpressionBinderBase.IsTimeSpan(expression.Type)) ? ClrCanonicalFunctions.DateTimeOffsetProperties["millisecond"] : ClrCanonicalFunctions.TimeSpanProperties["millisecond"])));
		Expression expression2 = MakePropertyAccess(propertyInfo, expression);
		Expression left = Expression.Convert(expression2, typeof(decimal));
		Expression functionCall = Expression.Divide(left, Expression.Constant(1000m, typeof(decimal)));
		return CreateFunctionCallWithNullPropagation(functionCall, array);
	}

	private Expression BindDateRelatedProperty(SingleValueFunctionCallNode node)
	{
		Expression[] array = BindArguments(node.Parameters);
		Expression expression = array[0];
		PropertyInfo member = (ExpressionBinderBase.IsDate(expression.Type) ? ClrCanonicalFunctions.DateProperties[node.Name] : ((!ExpressionBinderBase.IsDateTime(expression.Type)) ? ClrCanonicalFunctions.DateTimeOffsetProperties[node.Name] : ClrCanonicalFunctions.DateTimeProperties[node.Name]));
		return MakeFunctionCall(member, expression);
	}

	private Expression BindTimeRelatedProperty(SingleValueFunctionCallNode node)
	{
		Expression[] array = BindArguments(node.Parameters);
		Expression expression = array[0];
		PropertyInfo member = (ExpressionBinderBase.IsTimeOfDay(expression.Type) ? ClrCanonicalFunctions.TimeOfDayProperties[node.Name] : (ExpressionBinderBase.IsDateTime(expression.Type) ? ClrCanonicalFunctions.DateTimeProperties[node.Name] : ((!ExpressionBinderBase.IsTimeSpan(expression.Type)) ? ClrCanonicalFunctions.DateTimeOffsetProperties[node.Name] : ClrCanonicalFunctions.TimeSpanProperties[node.Name])));
		return MakeFunctionCall(member, expression);
	}

	private Expression BindConcat(SingleValueFunctionCallNode node)
	{
		Expression[] arguments = BindArguments(node.Parameters);
		ValidateAllStringArguments(node.Name, arguments);
		return MakeFunctionCall(ClrCanonicalFunctions.Concat, arguments);
	}

	private Expression BindTrim(SingleValueFunctionCallNode node)
	{
		Expression[] arguments = BindArguments(node.Parameters);
		ValidateAllStringArguments(node.Name, arguments);
		return MakeFunctionCall(ClrCanonicalFunctions.Trim, arguments);
	}

	private Expression BindToUpper(SingleValueFunctionCallNode node)
	{
		Expression[] arguments = BindArguments(node.Parameters);
		ValidateAllStringArguments(node.Name, arguments);
		return MakeFunctionCall(ClrCanonicalFunctions.ToUpper, arguments);
	}

	private Expression BindToLower(SingleValueFunctionCallNode node)
	{
		Expression[] arguments = BindArguments(node.Parameters);
		ValidateAllStringArguments(node.Name, arguments);
		return MakeFunctionCall(ClrCanonicalFunctions.ToLower, arguments);
	}

	private Expression BindIndexOf(SingleValueFunctionCallNode node)
	{
		Expression[] arguments = BindArguments(node.Parameters);
		ValidateAllStringArguments(node.Name, arguments);
		return MakeFunctionCall(ClrCanonicalFunctions.IndexOf, arguments);
	}

	private Expression BindSubstring(SingleValueFunctionCallNode node)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Expression[] array = BindArguments(node.Parameters);
		if (array[0].Type != typeof(string))
		{
			throw new ODataException(Error.Format(SRResources.FunctionNotSupportedOnEnum, node.Name));
		}
		if (array.Length == 2)
		{
			if (base.QuerySettings.HandleNullPropagation == HandleNullPropagationOption.True)
			{
				return MakeFunctionCall(ClrCanonicalFunctions.SubstringStartNoThrow, array);
			}
			return MakeFunctionCall(ClrCanonicalFunctions.SubstringStart, array);
		}
		if (base.QuerySettings.HandleNullPropagation == HandleNullPropagationOption.True)
		{
			return MakeFunctionCall(ClrCanonicalFunctions.SubstringStartAndLengthNoThrow, array);
		}
		return MakeFunctionCall(ClrCanonicalFunctions.SubstringStartAndLength, array);
	}

	private Expression BindLength(SingleValueFunctionCallNode node)
	{
		Expression[] arguments = BindArguments(node.Parameters);
		ValidateAllStringArguments(node.Name, arguments);
		return MakeFunctionCall(ClrCanonicalFunctions.Length, arguments);
	}

	private Expression BindContains(SingleValueFunctionCallNode node)
	{
		Expression[] array = BindArguments(node.Parameters);
		ValidateAllStringArguments(node.Name, array);
		return MakeFunctionCall(ClrCanonicalFunctions.Contains, array[0], array[1]);
	}

	private Expression BindStartsWith(SingleValueFunctionCallNode node)
	{
		Expression[] arguments = BindArguments(node.Parameters);
		ValidateAllStringArguments(node.Name, arguments);
		return MakeFunctionCall(ClrCanonicalFunctions.StartsWith, arguments);
	}

	private Expression BindEndsWith(SingleValueFunctionCallNode node)
	{
		Expression[] arguments = BindArguments(node.Parameters);
		ValidateAllStringArguments(node.Name, arguments);
		return MakeFunctionCall(ClrCanonicalFunctions.EndsWith, arguments);
	}

	private Expression[] BindArguments(IEnumerable<QueryNode> nodes)
	{
		return (from n in nodes.OfType<SingleValueNode>()
			select Bind((QueryNode)(object)n)).ToArray();
	}

	private static void ValidateAllStringArguments(string functionName, Expression[] arguments)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (arguments.Any((Expression arg) => arg.Type != typeof(string)))
		{
			throw new ODataException(Error.Format(SRResources.FunctionNotSupportedOnEnum, functionName));
		}
	}

	public virtual Expression BindAllNode(AllNode allNode)
	{
		ParameterExpression parameterExpression = HandleLambdaParameters(((LambdaNode)allNode).RangeVariables);
		Expression expression = Bind((QueryNode)(object)((LambdaNode)allNode).Source);
		Expression expression2 = expression;
		expression2 = Bind((QueryNode)(object)((LambdaNode)allNode).Body);
		expression2 = ApplyNullPropagationForFilterBody(expression2);
		expression2 = Expression.Lambda(expression2, parameterExpression);
		Expression expression3 = All(expression, expression2);
		ExitLamdbaScope();
		if (base.QuerySettings.HandleNullPropagation == HandleNullPropagationOption.True && ExpressionBinderBase.IsNullable(expression.Type))
		{
			expression3 = ExpressionBinderBase.ToNullable(expression3);
			return Expression.Condition(Expression.Equal(expression, ExpressionBinderBase.NullConstant), Expression.Constant(null, expression3.Type), expression3);
		}
		return expression3;
	}

	public virtual Expression BindAnyNode(AnyNode anyNode)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		ParameterExpression parameterExpression = HandleLambdaParameters(((LambdaNode)anyNode).RangeVariables);
		Expression expression = Bind((QueryNode)(object)((LambdaNode)anyNode).Source);
		Expression filter = null;
		if (((LambdaNode)anyNode).Body != null && (int)((QueryNode)((LambdaNode)anyNode).Body).Kind != 1)
		{
			filter = Bind((QueryNode)(object)((LambdaNode)anyNode).Body);
			filter = ApplyNullPropagationForFilterBody(filter);
			filter = Expression.Lambda(filter, parameterExpression);
		}
		Expression expression2 = Any(expression, filter);
		ExitLamdbaScope();
		if (base.QuerySettings.HandleNullPropagation == HandleNullPropagationOption.True && ExpressionBinderBase.IsNullable(expression.Type))
		{
			expression2 = ExpressionBinderBase.ToNullable(expression2);
			return Expression.Condition(Expression.Equal(expression, ExpressionBinderBase.NullConstant), Expression.Constant(null, expression2.Type), expression2);
		}
		return expression2;
	}

	private Expression BindCustomMethodExpressionOrNull(SingleValueFunctionCallNode node)
	{
		Expression[] array = BindArguments(node.Parameters);
		IEnumerable<Type> methodArgumentsType = array.Select((Expression argument) => argument.Type);
		if (UriFunctionsBinder.TryGetMethodInfo(node.Name, methodArgumentsType, out var methodInfo))
		{
			return MakeFunctionCall(methodInfo, array);
		}
		return null;
	}

	private ParameterExpression HandleLambdaParameters(IEnumerable<RangeVariable> rangeVariables)
	{
		ParameterExpression result = null;
		EnterLambdaScope();
		Dictionary<string, ParameterExpression> dictionary = new Dictionary<string, ParameterExpression>();
		foreach (RangeVariable rangeVariable in rangeVariables)
		{
			if (!_lambdaParameters.TryGetValue(rangeVariable.Name, out var value))
			{
				IEdmTypeReference val = rangeVariable.TypeReference;
				IEdmCollectionTypeReference val2 = (IEdmCollectionTypeReference)(object)((val is IEdmCollectionTypeReference) ? val : null);
				if (val2 != null)
				{
					IEdmType definition = ((IEdmTypeReference)val2).Definition;
					IEdmCollectionType val3 = (IEdmCollectionType)(object)((definition is IEdmCollectionType) ? definition : null);
					if (val3 != null)
					{
						val = val3.ElementType;
					}
				}
				value = Expression.Parameter(EdmLibHelpers.GetClrType(val, base.Model, base.AssembliesResolver), rangeVariable.Name);
				result = value;
			}
			dictionary.Add(rangeVariable.Name, value);
		}
		_lambdaParameters = dictionary;
		return result;
	}

	private void EnterLambdaScope()
	{
		_parametersStack.Push(_lambdaParameters);
	}

	private void ExitLamdbaScope()
	{
		if (_parametersStack.Count != 0)
		{
			_lambdaParameters = _parametersStack.Pop();
		}
		else
		{
			_lambdaParameters = null;
		}
	}

	private static Expression Any(Expression source, Expression filter)
	{
		source.Type.IsCollection(out var elementType);
		if (filter == null)
		{
			if (ExpressionBinderBase.IsIQueryable(source.Type))
			{
				return Expression.Call(null, ExpressionHelperMethods.QueryableEmptyAnyGeneric.MakeGenericMethod(elementType), source);
			}
			return Expression.Call(null, ExpressionHelperMethods.EnumerableEmptyAnyGeneric.MakeGenericMethod(elementType), source);
		}
		if (ExpressionBinderBase.IsIQueryable(source.Type))
		{
			return Expression.Call(null, ExpressionHelperMethods.QueryableNonEmptyAnyGeneric.MakeGenericMethod(elementType), source, filter);
		}
		return Expression.Call(null, ExpressionHelperMethods.EnumerableNonEmptyAnyGeneric.MakeGenericMethod(elementType), source, filter);
	}

	private static Expression All(Expression source, Expression filter)
	{
		source.Type.IsCollection(out var elementType);
		if (ExpressionBinderBase.IsIQueryable(source.Type))
		{
			return Expression.Call(null, ExpressionHelperMethods.QueryableAllGeneric.MakeGenericMethod(elementType), source, filter);
		}
		return Expression.Call(null, ExpressionHelperMethods.EnumerableAllGeneric.MakeGenericMethod(elementType), source, filter);
	}
}
