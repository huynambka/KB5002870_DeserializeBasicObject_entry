using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("KeywordQueryParser")]
[Serializable]
public class KeywordQueryParserOperator : QueryPipelineOperatorBase<KeywordQueryParserOperator>
{
	internal const string SchemaInputQueryPropertiesField = "QueryProperties";

	internal const string DefaultQueryTextFieldName = "QueryText";

	internal const string DefaultSearchApplicationIdFieldName = "SearchApplicationId";

	internal const string DefaultQueryTreeFieldName = "QueryTree";

	internal const string DefaultSiteIdFieldName = "SiteId";

	internal const string DefaultDuplicatesQueryFieldName = "DuplicatesQuery";

	internal const string DefaultCultureFieldName = "Culture";

	internal const string DefaultTimeZoneIdFieldName = "TimeZoneID";

	internal const string DefaultKeywordInclusionFieldName = "KeywordInclusion";

	internal const string DefaultSearchTermsFieldName = "SearchTerms";

	internal const string DefaultTenantIdFieldName = "TenantId";

	internal const string DefaultIndexSystemFieldName = "IndexSystem";

	internal const string DefaultBucketFieldName = "PropertyBag";

	[Property(Name = "queryTreeFieldName", DefaultValue = "QueryTree")]
	public string QueryTreeFieldName { get; set; }

	[Property(Name = "queryTextFieldName", DefaultValue = "QueryText")]
	public string QueryTextFieldName { get; set; }

	[Property(Name = "searchApplicationIdFieldName", DefaultValue = "SearchApplicationId")]
	public string SearchApplicationIdFieldName { get; set; }

	[Property(Name = "siteIdFieldName", DefaultValue = "SiteId")]
	public string SiteIdFieldName { get; set; }

	[Property(Name = "duplicatesQueryFieldName", DefaultValue = "DuplicatesQuery")]
	public string DuplicatesQueryFieldName { get; set; }

	[Property(Name = "cultureFieldName", DefaultValue = "Culture")]
	public string CultureFieldName { get; set; }

	[Property(Name = "timeZoneIdFieldName", DefaultValue = "TimeZoneID")]
	public string TimeZoneIdFieldName { get; set; }

	[Property(Name = "keywordInclusionFieldName", DefaultValue = "KeywordInclusion")]
	public string KeywordInclusionFieldName { get; set; }

	[Property(Name = "searchTermsFieldName", DefaultValue = "SearchTerms")]
	public string SearchTermsFieldName { get; set; }

	[Property(Name = "tenantIdFieldName", DefaultValue = "TenantId")]
	public string TenantIdFieldName { get; set; }

	[Property(Name = "indexSystemFieldName", DefaultValue = "IndexSystem")]
	public string IndexSystemFieldName { get; set; }

	[Property(Name = "bucketFieldName", DefaultValue = "PropertyBag")]
	public string BucketFieldName { get; set; }

	[Property(Name = "parseKqlStringNodes")]
	public bool ParseKqlStringNodes { get; set; }

	public bool HasQueryTreeInput { get; private set; }

	public bool HasSearchTermsInput { get; private set; }

	public KeywordQueryParserOperator()
	{
		QueryTreeFieldName = "QueryTree";
		QueryTextFieldName = "QueryText";
		SearchApplicationIdFieldName = "SearchApplicationId";
		SiteIdFieldName = "SiteId";
		CultureFieldName = "Culture";
		TimeZoneIdFieldName = "TimeZoneID";
		KeywordInclusionFieldName = "KeywordInclusion";
		SearchTermsFieldName = "SearchTerms";
		TenantIdFieldName = "TenantId";
		IndexSystemFieldName = "IndexSystem";
		BucketFieldName = "PropertyBag";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (!ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			return;
		}
		ValidationUtils.ValidateTypedInputFieldExistence(status, QueryTextFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
		ValidationUtils.ValidateTypedInputFieldExistence(status, SearchApplicationIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
		ValidationUtils.ValidateTypedInputFieldExistence(status, SiteIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
		ValidationUtils.ValidateTypedInputFieldExistence(status, CultureFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
		ValidationUtils.ValidateTypedInputFieldExistence(status, TimeZoneIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int32Type, inputEdges);
		ValidationUtils.ValidateTypedInputFieldExistence(status, KeywordInclusionFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int32Type, inputEdges);
		ValidationUtils.ValidateTypedInputFieldExistence(status, IndexSystemFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
		base.Specification = new TransformationSpecification();
		IRecordTypeDescriptor recordType = inputEdges[0].RecordSetType.RecordType;
		for (int i = 0; i < recordType.Count; i++)
		{
			FieldOccurrence val = recordType[i];
			string text = val.Name;
			if (text.Equals(QueryTreeFieldName))
			{
				HasQueryTreeInput = true;
				base.Specification.AddOwn(QueryTreeFieldName, (ITypeDescriptor)(object)TreeNodeType.Instance, canBeNull: false);
			}
			else if (text.Equals(SearchTermsFieldName))
			{
				HasSearchTermsInput = true;
				base.Specification.AddOwn(SearchTermsFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, canBeNull: false);
			}
			else
			{
				base.Specification.AddSubset(0, inputEdges[0].RecordSetType, i);
			}
		}
		if (!HasQueryTreeInput)
		{
			base.Specification.AddOwn(QueryTreeFieldName, (ITypeDescriptor)(object)TreeNodeType.Instance, canBeNull: false);
		}
		if (!HasSearchTermsInput)
		{
			base.Specification.AddOwn(SearchTermsFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, canBeNull: false);
		}
		status.SetSingleOutput(base.Specification.MakeOutputType());
	}
}
