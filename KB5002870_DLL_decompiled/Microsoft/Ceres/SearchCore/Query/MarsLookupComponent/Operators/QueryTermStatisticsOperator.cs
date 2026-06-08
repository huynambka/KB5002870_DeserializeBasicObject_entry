using System;
using System.Collections.Generic;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;

[Operator("QueryTermStatistics", MaxInputCount = 1, MinInputCount = 1, MaxOutputCount = 1, MinOutputCount = 1)]
[Serializable]
public sealed class QueryTermStatisticsOperator : TypedOperatorBase<QueryTermStatisticsOperator>, ITransformationBasedOperator
{
	private const string DefaultOutputFieldName = "StatisticsBlobs";

	internal static readonly LogContext LogContext = new LogContext("[ QueryTermStatisticsOperator ] ");

	[Property(Name = "queryTreeFieldName", DefaultValue = "Query", Role = "InputField")]
	public string QueryTreeFieldName { get; set; }

	[Property(Name = "tenantIdFieldName", Role = "InputField")]
	public string TenantIdFieldName { get; set; }

	[Property(Name = "generationIdFieldName", Role = "InputField")]
	public string GenerationIdFieldName { get; set; }

	[Property(Name = "timeoutFieldname", Role = "InputField")]
	public string TimeoutFieldName { get; set; }

	[Property(Name = "correlationIdFieldName", Role = "InputField")]
	public string CorrelationIdFieldName { get; set; }

	[Property(Name = "indexSystemName")]
	public string IndexSystemName { get; set; }

	[Property(Name = "indexSystemFieldName")]
	public string IndexSystemFieldName { get; set; }

	[Property(Name = "statisticsBlobOutputField")]
	public string StatisticsBlobsOutputField { get; set; }

	[Property(Name = "rankingModelIdFieldName", Role = "InputField")]
	public string RankingModelIdFieldName { get; set; }

	[Property(Name = "queryAllFragments")]
	public bool QueryAllFragments { get; set; }

	public TransformationSpecification Specification
	{
		get
		{
			IRecordSetTypeDescriptor recordSetType = base.SingleInput.RecordSetType;
			TransformationSpecification transformationSpecification = new TransformationSpecification();
			transformationSpecification.AddAll(0, recordSetType);
			transformationSpecification.AddOwn(string.IsNullOrWhiteSpace(StatisticsBlobsOutputField) ? "StatisticsBlobs" : StatisticsBlobsOutputField, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.BlobType), canBeNull: false, NameCollisionMode.ReplaceExisting);
			return transformationSpecification;
		}
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		status.SetSingleOutput(ValidateAndTypeQueryOutput(status));
	}

	private IRecordSetTypeDescriptor ValidateAndTypeQueryOutput(OperatorStatus status)
	{
		Edge singleInput = base.SingleInput;
		BasicMarsLookupOperator<MarsLookupOperator>.ValidateSufficientRoutingConfiguration(TenantIdFieldName, IndexSystemFieldName, IndexSystemName, status);
		BasicMarsLookupOperator<MarsLookupOperator>.ValidateQueryTreeField(QueryTreeFieldName, status, singleInput);
		BasicMarsLookupOperator<MarsLookupOperator>.ValidateGenerationIdField(GenerationIdFieldName, status, singleInput);
		BasicMarsLookupOperator<MarsLookupOperator>.ValidateIndexSystemName(IndexSystemName, status, singleInput);
		BasicMarsLookupOperator<MarsLookupOperator>.ValidateIndexSystemFieldName(IndexSystemFieldName, status, singleInput);
		BasicMarsLookupOperator<MarsLookupOperator>.ValidateTenantIdField(TenantIdFieldName, status, singleInput);
		BasicMarsLookupOperator<MarsLookupOperator>.ValidateCorrelationIdField(CorrelationIdFieldName, status, singleInput);
		BasicMarsLookupOperator<MarsLookupOperator>.ValidateTimeoutField(TimeoutFieldName, status, singleInput);
		if (Fields.IsFieldNameSet(RankingModelIdFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, RankingModelIdFieldName, singleInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.StringType, $"Ranking model id field with name {RankingModelIdFieldName} does not exist in input", $"Ranking model id field with name {RankingModelIdFieldName} has the wrong field type. Expected {BuiltInTypes.StringType}");
		}
		if (!Fields.IsFieldNameSet(StatisticsBlobsOutputField))
		{
			status.AddWarning("Statistics blobs output field name not set, using default value: StatisticsBlobs", "StatisticsBlobsOutputField");
		}
		return Specification.MakeOutputType();
	}
}
