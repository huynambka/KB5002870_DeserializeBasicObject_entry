using System;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.Evaluation.Operators;

[Serializable]
public class OperatorStatusMessage : PlugInStatusMessage
{
	public new OperatorBase Reporter { get; private set; }

	public OperatorBase InvolvedInput { get; set; }

	private OperatorStatusMessage(OperatorBase op, string message, Severity severity, string involvedProperty, OperatorBase involvedInput)
		: base(op, message, severity, involvedProperty)
	{
		Reporter = op;
		InvolvedInput = involvedInput;
	}

	internal OperatorStatusMessage(OperatorBase op, PlugInStatusMessage forCopying)
		: base(op, forCopying.Message, forCopying.Severity, forCopying.InvolvedProperty)
	{
		Reporter = op;
		InvolvedInput = null;
	}

	public static OperatorStatusMessage Warning(OperatorBase op, string message, string involvedProperty, OperatorBase involvedInput)
	{
		return new OperatorStatusMessage(op, message, Severity.Warning, involvedProperty, involvedInput);
	}

	public static OperatorStatusMessage Error(OperatorBase op, string message, string involvedProperty, OperatorBase involvedInput)
	{
		return new OperatorStatusMessage(op, message, Severity.Error, involvedProperty, involvedInput);
	}
}
