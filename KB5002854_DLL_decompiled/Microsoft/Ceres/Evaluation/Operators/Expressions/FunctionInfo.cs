using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions;

internal class FunctionInfo
{
	private readonly ExtendedParameterInfo[] extendedParameterInfos;

	private readonly ParameterInfo[] parametersWithoutStateVariable;

	private MethodInfo returnTypeHelperMethod;

	private bool IsLazy { get; set; }

	internal virtual ParameterInfo[] ParametersWithoutStateVariable => parametersWithoutStateVariable;

	internal MethodInfo MethodInfo { get; private set; }

	internal bool HasStateVariable { get; set; }

	internal bool HasEvaluatorContextVariable { get; set; }

	internal Type EnclosingType { get; private set; }

	private MethodInfo LazyMethod { get; set; }

	internal FunctionInfoAttribute FunctionInfoAttribute { get; private set; }

	internal IEnumerable<GroupsAttribute> GroupsAttributes { get; private set; }

	internal ExtendedParameterInfo StateVariable { get; private set; }

	internal ExtendedParameterInfo EvaluatorContextVariable { get; private set; }

	internal int StateVariablePosition { get; private set; }

	internal int EvaluatorContextVariablePosition { get; private set; }

	internal IEnumerable<ExtendedParameterInfo> ExtendedParameterInfo => extendedParameterInfos;

	internal FunctionInfo(MethodInfo methodInfo, FunctionInfoAttribute functionInfoAttribute, GroupsAttribute[] groupsAttributes, Type type)
	{
		MethodInfo = methodInfo;
		FunctionInfoAttribute = functionInfoAttribute;
		GroupsAttributes = groupsAttributes;
		EnclosingType = type;
		InitializeReturnTypeHelper();
		SetLazy();
		ParameterInfo[] parameters = methodInfo.GetParameters();
		extendedParameterInfos = new ExtendedParameterInfo[parameters.Length];
		int num = 0;
		ParameterInfo[] array = parameters;
		foreach (ParameterInfo parameterInfo in array)
		{
			StateVariableAttribute stateVariableAttribute = (StateVariableAttribute)parameterInfo.GetCustomAttributes(typeof(StateVariableAttribute), inherit: false).FirstOrDefault();
			EvaluatorContextVariableAttribute evaluatorContextVariableAttribute = (EvaluatorContextVariableAttribute)parameterInfo.GetCustomAttributes(typeof(EvaluatorContextVariableAttribute), inherit: false).FirstOrDefault();
			FunctionParameterInfoAttribute parameterInfoAttribute = (FunctionParameterInfoAttribute)parameterInfo.GetCustomAttributes(typeof(FunctionParameterInfoAttribute), inherit: false).FirstOrDefault();
			extendedParameterInfos[num] = new ExtendedParameterInfo(parameterInfo, stateVariableAttribute, evaluatorContextVariableAttribute, parameterInfoAttribute);
			if (stateVariableAttribute != null)
			{
				if (HasStateVariable)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Cannot register function {0} defined in type {1}. Only one state variable is allowed per function.", new object[2] { methodInfo.Name, methodInfo.DeclaringType }));
				}
				HasStateVariable = true;
				StateVariablePosition = num;
				StateVariable = extendedParameterInfos[num];
			}
			if (evaluatorContextVariableAttribute != null)
			{
				if (HasEvaluatorContextVariable)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Cannot register function {0} defined in type {1}. Only one evaluator context variable is allowed per function.", new object[2] { methodInfo.Name, methodInfo.DeclaringType }));
				}
				HasEvaluatorContextVariable = true;
				EvaluatorContextVariablePosition = num;
				EvaluatorContextVariable = extendedParameterInfos[num];
			}
			num++;
		}
		if (HasStateVariable || HasEvaluatorContextVariable)
		{
			parametersWithoutStateVariable = new ParameterInfo[extendedParameterInfos.Count() - (HasEvaluatorContextVariable ? 1 : 0) - (HasStateVariable ? 1 : 0)];
			int num2 = 0;
			ExtendedParameterInfo[] array2 = extendedParameterInfos;
			foreach (ExtendedParameterInfo extendedParameterInfo in array2)
			{
				if (!extendedParameterInfo.IsStateVariable && !extendedParameterInfo.IsEvaluatorContextVariable)
				{
					parametersWithoutStateVariable[num2] = extendedParameterInfo.ParameterInfo;
					num2++;
				}
			}
		}
		else
		{
			parametersWithoutStateVariable = parameters;
		}
	}

	private void InitializeReturnTypeHelper()
	{
		ReturnTypeHelperAttribute returnTypeHelperAttribute = (ReturnTypeHelperAttribute)MethodInfo.GetCustomAttributes(typeof(ReturnTypeHelperAttribute), inherit: false).FirstOrDefault();
		if (returnTypeHelperAttribute != null)
		{
			returnTypeHelperMethod = EnclosingType.GetMethod(returnTypeHelperAttribute.ReturnHelper);
		}
	}

	private void SetLazy()
	{
		object obj = MethodInfo.GetCustomAttributes(typeof(LazyEvaluateArgumentsAttribute), inherit: false).FirstOrDefault();
		IsLazy = obj != null;
		if (!IsLazy)
		{
			return;
		}
		Type[] array = new Type[MethodInfo.GetParameters().Length + 1];
		array[0] = typeof(IFieldTuple);
		for (int i = 0; i < MethodInfo.GetParameters().Length; i++)
		{
			if (HasStateVariable && i == StateVariablePosition)
			{
				array[i + 1] = MethodInfo.GetParameters()[i].GetType();
			}
			else
			{
				array[i + 1] = typeof(Func<IFieldTuple, object>);
			}
		}
		LazyMethod = EnclosingType.GetMethod(MethodInfo.Name, array);
	}

	protected Expression FixReturnType(MethodCallExpression expression, Expression[] args)
	{
		Type calculatedReturnType = GetCalculatedReturnType(args);
		if (calculatedReturnType != null)
		{
			return Expression.Convert(expression, calculatedReturnType);
		}
		return expression;
	}

	protected Expression[] CreateLazyArguments(Expression[] args, ParameterExpression record)
	{
		Expression[] array = new Expression[args.Length + 1];
		array[0] = record;
		for (int i = 0; i < args.Length; i++)
		{
			if (HasStateVariable && i == StateVariablePosition)
			{
				array[i] = args[i];
				continue;
			}
			Expression<Func<IFieldTuple, object>> expression = Expression.Lambda<Func<IFieldTuple, object>>(Expression.Convert(args[i], typeof(object)), new ParameterExpression[1] { record });
			Func<IFieldTuple, object> value = expression.Compile();
			array[i + 1] = Expression.Constant(value);
		}
		return array;
	}

	protected Type GetCalculatedReturnType(Expression[] args)
	{
		if (returnTypeHelperMethod != null)
		{
			return (Type)returnTypeHelperMethod.Invoke(null, new object[1] { args });
		}
		return null;
	}

	internal bool IsApplicable(Expression[] args, Func<Expression, Type, bool, Expression> expressionPromoter)
	{
		if (!HasStateVariable && !HasEvaluatorContextVariable)
		{
			if (extendedParameterInfos.Length != args.Length)
			{
				return false;
			}
		}
		else if (parametersWithoutStateVariable.Length != args.Length)
		{
			return false;
		}
		Type[] array = null;
		if (MethodInfo.IsGenericMethod)
		{
			array = GetTypeParameters(args.Select((Expression e) => e.Type).ToArray());
		}
		for (int num = 0; num < args.Length; num++)
		{
			ParameterInfo parameterInfo = ParametersWithoutStateVariable[num];
			if (parameterInfo.IsOut)
			{
				return false;
			}
			Type type = parameterInfo.ParameterType;
			if (MethodInfo.IsGenericMethod && parameterInfo.ParameterType.IsGenericType)
			{
				Type[] array2 = new Type[type.GetGenericArguments().Length];
				for (int num2 = 0; num2 < array2.Length; num2++)
				{
					array2[num2] = type.GetGenericArguments()[num2];
					if (parameterInfo.ParameterType.GetGenericArguments()[num2].IsGenericParameter)
					{
						array2[num2] = array[parameterInfo.ParameterType.GetGenericArguments()[num2].GenericParameterPosition];
					}
					if (array2[num2] == null)
					{
						return false;
					}
				}
				type = type.GetGenericTypeDefinition().MakeGenericType(array2);
			}
			else if (MethodInfo.IsGenericMethod && parameterInfo.ParameterType.IsGenericParameter)
			{
				type = array[parameterInfo.ParameterType.GenericParameterPosition];
			}
			Expression expression = expressionPromoter(args[num], type, arg3: false);
			if (expression == null)
			{
				return false;
			}
		}
		return true;
	}

	protected Expression CreateLazyCallIfNeeded(Expression[] args, IDictionary<string, object> externals)
	{
		Expression[] arguments = ConvertArgsIfNeeded(MethodInfo, args);
		if (!IsLazy)
		{
			MethodCallExpression expression;
			if (MethodInfo.IsGenericMethod)
			{
				Type[] argumentTypes = args.Select((Expression a) => a.Type).ToArray();
				expression = Expression.Call(MethodInfo.DeclaringType, MethodInfo.Name, GetTypeParameters(argumentTypes), arguments);
			}
			else
			{
				expression = Expression.Call(MethodInfo, arguments);
			}
			return FixReturnType(expression, args);
		}
		return FixReturnType(Expression.Call(LazyMethod, CreateLazyArguments(args, (ParameterExpression)externals["Argument/Record"])), args);
	}

	private static Expression[] ConvertArgsIfNeeded(MethodInfo method, Expression[] args)
	{
		Expression[] array = new Expression[args.Length];
		for (int i = 0; i < args.Length; i++)
		{
			array[i] = args[i];
			if (method.GetParameters()[i].ParameterType == typeof(object))
			{
				if (!ExpressionParser.IsNullableType(args[i].Type) && args[i].Type.IsValueType)
				{
					args[i] = Expression.Convert(args[i], typeof(Nullable<>).MakeGenericType(args[i].Type));
				}
				if (ExpressionParser.IsNullableType(args[i].Type) || args[i].Type.IsPrimitive)
				{
					array[i] = Expression.Convert(args[i], typeof(object));
				}
			}
		}
		return array;
	}

	internal Type[] GetTypeParameters(Type[] argumentTypes)
	{
		Type[] array = new Type[MethodInfo.GetGenericArguments().Length];
		for (int i = 0; i < argumentTypes.Length; i++)
		{
			Type parameterType = parametersWithoutStateVariable[i].ParameterType;
			if (parameterType.IsGenericType)
			{
				Type[] genericArguments = parameterType.GetGenericArguments();
				Type[] genericArguments2 = argumentTypes[i].GetGenericArguments();
				for (int j = 0; j < genericArguments.Length; j++)
				{
					if (genericArguments[j].IsGenericParameter)
					{
						int genericParameterPosition = genericArguments[j].GenericParameterPosition;
						Type type = ((genericArguments2.Length > j) ? genericArguments2[j] : null);
						if (array[genericParameterPosition] != null && array[genericParameterPosition] != genericArguments2[j])
						{
							throw new ParseException("Conflicting arguments");
						}
						array[genericParameterPosition] = type;
					}
				}
			}
			else
			{
				if (!parameterType.IsGenericParameter)
				{
					continue;
				}
				int genericParameterPosition2 = parameterType.GenericParameterPosition;
				if (array[genericParameterPosition2] != null && array[genericParameterPosition2] != argumentTypes[i])
				{
					Type type2 = (ExpressionParser.IsNullableType(array[genericParameterPosition2]) ? ExpressionParser.GetNonNullableType(array[genericParameterPosition2]) : array[genericParameterPosition2]);
					Type type3 = (ExpressionParser.IsNullableType(argumentTypes[i]) ? ExpressionParser.GetNonNullableType(argumentTypes[i]) : argumentTypes[i]);
					if (!(type2 == type3))
					{
						string message = $"Conflicting type arguments {ExpressionParser.GetTypeName(array[genericParameterPosition2])} and {ExpressionParser.GetTypeName(argumentTypes[i])} for function {MethodInfo.Name}";
						throw new ParseException(message);
					}
					array[genericParameterPosition2] = (ExpressionParser.IsNullableType(argumentTypes[i]) ? argumentTypes[i] : array[genericParameterPosition2]);
				}
				else
				{
					array[genericParameterPosition2] = argumentTypes[i];
				}
			}
		}
		return array;
	}

	internal virtual Expression CreateCallExpression(Expression[] args, IDictionary<string, object> externals)
	{
		return CreateLazyCallIfNeeded(args, externals);
	}

	protected int MapPositionWithStateVariable(int pos)
	{
		if (!HasStateVariable)
		{
			return pos;
		}
		if (pos >= StateVariablePosition)
		{
			return pos + 1;
		}
		return pos;
	}
}
