using System;
using Microsoft.Ceres.ContentEngine.Operators;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Office.Server.Search.ContentProcessing.Operators;

[Operator("HybridSidMapper", MaxOutputCount = 1, MinOutputCount = 1, InputOutputRelation = InputOutputRelation.Identity)]
[Serializable]
public class HybridSidMapperOperator : AbstractCcrOperator<HybridSidMapperOperator>
{
	[Property(Name = "isExternalContentFieldName", Description = "Name of the record field that indicates if the content is external or not", DefaultValue = "IsExternalContent", Role = "InputField")]
	public string IsExternalContentFieldName { get; set; }

	[Property(Name = "tenantIdFieldName", Description = "Name of the record field that represents the tenant id (partition id)", DefaultValue = "tenantId", Role = "InputField")]
	public string TenantIdFieldName { get; set; }

	[Property(Name = "contentBucketFieldName", Description = "Name of the record field that represents the bucket of crawled properties", DefaultValue = "content", Role = "InputField")]
	public string ContentBucketFieldName { get; set; }

	[Property(Name = "inputOnPremSidFieldName", Description = "Name of the record field that represents the on-prem SID claim")]
	public string InputOnPremSidFieldName { get; set; }

	[Property(Name = "outputPeopleFieldName", Description = "Name of the record field that should contain the mapped people string")]
	public string OutputPeopleFieldName { get; set; }

	public HybridSidMapperOperator()
	{
		TenantIdFieldName = "tenantId";
		IsExternalContentFieldName = "IsExternalContent";
		ContentBucketFieldName = "content";
		InputOnPremSidFieldName = "";
		OutputPeopleFieldName = "";
	}
}
