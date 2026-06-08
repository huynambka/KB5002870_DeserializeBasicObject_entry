using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Text;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;
using Microsoft.Office.Server.Search.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class BestbetsReaderEvaluator : QueryPipelineEvaluatorBase<BestbetsReader>
{
	private sealed class BestbetsReaderProducer : QueryPipelineProducerBase<BestbetsReader>
	{
		private class StoreProcedureConstants
		{
			public const string StoreProcedureName_GetKeywordInformation = "proc_MSS_GetKeywordInformation";

			public const string ParameterName_Term = "@Term";

			public const string ParameterName_ConsumerGpId = "@ConsumerGpId";

			public const string ParameterName_Keyword = "@Keyword";

			public const string ParameterName_Definition = "@Definition";

			public const int SpecialTermLength = 100;

			public const int ConsumerGroupIdLength = 50;

			public const int QuerySegmentLength = 100;

			public const string StoreProcedureName_GetBestBetsForQueryRules = "proc_MSS_GetBestBetsForQueryRules";

			public const string ParameterName_FarmId = "@FarmId";

			public const string ParameterName_TenantId = "@TenantId";

			public const string ParameterName_SiteCollectionId = "@SiteCollectionId";

			public const string ParameterName_SiteId = "@SiteId";

			public const string ParameterName_SourceId = "@SourceId";

			public const string ParameterName_IncludeInherited = "@IncludeInherited";

			public const string ParameterName_QueryRuleIds = "@QueryRuleIds";

			public const string ParameterName_QuerySegments = "@QuerySegments";

			public const string ParameterName_ExcludeBestBetOnlyRules = "@ExcludeBestBetOnlyRules";
		}

		public static class QueryRuleIdTable
		{
			public const string QueryRuleId = "QueryRuleId";

			public const string IsActive = "IsActive";

			public const string OwnerLevel = "OwnerLevel";

			public static DataTable CreateDataTable()
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("QueryRuleId", Type.GetType("System.Guid"));
				dataTable.Columns.Add("IsActive", Type.GetType("System.Byte"));
				dataTable.Columns.Add("OwnerLevel", Type.GetType("System.Byte"));
				return dataTable;
			}
		}

		public static class QuerySegmentTable
		{
			public const string Segment = "Segment";

			public const string MatchingOption = "MatchingOption";

			public static DataTable CreateDataTable()
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("Segment", Type.GetType("System.String"));
				dataTable.Columns.Add("MatchingOption", Type.GetType("System.Byte"));
				return dataTable;
			}
		}

		private int _farmIdInputFieldPosition;

		private int _partitionIdInputFieldPosition;

		private int _siteIdInputFieldPosition;

		private int _webIdInputFieldPosition;

		private int _sourceIdInputFieldPosition;

		private int _queryTreeInputFieldPosition;

		private int _searchApplicationIdInputFieldPosition;

		private int _timeZoneIdInputFieldPosition;

		private int _resultTypesInputFieldPosition;

		private int _resultCollectionInputFieldPosition;

		private int _queryTextInputFieldPosition;

		private int _queryRulesInputFieldPosition;

		private int _parentCorrelationIdInputFieldPosition;

		private IUpdateableResultTableCollectionField ResultField;

		private QueryExecutionContext ExecutionContext;

		private Guid FarmId { get; set; }

		private Guid PartitionId { get; set; }

		private Guid SiteId { get; set; }

		private Guid WebId { get; set; }

		private Guid SourceId { get; set; }

		private ITextualField QueryText { get; set; }

		private List<Guid?> QueryRules { get; set; }

		private int TimeZoneID { get; set; }

		private TreeNode QueryTree { get; set; }

		internal BestbetsReaderProducer(IQueryPipelineService service)
			: base(service)
		{
		}

		protected override void Initialize(TransformationHandler handler)
		{
			_queryTreeInputFieldPosition = ((RecordProducerBase<BestbetsReader>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<BestbetsReader>)(object)this).Operator.QueryTreeFieldName);
			_farmIdInputFieldPosition = ((RecordProducerBase<BestbetsReader>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<BestbetsReader>)(object)this).Operator.FarmIdFieldName);
			_partitionIdInputFieldPosition = ((RecordProducerBase<BestbetsReader>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<BestbetsReader>)(object)this).Operator.PartitionIdFieldName);
			_siteIdInputFieldPosition = ((RecordProducerBase<BestbetsReader>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<BestbetsReader>)(object)this).Operator.SiteIdFieldName);
			_webIdInputFieldPosition = ((RecordProducerBase<BestbetsReader>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<BestbetsReader>)(object)this).Operator.WebIdFieldName);
			_sourceIdInputFieldPosition = ((RecordProducerBase<BestbetsReader>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<BestbetsReader>)(object)this).Operator.SourceIdFieldName);
			_searchApplicationIdInputFieldPosition = ((RecordProducerBase<BestbetsReader>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<BestbetsReader>)(object)this).Operator.SearchApplicationIdFieldName);
			_timeZoneIdInputFieldPosition = ((RecordProducerBase<BestbetsReader>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<BestbetsReader>)(object)this).Operator.TimeZoneIDFieldName);
			_resultTypesInputFieldPosition = ((RecordProducerBase<BestbetsReader>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<BestbetsReader>)(object)this).Operator.ResultTypesFieldName);
			_queryRulesInputFieldPosition = ((RecordProducerBase<BestbetsReader>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<BestbetsReader>)(object)this).Operator.QueryRulesFieldName);
			_queryTextInputFieldPosition = ((RecordProducerBase<BestbetsReader>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<BestbetsReader>)(object)this).Operator.QueryTextFieldName);
			_parentCorrelationIdInputFieldPosition = ((RecordProducerBase<BestbetsReader>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<BestbetsReader>)(object)this).Operator.ParentCorrelationIdFieldName);
			_resultCollectionInputFieldPosition = ((RecordProducerBase<BestbetsReader>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<BestbetsReader>)(object)this).Operator.ResultCollectionFieldName);
			ResultField = (IUpdateableResultTableCollectionField)handler.GetHolderFor(((RecordProducerBase<BestbetsReader>)(object)this).Operator.ResultCollectionFieldName);
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Expected O, but got Unknown
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Expected O, but got Unknown
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Expected O, but got Unknown
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Expected O, but got Unknown
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Expected O, but got Unknown
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Expected O, but got Unknown
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Expected O, but got Unknown
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Expected O, but got Unknown
			//IL_0287: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Expected O, but got Unknown
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Expected O, but got Unknown
			//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0406: Expected O, but got Unknown
			ITreeNodeField val = (ITreeNodeField)((IFieldTuple)record)[_queryTreeInputFieldPosition];
			if (!((IField)val).IsNull())
			{
				QueryTree = val.TreeNode;
			}
			else
			{
				QueryTree = null;
			}
			if ((int)(IGuidField)((IFieldTuple)record)[_searchApplicationIdInputFieldPosition] != 0)
			{
				Guid? guidValue = ((IGuidField)((IFieldTuple)record)[_searchApplicationIdInputFieldPosition]).GuidValue;
				base.SearchServiceApplicationId = (guidValue.HasValue ? guidValue.Value : Guid.Empty);
			}
			else
			{
				base.SearchServiceApplicationId = Guid.Empty;
			}
			IGuidField val2 = (IGuidField)((IFieldTuple)record)[_farmIdInputFieldPosition];
			if (!((IField)val2).IsNull())
			{
				FarmId = val2.GuidValue ?? Guid.Empty;
			}
			else
			{
				FarmId = Guid.Empty;
			}
			IGuidField val3 = (IGuidField)((IFieldTuple)record)[_partitionIdInputFieldPosition];
			if (!((IField)val3).IsNull())
			{
				PartitionId = val3.GuidValue ?? Guid.Empty;
			}
			else
			{
				PartitionId = Guid.Empty;
			}
			IGuidField val4 = (IGuidField)((IFieldTuple)record)[_siteIdInputFieldPosition];
			if (!((IField)val4).IsNull())
			{
				SiteId = val4.GuidValue ?? Guid.Empty;
			}
			else
			{
				SiteId = Guid.Empty;
			}
			IGuidField val5 = (IGuidField)((IFieldTuple)record)[_webIdInputFieldPosition];
			if (!((IField)val5).IsNull())
			{
				WebId = val5.GuidValue ?? Guid.Empty;
			}
			else
			{
				WebId = Guid.Empty;
			}
			IGuidField val6 = (IGuidField)((IFieldTuple)record)[_sourceIdInputFieldPosition];
			if (!((IField)val6).IsNull())
			{
				SourceId = val6.GuidValue ?? Guid.Empty;
			}
			else
			{
				SourceId = Guid.Empty;
			}
			TimeZoneID = 1033;
			IInt32Field val7 = (IInt32Field)((IFieldTuple)record)[_timeZoneIdInputFieldPosition];
			if (!((IField)val7).IsNull())
			{
				TimeZoneID = val7.Int32Value;
			}
			ResultType val8 = (ResultType)0;
			IInt32Field val9 = (IInt32Field)((IFieldTuple)record)[_resultTypesInputFieldPosition];
			if (!((IField)val9).IsNull())
			{
				val8 = (ResultType)val9.Int32Value;
			}
			QueryText = (ITextualField)((IFieldTuple)record)[_queryTextInputFieldPosition];
			IGuidField val10 = (IGuidField)((IFieldTuple)record)[_parentCorrelationIdInputFieldPosition];
			ExecutionContext = null;
			Guid guid = Guid.Empty;
			if (!((IField)val10).IsNull())
			{
				guid = val10.GuidValue ?? Guid.Empty;
			}
			if (guid != Guid.Empty)
			{
				ExecutionContext = base.QueryPipelineService.GetQueryExecutionContext(guid);
			}
			if (ExecutionContext == null)
			{
				((TransformationBasedProducer<BestbetsReader>)this).SetNextRecord();
				return;
			}
			IListField val11 = (IListField)((IFieldTuple)record)[_queryRulesInputFieldPosition];
			if (!((IField)val11).IsNull())
			{
				QueryRules = new List<Guid?>((Guid?[])((IField)val11).Value);
			}
			else
			{
				QueryRules = new List<Guid?>();
			}
			Version version = new Version(QueryPipelineProducerBase<BestbetsReader>.GetPropertyValue(null, ExecutionContext.Configuration.QueryProperties, "PropertiesContractVersion", QueryPipelineConstants.PropertiesContractVersionDefault.ToString()));
			bool flag = SPSearchUtility.IsVersionO14(version) || SPSearchUtility.IsVersionO14point5(version);
			string language = QueryPipelineComponent.MapCultureToLanguage(ExecutionContext.Configuration.QueryProperties);
			ResultTableCollection val12 = null;
			if (!flag)
			{
				bool excludeBestBetOnlyRules = QueryPipelineProducerBase<BestbetsReader>.IsNextPageQuery(ExecutionContext.Configuration.QueryProperties) || QueryPipelineProducerBase<BestbetsReader>.IsRefinementQuery(ExecutionContext.Configuration.QueryProperties);
				val12 = GetBestBetResults(excludeBestBetOnlyRules, language);
			}
			else if ((val8 & 8) != 0)
			{
				val12 = GetO14BestBetResults();
			}
			if (val12 != null)
			{
				ResultField.ResultTableCollectionValue = val12;
			}
			else
			{
				ResultField.ResultTableCollectionValue = new ResultTableCollection();
			}
			((TransformationBasedProducer<BestbetsReader>)this).SetNextRecord();
		}

		private ResultTableCollection GetBestBetResults(bool excludeBestBetOnlyRules, string language)
		{
			List<QuerySegment> list = new List<QuerySegment>();
			StringNormalizer normalizer = new StringNormalizer(language);
			if (QueryText != null && !((IField)QueryText).IsNull())
			{
				QuerySegmentGenerator querySegmentGenerator = new QuerySegmentGenerator(normalizer);
				list.AddRange(querySegmentGenerator.Generate(QueryText, ((RecordProducerBase<BestbetsReader>)(object)this).Operator.TokenAnnotationName));
			}
			return RetrieveBestBetsFromDB(list, excludeBestBetOnlyRules);
		}

		private ResultTableCollection RetrieveBestBetsFromDB(List<QuerySegment> querySegments, bool excludeBestBetOnlyRules)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			//IL_0390: Unknown result type (might be due to invalid IL or missing references)
			//IL_0397: Expected O, but got Unknown
			ResultTableCollection val = new ResultTableCollection();
			SqlSession sqlSession = new SqlSession(base.SearchServiceApplication.SearchSettingsDatabaseConnectionString);
			sqlSession.MinimumCommandTimeout = 1;
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetBestBetsForQueryRules");
			sqlCommand.CommandTimeout = 1;
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = ((FarmId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)FarmId));
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = ((PartitionId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)PartitionId));
			sqlCommand.Parameters.Add("@SiteCollectionId", SqlDbType.UniqueIdentifier).Value = ((SiteId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)SiteId));
			sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = ((WebId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)WebId));
			sqlCommand.Parameters.Add("@SourceId", SqlDbType.UniqueIdentifier).Value = ((SourceId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)SourceId));
			sqlCommand.Parameters.Add("@IncludeInherited", SqlDbType.Bit).Value = 1;
			sqlCommand.Parameters.Add("@ExcludeBestBetOnlyRules", SqlDbType.Bit).Value = excludeBestBetOnlyRules;
			DataTable dataTable = WriteQueryRuleIds();
			SqlParameter sqlParameter = sqlCommand.Parameters.AddWithValue("@QueryRuleIds", dataTable);
			sqlParameter.SqlDbType = SqlDbType.Structured;
			DataTable dataTable2 = WriteQuerySegments(querySegments);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				StringBuilder stringBuilder = new StringBuilder("Parameters for proc_MSS_GetBestBetsForQueryRules");
				stringBuilder.Append("\nQuery rules: ");
				foreach (DataRow row in dataTable.Rows)
				{
					stringBuilder.Append(row[0].ToString() + ", ");
				}
				stringBuilder.Append("\nSegments: ");
				foreach (DataRow row2 in dataTable2.Rows)
				{
					stringBuilder.Append(row2[0].ToString() + ", ");
				}
				ULS.SendTraceTag(2199953u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : " + stringBuilder.ToString());
			}
			SqlParameter sqlParameter2 = sqlCommand.Parameters.AddWithValue("@QuerySegments", dataTable2);
			sqlParameter2.SqlDbType = SqlDbType.Structured;
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			using SqlDataReader reader = sqlSession.ExecuteReader(sqlCommand);
			stopwatch.Stop();
			val.Properties["SqlExecutionTimeMs"] = stopwatch.ElapsedMilliseconds;
			DataTable dataTable3 = new DataTable(((object)(ResultType)8).ToString());
			dataTable3.Load(reader);
			int count = dataTable3.Rows.Count;
			if (count > 0)
			{
				ResultTable val2 = new ResultTable(dataTable3, KnownTableTypes.SpecialTermResults, count, count, true, TimeZoneID);
				SetResultTitle(val2);
				val.Add(val2);
			}
			val.TriggeredRules = GetQueryRuleIds(reader);
			return val;
		}

		private void SetResultTitle(ResultTable table)
		{
			table.Properties["ResultTitle"] = string.Empty;
		}

		private List<Guid> GetQueryRuleIds(SqlDataReader reader)
		{
			List<Guid> list = new List<Guid>();
			reader.NextResult();
			while (reader.Read())
			{
				Guid item = (reader.IsDBNull(0) ? Guid.Empty : reader.GetGuid(0));
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
			return list;
		}

		private DataTable WriteQueryRuleIds()
		{
			DataTable dataTable = QueryRuleIdTable.CreateDataTable();
			if (QueryRules != null)
			{
				foreach (Guid? queryRule in QueryRules)
				{
					if (queryRule.HasValue)
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["QueryRuleId"] = queryRule.Value;
						dataRow["IsActive"] = 1;
						dataRow["OwnerLevel"] = 0;
						dataTable.Rows.Add(dataRow);
					}
				}
			}
			return dataTable;
		}

		private DataTable WriteQuerySegments(List<QuerySegment> querySegments)
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Expected I4, but got Unknown
			DataTable dataTable = QuerySegmentTable.CreateDataTable();
			if (querySegments != null)
			{
				foreach (QuerySegment querySegment in querySegments)
				{
					if (!string.IsNullOrEmpty(querySegment.Segment))
					{
						DataRow dataRow = dataTable.NewRow();
						if (querySegment.Segment.Length <= 100)
						{
							dataRow["Segment"] = querySegment.Segment;
							dataRow["MatchingOption"] = (byte)(int)querySegment.Position.Where;
							dataTable.Rows.Add(dataRow);
						}
					}
				}
			}
			return dataTable;
		}

		private ResultTableCollection GetO14BestBetResults()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Expected O, but got Unknown
			ResultTableCollection val = new ResultTableCollection();
			string value = ExtractPhrasesForSpecialTermsFromQueryTree();
			if (string.IsNullOrEmpty(value))
			{
				return val;
			}
			SqlSession sqlSession = new SqlSession(base.SearchServiceApplication.SearchSettingsDatabaseConnectionString);
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetKeywordInformation");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@Term", SqlDbType.NVarChar, 100).Value = value;
			sqlCommand.Parameters.Add("@ConsumerGpId", SqlDbType.NVarChar, 50).Value = SiteId.ToString();
			sqlCommand.Parameters.Add("@Keyword", SqlDbType.NVarChar, 100).Direction = ParameterDirection.Output;
			sqlCommand.Parameters.Add("@Definition", SqlDbType.NVarChar, 100).Direction = ParameterDirection.Output;
			using (SqlDataReader reader = sqlSession.ExecuteReader(sqlCommand))
			{
				DataTable dataTable = new DataTable(KnownTableTypes.SpecialTermResults);
				dataTable.Load(reader);
				int count = dataTable.Rows.Count;
				if (count > 0)
				{
					ResultTable val2 = new ResultTable(dataTable, KnownTableTypes.SpecialTermResults, count, count, true, TimeZoneID);
					val.Add(val2);
				}
			}
			val.KeywordTerm = sqlCommand.Parameters["@Keyword"].Value as string;
			val.KeywordDefinition = sqlCommand.Parameters["@Definition"].Value as string;
			return val;
		}

		private string ExtractPhrasesForSpecialTermsFromQueryTree()
		{
			TreeNode val = QueryTree;
			TreeNode parentNode = null;
			List<string> list = new List<string>();
			int num = 0;
			while (val != null)
			{
				if ((val is StringNode || val is TokenNode) && IsAllowedParentForSpecialTerms(parentNode))
				{
					AppendPhraseToList(val, list);
				}
				if (num == 0)
				{
					num++;
					parentNode = val;
					val = val.FirstChild;
				}
				else
				{
					val = val.NextSibling;
				}
			}
			if (list.Count <= 0)
			{
				return null;
			}
			return list[list.Count - 1];
		}

		private bool IsAllowedParentForSpecialTerms(TreeNode parentNode)
		{
			if (parentNode == null)
			{
				return true;
			}
			if (parentNode is AndNode)
			{
				return true;
			}
			if (parentNode is OrNode)
			{
				return true;
			}
			if (parentNode is WordsNode)
			{
				return true;
			}
			return false;
		}

		private void AppendPhraseToList(TreeNode treeNode, List<string> phraseList)
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			if (treeNode is StringNode)
			{
				StringNode val = (StringNode)(object)((treeNode is StringNode) ? treeNode : null);
				if ((int)val.Mode != 4)
				{
					phraseList.Add(val.Text.Trim());
				}
			}
			else if (treeNode is TokenNode)
			{
				TokenNode val2 = (TokenNode)(object)((treeNode is TokenNode) ? treeNode : null);
				phraseList.Add(val2.Token.Trim());
			}
		}
	}

	internal const string ResultTitleProperty = "ResultTitle";

	private static string componentName = typeof(BestbetsReaderEvaluator).FullName;

	internal BestbetsReaderEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(BestbetsReader op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new BestbetsReaderProducer(base.QueryPipelineService);
	}
}
