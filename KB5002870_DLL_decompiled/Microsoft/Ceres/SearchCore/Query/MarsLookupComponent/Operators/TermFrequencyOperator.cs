using System;
using System.Collections.Generic;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;

[Operator("TermFrequency", MinInputCount = 1, MaxInputCount = 1, MaxOutputCount = 1)]
[Serializable]
public sealed class TermFrequencyOperator : AbstractTermFrequencyOperator<TermFrequencyOperator>
{
	internal static readonly LogContext LogContext = new LogContext("[ TermFrequencyOperator ] ");

	protected override TransformationSpecification BuildResultType(OperatorStatus status, IList<Edge> inputEdges)
	{
		IRecordSetTypeDescriptor recordSetType = base.SingleInput.RecordSetType;
		TransformationSpecification transformationSpecification = new TransformationSpecification();
		transformationSpecification.AddSubset(0, recordSetType, base.SourcesPositions);
		if (!string.IsNullOrWhiteSpace(base.TermFieldName))
		{
			int num = recordSetType.RecordType.Position(base.TermFieldName);
			if (num > -1)
			{
				FieldOccurrence val = recordSetType.RecordType[num];
				if ((object)val.Type != (AbstractTypeDescriptor)(object)BuiltInTypes.StringType)
				{
					status.AddError("The word field need to be of the String type.", "TermFieldName");
				}
				else
				{
					transformationSpecification.AddSubset(0, recordSetType, num);
				}
			}
			else
			{
				status.AddError("The field specified does not exist in the input.", "TermFieldName");
			}
		}
		else
		{
			status.AddError("The word field name property is required.", "TermFieldName");
		}
		transformationSpecification.AddOwn(base.FrequencyFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int64Type, canBeNull: false);
		return transformationSpecification;
	}
}
