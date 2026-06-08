using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Ceres.Evaluation.Operators.Graphs.Validation;

public abstract class AbstractGraphValidator : IGraphValidator
{
	private readonly IEnumerable<OperatorTriggeredValidatorAttribute> validationTriggers;

	private readonly bool isMandatory;

	public string Name { get; private set; }

	public bool IsFailFast { get; private set; }

	protected AbstractGraphValidator()
	{
		GraphValidatorAttribute graphValidatorAttribute = (GraphValidatorAttribute)GetType().GetCustomAttributes(typeof(GraphValidatorAttribute), inherit: true).FirstOrDefault();
		IsFailFast = graphValidatorAttribute.IsFailFast;
		Name = graphValidatorAttribute.Name;
		isMandatory = graphValidatorAttribute.IsMandatory;
		validationTriggers = GetTriggers();
	}

	public void ValidateGraph(GraphStatus status, OperatorGraph graph)
	{
		if (isMandatory || IsTriggered(graph))
		{
			status.CurrentValidator = this;
			DoValidateGraph(status, graph);
		}
	}

	private IEnumerable<OperatorTriggeredValidatorAttribute> GetTriggers()
	{
		Attribute[] customAttributes = Attribute.GetCustomAttributes(GetType(), typeof(OperatorTriggeredValidatorAttribute));
		return customAttributes.OfType<OperatorTriggeredValidatorAttribute>();
	}

	private bool IsTriggered(OperatorGraph graph)
	{
		if (!ValidationData.GetTriggeredValidators(graph).Contains(GetType()))
		{
			return validationTriggers.Any((OperatorTriggeredValidatorAttribute t) => t.IsTriggered(graph));
		}
		return true;
	}

	protected abstract void DoValidateGraph(GraphStatus status, OperatorGraph graph);
}
