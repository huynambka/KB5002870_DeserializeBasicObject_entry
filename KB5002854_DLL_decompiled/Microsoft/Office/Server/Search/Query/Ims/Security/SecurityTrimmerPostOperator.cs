using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

[Operator("SecurityTrimmerPost")]
[Serializable]
public class SecurityTrimmerPostOperator : TypedOperatorBase<SecurityTrimmerPostOperator>, ITransformationBasedOperator
{
	internal const string DefaultDocUrlFieldName = "CrawlUrl";

	internal const string DefaultDocAclMetaFieldName = "docaclmeta";

	internal const string DefaultTrimmerIdFieldName = "PluggableSecurityTrimmerId";

	internal const string DefaultSearchAppIdFieldName = "SearchApplicationId";

	internal const string DefaultResultTableFieldName = "result";

	private const string ResultTableCollectionName = "resultTableCollectionFieldName";

	private const string PropertyNameSearchApp = "searchApplicationIdFieldName";

	private const string PropertyNameOutputFieldName = "outputFieldName";

	private const string PropertyNameDocUrlFieldName = "docUrlFieldName";

	private const string PropertyNameDocAclMetaFieldName = "docAclMetaFieldName";

	private const string PropertyNameTrimmerIdFieldName = "trimmerIdFieldName";

	[Property(Name = "docUrlFieldName", DisplayName = "Name of the field containing the document URL", DefaultValue = "CrawlUrl")]
	public string DocUrlFieldName { get; set; }

	[Property(Name = "docAclMetaFieldName", DisplayName = "Name of the field containing the meta ACL data for each document", DefaultValue = "docaclmeta")]
	public string DocAclMetaFieldName { get; set; }

	[Property(Name = "trimmerIdFieldName", DisplayName = "Name of the field containing the integer trimmer ID for each document", DefaultValue = "PluggableSecurityTrimmerId")]
	public string TrimmerIdFieldName { get; set; }

	[Property(Name = "outputFieldName", DisplayName = "Output _field name")]
	public string OutputFieldName { get; set; }

	[Property(Name = "searchApplicationIdFieldName", DefaultValue = "SearchApplicationId")]
	public string SearchApplicationIdFieldName { get; set; }

	[Property(Name = "resultTableCollectionFieldName", DefaultValue = "result")]
	public string ResultTableCollectionFieldName { get; set; }

	public TransformationSpecification Specification { get; private set; }

	public SecurityTrimmerPostOperator()
	{
		DocUrlFieldName = "CrawlUrl";
		DocAclMetaFieldName = "docaclmeta";
		TrimmerIdFieldName = "PluggableSecurityTrimmerId";
		SearchApplicationIdFieldName = "SearchApplicationId";
		ResultTableCollectionFieldName = "result";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			Specification = new TransformationSpecification();
			Specification.AddAll(0, inputEdges[0].RecordSetType, NameCollisionMode.SkipIfExisting);
			status.SetSingleOutput(Specification.MakeOutputType());
		}
	}
}
