using System;
using System.Collections.Generic;

namespace Microsoft.Ceres.Evaluation.Operators.Graphs.Validation;

[Serializable]
public class GlobalGraphStatusMessage : StatusMessage
{
	public IEnumerable<OperatorBase> InvolvedOperators { get; private set; }

	public string Reporter { get; private set; }

	protected internal GlobalGraphStatusMessage(IGraphValidator reporter, string message, Severity severity, IEnumerable<OperatorBase> involvedOperators)
		: base(message, severity)
	{
		Reporter = reporter.Name;
		InvolvedOperators = involvedOperators;
	}

	public override string ToString()
	{
		return string.Concat(base.Severity, ": (", Reporter, ") ", base.Message);
	}

	public static GlobalGraphStatusMessage Warning(IGraphValidator reporter, string message, IEnumerable<OperatorBase> involvedOperators)
	{
		return new GlobalGraphStatusMessage(reporter, message, Severity.Warning, involvedOperators);
	}

	public static GlobalGraphStatusMessage Error(IGraphValidator reporter, string message, IEnumerable<OperatorBase> involvedOperators)
	{
		return new GlobalGraphStatusMessage(reporter, message, Severity.Error, involvedOperators);
	}
}
