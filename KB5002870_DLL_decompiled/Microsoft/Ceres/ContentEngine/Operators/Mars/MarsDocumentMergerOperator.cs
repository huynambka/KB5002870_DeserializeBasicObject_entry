using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Ceres.ContentEngine.Operators.Mars;

[Operator("MarsDocumentMerger", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, InputOutputRelation = InputOutputRelation.Identity)]
[Serializable]
public sealed class MarsDocumentMergerOperator : TypedOperatorBase<MarsDocumentMergerOperator>, ITransformationBasedOperator
{
	public TransformationSpecification Specification { get; private set; }

	[Property(Name = "baseDocumentDataField", DisplayName = "Base document data field", Role = "InputFields")]
	public string BaseDocumentDataField { get; set; }

	[Property(Name = "deltaDocumentDataField", DisplayName = "Delta document data field", Role = "InputFields")]
	public string DeltaDocumentDataField { get; set; }

	[Property(Name = "mergedDocumentDataField", DisplayName = "Merged document data output field")]
	public string MergedDocumentDataField { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (!ValidationUtils.ValidatePropertySet(status, BaseDocumentDataField, "baseDocumentDataField") || !ValidationUtils.ValidatePropertySet(status, DeltaDocumentDataField, "deltaDocumentDataField") || !ValidationUtils.ValidatePropertySet(status, MergedDocumentDataField, "mergedDocumentDataField"))
		{
			return;
		}
		ValidationUtils.ValidateTypedInputFieldExistence(status, BaseDocumentDataField, (ITypeDescriptor[])(object)new ITypeDescriptor[2]
		{
			(ITypeDescriptor)BuiltInTypes.BlobType,
			(ITypeDescriptor)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.BlobType)
		}, inputEdges);
		ValidationUtils.ValidateTypedInputFieldExistence(status, DeltaDocumentDataField, (ITypeDescriptor)(object)BuiltInTypes.BlobType, inputEdges);
		List<int> list = new List<int>(inputEdges[0].RecordSetType.RecordType.Count);
		int num = inputEdges[0].RecordSetType.RecordType.Position(BaseDocumentDataField);
		int num2 = inputEdges[0].RecordSetType.RecordType.Position(DeltaDocumentDataField);
		for (int i = 0; i < inputEdges[0].RecordSetType.RecordType.Count; i++)
		{
			if (i != num && i != num2)
			{
				list.Add(i);
			}
		}
		Specification = new TransformationSpecification();
		Specification.AddSubset(0, inputEdges[0].RecordSetType, list.ToArray());
		Specification.AddOwn(MergedDocumentDataField, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.BlobType), canBeNull: true);
		status.SetSingleOutput(Specification.MakeOutputType());
	}
}
