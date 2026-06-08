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

[Operator("UserIdExtractor", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, InputOutputRelation = InputOutputRelation.Identity)]
[Serializable]
public sealed class UserIdExtractorOperator : TypedOperatorBase<UserIdExtractorOperator>, ITransformationBasedOperator
{
	internal static readonly LogContext LogContext = new LogContext("[ UserIdExtractorOperator ] ");

	public TransformationSpecification Specification { get; private set; }

	[Property(Name = "actorGuidListFieldName", Role = "InputField")]
	public string ActorGuidListFieldName { get; set; }

	[Property(Name = "actorGuidTableOutputFieldName", DisplayName = "AADID Table Output field name")]
	public string ActorGuidTableOutputFieldName { get; set; }

	[Property(Name = "aadObjectIdProperty", DisplayName = "AADID ObjectID property")]
	public string AADObjectIdProperty { get; set; }

	[Property(Name = "tenantIdFieldName", Role = "InputField")]
	public string TenantIdFieldName { get; set; }

	[Property(Name = "indexSystemFieldName", Role = "InputField")]
	public string IndexSystemFieldName { get; set; }

	[Property(Name = "siteCollectionIdFieldName", Role = "InputField")]
	public string SiteCollectionIdFieldName { get; set; }

	[Property(Name = "generationIdFieldName", Role = "InputField")]
	public string GenerationIdFieldName { get; set; }

	[Property(Name = "timeoutFieldName", Role = "InputField")]
	public string TimeoutFieldName { get; set; }

	[Property(Name = "correlationIdFieldName", Role = "InputField")]
	public string CorrelationIdFieldName { get; set; }

	[Property(Name = "userNameProperty", Role = "InputField")]
	public string UserNameProperty { get; set; }

	[Property(Name = "accountNameProperty", Role = "InputField")]
	public string AccountNameProperty { get; set; }

	[Property(Name = "outputFieldName", DisplayName = "Output field name")]
	public string OutputFieldName { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidateActorGuidListField(ActorGuidListFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateSufficientRoutingConfiguration(TenantIdFieldName, IndexSystemFieldName, string.Empty, status);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateTenantIdField(TenantIdFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateSiteCollectionIdField(SiteCollectionIdFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateGenerationIdField(GenerationIdFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateTimeoutField(TimeoutFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateCorrelationIdField(CorrelationIdFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateIndexSystemFieldName(IndexSystemFieldName, status, base.SingleInput);
			Specification = new TransformationSpecification();
			Specification.AddAll(0, inputEdges[0].RecordSetType);
			Specification.AddOwn(OutputFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int64Type, canBeNull: false);
			Specification.AddOwn(ActorGuidTableOutputFieldName, (ITypeDescriptor)(object)BuiltInTypes.DictionaryType((ITypeDescriptor)(object)BuiltInTypes.GuidType, (ITypeDescriptor)(object)BuiltInTypes.Int64Type), canBeNull: false);
			status.SetSingleOutput(Specification.MakeOutputType());
		}
	}

	internal static void ValidateActorGuidListField(string actorGuidsListFieldName, OperatorStatus status, Edge queryInput)
	{
		if (Fields.IsFieldNameSet(actorGuidsListFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, actorGuidsListFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.GuidType), LogContext.Format("The specified ActorGuidListFieldname must exist in the input", new object[0]), string.Format(CultureInfo.InvariantCulture, "The ActorGuidList field must be of type {0}", new object[1] { BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.GuidType) }));
		}
	}
}
