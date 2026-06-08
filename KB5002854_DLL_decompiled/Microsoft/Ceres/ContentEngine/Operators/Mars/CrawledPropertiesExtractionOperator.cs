using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Ceres.ContentEngine.Operators.Mars;

[Operator("CrawledPropertyExtractor", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1)]
[Serializable]
public sealed class CrawledPropertiesExtractionOperator : TypedOperatorBase<CrawledPropertiesExtractionOperator>, ITransformationBasedOperator
{
	[Property(Name = "crawledPropertyBuckets", DisplayName = "Bucket fields with crawled properties", Role = "InputFields")]
	public IList<string> CrawledPropertyBuckets { get; set; }

	[Property(Name = "indexSystemField", DisplayName = "Field in input record containing the target index system.", Role = "InputField")]
	public string IndexSystemField { get; set; }

	[Property(Name = "crawledPropertiesListField", DisplayName = "Output field for the list of crawled properties.")]
	public string CrawledPropertiesListField { get; set; }

	public TransformationSpecification Specification { get; private set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (!ValidationUtils.ValidateInputExists(status, inputEdges) || !ValidationUtils.ValidatePropertySet(status, CrawledPropertyBuckets, "CrawledPropertyBuckets") || !ValidationUtils.ValidatePropertySet(status, IndexSystemField, "IndexSystemField") || !ValidationUtils.ValidatePropertySet(status, CrawledPropertiesListField, "CrawledPropertiesListField"))
		{
			return;
		}
		ValidationUtils.ValidateTypedInputFieldExistence(status, IndexSystemField, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
		foreach (string crawledPropertyBucket in CrawledPropertyBuckets)
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, crawledPropertyBucket, (ITypeDescriptor)(object)BuiltInTypes.BucketType, inputEdges);
		}
		Specification = new TransformationSpecification();
		Specification.AddAll(0, inputEdges[0].RecordSetType);
		Specification.AddOwn(CrawledPropertiesListField, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType), canBeNull: false);
		status.SetSingleOutput(Specification.MakeOutputType());
	}
}
