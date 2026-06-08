using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("AnchorTextQueryProperties", Description = "Query AnchorTextComplete properties")]
[Serializable]
public class AnchorTextQueryPropertiesOperator : TypedOperatorBase<AnchorTextQueryPropertiesOperator>
{
	[Property(Name = "anchortextCompleteFieldName", Description = "Specifies the name of the field used for anchortext complete match.", DisplayName = "Anchortext complete match field name", Role = "InputField")]
	public string AnchorTextCompleteField { get; set; }

	[Property(Name = "queryTreeFieldName", Description = "Specifies the name of the field used query text.", DisplayName = "QueryText field name", Role = "InputField")]
	public string QueryTreeField { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (status.Status != ValidationStatus.Error && ValidationUtils.ValidateInputFieldExists(status, AnchorTextCompleteField, inputEdges) && ValidationUtils.ValidateInputFieldExists(status, QueryTreeField, inputEdges))
		{
			status.SetSingleOutput(base.SingleInput.RecordSetType);
		}
	}
}
