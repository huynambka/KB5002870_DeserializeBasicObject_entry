using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;

[Operator("IndexLookupTemplateExpansion")]
[Serializable]
public class IndexLookupTemplateExpansionOperator : TypedOperatorBase<IndexLookupTemplateExpansionOperator>, ITransformationBasedOperator
{
	internal const string DefaultPropertyBagFieldName = "PropertyBag";

	internal const string DefaultCorrelationIdFieldName = "CorrelationId";

	internal const string DefaultTenantIdFieldName = "TenantId";

	internal const string DefaultIndexSystemFieldName = "IndexSystem";

	internal const string DefaultTimeoutFieldName = "Timeout";

	internal const string DefaultLanguageFieldName = "Language";

	internal const string DefaultQueryFieldName = "Query";

	internal const string DefaultSecurityTrimmingScope = "docacl";

	public TransformationSpecification Specification { get; private set; }

	[Property(Name = "propertyBagField", DefaultValue = "PropertyBag", Role = "InputField")]
	public string PropertyBagFieldName { get; set; }

	[Property(Name = "tenantIdFieldName", DefaultValue = "TenantId", Role = "InputField")]
	public string TenantIdFieldName { get; set; }

	[Property(Name = "indexSystemFieldName", DefaultValue = "IndexSystem", Role = "InputField")]
	public string IndexSystemFieldName { get; set; }

	[Property(Name = "siteCollectionIdFieldName", Role = "InputField")]
	public string SiteCollectionIdFieldName { get; set; }

	[Property(Name = "generationIdFieldName", Role = "InputField")]
	public string GenerationIdFieldName { get; set; }

	[Property(Name = "timeoutFieldName", DefaultValue = "Timeout", Role = "InputField")]
	public string TimeoutFieldName { get; set; }

	[Property(Name = "correlationIdFieldName", DefaultValue = "CorrelationId", Role = "InputField")]
	public string CorrelationIdFieldName { get; set; }

	[Property(Name = "languageFieldName", DefaultValue = "Language", Role = "InputField")]
	public string LanguageFieldName { get; set; }

	[Property(Name = "queryFieldName", DefaultValue = "Query", Role = "InputField")]
	public string QueryFieldName { get; set; }

	[Property(Name = "securityTrimmingScope", DefaultValue = "docacl", Role = "InputField")]
	public string SecurityTrimmingScope { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateSufficientRoutingConfiguration(TenantIdFieldName, IndexSystemFieldName, string.Empty, status);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateTenantIdField(TenantIdFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateTimeoutField(TimeoutFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateCorrelationIdField(CorrelationIdFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateIndexSystemFieldName(IndexSystemFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateSiteCollectionIdField(SiteCollectionIdFieldName, status, base.SingleInput);
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateQueryTreeField(QueryFieldName, status, base.SingleInput);
			ValidationUtils.ValidateTypedInputFieldExistence(status, PropertyBagFieldName, (ITypeDescriptor)(object)BuiltInTypes.BucketType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, LanguageFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
			ValidationUtils.ValidatePropertySet(status, SecurityTrimmingScope, "securityTrimmingScope");
			Specification = new TransformationSpecification();
			Specification.AddAll(0, inputEdges[0].RecordSetType);
			status.SetSingleOutput(Specification.MakeOutputType());
		}
	}
}
