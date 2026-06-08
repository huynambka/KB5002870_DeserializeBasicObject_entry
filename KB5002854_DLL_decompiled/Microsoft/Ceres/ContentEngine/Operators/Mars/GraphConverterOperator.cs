using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Ceres.ContentEngine.Operators.Mars;

[Operator("GraphConverter", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, InputOutputRelation = InputOutputRelation.Identity)]
[Serializable]
public class GraphConverterOperator : TypedOperatorBase<GraphConverterOperator>, ITransformationBasedOperator
{
	public TransformationSpecification Specification { get; private set; }

	[Property(Name = "idField", DisplayName = "Document ID field", Role = "InputFields")]
	public string IdField { get; set; }

	[Property(Name = "tenantIdField", DisplayName = "Tenant ID field")]
	public string TenantIdField { get; set; }

	[Property(Name = "actionsField", DisplayName = "Actions Field")]
	public string ActionsField { get; set; }

	[Property(Name = "documentDataField", DisplayName = "The field containing the index document data")]
	public string IndexDocumentField { get; set; }

	public GraphConverterOperator()
	{
		IndexDocumentField = "indexDocument";
		ActionsField = "actions";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges) && ValidationUtils.ValidatePropertySet(status, IndexDocumentField, "IndexDocumentField"))
		{
			if (ValidationUtils.ValidatePropertySet(status, IdField, "idField"))
			{
				ValidationUtils.ValidateTypedInputFieldExistence(status, IdField, (ITypeDescriptor[])(object)new ITypeDescriptor[2]
				{
					(ITypeDescriptor)BuiltInTypes.Int32Type,
					(ITypeDescriptor)BuiltInTypes.Int64Type
				}, inputEdges);
			}
			if (TenantIdField != null)
			{
				ValidationUtils.ValidateTypedInputFieldExistence(status, TenantIdField, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			}
			if (ActionsField != null)
			{
				ValidationUtils.ValidateTypedInputFieldExistence(status, ActionsField, (ITypeDescriptor)(object)BuiltInTypes.BlobType, inputEdges);
			}
			Specification = new TransformationSpecification();
			Specification.AddAll(0, inputEdges[0].RecordSetType);
			Specification.AddOwn(IndexDocumentField, (ITypeDescriptor)(object)BuiltInTypes.BlobType, canBeNull: true);
			status.SetSingleOutput(Specification.MakeOutputType());
		}
	}
}
