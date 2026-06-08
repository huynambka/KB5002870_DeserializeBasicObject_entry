using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

[Operator("ScopeFilterAdder", MinInputCount = 1, MaxInputCount = 1)]
[Serializable]
public class ScopeFilterAdderOperator : TypedOperatorBase<ScopeFilterAdderOperator>, ITransformationBasedOperator
{
	private TransformationSpecification transformation;

	[Property(Name = "queryTreeFieldName")]
	public string QueryTreeFieldName { get; set; }

	[Property(Name = "hiddenConstraintsFieldName")]
	public string HiddenConstraintsFieldName { get; set; }

	[Property(Name = "siteIdFieldName")]
	public string SiteIdFieldName { get; set; }

	public TransformationSpecification Specification => transformation;

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		ValidationUtils.ValidatePropertySet(status, QueryTreeFieldName, "queryTreeFieldName");
		ValidationUtils.ValidatePropertySet(status, HiddenConstraintsFieldName, "hiddenConstraintsFieldName");
		ValidationUtils.ValidatePropertySet(status, SiteIdFieldName, "siteIdFieldName");
		IRecordSetTypeDescriptor recordSetType = inputEdges[0].RecordSetType;
		transformation = new TransformationSpecification();
		transformation.AddAll(0, recordSetType);
		transformation.SetSortedPrefix(recordSetType.SortedPrefix);
		transformation.SetPrimaryKeys(recordSetType.PrimaryKeys);
		status.SetSingleOutput(transformation.MakeOutputType());
	}
}
