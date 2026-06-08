using System;
using System.Collections.Generic;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;

[Operator("DocumentIdLookup", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, Description = "Merge MLO output and resolve document ids.")]
[Serializable]
public sealed class DocumentIdLookupOperator : TypedOperatorBase<DocumentIdLookupOperator>, ITransformationBasedOperator
{
	internal static readonly LogContext LogContext = new LogContext("DocumentIdLookupOperator");

	[Property(Name = "timeoutFieldName", Role = "InputField")]
	public string TimeoutFieldName { get; set; }

	[Property(Name = "correlationIdFieldName", Role = "InputField")]
	public string CorrelationIdFieldName { get; set; }

	[Property(Name = "tenantIdFieldName", Role = "InputField")]
	public string TenantIdFieldName { get; set; }

	[Property(Name = "indexSystemFieldName", Role = "InputField")]
	public string IndexSystemFieldName { get; set; }

	[Property(Name = "documentsFieldName", Role = "InputField")]
	public string DocumentsFieldName { get; set; }

	[Property(Name = "usersFieldName", Role = "InputField")]
	public string UsersFieldName { get; set; }

	public TransformationSpecification Specification { get; private set; }

	public DocumentIdLookupOperator()
	{
		CorrelationIdFieldName = "CorrelationId";
		TenantIdFieldName = "TenantId";
		IndexSystemFieldName = "IndexSystem";
		DocumentsFieldName = "Documents";
		UsersFieldName = "Users";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateSufficientRoutingConfiguration(TenantIdFieldName, string.Empty, string.Empty, status);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateTenantIdField(TenantIdFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateTimeoutField(TimeoutFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateCorrelationIdField(CorrelationIdFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateIndexSystemFieldName(IndexSystemFieldName, status, base.SingleInput);
			if (ValidationUtils.ValidatePropertySet(status, DocumentsFieldName, "DocumentsFieldName") && ValidationUtils.ValidatePropertySet(status, UsersFieldName, "UsersFieldName"))
			{
				ValidationUtils.ValidateTypedInputFieldExistence(status, DocumentsFieldName, (ITypeDescriptor)(object)BuiltInTypes.DictionaryType((ITypeDescriptor)(object)BuiltInTypes.StringType, (ITypeDescriptor)(object)BuiltInTypes.BucketType), inputEdges);
				ValidationUtils.ValidateTypedInputFieldExistence(status, UsersFieldName, (ITypeDescriptor)(object)BuiltInTypes.DictionaryType((ITypeDescriptor)(object)BuiltInTypes.StringType, (ITypeDescriptor)(object)BuiltInTypes.Int64Type), inputEdges);
				Specification = new TransformationSpecification();
				Specification.AddAll(0, inputEdges[0].RecordSetType);
				status.SetSingleOutput(Specification.MakeOutputType());
			}
		}
	}
}
