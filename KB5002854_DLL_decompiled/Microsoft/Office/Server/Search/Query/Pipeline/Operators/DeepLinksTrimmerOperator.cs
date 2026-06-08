using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("DeepLinksTrimmer")]
[Serializable]
public class DeepLinksTrimmerOperator : QueryPipelineOperatorBase<DeepLinksTrimmerOperator>
{
	internal const string DefaultResultCollectionFieldName = "ResultCollection";

	internal const string DefaultSecurityFieldName = "docacl";

	internal const string DefaultCorrelationIdFieldName = "CorrelationId";

	internal const string DefaultSourceIdFieldName = "SourceId";

	internal const string DefaultTenantIdFieldName = "TenantId";

	internal const string DefaultPropertyBagFieldName = "PropertyBag";

	[Property(Name = "tenantIdFieldName", DefaultValue = "TenantId")]
	public string TenantIdFieldName { get; set; }

	[Property(Name = "resultCollectionFieldName", DefaultValue = "ResultCollection")]
	public string ResultCollectionFieldName { get; set; }

	[Property(Name = "securityFieldName", DefaultValue = "docacl")]
	public string SecurityFieldName { get; set; }

	[Property(Name = "correlationIdFieldName", DefaultValue = "CorrelationId")]
	public string CorrelationIdFieldName { get; set; }

	[Property(Name = "sourceIdFieldName", DefaultValue = "SourceId")]
	public string SourceIdFieldName { get; set; }

	[Property(Name = "propertyBagFieldName", DefaultValue = "PropertyBag")]
	public string PropertyBagFieldName { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, TenantIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, ResultCollectionFieldName, (ITypeDescriptor)(object)SharePointTypes.ResultTableCollectionType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, SecurityFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, CorrelationIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, SourceIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, PropertyBagFieldName, (ITypeDescriptor)(object)BuiltInTypes.BucketType, inputEdges);
			base.Specification = new TransformationSpecification();
			base.Specification.AddAll(0, inputEdges[0].RecordSetType);
			status.SetSingleOutput(base.Specification.MakeOutputType());
		}
	}
}
