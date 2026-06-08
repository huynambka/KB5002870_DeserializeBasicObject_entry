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

[Operator("SingleUserActor")]
[Serializable]
public class SingleUserActorOperator : TypedOperatorBase<SingleUserActorOperator>, ITransformationBasedOperator
{
	internal static readonly LogContext LogContext = new LogContext("[ SingleUserActorOperator ] ");

	public TransformationSpecification Specification { get; private set; }

	[Property(Name = "actorIdsListFieldName", Role = "InputField")]
	public string ActorIdsListFieldName { get; set; }

	[Property(Name = "userIdFieldName", Role = "InputField")]
	public string UserIdFieldName { get; set; }

	[Property(Name = "outputFieldName", DisplayName = "Output field name")]
	public string OutputFieldName { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidateActorIdsListField(ActorIdsListFieldName, status, base.SingleInput);
			ValidateUserIdField(UserIdFieldName, status, base.SingleInput);
			ValidationUtils.ValidatePropertySet(status, OutputFieldName, "outputFieldName");
			Specification = new TransformationSpecification();
			Specification.AddAll(0, inputEdges[0].RecordSetType);
			Specification.AddOwn(OutputFieldName, (ITypeDescriptor)(object)BuiltInTypes.BooleanType, canBeNull: false);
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

	internal static void ValidateActorIdsListField(string actorIdsListFieldName, OperatorStatus status, Edge queryInput)
	{
		if (Fields.IsFieldNameSet(actorIdsListFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, actorIdsListFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.Int64Type), LogContext.Format("The specified ActorIdsListFieldName must exist in the input", new object[0]), string.Format(CultureInfo.InvariantCulture, "The ActorIdsList field must be of type {0}", new object[1] { BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.Int64Type) }));
		}
	}
}
