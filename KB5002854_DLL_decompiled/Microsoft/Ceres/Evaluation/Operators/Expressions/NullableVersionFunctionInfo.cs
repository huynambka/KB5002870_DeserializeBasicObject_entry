using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions;

internal class NullableVersionFunctionInfo : FunctionInfo
{
	private sealed class ModifiedParameterInfo : ParameterInfo
	{
		private readonly ParameterInfo original;

		private readonly Type modifiedType;

		public override string Name => original.Name;

		public override Type ParameterType => modifiedType;

		internal ModifiedParameterInfo(ParameterInfo original)
		{
			this.original = original;
			if (original.ParameterType.IsPrimitive)
			{
				modifiedType = CreateNullableVersion(original.ParameterType);
			}
			else
			{
				modifiedType = original.ParameterType;
			}
		}
	}

	private readonly ExtendedParameterInfo[] extendedParameterInfos;

	private readonly ParameterInfo[] parametersWithoutStateVariable;

	internal override ParameterInfo[] ParametersWithoutStateVariable => parametersWithoutStateVariable;

	private static Type CreateNullableVersion(Type original)
	{
		if (original == typeof(int))
		{
			return typeof(int?);
		}
		if (original == typeof(short))
		{
			return typeof(short?);
		}
		if (original == typeof(bool))
		{
			return typeof(bool?);
		}
		if (original == typeof(byte))
		{
			return typeof(byte?);
		}
		if (original == typeof(sbyte))
		{
			return typeof(sbyte?);
		}
		if (original == typeof(long))
		{
			return typeof(long?);
		}
		if (original == typeof(char))
		{
			return typeof(char?);
		}
		if (original == typeof(double))
		{
			return typeof(double?);
		}
		if (original == typeof(float))
		{
			return typeof(float?);
		}
		return original;
	}

	internal NullableVersionFunctionInfo(FunctionInfo basicVersion)
		: base(basicVersion.MethodInfo, basicVersion.FunctionInfoAttribute, (basicVersion.GroupsAttributes == null) ? null : basicVersion.GroupsAttributes.ToArray(), basicVersion.EnclosingType)
	{
		ParameterInfo[] parameters = base.MethodInfo.GetParameters();
		extendedParameterInfos = new ExtendedParameterInfo[parameters.Length];
		int num = 0;
		ParameterInfo[] array = parameters;
		foreach (ParameterInfo parameterInfo in array)
		{
			StateVariableAttribute stateVariableAttribute = (StateVariableAttribute)parameterInfo.GetCustomAttributes(typeof(StateVariableAttribute), inherit: false).FirstOrDefault();
			EvaluatorContextVariableAttribute evaluatorContextVariableAttribute = (EvaluatorContextVariableAttribute)parameterInfo.GetCustomAttributes(typeof(EvaluatorContextVariableAttribute), inherit: false).FirstOrDefault();
			FunctionParameterInfoAttribute parameterInfoAttribute = (FunctionParameterInfoAttribute)parameterInfo.GetCustomAttributes(typeof(FunctionParameterInfoAttribute), inherit: false).FirstOrDefault();
			if (parameterInfo.ParameterType.IsPrimitive)
			{
				extendedParameterInfos[num] = new ExtendedParameterInfo(new ModifiedParameterInfo(parameterInfo), stateVariableAttribute, evaluatorContextVariableAttribute, parameterInfoAttribute);
			}
			else
			{
				extendedParameterInfos[num] = new ExtendedParameterInfo(parameterInfo, stateVariableAttribute, evaluatorContextVariableAttribute, parameterInfoAttribute);
			}
			num++;
			if (stateVariableAttribute != null)
			{
				base.HasStateVariable = true;
			}
			if (evaluatorContextVariableAttribute != null)
			{
				base.HasEvaluatorContextVariable = true;
			}
		}
		if (base.HasStateVariable || base.HasEvaluatorContextVariable)
		{
			parametersWithoutStateVariable = new ParameterInfo[extendedParameterInfos.Count() - (base.HasStateVariable ? 1 : 0) - (base.HasEvaluatorContextVariable ? 1 : 0)];
		}
		else
		{
			parametersWithoutStateVariable = new ParameterInfo[extendedParameterInfos.Count()];
		}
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

	internal override Expression CreateCallExpression(Expression[] args, IDictionary<string, object> externals)
	{
		int num = 0;
		bool flag = true;
		foreach (Expression expression in args)
		{
			if (expression is ConstantExpression || externals.Values.Contains(expression) || num == base.StateVariablePosition)
			{
				num++;
				continue;
			}
			flag = false;
			break;
		}
		if (!flag)
		{
			return Expression.Invoke(CreateLambdaExpression(args, externals), args);
		}
		Expression expression2 = null;
		Expression[] array = new Expression[args.Length];
		num = 0;
		foreach (Expression expression3 in args)
		{
			if (!base.MethodInfo.GetParameters()[MapPositionWithStateVariable(num)].ParameterType.IsPrimitive)
			{
				array[num] = args[num];
				num++;
				continue;
			}
			if (expression3.Type.IsPrimitive)
			{
				array[num] = args[num];
				num++;
				continue;
			}
			Expression expression4 = ExpressionParser.GenerateNullTest(expression3);
			expression2 = ((expression2 != null) ? Expression.OrElse(expression2, expression4) : expression4);
			array[num] = Expression.Property(args[num], "Value");
			num++;
		}
		if (expression2 == null)
		{
			return FixReturnType(Expression.Call(base.MethodInfo, args), args);
		}
		Type type = CreateNullableVersion(GetCalculatedReturnType(args)) ?? CreateNullableVersion(base.MethodInfo.ReturnType);
		Expression expression5 = CreateLazyCallIfNeeded(array, externals);
		return Expression.Condition(expression2, Expression.Convert(Expression.Constant(null), type), Expression.Convert(expression5, type));
	}

	private LambdaExpression CreateLambdaExpression(Expression[] args, IDictionary<string, object> externals)
	{
		Expression expression = null;
		Expression[] array = new Expression[args.Length];
		int num = 0;
		ParameterExpression[] array2 = new ParameterExpression[args.Length];
		foreach (Expression expression2 in args)
		{
			ParameterInfo parameterInfo = extendedParameterInfos[num].ParameterInfo;
			if (parameterInfo is ModifiedParameterInfo modifiedParameterInfo && !expression2.Type.IsPrimitive)
			{
				ParameterExpression parameterExpression = (array2[num] = Expression.Parameter(modifiedParameterInfo.ParameterType, modifiedParameterInfo.Name));
				Expression expression3 = Expression.Equal(parameterExpression, Expression.Constant(null));
				expression = ((expression != null) ? Expression.OrElse(expression3, expression) : expression3);
				array[num] = Expression.Property(parameterExpression, "Value");
			}
			else
			{
				array2[num] = Expression.Parameter(extendedParameterInfos[num].ParameterInfo.ParameterType, extendedParameterInfos[num].ParameterInfo.Name);
				array[num] = array2[num];
			}
			num++;
		}
		Type type = CreateNullableVersion(GetCalculatedReturnType(args)) ?? CreateNullableVersion(base.MethodInfo.ReturnType);
		Expression expression4 = CreateLazyCallIfNeeded(array, externals);
		expression4 = Expression.Convert(expression4, type);
		if (expression == null)
		{
			return Expression.Lambda(expression4, array2);
		}
		Expression ifTrue = Expression.Convert(Expression.Constant(null), type);
		Expression body = Expression.Condition(expression, ifTrue, expression4);
		return Expression.Lambda(body, array2);
	}
}
