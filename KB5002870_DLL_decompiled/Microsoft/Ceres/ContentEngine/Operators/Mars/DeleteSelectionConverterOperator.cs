using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Ceres.ContentEngine.Operators.Mars;

[Operator("DeleteSelectionConverter", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, InputOutputRelation = InputOutputRelation.Identity)]
[Serializable]
public sealed class DeleteSelectionConverterOperator : TypedOperatorBase<DeleteSelectionConverterOperator>, ITransformationBasedOperator
{
	public TransformationSpecification Specification { get; private set; }

	[Property(Name = "tenantIdField", DisplayName = "Tenant ID field", Role = "InputFields")]
	public string TenantIdField { get; set; }

	[Property(Name = "startDocIdField", DisplayName = "Start DocId Field", Role = "InputFields")]
	public string StartDocIdField { get; set; }

	[Property(Name = "endDocIdField", DisplayName = "End DocId Field", Role = "InputFields")]
	public string EndDocIdField { get; set; }

	[Property(Name = "documentDataField", DisplayName = "The field containing the index document data")]
	public string IndexDocumentField { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (status != null && inputEdges != null && ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			bool flag = ValidationUtils.ValidatePropertySet(status, TenantIdField, "tenantIdField");
			flag &= ValidationUtils.ValidatePropertySet(status, StartDocIdField, "startDocIdField");
			if (flag & ValidationUtils.ValidatePropertySet(status, EndDocIdField, "endDocIdField"))
			{
				Specification = new TransformationSpecification();
				Specification.AddAll(0, inputEdges[0].RecordSetType);
				Specification.AddOwn(IndexDocumentField, (ITypeDescriptor)(object)BuiltInTypes.BlobType, canBeNull: true);
				status.SetSingleOutput(Specification.MakeOutputType());
			}
		}
	}
}
