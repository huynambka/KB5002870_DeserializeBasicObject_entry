using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class AcronymDefinitionDedupEvaluator : QueryPipelineEvaluatorBase<AcronymDefinitionDedupOperator>
{
	private sealed class AcronymDefinitionDedupProducer : QueryPipelineProducerBase<AcronymDefinitionDedupOperator>
	{
		internal const int ReturnRowLimit = 3;

		internal const int ReturnAcronymRowLimit = 3;

		internal const int RankRange = 10;

		internal const string AcronymDefinitonTableSchemaTermName = "Term";

		internal const string AcronymDefinitonTableSchemaExpansionName = "Expansion";

		internal const string AcronymDefinitonTableSchemaPathName = "Path";

		internal const string AcronymDefinitonTableSchemaRankName = "Rank";

		internal const string PhraseBreak = " ǂ ";

		internal const string RankBreak = " ǁ ";

		internal const string RenderTemplateIdString = "DefinitionsItem";

		internal const string RenderTemplateIdColumn = "RenderTemplateId";

		internal const string GroupTemplateIdString = "5";

		internal const string GroupTemplateIdProperty = "RenderTemplateId";

		internal const string ResultTitleProperty = "ResultTitle";

		private int resultCollectionInputFieldPosition;

		private int queryFieldPosition;

		internal AcronymDefinitionDedupProducer(IQueryPipelineService service)
			: base(service)
		{
		}

		protected override void Initialize(TransformationHandler handler)
		{
			resultCollectionInputFieldPosition = ((RecordProducerBase<AcronymDefinitionDedupOperator>)(object)this).Operator.SingleOutput.RecordSetType.RecordType.Position(((RecordProducerBase<AcronymDefinitionDedupOperator>)(object)this).Operator.ResultCollectionFieldName);
			queryFieldPosition = ((RecordProducerBase<AcronymDefinitionDedupOperator>)(object)this).Operator.SingleOutput.RecordSetType.RecordType.Position(((RecordProducerBase<AcronymDefinitionDedupOperator>)(object)this).Operator.QueryFieldName);
		}

		public override void ProcessRecordCore(IRecord record)
		{
			Deduplicate(record);
			((TransformationBasedProducer<AcronymDefinitionDedupOperator>)this).SetNextRecord();
		}

		private string ExtractQuery(string originalQuery, string queryName)
		{
			if (string.IsNullOrEmpty(originalQuery))
			{
				return originalQuery;
			}
			if (string.IsNullOrEmpty(queryName))
			{
				throw new InvalidOperationException("Empty value for parameter queryName.");
			}
			string text = queryName + ":\"";
			int num = originalQuery.IndexOf(text, StringComparison.InvariantCultureIgnoreCase);
			if (num == -1)
			{
				return null;
			}
			int num2 = num + text.Length;
			if (num2 >= originalQuery.Length)
			{
				return null;
			}
			int num3 = originalQuery.IndexOf('"', num2);
			if (num3 == -1 || num3 <= num2)
			{
				return null;
			}
			return originalQuery.Substring(num2, num3 - num2);
		}

		private void Deduplicate(IRecord record)
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected O, but got Unknown
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Expected O, but got Unknown
			if (record == null || resultCollectionInputFieldPosition == -1)
			{
				return;
			}
			ResultTableCollection val = null;
			IUpdateableResultTableCollectionField updateableResultTableCollectionField = (IUpdateableResultTableCollectionField)((IFieldTuple)record)[resultCollectionInputFieldPosition];
			if (updateableResultTableCollectionField != null)
			{
				val = updateableResultTableCollectionField.ResultTableCollectionValue;
			}
			ResultTable val2 = val[(ResultType)1];
			if (val2 == null || queryFieldPosition == -1)
			{
				return;
			}
			IField obj = ((IFieldTuple)record)[queryFieldPosition];
			IStringField val3 = (IStringField)(object)((obj is IStringField) ? obj : null);
			if (val3 == null)
			{
				return;
			}
			string stringValue = val3.StringValue;
			if (!string.IsNullOrEmpty(stringValue))
			{
				DataTable dataTable = new DataTable(((object)(ResultType)int.MinValue).ToString());
				dataTable.Columns.Add("Term", typeof(string));
				dataTable.Columns.Add("Expansion", typeof(string));
				dataTable.Columns.Add("Path", typeof(string));
				dataTable.Columns.Add("Rank", typeof(string));
				if (!dataTable.Columns.Contains("RenderTemplateId"))
				{
					dataTable.Columns.Add("RenderTemplateId");
				}
				string text = ExtractQuery(stringValue, ((RecordProducerBase<AcronymDefinitionDedupOperator>)(object)this).Operator.AcronymFieldName);
				int num = 0;
				if (!string.IsNullOrEmpty(text))
				{
					num = PopulateAcronymRows(text, val2, dataTable, 3);
				}
				string text2 = ExtractQuery(stringValue, ((RecordProducerBase<AcronymDefinitionDedupOperator>)(object)this).Operator.DefinitionFieldName);
				if (!string.IsNullOrEmpty(text2) && num < 3)
				{
					PopulateDefinitionRows(text2, val2, dataTable, 3 - num);
				}
				ResultTable val4 = new ResultTable(dataTable, (ResultType)int.MinValue, dataTable.Rows.Count, dataTable.Rows.Count, true, 0);
				val4.Properties["RenderTemplateId"] = "5";
				string text3 = ((!string.IsNullOrEmpty(text)) ? text : text2);
				if (!string.IsNullOrEmpty(text3))
				{
					val4.Properties["ResultTitle"] = "DEFINITIONS FOR " + text3;
				}
				if (val.GetNonInterleavedResultTables() is IList<ResultTable> list)
				{
					list.Clear();
				}
				val.Add(val4);
			}
		}

		private int PopulateAcronymRows(string query, ResultTable relevantResults, DataTable acronymResults, int rowLimit)
		{
			return PopulateRows(query, relevantResults, ((RecordProducerBase<AcronymDefinitionDedupOperator>)(object)this).Operator.AcronymExpansionFieldName, ((RecordProducerBase<AcronymDefinitionDedupOperator>)(object)this).Operator.PathFieldName, acronymResults, rowLimit);
		}

		private int PopulateDefinitionRows(string query, ResultTable relevantResults, DataTable definitionResults, int rowLimit)
		{
			return PopulateRows(query, relevantResults, ((RecordProducerBase<AcronymDefinitionDedupOperator>)(object)this).Operator.DefinitionContentFieldName, ((RecordProducerBase<AcronymDefinitionDedupOperator>)(object)this).Operator.PathFieldName, definitionResults, rowLimit);
		}

		private int PopulateRows(string query, ResultTable relevantResults, string phraseColumnName, string pathColumnName, DataTable returnResults, int rowLimit)
		{
			int num = 0;
			if (relevantResults == null || relevantResults.RowCount <= 0 || string.IsNullOrEmpty(query) || rowLimit < 0)
			{
				return num;
			}
			DataColumnCollection columns = relevantResults.Table.Columns;
			if (!columns.Contains(phraseColumnName) || !columns.Contains(pathColumnName))
			{
				return num;
			}
			DataRow[] array = new DataRow[10];
			DataRowCollection resultRows = relevantResults.ResultRows;
			foreach (DataRow item in resultRows)
			{
				string text = item[phraseColumnName] as string;
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				string value = item[pathColumnName] as string;
				if (string.IsNullOrEmpty(value))
				{
					continue;
				}
				string[] array2 = text.Split(new string[1] { " ǂ " }, StringSplitOptions.None);
				for (int i = 0; i < array2.Length; i++)
				{
					if (string.IsNullOrEmpty(array2[i]) || !array2[i].EndsWith(query, StringComparison.InvariantCultureIgnoreCase))
					{
						continue;
					}
					string[] array3 = array2[i].Split(new string[1] { " ǁ " }, StringSplitOptions.None);
					if (array3 != null && array3.Length == 3)
					{
						string text2 = array3[2];
						string value2 = array3[0];
						string text3 = array3[1];
						if (string.Compare(text2, query, StringComparison.InvariantCultureIgnoreCase) == 0 && int.TryParse(text3, out var result) && result >= 0 && result < 10 && array[result] == null)
						{
							DataRow dataRow2 = returnResults.NewRow();
							dataRow2[0] = text2;
							dataRow2[1] = value2;
							dataRow2[2] = value;
							dataRow2[3] = text3;
							dataRow2["RenderTemplateId"] = "DefinitionsItem";
							array[result] = dataRow2;
						}
					}
				}
			}
			DataRow[] array4 = array;
			foreach (DataRow dataRow3 in array4)
			{
				if (dataRow3 != null)
				{
					returnResults.Rows.Add(dataRow3);
					num++;
					if (num >= rowLimit)
					{
						return num;
					}
				}
			}
			return num;
		}
	}

	internal AcronymDefinitionDedupEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(AcronymDefinitionDedupOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new AcronymDefinitionDedupProducer(base.QueryPipelineService);
	}
}
