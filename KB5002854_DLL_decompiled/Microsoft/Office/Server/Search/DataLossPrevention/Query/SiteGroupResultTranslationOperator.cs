using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Query;

[Operator("SiteGroupResultTranslation")]
[Serializable]
public class SiteGroupResultTranslationOperator : TypedOperatorBase<SiteGroupResultTranslationOperator>, ITransformationBasedOperator
{
	private static SiteGroupTranslator translator = new SiteGroupTranslator();

	internal static SiteGroupTranslator Translator => translator;

	[Property(Name = "otherField")]
	public string OtherFieldName { get; set; }

	[Property(Name = "partitionIdField")]
	public string PartitionIdFieldName { get; set; }

	public TransformationSpecification Specification { get; private set; }

	public SiteGroupResultTranslationOperator()
	{
		PartitionIdFieldName = "PartitionId";
		OtherFieldName = "Other";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (status == null)
		{
			throw new ArgumentNullException("status");
		}
		if (inputEdges == null)
		{
			throw new ArgumentNullException("inputEdges");
		}
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, OtherFieldName, (ITypeDescriptor)(object)BuiltInTypes.BucketType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, PartitionIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			Specification = new TransformationSpecification();
			Specification.AddAll(0, inputEdges[0].RecordSetType);
			status.SetSingleOutput(Specification.MakeOutputType());
		}
	}
}
