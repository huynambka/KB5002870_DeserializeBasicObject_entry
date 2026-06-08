using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

[Operator("RefinerObfuscator")]
[Serializable]
public class RefinerObfuscatorOperator : TypedOperatorBase<RefinerObfuscatorOperator>, ITransformationBasedOperator
{
	internal const string DefaultSearchAppIdFieldName = "SearchApplicationId";

	private const string DefaultResultTableFieldName = "result";

	private const string DefaultTrimDataFieldName = "PluggableSecurityTrim";

	private const string PropertyNameTrimDataFieldName = "trimDataFieldName";

	private const string PropertyNameSearchServiceIdFieldName = "searchServiceIdFieldName";

	private const string DefaultRefinerCountThresholdPst = "5";

	private const string DefaultMode = "AlwaysIfTrimmers";

	private const string ResultTableCollectionName = "resultTableCollectionFieldName";

	private const string ThresholdPercentFieldName = "countThresholdPstOther";

	private const string ModeFieldName = "mode";

	[Property(Name = "searchServiceIdFieldName", DefaultValue = "SearchApplicationId")]
	public string SearchApplicationIdFieldName { get; set; }

	[Property(Name = "resultTableCollectionFieldName", DefaultValue = "result")]
	public string ResultTableCollectionFieldName { get; set; }

	[Property(Name = "countThresholdPstOther", DefaultValue = "5")]
	public string ThresholdPercent { get; set; }

	[Property(Name = "mode", DefaultValue = "AlwaysIfTrimmers")]
	public string Mode { get; set; }

	[Property(Name = "trimDataFieldName", DefaultValue = "PluggableSecurityTrim")]
	public string TrimDataFieldName { get; set; }

	public TransformationSpecification Specification { get; private set; }

	public RefinerObfuscatorOperator()
	{
		ResultTableCollectionFieldName = "result";
		ThresholdPercent = "5";
		SearchApplicationIdFieldName = "SearchApplicationId";
		Mode = "AlwaysIfTrimmers";
		TrimDataFieldName = "PluggableSecurityTrim";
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
