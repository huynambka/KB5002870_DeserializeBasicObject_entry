using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.SearchCore.Admin.Config;

namespace Microsoft.Office.Server.Search.TenantMapping.CTS;

[Operator("TenantIndexSystemFeedMapper", MaxOutputCount = 1, MinOutputCount = 1)]
[Serializable]
public class TenantIndexSystemMappingFeedOperator : TypedOperatorBase<TenantIndexSystemMappingFeedOperator>
{
	[Property(Name = "tenantIdField")]
	public string TenantIdField { get; set; }

	[Property(Name = "indexSystemField")]
	public string IndexSystemField { get; set; }

	[Property(Name = "scratchIndexSystemField")]
	public string ScratchIndexSystemField { get; set; }

	[Property(Name = "indexSystemType")]
	public IndexSystemIndexType IndexSystemType { get; set; }

	[Property(Name = "abortFeedOnScsEnabled")]
	public bool AbortFeedOnScsEnabled { get; set; }

	[Property(Name = "isTestRunField")]
	public string IsTestRunField { get; set; }

	public TenantIndexSystemMappingFeedOperator()
	{
		IndexSystemType = (IndexSystemIndexType)1;
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (status != null && inputEdges != null && ValidationUtils.ValidatePropertySet(status, TenantIdField, "TenantIdField") && ValidationUtils.ValidatePropertySet(status, IndexSystemField, "IndexSystemField") && ValidationUtils.ValidatePropertySet(status, ScratchIndexSystemField, "ScratchIndexSystemField"))
		{
			if (TenantIdField != null)
			{
				ValidationUtils.ValidateTypedInputFieldExistence(status, TenantIdField, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			}
			TransformationSpecification transformationSpecification = new TransformationSpecification();
			transformationSpecification.AddAll(0, inputEdges[0].RecordSetType);
			transformationSpecification.AddOwn(IndexSystemField, (ITypeDescriptor)(object)BuiltInTypes.StringType, canBeNull: true);
			transformationSpecification.AddOwn(ScratchIndexSystemField, (ITypeDescriptor)(object)BuiltInTypes.StringType, canBeNull: true);
			status.SetSingleOutput(transformationSpecification.MakeOutputType());
		}
	}
}
