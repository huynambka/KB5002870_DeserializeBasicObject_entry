using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions;

public static class FunctionBinder
{
	private struct BindParameters
	{
		private readonly string expression;

		private readonly IRecordTypeDescriptor descriptor;

		private readonly FieldOccurrence targetField;

		public BindParameters(string expression, IRecordTypeDescriptor descriptor, FieldOccurrence targetField)
		{
			this.expression = expression;
			this.descriptor = descriptor;
			this.targetField = targetField;
		}

		private bool Equals(BindParameters other)
		{
			if (object.Equals(other.expression, expression) && object.Equals(other.descriptor, descriptor))
			{
				return object.Equals(other.targetField, targetField);
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (object.ReferenceEquals(null, obj))
			{
				return false;
			}
			if (obj.GetType() != typeof(BindParameters))
			{
				return false;
			}
			return Equals((BindParameters)obj);
		}

		public override int GetHashCode()
		{
			int num = ((expression != null) ? expression.GetHashCode() : 0);
			num = (num * 397) ^ ((descriptor != null) ? ((object)descriptor).GetHashCode() : 0);
			return (num * 397) ^ ((targetField != null) ? ((object)targetField).GetHashCode() : 0);
		}

		public static bool operator ==(BindParameters left, BindParameters right)
		{
			return left.Equals(right);
		}

		public static bool operator !=(BindParameters left, BindParameters right)
		{
			return !left.Equals(right);
		}
	}

	internal const string ContextName = "Closure/Context";

	internal const string RecordName = "Argument/Record";

	internal const string FieldName = "Argument/Field";

	private static readonly MethodInfo setValue = typeof(IUpdateableField).GetMethod("SetValue", new Type[1] { typeof(object) });

	private static readonly ConcurrentDictionary<BindParameters, Action<IFieldTuple, ExpressionContext, IUpdateableField>> BindActionCache = new ConcurrentDictionary<BindParameters, Action<IFieldTuple, ExpressionContext, IUpdateableField>>();

	private static readonly BindParameters EmptyBindParameters = default(BindParameters);

	private static readonly ConcurrentDictionary<BindParameters, Func<IFieldTuple, ExpressionContext, bool?>> BindNullablePredicateCache = new ConcurrentDictionary<BindParameters, Func<IFieldTuple, ExpressionContext, bool?>>();

	public static void AddParserType(Type type)
	{
		FunctionRegistry.Instance.AddType(type);
	}

	public static void RemoveParserType(Type type)
	{
		FunctionRegistry.Instance.RemoveType(type);
	}

	public static Pair<TypeOccurrence, Action<IFieldTuple, IUpdateableField>> BindAction(string expression, IRecordTypeDescriptor descriptor)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return BindAction(expression, descriptor, (IEvaluatorExpressionContext)null);
	}

	public static Pair<TypeOccurrence, Action<IFieldTuple, IUpdateableField>> BindAction(string expression, IRecordTypeDescriptor descriptor, IEvaluatorExpressionContext evaluatorExpressionContext)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		ParameterExpression parameterExpression = Expression.Parameter(typeof(IFieldTuple), "Argument/Record");
		ParameterExpression parameterExpression2 = Expression.Parameter(typeof(ExpressionContext), "Closure/Context");
		Expression expression2 = DynamicExpression.Parse(null, expression, FunctionRegistry.Instance, MakeSymbolsMap(descriptor, parameterExpression, parameterExpression2));
		TypeOccurrence type = TypeRegistry.Singleton.GetType(expression2.Type);
		ParameterExpression parameterExpression3 = Expression.Parameter(typeof(IUpdateableField), "Argument/Field");
		UnaryExpression instance = Expression.TypeAs(parameterExpression3, type.Type.UpdateableFieldType);
		MethodCallExpression body = Expression.Call(instance, TypeDescriptorExtensions.GetBestValueSetter(type.Type, type.CanBeNull), expression2);
		Expression<Action<IFieldTuple, ExpressionContext, IUpdateableField>> expression3 = Expression.Lambda<Action<IFieldTuple, ExpressionContext, IUpdateableField>>(body, new ParameterExpression[3] { parameterExpression, parameterExpression2, parameterExpression3 });
		return Pair.Of<TypeOccurrence, Action<IFieldTuple, IUpdateableField>>(new TypeOccurrence(type.Type, type.CanBeNull), CreateClosure(expression3.Compile(), evaluatorExpressionContext));
	}

	public static Action<IFieldTuple, IUpdateableField> BindAction(string expression, IRecordTypeDescriptor descriptor, FieldOccurrence targetField)
	{
		return BindAction(expression, descriptor, targetField, null);
	}

	public static Action<IFieldTuple, IUpdateableField> BindAction(string expression, IRecordTypeDescriptor descriptor, FieldOccurrence targetField, IEvaluatorExpressionContext evaluatorExpressionContext)
	{
		BindParameters emptyBindParameters = EmptyBindParameters;
		emptyBindParameters = new BindParameters(expression, descriptor, targetField);
		if (BindActionCache.TryGetValue(emptyBindParameters, out var value))
		{
			return CreateClosure(value, evaluatorExpressionContext);
		}
		ParameterExpression parameterExpression = Expression.Parameter(typeof(IFieldTuple), "Argument/Record");
		ParameterExpression parameterExpression2 = Expression.Parameter(typeof(IUpdateableField), "Argument/Field");
		ParameterExpression parameterExpression3 = Expression.Parameter(typeof(ExpressionContext), "Closure/Context");
		Expression body = DynamicExpression.Parse(null, expression, FunctionRegistry.Instance, MakeSymbolsMap(descriptor, parameterExpression, parameterExpression3));
		MethodCallExpression body2;
		if (targetField != null)
		{
			Type returnType = (targetField.CanBeNull ? targetField.Type.ValueType : (targetField.Type.PrimitiveValueType ?? targetField.Type.ValueType));
			body = UnifyIfNecessary(returnType, body);
			UnaryExpression instance = Expression.TypeAs(parameterExpression2, targetField.Type.UpdateableFieldType);
			body2 = Expression.Call(instance, TypeDescriptorExtensions.GetBestValueSetter(targetField.Type, targetField.CanBeNull), body);
		}
		else
		{
			body = UnifyIfNecessary(typeof(object), body);
			body2 = Expression.Call(parameterExpression2, setValue, body);
		}
		Expression<Action<IFieldTuple, ExpressionContext, IUpdateableField>> expression2 = Expression.Lambda<Action<IFieldTuple, ExpressionContext, IUpdateableField>>(body2, new ParameterExpression[3] { parameterExpression, parameterExpression3, parameterExpression2 });
		value = expression2.Compile();
		value = BindActionCache.GetOrAdd(emptyBindParameters, value);
		return CreateClosure(value, evaluatorExpressionContext);
	}

	private static Func<TInput, TReturn> CreateClosure<TInput, TReturn>(Func<TInput, ExpressionContext, TReturn> original, IEvaluatorExpressionContext evaluatorExpressionContext)
	{
		ExpressionContext context = new ExpressionContext(evaluatorExpressionContext);
		return (TInput x) => original(x, context);
	}

	private static Func<IFieldTuple, TInput, TReturn> CreateClosure<TInput, TReturn>(Func<IFieldTuple, TInput, ExpressionContext, TReturn> original, IEvaluatorExpressionContext evaluatorExpressionContext)
	{
		ExpressionContext context = new ExpressionContext(evaluatorExpressionContext);
		return (IFieldTuple x, TInput y) => original(x, y, context);
	}

	private static Predicate<IFieldTuple> CreatePredicateClosureFromNullable(Func<IFieldTuple, ExpressionContext, bool?> original, IEvaluatorExpressionContext evaluatorExpressionContext)
	{
		ExpressionContext context = new ExpressionContext(evaluatorExpressionContext);
		return (IFieldTuple x) => Predicate(x, context, original);
	}

	private static bool Predicate(IFieldTuple fieldTuple, ExpressionContext context, Func<IFieldTuple, ExpressionContext, bool?> original)
	{
		bool? flag = original(fieldTuple, context);
		if (!flag.HasValue)
		{
			return false;
		}
		return flag.Value;
	}

	private static Action<IFieldTuple, IUpdateableField> CreateClosure(Action<IFieldTuple, ExpressionContext, IUpdateableField> original, IEvaluatorExpressionContext evaluatorExpressionContext)
	{
		ExpressionContext context = new ExpressionContext(evaluatorExpressionContext);
		return delegate(IFieldTuple x, IUpdateableField y)
		{
			original(x, context, y);
		};
	}

	public static Func<IFieldTuple, object> BindFunction(Type returnType, string expression, IRecordTypeDescriptor descriptor)
	{
		return BindFunction<object>(returnType, expression, descriptor);
	}

	public static Func<IFieldTuple, TReturn> BindFunction<TReturn>(string expression, IRecordTypeDescriptor descriptor)
	{
		return BindFunction<TReturn>(typeof(TReturn), expression, descriptor, null);
	}

	public static Func<IFieldTuple, TReturn> BindFunction<TReturn>(string expression, IRecordTypeDescriptor descriptor, IEvaluatorExpressionContext evaluatorExpressionContext)
	{
		return BindFunction<TReturn>(typeof(TReturn), expression, descriptor, evaluatorExpressionContext);
	}

	public static Func<IFieldTuple, TReturn> BindFunction<TReturn>(Type returnType, string expression, IRecordTypeDescriptor descriptor)
	{
		return BindFunction<TReturn>(returnType, expression, descriptor, null);
	}

	public static Func<IFieldTuple, TReturn> BindFunction<TReturn>(Type returnType, string expression, IRecordTypeDescriptor descriptor, IEvaluatorExpressionContext evaluatorExpressionContext)
	{
		ParameterExpression parameter = Expression.Parameter(typeof(object), string.Empty);
		Func<IFieldTuple, object, TReturn> function = BindFunction<object, TReturn>(returnType, expression, descriptor, evaluatorExpressionContext, parameter, null);
		return (IFieldTuple x) => function(x, null);
	}

	public static Func<IFieldTuple, TInput, TReturn> BindFunction<TInput, TReturn>(Type returnType, string expression, IRecordTypeDescriptor descriptor, IEvaluatorExpressionContext evaluatorExpressionContext, ParameterExpression parameter, Dictionary<string, object> extraMappings)
	{
		Type typeFromHandle = typeof(TReturn);
		if (!ExpressionParser.IsCompatibleWith(returnType, typeFromHandle))
		{
			throw new ArgumentException(string.Concat(typeFromHandle, " is not assignable from ", returnType));
		}
		ParameterExpression parameterExpression = Expression.Parameter(typeof(IFieldTuple), "Argument/Record");
		ParameterExpression parameterExpression2 = Expression.Parameter(typeof(ExpressionContext), "Closure/Context");
		Dictionary<string, object> dictionary = MakeSymbolsMap(descriptor, parameterExpression, parameterExpression2, extraMappings);
		Expression body = DynamicExpression.Parse(returnType, expression, FunctionRegistry.Instance, dictionary);
		body = UnifyIfNecessary(typeFromHandle, body);
		Expression<Func<IFieldTuple, TInput, ExpressionContext, TReturn>> expression2 = Expression.Lambda<Func<IFieldTuple, TInput, ExpressionContext, TReturn>>(body, new ParameterExpression[3] { parameterExpression, parameter, parameterExpression2 });
		return CreateClosure(expression2.Compile(), evaluatorExpressionContext);
	}

	public static Func<IFieldTuple, bool?> BindNullablePredicate(string expression, IRecordTypeDescriptor descriptor)
	{
		return BindNullablePredicate(expression, descriptor, null);
	}

	public static Func<IFieldTuple, bool?> BindNullablePredicate(string expression, IRecordTypeDescriptor descriptor, IEvaluatorExpressionContext evaluatorExpressionContext)
	{
		BindParameters emptyBindParameters = EmptyBindParameters;
		emptyBindParameters = new BindParameters(expression, descriptor, null);
		if (BindNullablePredicateCache.TryGetValue(emptyBindParameters, out var value))
		{
			return CreateClosure(value, evaluatorExpressionContext);
		}
		ParameterExpression parameterExpression = Expression.Parameter(typeof(IFieldTuple), "Argument/Record");
		ParameterExpression parameterExpression2 = Expression.Parameter(typeof(ExpressionContext), "Closure/Context");
		Expression expression2 = DynamicExpression.Parse(typeof(bool?), expression, FunctionRegistry.Instance, MakeSymbolsMap(descriptor, parameterExpression, parameterExpression2));
		if (expression2.Type != typeof(bool?))
		{
			throw new ArgumentException("The expression must return a Boolean");
		}
		Expression<Func<IFieldTuple, ExpressionContext, bool?>> expression3 = Expression.Lambda<Func<IFieldTuple, ExpressionContext, bool?>>(expression2, new ParameterExpression[2] { parameterExpression, parameterExpression2 });
		value = expression3.Compile();
		value = BindNullablePredicateCache.GetOrAdd(emptyBindParameters, value);
		return CreateClosure(value, evaluatorExpressionContext);
	}

	public static Predicate<IFieldTuple> BindPredicate(string expression, IRecordTypeDescriptor descriptor)
	{
		return BindPredicate(expression, descriptor, null);
	}

	public static List<string> GetIdentifiers(string expression, Type returnType, IRecordTypeDescriptor descriptor, Dictionary<string, ITypeDescriptor> fieldsInBucket, int bucketIndex)
	{
		ParameterExpression parameterExpression = CreateRecordParameter();
		ParameterExpression context = Expression.Parameter(typeof(ExpressionContext), "Closure/Context");
		Dictionary<string, object> inputSymbols = MakeSymbolsMapForBucketAccess(bucketIndex, fieldsInBucket, parameterExpression);
		ExpressionParser expressionParser = new ExpressionParser(locateIdentifiers: true, null, expression, FunctionRegistry.Instance, new object[1] { MakeSymbolsMap(descriptor, parameterExpression, context, inputSymbols) });
		expressionParser.Parse(returnType);
		return expressionParser.GetLocatedIdentifiers();
	}

	public static Expression CreateBucketAccessor(int bucketIndex, string innerFieldName, ParameterExpression recordExpression, ITypeDescriptor innerType)
	{
		MethodInfo method = typeof(IFieldTuple).GetMethod("get_Item", new Type[1] { typeof(int) });
		MethodInfo method2 = typeof(IBucketField).GetMethod("get_Item", new Type[1] { typeof(string) });
		MethodCallExpression expression = Expression.Call(recordExpression, method, Expression.Constant(bucketIndex));
		UnaryExpression instance = Expression.TypeAs(expression, ((AbstractTypeDescriptor)BuiltInTypes.BucketType).FieldType);
		MethodCallExpression expression2 = Expression.Call(instance, method2, Expression.Constant(innerFieldName));
		MethodInfo bestValueGetter = TypeDescriptorExtensions.GetBestValueGetter(innerType, true);
		Expression expression3 = Expression.TypeAs(expression2, innerType.FieldType);
		BinaryExpression test = Expression.Equal(expression3, Expression.Constant(null));
		Expression ifFalse = Expression.TypeAs(Expression.Call(expression3, bestValueGetter), innerType.ValueType);
		Expression ifTrue = Expression.TypeAs(Expression.Constant(null), innerType.ValueType);
		return Expression.Condition(test, ifTrue, ifFalse);
	}

	public static bool ValidateExpression(string expression, Type returnType, Dictionary<Type, List<string>> allowedFunctions, IRecordTypeDescriptor typeDescriptor, Dictionary<string, ITypeDescriptor> fieldsInBucket, int bucketIndex)
	{
		FunctionRegistry functionRegistry = new FunctionRegistry();
		foreach (KeyValuePair<Type, List<string>> allowedFunction in allowedFunctions)
		{
			foreach (string item in allowedFunction.Value)
			{
				functionRegistry.AddFunction(allowedFunction.Key, item, addNullableVariant: true);
			}
		}
		ParameterExpression parameterExpression = CreateRecordParameter();
		ParameterExpression context = Expression.Parameter(typeof(ExpressionContext), "Closure/Context");
		Dictionary<string, object> inputSymbols = MakeSymbolsMapForBucketAccess(bucketIndex, fieldsInBucket, parameterExpression);
		ExpressionParser expressionParser = new ExpressionParser(null, expression, functionRegistry, new object[1] { MakeSymbolsMap(typeDescriptor, parameterExpression, context, inputSymbols) });
		try
		{
			expressionParser.Parse(returnType);
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}

	public static Predicate<IFieldTuple> BindPredicate(string expression, IRecordTypeDescriptor descriptor, IEvaluatorExpressionContext evaluatorExpressionContext, Dictionary<Type, List<string>> availableFunctions, Dictionary<string, ITypeDescriptor> fieldsInBucket, int bucketIndex)
	{
		ParameterExpression parameterExpression = Expression.Parameter(typeof(IFieldTuple), "Argument/Record");
		FunctionRegistry functionRegistry = new FunctionRegistry();
		foreach (KeyValuePair<Type, List<string>> availableFunction in availableFunctions)
		{
			foreach (string item in availableFunction.Value)
			{
				functionRegistry.AddFunction(availableFunction.Key, item, addNullableVariant: true);
			}
		}
		Dictionary<string, object> inputSymbols = MakeSymbolsMapForBucketAccess(bucketIndex, fieldsInBucket, parameterExpression);
		ParameterExpression parameterExpression2 = Expression.Parameter(typeof(ExpressionContext), "Closure/Context");
		Expression expression2 = DynamicExpression.Parse(typeof(bool?), expression, functionRegistry, MakeSymbolsMap(descriptor, parameterExpression, parameterExpression2, inputSymbols));
		if (expression2.Type != typeof(bool?))
		{
			throw new ArgumentException("The expression must return a Boolean");
		}
		Expression<Func<IFieldTuple, ExpressionContext, bool?>> expression3 = Expression.Lambda<Func<IFieldTuple, ExpressionContext, bool?>>(expression2, new ParameterExpression[2] { parameterExpression, parameterExpression2 });
		return CreatePredicateClosureFromNullable(expression3.Compile(), evaluatorExpressionContext);
	}

	public static Predicate<IFieldTuple> BindPredicate(string expression, IRecordTypeDescriptor descriptor, IEvaluatorExpressionContext evaluatorExpressionContext)
	{
		ParameterExpression parameterExpression = Expression.Parameter(typeof(IFieldTuple), "Argument/Record");
		ParameterExpression parameterExpression2 = Expression.Parameter(typeof(ExpressionContext), "Closure/Context");
		Expression expression2 = DynamicExpression.Parse(typeof(bool?), expression, FunctionRegistry.Instance, MakeSymbolsMap(descriptor, parameterExpression, parameterExpression2));
		if (expression2.Type != typeof(bool?))
		{
			throw new ArgumentException("The expression must return a Boolean");
		}
		Expression<Func<IFieldTuple, ExpressionContext, bool?>> expression3 = Expression.Lambda<Func<IFieldTuple, ExpressionContext, bool?>>(expression2, new ParameterExpression[2] { parameterExpression, parameterExpression2 });
		return CreatePredicateClosureFromNullable(expression3.Compile(), evaluatorExpressionContext);
	}

	private static Dictionary<string, object> MakeSymbolsMapForBucketAccess(int bucketIndex, Dictionary<string, ITypeDescriptor> fieldsInBucket, ParameterExpression recordParameter)
	{
		if (recordParameter == null)
		{
			recordParameter = CreateRecordParameter();
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (fieldsInBucket != null)
		{
			foreach (KeyValuePair<string, ITypeDescriptor> item in fieldsInBucket)
			{
				Expression value = CreateBucketAccessor(bucketIndex, item.Key, recordParameter, item.Value);
				dictionary.Add(item.Key, value);
			}
		}
		return dictionary;
	}

	private static Dictionary<string, object> MakeSymbolsMap(IRecordTypeDescriptor descriptor, Expression record, Expression context)
	{
		return MakeSymbolsMap(descriptor, record, context, null);
	}

	private static Dictionary<string, object> MakeSymbolsMap(IRecordTypeDescriptor descriptor, Expression record, Expression context, Dictionary<string, object> inputSymbols)
	{
		Dictionary<string, object> dictionary = inputSymbols ?? new Dictionary<string, object>();
		dictionary["Argument/Record"] = record;
		if (context != null)
		{
			dictionary["Closure/Context"] = context;
		}
		MethodInfo method = typeof(IFieldTuple).GetMethod("get_Item", new Type[1] { typeof(int) });
		if (descriptor != null)
		{
			for (int i = 0; i < descriptor.Count; i++)
			{
				ITypeDescriptor type = descriptor[i].Type;
				MethodInfo bestValueGetter = TypeDescriptorExtensions.GetBestValueGetter(type, descriptor[i].CanBeNull);
				if (bestValueGetter != null)
				{
					MethodCallExpression expression = Expression.Call(record, method, Expression.Constant(i));
					UnaryExpression instance = Expression.TypeAs(expression, type.FieldType);
					MethodCallExpression value = Expression.Call(instance, bestValueGetter);
					if (!dictionary.ContainsKey(descriptor.Name(i)))
					{
						dictionary.Add(descriptor.Name(i), value);
					}
				}
				else
				{
					MethodCallExpression expression2 = Expression.Call(record, method, Expression.Constant(i));
					UnaryExpression value2 = Expression.TypeAs(expression2, type.FieldType);
					if (!dictionary.ContainsKey(descriptor.Name(i)))
					{
						dictionary.Add(descriptor.Name(i), value2);
					}
				}
			}
		}
		return dictionary;
	}

	private static Expression UnifyIfNecessary(Type returnType, Expression body)
	{
		if (returnType != body.Type)
		{
			try
			{
				body = Expression.Convert(body, returnType);
			}
			catch (InvalidOperationException)
			{
				string message = $"Cannot implicitly convert from expression type {GetTypeName(body.Type)} to field type {GetTypeName(returnType)}.";
				throw new ParseException(message, 0);
			}
		}
		return body;
	}

	internal static string GetTypeName(Type type)
	{
		if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
		{
			return type.GetGenericArguments()[0].Name;
		}
		return type.Name;
	}

	internal static MethodInfo GetPropertyGetterForFieldType(Type fieldType)
	{
		string text = fieldType.Name;
		if (text.StartsWith("I", StringComparison.Ordinal))
		{
			text = text.Substring(1);
		}
		if (text.EndsWith("Field", StringComparison.Ordinal))
		{
			text = text.Substring(0, text.Length - 5);
		}
		ITypeDescriptor type = TypeRegistry.Singleton.GetType((Uri)null, text);
		return TypeDescriptorExtensions.GetBestValueGetter(type, true);
	}

	public static void AttachEvaluatorExpressionContext(IEvaluatorExpressionContext evaluatorExpressionContext, Action<IFieldTuple, IUpdateableField> original)
	{
		object target = original.Target;
		FieldInfo field = target.GetType().GetField("context");
		ExpressionContext expressionContext = (ExpressionContext)field.GetValue(target);
		expressionContext.EvaluatorExpressionContext = evaluatorExpressionContext;
	}

	public static void AttachEvaluatorExpressionContext(IEvaluatorExpressionContext evaluatorExpressionContext, Func<IFieldTuple, bool?> original)
	{
		object target = original.Target;
		FieldInfo field = target.GetType().GetField("context");
		ExpressionContext expressionContext = (ExpressionContext)field.GetValue(target);
		expressionContext.EvaluatorExpressionContext = evaluatorExpressionContext;
	}

	public static void AttachEvaluatorExpressionContext(IEvaluatorExpressionContext evaluatorExpressionContext, Predicate<IFieldTuple> original)
	{
		object target = original.Target;
		FieldInfo field = target.GetType().GetField("context");
		ExpressionContext expressionContext = (ExpressionContext)field.GetValue(target);
		expressionContext.EvaluatorExpressionContext = evaluatorExpressionContext;
	}

	public static LambdaExpression BindPredicate(ParameterExpression[] parameters, Type resultType, string expression, FunctionRegistry functionRegistry, params object[] values)
	{
		return DynamicExpression.ParseLambda(parameters, resultType, expression, functionRegistry, values);
	}

	public static ParameterExpression CreateRecordParameter()
	{
		return Expression.Parameter(typeof(IFieldTuple), "Argument/Record");
	}
}
