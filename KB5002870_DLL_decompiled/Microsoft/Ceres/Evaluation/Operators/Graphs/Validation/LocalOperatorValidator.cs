using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils.Collections;

namespace Microsoft.Ceres.Evaluation.Operators.Graphs.Validation;

[GraphValidator("LocalOperatorValidiation", IsMandatory = true)]
internal class LocalOperatorValidator : AbstractGraphValidator
{
	protected override void DoValidateGraph(GraphStatus status, OperatorGraph graph)
	{
		HashSet<OperatorBase> cleared = new HashSet<OperatorBase>();
		EnumerableHelper.ForEach<OperatorBase>(graph.Roots, (Action<OperatorBase>)delegate(OperatorBase op)
		{
			op.ClearValidationStatusCascading(cleared);
		});
		EnumerableHelper.ForEach<OperatorBase>(graph.Roots, (Action<OperatorBase>)delegate(OperatorBase op)
		{
			op.ValidateIfNotValidatedCascading();
		});
		status.Status = ((!graph.Operators.Any((OperatorBase op) => op.GetStatus() == ValidationStatus.Error)) ? ValidationStatus.Ok : ValidationStatus.Error);
		status.AddOperatorMessages(graph.Operators.SelectMany((OperatorBase op) => op.GetStatusMessages()));
	}
}
