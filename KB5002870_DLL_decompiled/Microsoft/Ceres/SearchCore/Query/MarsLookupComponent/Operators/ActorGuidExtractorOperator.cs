using System;
using System.Collections.Generic;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;

[Operator("ActorGuidExtractor")]
[Serializable]
public class ActorGuidExtractorOperator : TypedOperatorBase<ActorGuidExtractorOperator>, ITransformationBasedOperator
{
	internal static readonly LogContext LogContext = new LogContext("[ ActorGuidExtractorOperator ] ");

	public TransformationSpecification Specification { get; private set; }

	[Property(Name = "tenantIdFieldName", Role = "InputField")]
	public string TenantIdFieldName { get; set; }

	[Property(Name = "correlationIdFieldName", Role = "InputField")]
	public string CorrelationIdFieldName { get; set; }

	[Property(Name = "graphQueryTreeFieldName", Role = "InputField")]
	public string GraphQueryTreeFieldName { get; set; }

	[Property(Name = "outputFieldName", DisplayName = "Output field name")]
	public string OutputFieldName { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateTenantIdField(TenantIdFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateCorrelationIdField(CorrelationIdFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateQueryTreeField(GraphQueryTreeFieldName, status, base.SingleInput);
			ValidationUtils.ValidatePropertySet(status, OutputFieldName, "outputFieldName");
			Specification = new TransformationSpecification();
			Specification.AddAll(0, inputEdges[0].RecordSetType);
			Specification.AddOwn(OutputFieldName, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.GuidType), canBeNull: false);
			status.SetSingleOutput(Specification.MakeOutputType());
		}
	}
}
