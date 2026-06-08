using System;
using System.Collections.Generic;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("GloMloMerger", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, InputOutputRelation = InputOutputRelation.Identity)]
[Serializable]
public class GloMloMergerOperator : TypedOperatorBase<GloMloMergerOperator>, ITransformationBasedOperator
{
	internal static readonly LogContext LogContext = new LogContext("[ GloMloMergerOperator ] ");

	public TransformationSpecification Specification { get; private set; }

	[Property(Name = "tenantIdFieldName", Role = "InputField")]
	public string TenantIdFieldName { get; set; }

	[Property(Name = "regularEdgesFieldName", Role = "InputField")]
	public string RegularEdgesFieldName { get; set; }

	[Property(Name = "selfContainedEdgesFieldName", Role = "InputField")]
	public string SelfContainedEdgesFieldName { get; set; }

	[Property(Name = "selfContainedEdgesRanksFieldName", Role = "InputField")]
	public string SelfContainedEdgesRanksFieldName { get; set; }

	[Property(Name = "rowLimitFieldName", Role = "InputField")]
	public string RowLimitFieldName { get; set; }

	[Property(Name = "marsResultsFieldName", Role = "InputField")]
	public string MarsResultsFieldName { get; set; }

	[Property(Name = "selectPropertiesFieldName", Role = "InputField")]
	public string SelectPropertiesFieldName { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (status != null && inputEdges != null && ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			Specification = new TransformationSpecification();
			Specification.AddAll(0, inputEdges[0].RecordSetType);
			status.SetSingleOutput(Specification.MakeOutputType());
		}
	}
}
