using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;

[Operator("GraphLookup", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, InputOutputRelation = InputOutputRelation.Identity)]
[Serializable]
public sealed class GraphLookupOperator : TypedOperatorBase<GraphLookupOperator>, ITransformationBasedOperator
{
	internal static readonly LogContext LogContext = new LogContext("[ GraphLookupOperator ] ");

	public TransformationSpecification Specification { get; private set; }

	[Property(Name = "tenantIdFieldName", Role = "InputField")]
	public string TenantIdFieldName { get; set; }

	[Property(Name = "rowLimitFieldName", Role = "InputField")]
	public string RowLimitFieldName { get; set; }

	[Property(Name = "indexSystemField", Role = "InputField")]
	public string IndexSystemFieldName { get; set; }

	[Property(Name = "siteCollectionIdFieldName")]
	public string SiteCollectionIdFieldName { get; set; }

	[Property(Name = "generationIdFieldName", Role = "InputField")]
	public string GenerationIdFieldName { get; set; }

	[Property(Name = "correlationIdFieldName", Role = "InputField")]
	public string CorrelationIdFieldName { get; set; }

	[Property(Name = "queryTreeFieldName", Role = "InputField")]
	public string QueryTreeFieldName { get; set; }

	[Property(Name = "graphQueryFieldName", Role = "InputField")]
	public string GraphQueryFieldName { get; set; }

	[Property(Name = "graphQueryTreeFieldName", Role = "InputField")]
	public string GraphQueryTreeFieldName { get; set; }

	[Property(Name = "timeoutFieldName", Role = "InputField")]
	public string TimeoutFieldName { get; set; }

	[Property(Name = "userIdFieldName", Role = "InputField")]
	public string UserIdFieldName { get; set; }

	[Property(Name = "validActorIdsFieldName", Role = "InputField")]
	public string ValidActorIdsFieldName { get; set; }

	[Property(Name = "graphRankingModelFieldName", Role = "InputField")]
	public string GraphRankingModelFieldName { get; set; }

	[Property(Name = "graphRestrictionModeFieldName", Role = "InputField")]
	public string GraphRestrictionModeFieldName { get; set; }

	[Property(Name = "regularEdgesOutputFieldName", DisplayName = "Regular Edges Output field name")]
	public string RegularEdgesOutputFieldName { get; set; }

	[Property(Name = "selfContainedEdgesOutputFieldName", DisplayName = "Self contained Edges Output field name")]
	public string SelfContainedEdgesOutputFieldName { get; set; }

	[Property(Name = "selfContainedEdgesRanksOutputFieldName", DisplayName = "Self contained Edges' Ranks Output field name")]
	public string SelfContainedEdgesRanksOutputFieldName { get; set; }

	[Property(Name = "actorGuidTableFieldName", Role = "InputField")]
	public string ActorGuidTableFieldName { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (inputEdges != null && status != null && ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateSufficientRoutingConfiguration(TenantIdFieldName, string.Empty, string.Empty, status);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateTenantIdField(TenantIdFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateSiteCollectionIdField(SiteCollectionIdFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateGenerationIdField(GenerationIdFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateCorrelationIdField(CorrelationIdFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateQueryTreeField(GraphQueryTreeFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateQueryTreeField(QueryTreeFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateTimeoutField(TimeoutFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateIndexSystemFieldName(IndexSystemFieldName, status, base.SingleInput);
			ValidateGraphQuery(GraphQueryFieldName, status, base.SingleInput);
			ValidateRowLimitField(RowLimitFieldName, status, base.SingleInput);
			ValidateUserIdField(UserIdFieldName, status, base.SingleInput);
			ValidateValidActorIdsField(ValidActorIdsFieldName, status, base.SingleInput);
			ValidateGraphRankingModelField(GraphRankingModelFieldName, status, base.SingleInput);
			ValidateGraphRestrictionMode(GraphRestrictionModeFieldName, status, base.SingleInput);
			ValidateActorGuidTableField(ActorGuidTableFieldName, status, base.SingleInput);
			Specification = new TransformationSpecification();
			Specification.AddAll(0, inputEdges[0].RecordSetType);
			Specification.AddOwn(RegularEdgesOutputFieldName, (ITypeDescriptor)(object)BuiltInTypes.BlobType, canBeNull: false);
			Specification.AddOwn(SelfContainedEdgesOutputFieldName, (ITypeDescriptor)(object)BuiltInTypes.BlobType, canBeNull: false);
			Specification.AddOwn(SelfContainedEdgesRanksOutputFieldName, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.DoubleType), canBeNull: false);
			status.SetSingleOutput(Specification.MakeOutputType());
		}
	}

	internal static void ValidateGraphQuery(string graphQueryFieldName, OperatorStatus status, Edge queryInput)
	{
		if (Fields.IsFieldNameSet(graphQueryFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, graphQueryFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.StringType, LogContext.Format("The specified graphQueryFieldName must exist in the input", new object[0]), string.Format(CultureInfo.InvariantCulture, "The graphQueryFieldName must be of type {0}", new object[1] { BuiltInTypes.StringType }));
		}
	}

	internal static void ValidateRowLimitField(string rowLimitFieldName, OperatorStatus status, Edge queryInput)
	{
		if (Fields.IsFieldNameSet(rowLimitFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, rowLimitFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.Int32Type, LogContext.Format("The specified RowLimitFieldName must exist in the input", new object[0]), string.Format(CultureInfo.InvariantCulture, "The Row Limit field must be of type {0}", new object[1] { BuiltInTypes.Int32Type }));
		}
	}

	internal static void ValidateUserIdField(string userIdFieldName, OperatorStatus status, Edge queryInput)
	{
		if (Fields.IsFieldNameSet(userIdFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, userIdFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.Int64Type, LogContext.Format("The specified UserIdFieldName must exist in the input", new object[0]), string.Format(CultureInfo.InvariantCulture, "The UserId field must be of type {0}", new object[1] { BuiltInTypes.Int64Type }));
		}
	}

	internal static void ValidateValidActorIdsField(string validActorIdsFieldName, OperatorStatus status, Edge queryInput)
	{
		if (Fields.IsFieldNameSet(validActorIdsFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, validActorIdsFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.Int64Type), LogContext.Format("The specified validActorIdsFieldName must exist in the input", new object[0]), string.Format(CultureInfo.InvariantCulture, "The validActorIds field must be of type {0}", new object[1] { BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.Int64Type) }));
		}
	}

	internal static void ValidateGraphRankingModelField(string graphRankingModelFieldName, OperatorStatus status, Edge queryInput)
	{
		if (Fields.IsFieldNameSet(graphRankingModelFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, graphRankingModelFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.StringType, LogContext.Format("The specified graphRankingModelFieldName must exist in the input", new object[0]), string.Format(CultureInfo.InvariantCulture, "The GraphRankingModel field must be of type {0}", new object[1] { BuiltInTypes.StringType }));
		}
	}

	internal static void ValidateGraphRestrictionMode(string graphRestrictionModeFieldName, OperatorStatus status, Edge queryInput)
	{
		if (Fields.IsFieldNameSet(graphRestrictionModeFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, graphRestrictionModeFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.StringType, LogContext.Format("The specified graphRestrictionModeFieldName must exist in the input", new object[0]), string.Format(CultureInfo.InvariantCulture, "The GraphRestrictionMode field must be of type {0}", new object[1] { BuiltInTypes.StringType }));
		}
	}

	internal static void ValidateActorGuidTableField(string actorGuidTableFieldName, OperatorStatus status, Edge queryInput)
	{
		if (Fields.IsFieldNameSet(actorGuidTableFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, actorGuidTableFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.DictionaryType((ITypeDescriptor)(object)BuiltInTypes.GuidType, (ITypeDescriptor)(object)BuiltInTypes.Int64Type), LogContext.Format("The specified ActorGuidTableFieldName must exist in the input", new object[0]), string.Format(CultureInfo.InvariantCulture, "The ActorGuidTable field must be of type {0}", new object[1] { BuiltInTypes.DictionaryType((ITypeDescriptor)(object)BuiltInTypes.GuidType, (ITypeDescriptor)(object)BuiltInTypes.Int64Type) }));
		}
	}
}
