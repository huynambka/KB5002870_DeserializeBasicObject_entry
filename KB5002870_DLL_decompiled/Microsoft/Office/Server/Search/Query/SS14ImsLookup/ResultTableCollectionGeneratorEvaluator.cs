using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.RecordSets;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.Flighting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

internal class ResultTableCollectionGeneratorEvaluator : AbstractPullEvaluator
{
	private sealed class ResultTableCollectionGeneratingRecordSet : RecordSet
	{
		private sealed class FlushStoppingRecordSetEnumerator : IEnumerable<IRecord>, IEnumerable
		{
			private readonly IRecordSet recordSet;

			public FlushStoppingRecordSetEnumerator(IRecordSet recordSet)
			{
				this.recordSet = recordSet;
			}

			public IEnumerator<IRecord> GetEnumerator()
			{
				while (recordSet.MoveNext() && !recordSet.Current.Metadata.FlushRecord)
				{
					yield return recordSet.Current;
				}
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return GetEnumerator();
			}
		}

		private const string GenerationIdFieldName = "GenerationId";

		private const string IndexSystemFieldName = "indexSystem";

		private const string isPartialFieldName = "IsPartial";

		private const string hasParseExceptionFieldName = "HasParseException";

		private const string isPartialUpnDocIdMappingFieldName = "IsPartialUpnDocIdMapping";

		private const string wordBreakerLanguageFieldName = "WordBreakerLanguage";

		private readonly IList<IRecordSet> inputs;

		private readonly IRecordSet metadataInput;

		private readonly TransformationHandler transformationHandler;

		private readonly IRecord holder;

		private readonly IUpdateableResultTableCollectionField resultField;

		private readonly IList<KeyValuePair<string, IRecordSet>> inputResultSetList = new List<KeyValuePair<string, IRecordSet>>();

		private readonly int generationIdPosition;

		private string wasGroupRestrictedFieldName;

		private readonly int indexSystemIdPosition;

		private readonly int wasGroupRestrictedFieldPosition;

		private int searchTermsPosition;

		private int querySuggestionPosition;

		private string extraRefinersFieldName;

		private readonly HashSet<string> filteredProperties;

		private readonly int bypassResultTypesPosition = -1;

		private readonly HashSet<string> resultTypeFilteredProperties;

		public ResultTableCollectionGeneratingRecordSet(IList<IRecordSet> inputs, ResultTableCollectionGeneratorOperator op)
		{
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Expected O, but got Unknown
			this.inputs = inputs;
			metadataInput = inputs[op.GetInputPositionForUpstream(op.MetadataInputName)];
			extraRefinersFieldName = op.ExtraRefinersFieldName;
			generationIdPosition = metadataInput.Properties.RecordSetType.RecordType.Position("GenerationId");
			indexSystemIdPosition = metadataInput.Properties.RecordSetType.RecordType.Position("indexSystem");
			wasGroupRestrictedFieldName = op.WasGroupRestrictedFieldName;
			wasGroupRestrictedFieldPosition = metadataInput.Properties.RecordSetType.RecordType.Position(wasGroupRestrictedFieldName);
			searchTermsPosition = metadataInput.Properties.RecordSetType.RecordType.Position(op.SearchTermsFieldName);
			querySuggestionPosition = metadataInput.Properties.RecordSetType.RecordType.Position(op.QuerySuggestionFieldName);
			transformationHandler = new TransformationHandler(op.Specification, (RecordSetProperties[])(object)new RecordSetProperties[1] { metadataInput.Properties });
			resultField = (IUpdateableResultTableCollectionField)transformationHandler.GetHolderFor(op.ResultTableCollectionFieldName);
			filteredProperties = ((op.FilteredProperties != null) ? new HashSet<string>(op.FilteredProperties) : new HashSet<string>());
			resultTypeFilteredProperties = new HashSet<string>(filteredProperties) { "ResultTypeId" };
			if (op.BypassResultTypesFieldName != null)
			{
				bypassResultTypesPosition = metadataInput.Properties.RecordSetType.RecordType.Position(op.BypassResultTypesFieldName);
			}
			holder = transformationHandler.OutputProperties.Holder;
			((RecordSet)this).Properties = transformationHandler.OutputProperties;
			foreach (KeyValuePair<string, string> item in op.InputToTableTypeMap)
			{
				inputResultSetList.Add(new KeyValuePair<string, IRecordSet>(item.Value, inputs[op.GetInputPositionForUpstream(item.Key)]));
			}
		}

		protected override bool DoMoveNext()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected O, but got Unknown
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Expected O, but got Unknown
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Expected O, but got Unknown
			bool result = false;
			if (metadataInput.MoveNext())
			{
				if (metadataInput.Current.Metadata.FlushRecord)
				{
					holder.Metadata.FlushRecord = true;
				}
				else
				{
					ResultTableCollection val = new ResultTableCollection();
					ExtractTotalHitsFromMetadataBucket((IEnumerable<IField>)metadataInput.Current, out var totalHits, out var totalHitsIncludingDuplicates);
					ULS.SendTraceTag(4543954u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, $"ResultTableCollectionGenerator: Metadata from bucket field: TotalHits={totalHits} TotalHitsIncludingDuplicates={totalHitsIncludingDuplicates}");
					HashSet<string> hashSet = null;
					if (VariantConfiguration.IsFeatureEnabled((ExpFeatureId)95))
					{
						hashSet = filteredProperties;
						if (bypassResultTypesPosition >= 0 && ((IBooleanField)((IFieldTuple)metadataInput.Current)[bypassResultTypesPosition]).BooleanValue)
						{
							hashSet = resultTypeFilteredProperties;
						}
					}
					else
					{
						HashSet<string> hashSet2 = new HashSet<string>();
						hashSet2.Add("Realm");
						hashSet = hashSet2;
					}
					PopulateMetadata(val, metadataInput.Current);
					foreach (KeyValuePair<string, IRecordSet> inputResultSet in inputResultSetList)
					{
						bool addIfEmpty = !inputResultSet.Key.Equals(KnownTableTypes.RefinementResults, StringComparison.Ordinal) || extraRefinersFieldName == null || ((IListField)(IListField<string>)(object)metadataInput.Current[extraRefinersFieldName]).Count > 0;
						ResultTable val2 = ResultTableCollectionUtil.CreateFromRecords(new FlushStoppingRecordSetEnumerator(inputResultSet.Value), inputResultSet.Key, isTotalRowsExact: false, 0, totalHits, null, inputResultSet.Value.Properties.RecordSetType.RecordType, addIfEmpty, hashSet);
						if (val2 != null)
						{
							val.Add(val2);
						}
					}
					long num = -1L;
					if (generationIdPosition >= 0)
					{
						IInt64Field val3 = (IInt64Field)((IFieldTuple)metadataInput.Current)[generationIdPosition];
						num = val3.Int64Value;
					}
					else
					{
						ULS.SendTraceTag(1065730u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Could not find generation id in metadata.");
					}
					string text = "";
					if (indexSystemIdPosition >= 0)
					{
						IStringField val4 = (IStringField)((IFieldTuple)metadataInput.Current)[indexSystemIdPosition];
						text = val4.StringValue;
					}
					if (val.Exists((ResultType)1))
					{
						val[(ResultType)1].Properties["GenerationId"] = num;
						val[(ResultType)1].Properties["indexSystem"] = text;
						val[(ResultType)1].TotalRows = totalHits;
						val[(ResultType)1].TotalRowsIncludingDuplicates = totalHitsIncludingDuplicates;
					}
					resultField.ResultTableCollectionValue = val;
					holder.Metadata.FlushRecord = false;
				}
				((RecordSet)this).Current = holder;
				result = true;
			}
			return result;
		}

		private void PopulateMetadata(ResultTableCollection resultTableCollection, IRecord record)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			if (searchTermsPosition > -1)
			{
				string stringValue = ((IStringField)((IFieldTuple)record)[searchTermsPosition]).StringValue;
				if (string.IsNullOrEmpty(stringValue))
				{
					resultTableCollection.QueryTerms = new string[0];
				}
				else
				{
					string[] queryTerms = stringValue.Split(' ');
					resultTableCollection.QueryTerms = queryTerms;
				}
			}
			if (querySuggestionPosition > -1)
			{
				resultTableCollection.SpellingSuggestion = ((IStringField)((IFieldTuple)record)[querySuggestionPosition]).StringValue;
			}
			if (wasGroupRestrictedFieldName != null)
			{
				bool flag = false;
				if (wasGroupRestrictedFieldPosition > -1)
				{
					flag = ((IBooleanField)((IFieldTuple)metadataInput.Current)[wasGroupRestrictedFieldPosition]).BooleanValue;
				}
				resultTableCollection.Properties[wasGroupRestrictedFieldName] = flag;
			}
			bool flag2 = false;
			bool flag3 = false;
			string text = string.Empty;
			bool flag4 = false;
			foreach (IField item in (IEnumerable<IField>)record)
			{
				IBucketField val = (IBucketField)(object)((item is IBucketField) ? item : null);
				if (val == null)
				{
					continue;
				}
				if (val.Position("IsPartial") >= 0)
				{
					IField obj = val["IsPartial"];
					IBooleanField val2 = (IBooleanField)(object)((obj is IBooleanField) ? obj : null);
					if (val2 != null)
					{
						flag2 = val2.BooleanValue;
					}
				}
				if (val.Position("HasParseException") >= 0)
				{
					IField obj2 = val["HasParseException"];
					IBooleanField val3 = (IBooleanField)(object)((obj2 is IBooleanField) ? obj2 : null);
					if (val3 != null)
					{
						flag3 = val3.BooleanValue;
					}
				}
				if (val.Position("WordBreakerLanguage") >= 0)
				{
					IField obj3 = val["WordBreakerLanguage"];
					IStringField val4 = (IStringField)(object)((obj3 is IStringField) ? obj3 : null);
					if (val4 != null)
					{
						text = val4.StringValue;
					}
				}
				if (val.Position("IsPartialUpnDocIdMapping") >= 0)
				{
					IField obj4 = val["IsPartialUpnDocIdMapping"];
					IBooleanField val5 = (IBooleanField)(object)((obj4 is IBooleanField) ? obj4 : null);
					if (val5 != null)
					{
						flag4 = val5.BooleanValue;
					}
				}
			}
			resultTableCollection.Properties["IsPartial"] = flag2;
			resultTableCollection.Properties["HasParseException"] = flag3;
			resultTableCollection.Properties["WordBreakerLanguage"] = text;
			resultTableCollection.Properties["IsPartialUpnDocIdMapping"] = flag4;
			transformationHandler.Update(0, record);
		}

		private static void ExtractTotalHitsFromMetadataBucket(IEnumerable<IField> record, out int totalHits, out int totalHitsIncludingDuplicates)
		{
			totalHits = 0;
			totalHitsIncludingDuplicates = 0;
			foreach (IField item in record)
			{
				IBucketField val = (IBucketField)(object)((item is IBucketField) ? item : null);
				if (val != null && val.Position("TotalHits") >= 0)
				{
					IField obj = val["TotalHits"];
					IInt64Field val2 = (IInt64Field)(object)((obj is IInt64Field) ? obj : null);
					if (val2 != null)
					{
						totalHits = (int)val2.Int64Value;
					}
					IField obj2 = val["TotalHitsIncludingDuplicates"];
					IInt64Field val3 = (IInt64Field)(object)((obj2 is IInt64Field) ? obj2 : null);
					if (val3 != null)
					{
						totalHitsIncludingDuplicates = (int)val3.Int64Value;
					}
					return;
				}
			}
			ULS.SendTraceTag(922635u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ResultTableCollectionGenerator: No field containing the total number of hits was found.");
		}

		protected override void DoClose()
		{
			foreach (IRecordSet input in inputs)
			{
				input.Close();
			}
		}
	}

	protected override IRecordSet SetupOutput(Edge outputEdge, IList<IRecordSet> inputs)
	{
		return (IRecordSet)(object)new ResultTableCollectionGeneratingRecordSet(inputs, (ResultTableCollectionGeneratorOperator)((Evaluator)this).Op);
	}
}
