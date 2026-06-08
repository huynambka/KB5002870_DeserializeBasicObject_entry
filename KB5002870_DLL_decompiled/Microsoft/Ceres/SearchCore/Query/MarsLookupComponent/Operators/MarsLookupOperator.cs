using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Services.Schema;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;

[Operator("MarsLookup", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 2, MaxOutputCount = 3)]
[Serializable]
public sealed class MarsLookupOperator : BasicMarsLookupOperator<MarsLookupOperator>, IIndexLookup
{
	internal const string DynamicFieldPrefix = "dyn_";

	public const string TotalHitsFieldName = "TotalHits";

	public const string TotalHitsIncludingDuplicatesFieldName = "TotalHitsIncludingDuplicates";

	public const string SimpleQueryModeFieldName = "SimpleQueryMode";

	public const string HasParseException = "HasParseException";

	public const string IsPartial = "IsPartial";

	public const string IsPartialUpnDocIdMappingFieldName = "IsPartialUpnDocIdMapping";

	public const string SearchAllTenantContentPropertyName = "SearchAllTenantContent";

	public static ITypeDescriptor TotalHitsFieldType = (ITypeDescriptor)(object)BuiltInTypes.Int64Type;

	public static ITypeDescriptor TotalHitsIncludingDuplicatesFieldType = (ITypeDescriptor)(object)BuiltInTypes.Int64Type;

	public static ITypeDescriptor SimpleQueryModeFieldType = (ITypeDescriptor)(object)BuiltInTypes.BooleanType;

	public static ITypeDescriptor IsPartialFieldType = (ITypeDescriptor)(object)BuiltInTypes.BooleanType;

	[Property(Name = "trimHitsFieldName", Role = "InputField")]
	public string TrimHitsFieldName { get; set; }

	[Property(Name = "trimOffsetFieldName", Role = "InputField")]
	public string TrimOffsetFieldName { get; set; }

	[Property(Name = "rankingModelIdFieldName", Role = "InputField")]
	public string RankingModelIdFieldName { get; set; }

	[Property(Name = "termStatisticsFieldName", Role = "InputField")]
	public string TermStatisticsFieldName { get; set; }

	[Property(Name = "fields")]
	public IList<string> Fields { get; set; }

	internal IList<FieldSpec> FieldSpecifications { get; private set; }

	[Property(Name = "extraFieldsFieldName", Role = "InputField")]
	public string ExtraFieldsFieldName { get; set; }

	[Property(Name = "sortFieldName", Role = "InputField")]
	public string SortFieldName { get; set; }

	[Property(Name = "indexScopeFieldName", Role = "InputField")]
	public string IndexScopeFieldName { get; set; }

	[Property(Name = "refiners")]
	public IList<string> Refiners { get; set; }

	internal IList<RefinerSpec> RefinerSpecs { get; private set; }

	[Property(Name = "extraRefinersFieldName", Role = "InputField")]
	public string ExtraRefinersFieldName { get; set; }

	[Property(Name = "collapseSpecificationFieldName", Role = "InputField")]
	public string CollapseSpecificationFieldName { get; set; }

	[Property(Name = "totalRowsExactMinimumFieldName", Role = "InputField")]
	public string TotalRowsExactMinimumFieldName { get; set; }

	[Property(Name = "cachePreWarmingFieldName", Role = "InputField")]
	public string CachePreWarmingFieldName { get; set; }

	[Property(Name = "resultOutputLabel", Role = "OutputOperatorLabel")]
	public string ResultOutputLabel { get; set; }

	[Property(Name = "refinerOutputLabel", Role = "OutputOperatorLabel")]
	public string RefinerOutputLabel { get; set; }

	[Property(Name = "queryContextFields", Role = "InputFields")]
	public IList<string> QueryContextFields { get; set; }

	[Property(Name = "forwardToResultsFields", Role = "InputFields")]
	public IList<string> ForwardToResultsFields { get; set; }

	[Property(Name = "forwardToRefinersFields", Role = "InputFields")]
	public IList<string> ForwardToRefinersFields { get; set; }

	[Property(Name = "prevalidationsOnSimpleModeFieldName", Role = "InputFields")]
	public string PrevalidationsOnSimpleModeFieldName { get; set; }

	[Property(Name = "enableSkiplistsDuringQueryFieldName", Role = "InputFields")]
	public string EnableSkiplistsDuringQueryFieldName { get; set; }

	[Property(Name = "hints", DefaultValue = "\"None\"")]
	public QueryHints Hints { get; set; }

	[Property(Name = "propertyBagFieldName", Role = "InputField")]
	public string PropertyBagFieldName { get; set; }

	[Property(Name = "logPrivateDocumentsInResult")]
	public bool LogPrivateDocumentsInResult { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		ISchemaCatalogLookup schemaLookup = MarsLookupOperatorSource.GetSchemaLookup();
		if (inputEdges.Count == 0)
		{
			status.AddError("No input defined, 1 is required. No output schema defined.");
			return;
		}
		SetQueryOutput(status, ValidateAndTypeQueryOutput(status, inputEdges));
		Edge singleInput = base.SingleInput;
		ValidateResultOutput(this, status, singleInput, base.Outputs, Fields, schemaLookup);
		ValidateAllOptionalInputFields(status, singleInput);
		bool use;
		int outEdgeIndex = MarsLookupUtils.ValidateRefinerOutput(status, Refiners, BasicMarsLookupOperator<MarsLookupOperator>.IsFieldNameSet(ExtraRefinersFieldName), RefinerOutputLabel, base.Outputs, out use);
		if (use)
		{
			IRecordSetTypeDescriptor val = MarsLookupUtils.ConstructRefinerOutput();
			if (ForwardToRefinersFields != null)
			{
				val = AddFieldsToOutput(val, ForwardToRefinersFields, singleInput.RecordSetType.RecordType, PropertyBagFieldName);
			}
			status.SetOutput(outEdgeIndex, val);
		}
	}

	private static IRecordSetTypeDescriptor AddFieldsToOutput(IRecordSetTypeDescriptor descriptor, IEnumerable<string> fields, IRecordTypeDescriptor inputRecord, string propertyBagFieldName)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		if (fields != null)
		{
			List<FieldOccurrence> list = new List<FieldOccurrence>();
			foreach (string field in fields)
			{
				int num = inputRecord.Position(field);
				ITypeDescriptor typeDescriptor;
				string fieldName;
				if (num > -1)
				{
					list.Add(inputRecord[num].Duplicate(list.Count));
				}
				else if (MarsLookupUtils.ResolvePropertyBagField(propertyBagFieldName, field, out typeDescriptor, out fieldName))
				{
					list.Add(new FieldOccurrence(fieldName, typeDescriptor, list.Count));
				}
			}
			descriptor = RecordSetTypeDescriptors.Append(descriptor, list.ToArray());
		}
		return descriptor;
	}

	internal void ValidateResultOutput(IIndexLookup op, OperatorStatus status, Edge queryInput, ICollection<Edge> outputs, IList<string> fields, ISchemaCatalogLookup schemaLookup)
	{
		ValidateOptionalInputFields(status, op, queryInput);
		int outEdgeIndex;
		if (op.ResultOutputLabel == null)
		{
			status.AddError("No result output label specified", "ResultOutputLabel");
			outEdgeIndex = 0;
		}
		else
		{
			outEdgeIndex = MarsLookupUtils.GetOutput(op.ResultOutputLabel, out var found, outputs);
			if (!found)
			{
				status.AddError("Unable to locate result output", "ResultOutputLabel");
			}
		}
		IRecordSetTypeDescriptor val = ConstructResultOutput(status, fields, schemaLookup);
		if (ForwardToResultsFields != null)
		{
			val = AddFieldsToOutput(val, ForwardToResultsFields, queryInput.RecordSetType.RecordType, PropertyBagFieldName);
		}
		status.SetOutput(outEdgeIndex, val);
	}

	private IRecordSetTypeDescriptor ConstructResultOutput(OperatorStatus status, IList<string> fields, ISchemaCatalogLookup schemaLookup)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		List<FieldOccurrence> list = new List<FieldOccurrence>();
		list.Add(new FieldOccurrence(MarsLookupUtils.ResultRankFieldName, (ITypeDescriptor)(object)BuiltInTypes.DoubleType, list.Count, false));
		list.Add(new FieldOccurrence(MarsLookupUtils.ResultDocIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int64Type, list.Count, false));
		if (ExtraFieldsFieldName != null)
		{
			list.Add(new FieldOccurrence(MarsLookupUtils.ResultOtherFieldName, (ITypeDescriptor)(object)BuiltInTypes.BucketType, list.Count));
		}
		if (fields != null && fields.Count > 0)
		{
			if (string.IsNullOrEmpty(base.IndexSystemName))
			{
				status.AddError("Cannot specify fields to retrieve for all queries without specifying an index system.");
			}
			else
			{
				int defaultSchemaId = GetDefaultSchemaId(schemaLookup);
				HashSet<string> missing = new HashSet<string>();
				HashSet<string> hashSet = new HashSet<string>();
				FieldSpecifications = schemaLookup.GetFieldSpecs(defaultSchemaId, fields, hashSet.Add, delegate(string m)
				{
					missing.Add(m);
				})?.ToArray();
				foreach (FieldSpec fieldSpecification in FieldSpecifications)
				{
					list.Add(fieldSpecification.ToFieldOccurrence(list.Count));
				}
				if (missing.Count > 0)
				{
					status.AddError(string.Format(CultureInfo.InvariantCulture, "The following fields do not exist in the schema: {0}", new object[1] { string.Join(", ", missing.OrderBy((string s) => s)) }));
				}
			}
		}
		if (Refiners != null && Refiners.Count > 0)
		{
			if (string.IsNullOrEmpty(base.IndexSystemName))
			{
				status.AddError("Cannot specify fields to refiners for all queries without specifying an index system.");
			}
			else
			{
				int schemaId = GetDefaultSchemaId(schemaLookup);
				RefinerSpecs = (from refiner in Refiners
					select schemaLookup.NormalizeRefiner(schemaId, refiner) into rs
					where rs != null
					select rs).ToList();
			}
		}
		return RecordSetTypeDescriptors.Create(0, (IEnumerable<FieldOccurrence>)null, list.ToArray());
	}

	private void ValidateAllOptionalInputFields(OperatorStatus status, Edge queryInput)
	{
		if (BasicMarsLookupOperator<MarsLookupOperator>.IsFieldNameSet(ExtraFieldsFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, ExtraFieldsFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType), $"Extra fields field with name {ExtraFieldsFieldName} does not exist in input", $"Extra fields field with name {ExtraFieldsFieldName} has the wrong field type. Expected {BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType)}");
		}
		if (BasicMarsLookupOperator<MarsLookupOperator>.IsFieldNameSet(ExtraRefinersFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, ExtraRefinersFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => ((object)x).Equals((object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType)), $"Extra refiners field with name {ExtraRefinersFieldName} does not exist in input", $"Extra refiners field with name {ExtraRefinersFieldName} has the wrong field type. Expected {BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType)}");
		}
		if (BasicMarsLookupOperator<MarsLookupOperator>.IsFieldNameSet(CollapseSpecificationFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, CollapseSpecificationFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.StringType, $"Collapse specification field with name {CollapseSpecificationFieldName} does not exist in input", $"Collapse specification field with name {CollapseSpecificationFieldName} has the wrong field type. Expected {BuiltInTypes.StringType}");
		}
		if (BasicMarsLookupOperator<MarsLookupOperator>.IsFieldNameSet(IndexScopeFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, IndexScopeFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.StringType, string.Format(CultureInfo.InvariantCulture, "Index scope field with name {0} does not exist in the input", new object[1] { IndexScopeFieldName }), string.Format(CultureInfo.InvariantCulture, "Index scope field with name {0} has the wrong field type. Expected {1}.", new object[2]
			{
				IndexScopeFieldName,
				BuiltInTypes.StringType
			}));
		}
		if (BasicMarsLookupOperator<MarsLookupOperator>.IsFieldNameSet(TotalRowsExactMinimumFieldName))
		{
			string errorFieldDoesNotExist = $"Total rows exact minimum field with name {TotalRowsExactMinimumFieldName} does not exist in input";
			string errorFieldOfWrongType = $"Total rows exact minimum field with name {TotalRowsExactMinimumFieldName} has the wrong field type. Expected {BuiltInTypes.BooleanType}";
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, TotalRowsExactMinimumFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.Int32Type, errorFieldDoesNotExist, errorFieldOfWrongType);
		}
		if (QueryContextFields != null)
		{
			foreach (string queryContextField in QueryContextFields)
			{
				BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, queryContextField, queryInput.RecordSetType, (ITypeDescriptor x) => true, "Query context field with name " + queryContextField + " requested, does not exist.", "All types supported. This error never happens.");
			}
		}
		if (ForwardToResultsFields != null)
		{
			foreach (string forwardToResultsField in ForwardToResultsFields)
			{
				BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, forwardToResultsField, queryInput.RecordSetType, PropertyBagFieldName, (ITypeDescriptor x) => true, string.Format(CultureInfo.InvariantCulture, "Field {0} is not present in the input and cannot be forwarded to the results.", new object[1] { forwardToResultsField }), string.Empty);
			}
		}
		if (ForwardToRefinersFields != null)
		{
			foreach (string forwardToRefinersField in ForwardToRefinersFields)
			{
				BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, forwardToRefinersField, queryInput.RecordSetType, PropertyBagFieldName, (ITypeDescriptor x) => true, string.Format(CultureInfo.InvariantCulture, "Field {0} is not present in the input and cannot be forwarded to the refiners.", new object[1] { forwardToRefinersField }), string.Empty);
			}
		}
		if (BasicMarsLookupOperator<MarsLookupOperator>.IsFieldNameSet(CachePreWarmingFieldName) && queryInput.RecordSetType.RecordType.Contains(CachePreWarmingFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, CachePreWarmingFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.Int32Type, $"Cache pre warming field with name {CachePreWarmingFieldName} does not exist in input", $"Cache pre warming field with name {CachePreWarmingFieldName} has the wrong field type. Expected {BuiltInTypes.Int32Type}");
		}
		if (BasicMarsLookupOperator<MarsLookupOperator>.IsFieldNameSet(PrevalidationsOnSimpleModeFieldName) && queryInput.RecordSetType.RecordType.Contains(PrevalidationsOnSimpleModeFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, PrevalidationsOnSimpleModeFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.BooleanType, $"Prevalidation on simple mode field with name {PrevalidationsOnSimpleModeFieldName} does not exist in input", $"Prevalidation on simple mode field with name {PrevalidationsOnSimpleModeFieldName} has the wrong field type. Expected {BuiltInTypes.BooleanType}");
		}
		if (BasicMarsLookupOperator<MarsLookupOperator>.IsFieldNameSet(EnableSkiplistsDuringQueryFieldName) && queryInput.RecordSetType.RecordType.Contains(EnableSkiplistsDuringQueryFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, EnableSkiplistsDuringQueryFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.BooleanType, $"Enabled skiplists during query field with name {EnableSkiplistsDuringQueryFieldName} does not exist in input", $"Enabled skiplists during query field with name {EnableSkiplistsDuringQueryFieldName} has the wrong field type. Expected {BuiltInTypes.BooleanType}");
		}
	}

	internal static void ValidateOptionalInputFields(OperatorStatus status, IIndexLookup lookup, Edge queryInput)
	{
		if (BasicMarsLookupOperator<MarsLookupOperator>.IsFieldNameSet(lookup.TrimHitsFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, lookup.TrimHitsFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.Int32Type, $"Trim hits field with name {lookup.TrimHitsFieldName} does not exist in input", $"Trim hits field with name {lookup.TrimHitsFieldName} has the wrong field type. Expected {BuiltInTypes.Int32Type}");
		}
		if (BasicMarsLookupOperator<MarsLookupOperator>.IsFieldNameSet(lookup.SortFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, lookup.SortFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType) || (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.StringType, $"Sort field with name {lookup.SortFieldName} does not exist in input", $"Sort field with name {lookup.SortFieldName} has the wrong field type. Expected {BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType)} or {BuiltInTypes.StringType}");
		}
		if (BasicMarsLookupOperator<MarsLookupOperator>.IsFieldNameSet(lookup.TrimOffsetFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, lookup.TrimOffsetFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.Int32Type, $"Trim offset field with name {lookup.TrimOffsetFieldName} does not exist in input", $"Trim offset field with name {lookup.TrimOffsetFieldName} has the wrong field type. Expected {BuiltInTypes.Int32Type}");
		}
		if (BasicMarsLookupOperator<MarsLookupOperator>.IsFieldNameSet(lookup.RankingModelIdFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, lookup.RankingModelIdFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.StringType, $"Ranking model id field with name {lookup.RankingModelIdFieldName} does not exist in input", $"Ranking model id field with name {lookup.RankingModelIdFieldName} has the wrong field type. Expected {BuiltInTypes.StringType}");
		}
		if (BasicMarsLookupOperator<MarsLookupOperator>.IsFieldNameSet(lookup.TermStatisticsFieldName))
		{
			BasicMarsLookupOperator<MarsLookupOperator>.ValidateInputField(status, lookup.TermStatisticsFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => ((object)x).Equals((object)MarsLookupUtils.TermStatisticsFieldType), $"Term statistics field with name {lookup.TermStatisticsFieldName} does not exist in input", $"Term statistics field with name {lookup.TermStatisticsFieldName} has the wrong field type. Expected {MarsLookupUtils.TermStatisticsFieldType}");
		}
	}

	public override EvaluationMode GetOutputMode(int outputPosition)
	{
		if (outputPosition == QueryOutputIndex)
		{
			return EvaluationMode.Neutral;
		}
		return EvaluationMode.Push;
	}

	public override EvaluationMode GetInputMode(int inputPosition)
	{
		return base.Outputs[QueryOutputIndex].Mode;
	}

	public override bool AddQueueListener(IQueueListener listener)
	{
		queueListener = listener;
		return true;
	}
}
