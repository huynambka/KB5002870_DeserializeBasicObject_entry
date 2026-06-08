using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Web.Http;
using System.Web.Http.Dispatcher;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;
using Microsoft.OData.UriParser.Aggregation;

namespace System.Web.OData.Query.Expressions;

internal class AggregationBinder : ExpressionBinderBase
{
	private Type _elementType;

	private TransformationNode _transformation;

	private ParameterExpression _lambdaParameter;

	private IEnumerable<AggregateExpression> _aggregateExpressions;

	private IEnumerable<GroupByPropertyNode> _groupingProperties;

	private Type _groupByClrType;

	public Type ResultClrType { get; private set; }

	public IEdmTypeReference ResultType { get; private set; }

	internal AggregationBinder(ODataQuerySettings settings, IAssembliesResolver assembliesResolver, Type elementType, IEdmModel model, TransformationNode transformation)
		: base(model, assembliesResolver, settings)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected I4, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		_elementType = elementType;
		_transformation = transformation;
		_lambdaParameter = Expression.Parameter(_elementType, "$it");
		TransformationNodeKind kind = transformation.Kind;
		switch ((int)kind)
		{
		case 0:
		{
			TransformationNode transformation3 = _transformation;
			AggregateTransformationNode val2 = (AggregateTransformationNode)(object)((transformation3 is AggregateTransformationNode) ? transformation3 : null);
			_aggregateExpressions = val2.Expressions;
			ResultClrType = AggregationDynamicTypeProvider.GetResultType<DynamicTypeWrapper>(base.Model, null, _aggregateExpressions);
			break;
		}
		case 1:
		{
			TransformationNode transformation2 = _transformation;
			GroupByTransformationNode val = (GroupByTransformationNode)(object)((transformation2 is GroupByTransformationNode) ? transformation2 : null);
			_groupingProperties = val.GroupingProperties;
			if (val.ChildTransformations != null)
			{
				if ((int)val.ChildTransformations.Kind != 0)
				{
					throw new NotImplementedException();
				}
				_aggregateExpressions = ((AggregateTransformationNode)val.ChildTransformations).Expressions;
			}
			_groupByClrType = AggregationDynamicTypeProvider.GetResultType<DynamicTypeWrapper>(base.Model, _groupingProperties);
			ResultClrType = AggregationDynamicTypeProvider.GetResultType<DynamicTypeWrapper>(base.Model, _groupingProperties, _aggregateExpressions);
			break;
		}
		default:
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, SRResources.NotSupportedTransformationKind, new object[1] { transformation.Kind }));
		}
		_groupByClrType = _groupByClrType ?? typeof(DynamicTypeWrapper);
	}

	public IQueryable Bind(IQueryable query)
	{
		IQueryable grouping = BindGroupBy(query);
		return BindSelect(grouping);
	}

	private IQueryable BindSelect(IQueryable grouping)
	{
		Type type = typeof(IGrouping<, >).MakeGenericType(_groupByClrType, _elementType);
		ParameterExpression parameterExpression = Expression.Parameter(type, "$it");
		List<MemberAssignment> list = null;
		MemberExpression propertyAccessor = Expression.Property(parameterExpression, "Key");
		list = CreateSelectMemberAssigments(ResultClrType, propertyAccessor, _groupingProperties);
		if (_aggregateExpressions != null)
		{
			foreach (AggregateExpression aggregateExpression in _aggregateExpressions)
			{
				list.Add(Expression.Bind(ResultClrType.GetMember(aggregateExpression.Alias).Single(), CreateAggregationExpression(parameterExpression, aggregateExpression)));
			}
		}
		LambdaExpression expression = Expression.Lambda(Expression.MemberInit(Expression.New(ResultClrType), list), parameterExpression);
		return ExpressionHelpers.Select(grouping, expression, type);
	}

	private List<MemberAssignment> CreateSelectMemberAssigments(Type type, MemberExpression propertyAccessor, IEnumerable<GroupByPropertyNode> properties)
	{
		List<MemberAssignment> list = new List<MemberAssignment>();
		if (_groupingProperties != null)
		{
			foreach (GroupByPropertyNode property in properties)
			{
				MemberExpression memberExpression = Expression.Property(propertyAccessor, property.Name);
				MemberInfo memberInfo = type.GetMember(property.Name).Single();
				if (property.Expression != null)
				{
					list.Add(Expression.Bind(memberInfo, memberExpression));
					continue;
				}
				Type propertyType = (memberInfo as PropertyInfo).PropertyType;
				MemberInitExpression expression = Expression.MemberInit(Expression.New(propertyType), CreateSelectMemberAssigments(propertyType, memberExpression, property.ChildTransformations));
				list.Add(Expression.Bind(memberInfo, expression));
			}
		}
		return list;
	}

	private Expression CreateAggregationExpression(ParameterExpression accum, AggregateExpression expression)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected I4, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		LambdaExpression lambdaExpression = Expression.Lambda(BindAccessor(expression.Expression), _lambdaParameter);
		MethodInfo method = ExpressionHelperMethods.QueryableAsQueryable.MakeGenericMethod(_elementType);
		Expression arg = Expression.Call(null, method, accum);
		AggregationMethod method2 = expression.Method;
		switch ((int)method2)
		{
		case 1:
		{
			MethodInfo method8 = ExpressionHelperMethods.QueryableMin.MakeGenericMethod(_elementType, lambdaExpression.Body.Type);
			return Expression.Call(null, method8, arg, lambdaExpression);
		}
		case 2:
		{
			MethodInfo method7 = ExpressionHelperMethods.QueryableMax.MakeGenericMethod(_elementType, lambdaExpression.Body.Type);
			return Expression.Call(null, method7, arg, lambdaExpression);
		}
		case 0:
		{
			if (!ExpressionHelperMethods.QueryableSumGenerics.TryGetValue(lambdaExpression.Body.Type, out var value2))
			{
				throw new ODataException(Error.Format(SRResources.AggregationNotSupportedForType, expression.Method, expression.Expression, lambdaExpression.Body.Type));
			}
			MethodInfo method9 = value2.MakeGenericMethod(_elementType);
			return Expression.Call(null, method9, arg, lambdaExpression);
		}
		case 3:
		{
			if (!ExpressionHelperMethods.QueryableAverageGenerics.TryGetValue(lambdaExpression.Body.Type, out var value))
			{
				throw new ODataException(Error.Format(SRResources.AggregationNotSupportedForType, expression.Method, expression.Expression, lambdaExpression.Body.Type));
			}
			MethodInfo method6 = value.MakeGenericMethod(_elementType);
			return Expression.Call(null, method6, arg, lambdaExpression);
		}
		case 4:
		{
			MethodInfo method3 = ExpressionHelperMethods.QueryableSelectGeneric.MakeGenericMethod(_elementType, lambdaExpression.Body.Type);
			Expression expression2 = Expression.Call(null, method3, arg, lambdaExpression);
			MethodInfo method4 = ExpressionHelperMethods.QueryableDistinct.MakeGenericMethod(lambdaExpression.Body.Type);
			Expression expression3 = Expression.Call(null, method4, expression2);
			MethodInfo method5 = ExpressionHelperMethods.QueryableCountGeneric.MakeGenericMethod(lambdaExpression.Body.Type);
			return Expression.Call(null, method5, expression3);
		}
		default:
			throw new ODataException(Error.Format(SRResources.AggregationMethodNotSupported, expression.Method));
		}
	}

	private Expression BindAccessor(SingleValueNode node)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected I4, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected I4, but got Unknown
		QueryNodeKind kind = ((QueryNode)node).Kind;
		if ((int)kind <= 12)
		{
			switch (kind - 2)
			{
			default:
				switch (kind - 11)
				{
				case 1:
				{
					SingleValueOpenPropertyAccessNode val5 = (SingleValueOpenPropertyAccessNode)(object)((node is SingleValueOpenPropertyAccessNode) ? node : null);
					return Expression.Property(BindAccessor(val5.Source), val5.Name);
				}
				case 0:
				{
					SingleNavigationNode val4 = (SingleNavigationNode)(object)((node is SingleNavigationNode) ? node : null);
					return CreatePropertyAccessExpression(BindAccessor((SingleValueNode)(object)val4.Source), (IEdmProperty)(object)val4.NavigationProperty);
				}
				}
				break;
			case 4:
			{
				SingleValuePropertyAccessNode val3 = (SingleValuePropertyAccessNode)(object)((node is SingleValuePropertyAccessNode) ? node : null);
				return CreatePropertyAccessExpression(BindAccessor(val3.Source), val3.Property);
			}
			case 2:
			{
				BinaryOperatorNode val2 = (BinaryOperatorNode)(object)((node is BinaryOperatorNode) ? node : null);
				Expression left = BindAccessor(val2.Left);
				Expression right = BindAccessor(val2.Right);
				return CreateBinaryExpression(val2.OperatorKind, left, right, liftToNull: true);
			}
			case 0:
			{
				ConvertNode val = (ConvertNode)(object)((node is ConvertNode) ? node : null);
				return CreateConvertExpression(val, BindAccessor(val.Source));
			}
			case 1:
			case 3:
				break;
			}
		}
		else
		{
			if ((int)kind == 16)
			{
				return _lambdaParameter;
			}
			if ((int)kind == 27)
			{
				SingleComplexNode val6 = (SingleComplexNode)(object)((node is SingleComplexNode) ? node : null);
				return CreatePropertyAccessExpression(BindAccessor((SingleValueNode)(object)val6.Source), val6.Property);
			}
		}
		throw Error.NotSupported(SRResources.QueryNodeBindingNotSupported, ((QueryNode)node).Kind, typeof(AggregationBinder).Name);
	}

	private Expression CreatePropertyAccessExpression(Expression source, IEdmProperty property)
	{
		string clrPropertyName = EdmLibHelpers.GetClrPropertyName(property, base.Model);
		if (base.QuerySettings.HandleNullPropagation == HandleNullPropagationOption.True && ExpressionBinderBase.IsNullable(source.Type) && source != _lambdaParameter)
		{
			Expression source2 = Expression.Property(RemoveInnerNullPropagation(source), clrPropertyName);
			Expression expression = ExpressionBinderBase.ToNullable(ConvertNonStandardPrimitives(source2));
			return Expression.Condition(Expression.Equal(source, ExpressionBinderBase.NullConstant), Expression.Constant(null, expression.Type), expression);
		}
		return ConvertNonStandardPrimitives(Expression.Property(source, clrPropertyName));
	}

	private IQueryable BindGroupBy(IQueryable query)
	{
		LambdaExpression lambdaExpression = null;
		if (_groupingProperties != null && _groupingProperties.Any())
		{
			List<MemberAssignment> bindings = CreateGroupByMemberAssignments(_groupByClrType, _groupingProperties);
			lambdaExpression = Expression.Lambda(Expression.MemberInit(Expression.New(_groupByClrType), bindings), _lambdaParameter);
		}
		else
		{
			lambdaExpression = Expression.Lambda(Expression.New(_groupByClrType), _lambdaParameter);
		}
		return ExpressionHelpers.GroupBy(query, lambdaExpression, _elementType, _groupByClrType);
	}

	private List<MemberAssignment> CreateGroupByMemberAssignments(Type type, IEnumerable<GroupByPropertyNode> properties)
	{
		List<MemberAssignment> list = new List<MemberAssignment>();
		foreach (GroupByPropertyNode property in properties)
		{
			MemberInfo memberInfo = type.GetMember(property.Name).Single();
			if (property.Expression != null)
			{
				list.Add(Expression.Bind(memberInfo, BindAccessor(property.Expression)));
				continue;
			}
			Type propertyType = (memberInfo as PropertyInfo).PropertyType;
			MemberInitExpression expression = Expression.MemberInit(Expression.New(propertyType), CreateGroupByMemberAssignments(propertyType, property.ChildTransformations));
			list.Add(Expression.Bind(memberInfo, expression));
		}
		return list;
	}
}
