using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;

[Operator("TermFrequencyReader", MaxInputCount = 1, MinInputCount = 1, MaxOutputCount = 1)]
[Serializable]
public sealed class TermFrequencyReaderOperator : AbstractTermFrequencyOperator<TermFrequencyReaderOperator>
{
	[Property(Name = "minimumFrequencyFieldName")]
	public string MinimumFrequencyFieldName { get; set; }

	[Property(Name = "correlationId", DisplayName = "Correlation ID")]
	public string CorrelationId { get; set; }

	[Property(Name = "includeSourceInOutput")]
	public bool IncludeSourceInOutput { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (CorrelationId == null)
		{
			CorrelationId = string.Empty;
		}
		base.ValidateAndType(status, inputEdges);
	}

	protected override TransformationSpecification BuildResultType(OperatorStatus status, IList<Edge> inputEdges)
	{
		IRecordSetTypeDescriptor recordSetType = base.SingleInput.RecordSetType;
		if (!string.IsNullOrWhiteSpace(MinimumFrequencyFieldName))
		{
			int num = recordSetType.RecordType.Position(MinimumFrequencyFieldName);
			if (num > -1)
			{
				FieldOccurrence val = recordSetType.RecordType[num];
				if ((object)val.Type != (AbstractTypeDescriptor)(object)BuiltInTypes.Int64Type)
				{
					status.AddError("Minimum frequency field should be of the Int64 type.", "MinimumFrequencyFieldName");
				}
			}
			else
			{
				status.AddError("Minimum frequency field name specified but does not exist in input.", "MinimumFrequencyFieldName");
			}
		}
		TransformationSpecification transformationSpecification = new TransformationSpecification();
		if (IncludeSourceInOutput)
		{
			transformationSpecification.AddSubset(0, recordSetType, base.SourcesPositions);
		}
		transformationSpecification.AddOwn(base.TermFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, canBeNull: false);
		transformationSpecification.AddOwn(base.FrequencyFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int64Type, canBeNull: false);
		return transformationSpecification;
	}
}
