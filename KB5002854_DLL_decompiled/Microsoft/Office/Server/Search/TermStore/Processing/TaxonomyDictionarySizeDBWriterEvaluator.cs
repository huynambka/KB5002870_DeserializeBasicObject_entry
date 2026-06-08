using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Search.TermStore.Operators;

namespace Microsoft.Office.Server.Search.TermStore.Processing;

internal class TaxonomyDictionarySizeDBWriterEvaluator : ProducerEvaluator<TaxonomyDictionarySizeDBWriterOperator>
{
	private sealed class TaxonomyDictionarySizeDBWriterProducer : TransformationBasedProducer<TaxonomyDictionarySizeDBWriterOperator>
	{
		private static readonly ILogWriter Logger = Logs.Get(typeof(TaxonomyDictionarySizeDBWriterProducer).Name);

		private static Dictionary<int, int> dictionaryTermCount = new Dictionary<int, int>();

		private int inLogicalDictionaryIdPos;

		protected override void Initialize(TransformationHandler handler)
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			inLogicalDictionaryIdPos = ((RecordProducerBase<TaxonomyDictionarySizeDBWriterOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position("LogicalDictionary");
			if (inLogicalDictionaryIdPos < 0)
			{
				throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "{0} field wasn't found in the record's input schema.", new object[1] { "LogicalDictionary" }));
			}
		}

		public override void Flush()
		{
			WriteToDB();
			dictionaryTermCount.Clear();
		}

		private void WriteToDB()
		{
			string connectionString = ((RecordProducerBase<TaxonomyDictionarySizeDBWriterOperator>)(object)this).Operator.ConnectionString;
			string cmdText = "proc_MSS_UpdateTaxonomyDictionarySizes";
			SqlSession sqlSession = new SqlSession(connectionString);
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			DataTable dataTable = PopulateSizesTable();
			SqlParameter sqlParameter = sqlCommand.Parameters.AddWithValue("@Sizes", dataTable);
			sqlParameter.SqlDbType = SqlDbType.Structured;
			Logger.Info("Updating sizes of {0} taxonomy dictionaries in the admin database", new object[1] { dataTable.Rows.Count });
			sqlSession.ExecuteNonQuery(sqlCommand);
		}

		private DataTable PopulateSizesTable()
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("Id", Type.GetType("System.Int32"));
			dataTable.Columns.Add("CompiledTermsCount", Type.GetType("System.Int32"));
			foreach (KeyValuePair<int, int> item in dictionaryTermCount)
			{
				if (Logger.IsVerboseEnabled())
				{
					Logger.Verbose("Seen {0} terms for taxonomy dictionary {1}", new object[2] { item.Key, item.Value });
				}
				DataRow dataRow = dataTable.NewRow();
				dataRow[0] = item.Key;
				dataRow[1] = item.Value;
				dataTable.Rows.Add(dataRow);
			}
			return dataTable;
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			int? nullableInt32Value = ((IInt32Field)((IFieldTuple)record)[inLogicalDictionaryIdPos]).NullableInt32Value;
			if (nullableInt32Value.HasValue)
			{
				int value = nullableInt32Value.Value;
				if (dictionaryTermCount.TryGetValue(value, out var value2))
				{
					dictionaryTermCount[value] = value2 + 1;
				}
				else
				{
					dictionaryTermCount.Add(value, 1);
				}
				base.SetNextRecord();
			}
		}
	}

	protected override IRecordProducer GetProducer(TaxonomyDictionarySizeDBWriterOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new TaxonomyDictionarySizeDBWriterProducer();
	}
}
