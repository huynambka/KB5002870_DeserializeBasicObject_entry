using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

[Operator("SecurityTrimmerPre")]
[Serializable]
public class SecurityTrimmerPreOperator : TypedOperatorBase<SecurityTrimmerPreOperator>, ITransformationBasedOperator
{
	internal const string DefaultSearchAppIdFieldName = "SearchApplicationId";

	internal const string DefaultTenantIdFieldName = "TenantId";

	internal const string DefaultPropertyBagFieldName = "PropertyBag";

	internal const string DefaultTrimHitsFieldName = "TrimHits";

	internal const string DefaultTrimHitsAdjustmentPst = "150";

	private const string PropertyNameSearchServiceIdFieldName = "searchServiceIdFieldName";

	private const string PropertyNameTenantIdFieldName = "tenantIdFieldName";

	private const string PropertyNamePropertyBagFieldName = "propertyBagFieldName";

	private const string PropertyNameTrimHitsFieldName = "trimHitsFieldName";

	private const string PropertyTrimHitsAdjustmentPst = "trimHitsAdjustmentPst";

	private const string PropertyNameOutputFieldName = "outputFieldName";

	[Property(Name = "searchServiceIdFieldName", DefaultValue = "SearchApplicationId")]
	public string SearchApplicationIdFieldName { get; set; }

	[Property(Name = "tenantIdFieldName", DefaultValue = "TenantId")]
	public string TenantIdFieldName { get; set; }

	[Property(Name = "propertyBagFieldName", DefaultValue = "PropertyBag")]
	public string PropertyBagFieldName { get; set; }

	[Property(Name = "trimHitsFieldName", DefaultValue = "TrimHits")]
	public string TrimHitsFieldName { get; set; }

	[Property(Name = "trimHitsAdjustmentPst", DefaultValue = "150")]
	public string TrimHitsPstAdjustment { get; set; }

	[Property(Name = "outputFieldName", DisplayName = "Output _field name")]
	public string OutputFieldName { get; set; }

	[Property(Name = "domainId", DisplayName = "D_omain ID", DefaultValue = "\"w\"")]
	public string DomainId { get; set; }

	public TransformationSpecification Specification { get; private set; }

	public SecurityTrimmerPreOperator()
	{
		DomainId = "w";
		SearchApplicationIdFieldName = "SearchApplicationId";
		TrimHitsFieldName = "TrimHits";
		TrimHitsPstAdjustment = "150";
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
