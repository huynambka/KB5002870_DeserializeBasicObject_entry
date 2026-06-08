using System.Collections.Generic;
using System.Data.Linq;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Web.Http;
using System.Web.Http.Dispatcher;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using System.Xml.Linq;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Query.Expressions;

public abstract class ExpressionBinderBase
{
	internal static readonly MethodInfo StringCompareMethodInfo = typeof(string).GetMethod("Compare", new Type[3]
	{
		typeof(string),
		typeof(string),
		typeof(StringComparison)
	});

	internal static readonly Expression NullConstant = Expression.Constant(null);

	internal static readonly Expression FalseConstant = Expression.Constant(false);

	internal static readonly Expression TrueConstant = Expression.Constant(true);

	internal static readonly Expression ZeroConstant = Expression.Constant(0);

	internal static readonly Expression OrdinalStringComparisonConstant = Expression.Constant(StringComparison.Ordinal);

	internal static readonly MethodInfo EnumTryParseMethod = typeof(Enum).GetMethods().Single((MethodInfo m) => m.Name == "TryParse" && m.GetParameters().Length == 2);

	internal static readonly Dictionary<BinaryOperatorKind, ExpressionType> BinaryOperatorMapping = new Dictionary<BinaryOperatorKind, ExpressionType>
	{
		{
			(BinaryOperatorKind)8,
			ExpressionType.Add
		},
		{
			(BinaryOperatorKind)1,
			ExpressionType.AndAlso
		},
		{
			(BinaryOperatorKind)11,
			ExpressionType.Divide
		},
		{
			(BinaryOperatorKind)2,
			ExpressionType.Equal
		},
		{
			(BinaryOperatorKind)4,
			ExpressionType.GreaterThan
		},
		{
			(BinaryOperatorKind)5,
			ExpressionType.GreaterThanOrEqual
		},
		{
			(BinaryOperatorKind)6,
			ExpressionType.LessThan
		},
		{
			(BinaryOperatorKind)7,
			ExpressionType.LessThanOrEqual
		},
		{
			(BinaryOperatorKind)12,
			ExpressionType.Modulo
		},
		{
			(BinaryOperatorKind)10,
			ExpressionType.Multiply
		},
		{
			(BinaryOperatorKind)3,
			ExpressionType.NotEqual
		},
		{
			(BinaryOperatorKind)0,
			ExpressionType.OrElse
		},
		{
			(BinaryOperatorKind)9,
			ExpressionType.Subtract
		}
	};

	internal IEdmModel Model { get; set; }

	internal ODataQuerySettings QuerySettings { get; set; }

	internal IAssembliesResolver AssembliesResolver { get; set; }

	protected ExpressionBinderBase(IServiceProvider requestContainer)
	{
		QuerySettings = ServiceProviderServiceExtensions.GetRequiredService<ODataQuerySettings>(requestContainer);
		Model = ServiceProviderServiceExtensions.GetRequiredService<IEdmModel>(requestContainer);
		AssembliesResolver = ServiceProviderServiceExtensions.GetRequiredService<IAssembliesResolver>(requestContainer);
	}

	internal ExpressionBinderBase(IEdmModel model, IAssembliesResolver assembliesResolver, ODataQuerySettings querySettings)
		: this(model, querySettings)
	{
		AssembliesResolver = assembliesResolver;
	}

	internal ExpressionBinderBase(IEdmModel model, ODataQuerySettings querySettings)
	{
		QuerySettings = querySettings;
		Model = model;
	}

	internal Expression CreateBinaryExpression(BinaryOperatorKind binaryOperator, Expression left, Expression right, bool liftToNull)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Expected I4, but got Unknown
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Invalid comparison between Unknown and I4
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		Type type = Nullable.GetUnderlyingType(left.Type) ?? left.Type;
		Type type2 = Nullable.GetUnderlyingType(right.Type) ?? right.Type;
		if ((type.IsEnum || type2.IsEnum) && (int)binaryOperator != 13)
		{
			Type enumType = (type.IsEnum ? type : type2);
			Type underlyingType = Enum.GetUnderlyingType(enumType);
			left = ConvertToEnumUnderlyingType(left, enumType, underlyingType);
			right = ConvertToEnumUnderlyingType(right, enumType, underlyingType);
		}
		if (type == typeof(DateTime) && type2 == typeof(DateTimeOffset))
		{
			right = DateTimeOffsetToDateTime(right);
		}
		else if (type2 == typeof(DateTime) && type == typeof(DateTimeOffset))
		{
			left = DateTimeOffsetToDateTime(left);
		}
		if ((IsDateOrOffset(type) && IsDate(type2)) || (IsDate(type) && IsDateOrOffset(type2)))
		{
			left = CreateDateBinaryExpression(left);
			right = CreateDateBinaryExpression(right);
		}
		if ((IsDateOrOffset(type) && IsTimeOfDay(type2)) || (IsTimeOfDay(type) && IsDateOrOffset(type2)) || (IsTimeSpan(type) && IsTimeOfDay(type2)) || (IsTimeOfDay(type) && IsTimeSpan(type2)))
		{
			left = CreateTimeBinaryExpression(left);
			right = CreateTimeBinaryExpression(right);
		}
		if (left.Type != right.Type)
		{
			left = ToNullable(left);
			right = ToNullable(right);
		}
		if (left.Type == typeof(string) || right.Type == typeof(string))
		{
			left = ConvertNull(left, typeof(string));
			right = ConvertNull(right, typeof(string));
			switch (binaryOperator - 4)
			{
			case 0:
			case 1:
			case 2:
			case 3:
				left = Expression.Call(StringCompareMethodInfo, left, right, OrdinalStringComparisonConstant);
				right = ZeroConstant;
				break;
			}
		}
		if (BinaryOperatorMapping.TryGetValue(binaryOperator, out var value))
		{
			if (left.Type == typeof(byte[]) || right.Type == typeof(byte[]))
			{
				left = ConvertNull(left, typeof(byte[]));
				right = ConvertNull(right, typeof(byte[]));
				switch (value)
				{
				case ExpressionType.Equal:
					return Expression.MakeBinary(value, left, right, liftToNull, Linq2ObjectsComparisonMethods.AreByteArraysEqualMethodInfo);
				case ExpressionType.NotEqual:
					return Expression.MakeBinary(value, left, right, liftToNull, Linq2ObjectsComparisonMethods.AreByteArraysNotEqualMethodInfo);
				default:
				{
					IEdmPrimitiveType edmPrimitiveTypeOrNull = EdmLibHelpers.GetEdmPrimitiveTypeOrNull(typeof(byte[]));
					throw new ODataException(Error.Format(SRResources.BinaryOperatorNotSupported, ExtensionMethods.FullName((IEdmSchemaElement)(object)edmPrimitiveTypeOrNull), ExtensionMethods.FullName((IEdmSchemaElement)(object)edmPrimitiveTypeOrNull), binaryOperator));
				}
				}
			}
			return Expression.MakeBinary(value, left, right, liftToNull, null);
		}
		if (TypeHelper.IsEnum(left.Type) && TypeHelper.IsEnum(right.Type) && (int)binaryOperator == 13)
		{
			UnaryExpression flag = Expression.Convert(right, typeof(Enum));
			return BindHas(left, flag);
		}
		throw Error.NotSupported(SRResources.QueryNodeBindingNotSupported, binaryOperator, typeof(FilterBinder).Name);
	}

	internal Expression CreateConvertExpression(ConvertNode convertNode, Expression source)
	{
		Type clrType = EdmLibHelpers.GetClrType(((SingleValueNode)convertNode).TypeReference, Model, AssembliesResolver);
		if (clrType == typeof(bool?) && source.Type == typeof(bool))
		{
			return source;
		}
		if (clrType == typeof(Date?) && (source.Type == typeof(DateTimeOffset?) || source.Type == typeof(DateTime?)))
		{
			return source;
		}
		if ((clrType == typeof(TimeOfDay?) && source.Type == typeof(TimeOfDay)) || (clrType == typeof(Date?) && source.Type == typeof(Date)))
		{
			return source;
		}
		if (clrType == typeof(TimeOfDay?) && (source.Type == typeof(DateTimeOffset?) || source.Type == typeof(DateTime?) || source.Type == typeof(TimeSpan?)))
		{
			return source;
		}
		if (source == NullConstant)
		{
			return source;
		}
		if (TypeHelper.IsEnum(source.Type))
		{
			return source;
		}
		if (QuerySettings.HandleNullPropagation == HandleNullPropagationOption.True && IsNullable(source.Type) && !IsNullable(clrType))
		{
			return Expression.Condition(CheckForNull(source), Expression.Constant(null, ToNullable(clrType)), Expression.Convert(ExtractValueFromNullableExpression(source), ToNullable(clrType)));
		}
		return Expression.Convert(source, clrType);
	}

	internal Expression ConvertNonStandardPrimitives(Expression source)
	{
		bool isNonstandardEdmPrimitive;
		Type type = EdmLibHelpers.IsNonstandardEdmPrimitive(source.Type, out isNonstandardEdmPrimitive);
		if (isNonstandardEdmPrimitive)
		{
			Type underlyingTypeOrSelf = TypeHelper.GetUnderlyingTypeOrSelf(source.Type);
			Expression expression = null;
			if (underlyingTypeOrSelf.IsEnum)
			{
				expression = source;
			}
			else
			{
				switch (Type.GetTypeCode(underlyingTypeOrSelf))
				{
				case TypeCode.UInt16:
				case TypeCode.UInt32:
				case TypeCode.UInt64:
					expression = Expression.Convert(ExtractValueFromNullableExpression(source), type);
					break;
				case TypeCode.Char:
					expression = Expression.Call(ExtractValueFromNullableExpression(source), "ToString", (Type[])null, (Expression[])null);
					break;
				case TypeCode.DateTime:
					expression = source;
					break;
				case TypeCode.Object:
					if (underlyingTypeOrSelf == typeof(char[]))
					{
						expression = Expression.New(typeof(string).GetConstructor(new Type[1] { typeof(char[]) }), source);
					}
					else if (underlyingTypeOrSelf == typeof(XElement))
					{
						expression = Expression.Call(source, "ToString", (Type[])null, (Expression[])null);
					}
					else if (underlyingTypeOrSelf == typeof(Binary))
					{
						expression = Expression.Call(source, "ToArray", (Type[])null, (Expression[])null);
					}
					break;
				}
			}
			if (QuerySettings.HandleNullPropagation == HandleNullPropagationOption.True && IsNullable(source.Type))
			{
				return Expression.Condition(CheckForNull(source), Expression.Constant(null, ToNullable(expression.Type)), ToNullable(expression));
			}
			return expression;
		}
		return source;
	}

	internal Expression MakePropertyAccess(PropertyInfo propertyInfo, Expression argument)
	{
		Expression source = argument;
		if (QuerySettings.HandleNullPropagation == HandleNullPropagationOption.True)
		{
			source = RemoveInnerNullPropagation(argument);
		}
		source = ExtractValueFromNullableExpression(source);
		return Expression.Property(source, propertyInfo);
	}

	internal Expression MakeFunctionCall(MemberInfo member, params Expression[] arguments)
	{
		IEnumerable<Expression> arguments2 = arguments;
		if (QuerySettings.HandleNullPropagation == HandleNullPropagationOption.True)
		{
			arguments2 = arguments.Select((Expression a) => RemoveInnerNullPropagation(a));
		}
		arguments2 = ExtractValueFromNullableArguments(arguments2);
		Expression functionCall;
		if (member.MemberType == MemberTypes.Method)
		{
			MethodInfo methodInfo = member as MethodInfo;
			functionCall = ((!methodInfo.IsStatic) ? Expression.Call(arguments2.First(), methodInfo, arguments2.Skip(1)) : Expression.Call(null, methodInfo, arguments2));
		}
		else
		{
			functionCall = Expression.Property(arguments2.First(), member as PropertyInfo);
		}
		return CreateFunctionCallWithNullPropagation(functionCall, arguments);
	}

	internal Expression CreateFunctionCallWithNullPropagation(Expression functionCall, Expression[] arguments)
	{
		if (QuerySettings.HandleNullPropagation == HandleNullPropagationOption.True)
		{
			Expression expression = CheckIfArgumentsAreNull(arguments);
			if (expression == FalseConstant)
			{
				return functionCall;
			}
			return Expression.Condition(expression, Expression.Constant(null, ToNullable(functionCall.Type)), ToNullable(functionCall));
		}
		return functionCall;
	}

	internal Expression RemoveInnerNullPropagation(Expression expression)
	{
		if (QuerySettings.HandleNullPropagation == HandleNullPropagationOption.True && expression.NodeType == ExpressionType.Conditional)
		{
			ConditionalExpression conditionalExpression = (ConditionalExpression)expression;
			if (conditionalExpression.Test.NodeType != ExpressionType.OrElse)
			{
				expression = conditionalExpression.IfFalse;
				if (expression.NodeType == ExpressionType.Convert)
				{
					UnaryExpression unaryExpression = expression as UnaryExpression;
					if (Nullable.GetUnderlyingType(unaryExpression.Type) == unaryExpression.Operand.Type)
					{
						expression = unaryExpression.Operand;
					}
				}
			}
		}
		return expression;
	}

	private static Expression CheckIfArgumentsAreNull(Expression[] arguments)
	{
		if (arguments.Any((Expression arg) => arg == NullConstant))
		{
			return TrueConstant;
		}
		arguments = (from arg in arguments
			select CheckForNull(arg) into arg
			where arg != null
			select arg).ToArray();
		if (arguments.Any())
		{
			return arguments.Aggregate((Expression left, Expression right) => Expression.OrElse(left, right));
		}
		return FalseConstant;
	}

	internal static Expression CheckForNull(Expression expression)
	{
		if (IsNullable(expression.Type) && expression.NodeType != ExpressionType.Constant)
		{
			return Expression.Equal(expression, Expression.Constant(null));
		}
		return null;
	}

	private static IEnumerable<Expression> ExtractValueFromNullableArguments(IEnumerable<Expression> arguments)
	{
		return arguments.Select((Expression arg) => ExtractValueFromNullableExpression(arg));
	}

	internal static Expression ExtractValueFromNullableExpression(Expression source)
	{
		if (!(Nullable.GetUnderlyingType(source.Type) != null))
		{
			return source;
		}
		return Expression.Property(source, "Value");
	}

	internal Expression BindHas(Expression left, Expression flag)
	{
		Expression[] arguments = new Expression[2] { left, flag };
		return MakeFunctionCall(ClrCanonicalFunctions.HasFlag, arguments);
	}

	private Expression GetProperty(Expression source, string propertyName)
	{
		if (IsDateOrOffset(source.Type))
		{
			if (IsDateTime(source.Type))
			{
				return MakePropertyAccess(ClrCanonicalFunctions.DateTimeProperties[propertyName], source);
			}
			return MakePropertyAccess(ClrCanonicalFunctions.DateTimeOffsetProperties[propertyName], source);
		}
		if (IsDate(source.Type))
		{
			return MakePropertyAccess(ClrCanonicalFunctions.DateProperties[propertyName], source);
		}
		if (IsTimeOfDay(source.Type))
		{
			return MakePropertyAccess(ClrCanonicalFunctions.TimeOfDayProperties[propertyName], source);
		}
		if (IsTimeSpan(source.Type))
		{
			return MakePropertyAccess(ClrCanonicalFunctions.TimeSpanProperties[propertyName], source);
		}
		return source;
	}

	private Expression CreateDateBinaryExpression(Expression source)
	{
		source = ConvertToDateTimeRelatedConstExpression(source);
		Expression property = GetProperty(source, "year");
		Expression property2 = GetProperty(source, "month");
		Expression property3 = GetProperty(source, "day");
		Expression functionCall = Expression.Add(Expression.Add(Expression.Multiply(property, Expression.Constant(10000)), Expression.Multiply(property2, Expression.Constant(100))), property3);
		return CreateFunctionCallWithNullPropagation(functionCall, new Expression[1] { source });
	}

	private Expression CreateTimeBinaryExpression(Expression source)
	{
		source = ConvertToDateTimeRelatedConstExpression(source);
		Expression property = GetProperty(source, "hour");
		Expression property2 = GetProperty(source, "minute");
		Expression property3 = GetProperty(source, "second");
		Expression property4 = GetProperty(source, "millisecond");
		Expression left = Expression.Multiply(Expression.Convert(property, typeof(long)), Expression.Constant(36000000000L));
		Expression left2 = Expression.Multiply(Expression.Convert(property2, typeof(long)), Expression.Constant(600000000L));
		Expression left3 = Expression.Multiply(Expression.Convert(property3, typeof(long)), Expression.Constant(10000000L));
		Expression functionCall = Expression.Add(left, Expression.Add(left2, Expression.Add(left3, Expression.Convert(property4, typeof(long)))));
		return CreateFunctionCallWithNullPropagation(functionCall, new Expression[1] { source });
	}

	private static Expression ConvertToDateTimeRelatedConstExpression(Expression source)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		object obj = ExtractParameterizedConstant(source);
		if (obj != null && source.Type.IsNullable())
		{
			DateTimeOffset? dateTimeOffset = obj as DateTimeOffset?;
			if (dateTimeOffset.HasValue)
			{
				return Expression.Constant(dateTimeOffset.Value, typeof(DateTimeOffset));
			}
			DateTime? dateTime = obj as DateTime?;
			if (dateTime.HasValue)
			{
				return Expression.Constant(dateTime.Value, typeof(DateTime));
			}
			Date? val = obj as Date?;
			if (val.HasValue)
			{
				return Expression.Constant(val.Value, typeof(Date));
			}
			TimeOfDay? val2 = obj as TimeOfDay?;
			if (val2.HasValue)
			{
				return Expression.Constant(val2.Value, typeof(TimeOfDay));
			}
		}
		return source;
	}

	internal static Expression ConvertToEnumUnderlyingType(Expression expression, Type enumType, Type enumUnderlyingType)
	{
		object obj = ExtractParameterizedConstant(expression);
		if (obj != null)
		{
			if (obj is string value)
			{
				return Expression.Constant(Convert.ChangeType(Enum.Parse(enumType, value), enumUnderlyingType, CultureInfo.InvariantCulture));
			}
			return Expression.Constant(Convert.ChangeType(obj, enumUnderlyingType, CultureInfo.InvariantCulture));
		}
		if (expression.Type == enumType)
		{
			return Expression.Convert(expression, enumUnderlyingType);
		}
		if (Nullable.GetUnderlyingType(expression.Type) == enumType)
		{
			return Expression.Convert(expression, typeof(Nullable<>).MakeGenericType(enumUnderlyingType));
		}
		if (expression.NodeType == ExpressionType.Constant && ((ConstantExpression)expression).Value == null)
		{
			return expression;
		}
		throw Error.NotSupported(SRResources.ConvertToEnumFailed, enumType, expression.Type);
	}

	internal static object ExtractParameterizedConstant(Expression expression)
	{
		if (expression.NodeType == ExpressionType.MemberAccess)
		{
			MemberExpression memberExpression = expression as MemberExpression;
			if (memberExpression.Expression.NodeType == ExpressionType.Constant)
			{
				ConstantExpression constantExpression = memberExpression.Expression as ConstantExpression;
				LinqParameterContainer linqParameterContainer = constantExpression.Value as LinqParameterContainer;
				return linqParameterContainer.Property;
			}
		}
		return null;
	}

	internal static Expression DateTimeOffsetToDateTime(Expression expression)
	{
		if (expression is UnaryExpression unaryExpression && Nullable.GetUnderlyingType(unaryExpression.Type) == unaryExpression.Operand.Type)
		{
			expression = unaryExpression.Operand;
		}
		object obj = ExtractParameterizedConstant(expression);
		DateTimeOffset? dateTimeOffset = obj as DateTimeOffset?;
		if (dateTimeOffset.HasValue)
		{
			expression = Expression.Constant(EdmPrimitiveHelpers.ConvertPrimitiveValue(dateTimeOffset.Value, typeof(DateTime)));
		}
		return expression;
	}

	internal static bool IsNullable(Type t)
	{
		if (!t.IsValueType || (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(Nullable<>)))
		{
			return true;
		}
		return false;
	}

	internal static Type ToNullable(Type t)
	{
		if (IsNullable(t))
		{
			return t;
		}
		return typeof(Nullable<>).MakeGenericType(t);
	}

	internal static Expression ToNullable(Expression expression)
	{
		if (!IsNullable(expression.Type))
		{
			return Expression.Convert(expression, ToNullable(expression.Type));
		}
		return expression;
	}

	internal static bool IsIQueryable(Type type)
	{
		return typeof(IQueryable).IsAssignableFrom(type);
	}

	internal static bool IsDoubleOrDecimal(Type type)
	{
		if (!IsType<double>(type))
		{
			return IsType<decimal>(type);
		}
		return true;
	}

	internal static bool IsDateRelated(Type type)
	{
		if (!ExpressionBinderBase.IsType<Date>(type) && !IsType<DateTime>(type))
		{
			return IsType<DateTimeOffset>(type);
		}
		return true;
	}

	internal static bool IsTimeRelated(Type type)
	{
		if (!ExpressionBinderBase.IsType<TimeOfDay>(type) && !IsType<DateTime>(type) && !IsType<DateTimeOffset>(type))
		{
			return IsType<TimeSpan>(type);
		}
		return true;
	}

	internal static bool IsDateOrOffset(Type type)
	{
		if (!IsType<DateTime>(type))
		{
			return IsType<DateTimeOffset>(type);
		}
		return true;
	}

	internal static bool IsDateTime(Type type)
	{
		return IsType<DateTime>(type);
	}

	internal static bool IsTimeSpan(Type type)
	{
		return IsType<TimeSpan>(type);
	}

	internal static bool IsTimeOfDay(Type type)
	{
		return ExpressionBinderBase.IsType<TimeOfDay>(type);
	}

	internal static bool IsDate(Type type)
	{
		return ExpressionBinderBase.IsType<Date>(type);
	}

	internal static bool IsInteger(Type type)
	{
		if (!IsType<short>(type) && !IsType<int>(type))
		{
			return IsType<long>(type);
		}
		return true;
	}

	internal static bool IsType<T>(Type type) where T : struct
	{
		if (!(type == typeof(T)))
		{
			return type == typeof(T?);
		}
		return true;
	}

	internal static Expression ConvertNull(Expression expression, Type type)
	{
		if (expression is ConstantExpression { Value: null })
		{
			return Expression.Constant(null, type);
		}
		return expression;
	}
}
