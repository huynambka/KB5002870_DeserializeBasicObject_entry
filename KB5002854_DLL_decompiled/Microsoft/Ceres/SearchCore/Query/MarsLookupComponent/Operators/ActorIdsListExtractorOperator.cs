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

[Operator("ActorIdsListExtractor")]
[Serializable]
public class ActorIdsListExtractorOperator : TypedOperatorBase<ActorIdsListExtractorOperator>, ITransformationBasedOperator
{
	internal static readonly LogContext LogContext = new LogContext("[ ActorIdsListExtractorOperator ] ");

	public TransformationSpecification Specification { get; private set; }

	[Property(Name = "tenantIdFieldName", Role = "InputField")]
	public string TenantIdFieldName { get; set; }

	[Property(Name = "correlationIdFieldName", Role = "InputField")]
	public string CorrelationIdFieldName { get; set; }

	[Property(Name = "graphQueryTreeFieldName", Role = "InputField")]
	public string GraphQueryTreeFieldName { get; set; }

	[Property(Name = "userIdFieldName", Role = "InputField")]
	public string UserIdFieldName { get; set; }

	[Property(Name = "outputFieldName", DisplayName = "Output field name")]
	public string OutputFieldName { get; set; }

	[Property(Name = "actorGuidTableFieldName", Role = "InputField")]
	public string ActorGuidTableFieldName { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateTenantIdField(TenantIdFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateCorrelationIdField(CorrelationIdFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateQueryTreeField(GraphQueryTreeFieldName, status, base.SingleInput);
			ValidateUserIdField(UserIdFieldName, status, base.SingleInput);
			ValidateActorGuidTableField(ActorGuidTableFieldName, status, base.SingleInput);
			ValidationUtils.ValidatePropertySet(status, OutputFieldName, "outputFieldName");
			Specification = new TransformationSpecification();
			Specification.AddAll(0, inputEdges[0].RecordSetType);
			Specification.AddOwn(OutputFieldName, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.Int64Type), canBeNull: false);
			status.SetSingleOutput(Specification.MakeOutputType());
		}
	}

	internal static void ValidateUserIdField(string userIdFieldName, OperatorStatus status, Edge queryInput)
	{
		if (Fields.IsFieldNameSet(userIdFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, userIdFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.Int64Type, LogContext.Format("The specified UserIdFieldName must exist in the input", new object[0]), string.Format(CultureInfo.InvariantCulture, "The UserId field must be of type {0}", new object[1] { BuiltInTypes.Int64Type }));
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
