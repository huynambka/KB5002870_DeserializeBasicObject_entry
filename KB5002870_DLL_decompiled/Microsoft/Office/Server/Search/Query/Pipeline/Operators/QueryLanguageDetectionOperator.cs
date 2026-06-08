using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("QueryLanguageDetection")]
[Serializable]
public class QueryLanguageDetectionOperator : QueryPipelineOperatorBase<QueryLanguageDetectionOperator>
{
	internal const string DefaultLanguageFieldName = "language";

	internal const string DefaultQueryTextFieldName = "QueryText";

	internal const string DefaultPropertyBagFieldName = "PropertyBag";

	internal const string DefaultOriginalQueryTextFieldName = "OriginalQueryText";

	internal const string DefaultSearchTermsFieldName = "SearchTerms";

	[Property(Name = "languageField", DefaultValue = "language", Role = "InputField")]
	public string LanguageField { get; set; }

	[Property(Name = "queryTextField", DefaultValue = "QueryText", Role = "InputField")]
	public string QueryTextField { get; set; }

	[Property(Name = "propertyBagField", DefaultValue = "PropertyBag", Role = "InputField")]
	public string PropertyBagField { get; set; }

	[Property(Name = "originalQueryTextField", DefaultValue = "OriginalQueryText", Role = "InputField")]
	public string OriginalQueryTextField { get; set; }

	[Property(Name = "searchTermsField", DefaultValue = "SearchTerms", Role = "InputField")]
	public string SearchTermsField { get; set; }

	public QueryLanguageDetectionOperator()
	{
		LanguageField = "language";
		QueryTextField = "QueryText";
		PropertyBagField = "PropertyBag";
		OriginalQueryTextField = "OriginalQueryText";
		SearchTermsField = "SearchTerms";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (status != null && inputEdges != null && inputEdges.Count > 0 && ValidationUtils.ValidatePropertySet(status, LanguageField, "LanguageField") && ValidationUtils.ValidatePropertySet(status, QueryTextField, "QueryTextField") && ValidationUtils.ValidatePropertySet(status, PropertyBagField, "PropertyBagField") && ValidationUtils.ValidatePropertySet(status, OriginalQueryTextField, "OriginalQueryTextField"))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, LanguageField, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, QueryTextField, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, PropertyBagField, (ITypeDescriptor)(object)BuiltInTypes.BucketType, inputEdges);
			base.Specification = new TransformationSpecification();
			int num = base.SingleInput.RecordSetType.RecordType.Position(LanguageField);
			base.Specification.AddPrefix(0, inputEdges[0].RecordSetType, num);
			base.Specification.AddOwn(LanguageField, (ITypeDescriptor)(object)BuiltInTypes.StringType, base.SingleInput.RecordSetType.RecordType[num].CanBeNull);
			for (int i = num + 1; i < base.SingleInput.RecordSetType.RecordType.Count; i++)
			{
				base.Specification.AddSubset(0, inputEdges[0].RecordSetType, i);
			}
			base.Specification.SetSortedPrefix(base.SingleInput.RecordSetType.SortedPrefix);
			base.Specification.SetPrimaryKeys(base.SingleInput.RecordSetType.PrimaryKeys);
			status.SetSingleOutput(base.Specification.MakeOutputType());
		}
	}
}
