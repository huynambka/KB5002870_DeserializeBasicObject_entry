using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

[Operator("SecurityTrimmerReduce")]
[Serializable]
public class SecurityTrimmerReduceOperator : TypedOperatorBase<SecurityTrimmerReduceOperator>, ITransformationBasedOperator
{
	internal const string DefaultSearchAppIdFieldName = "SearchApplicationId";

	internal const string DefaultRowsPerPageFieldName = "RowsPerPage";

	internal const string DefaultTrimOffsetFieldName = "TrimOffset";

	private const string PropertyNameSearchServiceIdFieldName = "searchServiceIdFieldName";

	private const string PropertyNameInputFieldName = "inputFieldName";

	private const string DefaultResultTableFieldName = "result";

	private const string ResultTableCollectionName = "resultTableCollectionFieldName";

	private const string PropertyNameRowsPerPageFieldName = "rowsPerPageFieldName";

	private const string PropertyNameTrimOffsetFieldName = "trimOffsetFieldName";

	[Property(Name = "searchServiceIdFieldName", DefaultValue = "SearchApplicationId")]
	public string SearchApplicationIdFieldName { get; set; }

	[Property(Name = "inputFieldName")]
	public string InputFieldName { get; set; }

	[Property(Name = "resultTableCollectionFieldName", DefaultValue = "result")]
	public string ResultTableCollectionFieldName { get; set; }

	[Property(Name = "rowsPerPageFieldName", DefaultValue = "RowsPerPage")]
	public string RowsPerPageFieldName { get; set; }

	[Property(Name = "trimOffsetFieldName", DefaultValue = "TrimOffset")]
	public string TrimOffsetFieldName { get; set; }

	public TransformationSpecification Specification { get; private set; }

	public SecurityTrimmerReduceOperator()
	{
		ResultTableCollectionFieldName = "result";
		SearchApplicationIdFieldName = "SearchApplicationId";
		RowsPerPageFieldName = "RowsPerPage";
		TrimOffsetFieldName = "TrimOffset";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			Specification = new TransformationSpecification();
			Specification.AddAll(0, inputEdges[0].RecordSetType, NameCollisionMode.SkipIfExisting);
			status.SetSingleOutput(Specification.MakeOutputType());
		}
	}
}
