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

[Operator("ActorSecurityTrimmer")]
[Serializable]
public class ActorSecurityTrimmerOperator : TypedOperatorBase<ActorSecurityTrimmerOperator>, ITransformationBasedOperator
{
	internal const string DefaultClaimSetFieldName = "docacl";

	internal static readonly LogContext LogContext = new LogContext("[ ActorSecurityTrimmerOperator ] ");

	public TransformationSpecification Specification { get; private set; }

	[Property(Name = "tenantIdFieldName", Role = "InputField")]
	public string TenantIdFieldName { get; set; }

	[Property(Name = "indexSystemFieldName", Role = "InputField")]
	public string IndexSystemFieldName { get; set; }

	[Property(Name = "generationIdFieldName", Role = "InputField")]
	public string GenerationIdFieldName { get; set; }

	[Property(Name = "timeoutFieldName", Role = "InputField")]
	public string TimeoutFieldName { get; set; }

	[Property(Name = "correlationIdFieldName", Role = "InputField")]
	public string CorrelationIdFieldName { get; set; }

	[Property(Name = "securityPreFilterTreeFieldName", Role = "InputField")]
	public string SecurityPreFilterTreeFieldName { get; set; }

	[Property(Name = "claimSetFieldName", Role = "InputField", DefaultValue = "docacl")]
	public string ClaimSetFieldName { get; set; }

	[Property(Name = "claimSetHashFieldName", Role = "InputField", DefaultValue = "docaclhash")]
	public string ClaimSetHashFieldName { get; set; }

	[Property(Name = "userIdFieldName", Role = "InputField")]
	public string UserIdFieldName { get; set; }

	[Property(Name = "actorIdsFieldName", DisplayName = "Actor ids field name")]
	public string ActorIdsFieldName { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (!ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			return;
		}
		BasicMarsLookupOperator<MarsLookupOperator>.ValidateSufficientRoutingConfiguration(TenantIdFieldName, IndexSystemFieldName, string.Empty, status);
		BasicMarsLookupOperator<MarsLookupOperator>.ValidateTenantIdField(TenantIdFieldName, status, base.SingleInput);
		BasicMarsLookupOperator<MarsLookupOperator>.ValidateGenerationIdField(GenerationIdFieldName, status, base.SingleInput);
		BasicMarsLookupOperator<MarsLookupOperator>.ValidateTimeoutField(TimeoutFieldName, status, base.SingleInput);
		BasicMarsLookupOperator<MarsLookupOperator>.ValidateCorrelationIdField(CorrelationIdFieldName, status, base.SingleInput);
		BasicMarsLookupOperator<MarsLookupOperator>.ValidateIndexSystemFieldName(IndexSystemFieldName, status, base.SingleInput);
		if (SecurityPreFilterTreeFieldName != null)
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateQueryTreeField(SecurityPreFilterTreeFieldName, status, base.SingleInput);
		}
		ValidateUserIdField(UserIdFieldName, status, base.SingleInput);
		ValidateActorIdsField(ActorIdsFieldName, status, base.SingleInput);
		ValidateClaimSetField(ClaimSetFieldName, status, base.SingleInput);
		ValidateClaimSetHashField(ClaimSetHashFieldName, status, base.SingleInput);
		if (status.Status == ValidationStatus.Ok)
		{
			int num = inputEdges[0].RecordSetType.RecordType.Position(ActorIdsFieldName);
			Specification = new TransformationSpecification();
			Specification.AddPrefix(0, inputEdges[0].RecordSetType, num);
			Specification.AddOwn(ActorIdsFieldName, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.Int64Type), canBeNull: false);
			for (int i = num + 1; i < inputEdges[0].RecordSetType.RecordType.Count; i++)
			{
				Specification.AddSubset(0, inputEdges[0].RecordSetType, i);
			}
			Specification.SetSortedPrefix(inputEdges[0].RecordSetType.SortedPrefix);
			Specification.SetPrimaryKeys(inputEdges[0].RecordSetType.PrimaryKeys);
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

	internal static void ValidateActorIdsField(string actorIdsFieldName, OperatorStatus status, Edge queryInput)
	{
		if (Fields.IsFieldNameSet(actorIdsFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, actorIdsFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.Int64Type), LogContext.Format("The specified ActorIdsFieldName must exist in the input", new object[0]), string.Format(CultureInfo.InvariantCulture, "The ActorIds field must be of type {0}", new object[1] { BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.Int64Type) }));
		}
	}

	internal static void ValidateClaimSetField(string claimSetFieldName, OperatorStatus status, Edge queryInput)
	{
		if (Fields.IsFieldNameSet(claimSetFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, claimSetFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.StringType, LogContext.Format("The specified claimSetFieldName must exist in the input", new object[0]), string.Format(CultureInfo.InvariantCulture, "The {0} field must be of type {1}", new object[2]
			{
				claimSetFieldName,
				BuiltInTypes.StringType
			}));
		}
	}

	internal static void ValidateClaimSetHashField(string claimSetHashFieldName, OperatorStatus status, Edge queryInput)
	{
		if (Fields.IsFieldNameSet(claimSetHashFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, claimSetHashFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.BlobType, LogContext.Format("The specified claimSetHashFieldName must exist in the input", new object[0]), string.Format(CultureInfo.InvariantCulture, "The {0} field must be of type {1}", new object[2]
			{
				claimSetHashFieldName,
				BuiltInTypes.BlobType
			}));
		}
	}
}
