using System.Reflection;
using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions;

public class ExtendedParameterInfo
{
	public ParameterInfo ParameterInfo { get; private set; }

	public StateVariableAttribute StateVariableAttribute { get; private set; }

	public EvaluatorContextVariableAttribute EvaluatorContextVariableAttribute { get; private set; }

	public FunctionParameterInfoAttribute ParameterInfoAttribute { get; private set; }

	public string Name
	{
		get
		{
			if (ParameterInfoAttribute != null && !string.IsNullOrEmpty(ParameterInfoAttribute.Name))
			{
				return ParameterInfoAttribute.Name;
			}
			if (ParameterInfo != null)
			{
				return ParameterInfo.Name;
			}
			return null;
		}
	}

	public string Description
	{
		get
		{
			if (ParameterInfoAttribute != null && !string.IsNullOrEmpty(ParameterInfoAttribute.Description))
			{
				return ParameterInfoAttribute.Name;
			}
			return null;
		}
	}

	public bool IsStateVariable => StateVariableAttribute != null;

	public bool IsEvaluatorContextVariable => EvaluatorContextVariableAttribute != null;

	internal ExtendedParameterInfo(ParameterInfo parameterInfo, StateVariableAttribute stateVariableAttribute, EvaluatorContextVariableAttribute evaluatorContextVariableAttribute, FunctionParameterInfoAttribute parameterInfoAttribute)
	{
		ParameterInfo = parameterInfo;
		StateVariableAttribute = stateVariableAttribute;
		ParameterInfoAttribute = parameterInfoAttribute;
		EvaluatorContextVariableAttribute = evaluatorContextVariableAttribute;
	}
}
