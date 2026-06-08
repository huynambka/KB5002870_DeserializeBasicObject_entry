using System;
using System.Data;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.Flighting;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class LayoutsSelectorEvaluator : QueryPipelineEvaluatorBase<LayoutsSelectorOperator>
{
	private sealed class LayoutsSelectorProducer : QueryPipelineProducerBase<LayoutsSelectorOperator>
	{
		private const string RenderTemplateIdColumn = "RenderTemplateId";

		private const string RenderTemplateIdProperty = "RenderTemplateId";

		private const string GroupTemplateIdProperty = "GroupTemplateId";

		private const string ItemTemplateIdProperty = "ItemTemplateId";

		private const string ResultTitleProperty = "ResultTitle";

		private const string QueryRuleIdProperty = "QueryRuleId";

		private const string ResultTypeIdColumn = "ResultTypeId";

		private IUpdateableResultTableCollectionField _resultField;

		private int _resultFieldPosition;

		private int _searchApplicationIdInputFieldPosition;

		private int _correlationIdInputFieldPosition;

		public LayoutsSelectorProducer(IQueryPipelineService service)
			: base(service)
		{
		}

		protected override void Initialize(TransformationHandler handler)
		{
			_resultFieldPosition = ((RecordProducerBase<LayoutsSelectorOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<LayoutsSelectorOperator>)(object)this).Operator.ResultFieldName);
			_searchApplicationIdInputFieldPosition = ((RecordProducerBase<LayoutsSelectorOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<LayoutsSelectorOperator>)(object)this).Operator.SearchApplicationIdFieldName);
			_correlationIdInputFieldPosition = ((RecordProducerBase<LayoutsSelectorOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<LayoutsSelectorOperator>)(object)this).Operator.CorrelationIdFieldName);
			_resultField = (IUpdateableResultTableCollectionField)handler.GetHolderFor(((RecordProducerBase<LayoutsSelectorOperator>)(object)this).Operator.ResultFieldName);
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Expected O, but got Unknown
			IGuidField val = (IGuidField)((IFieldTuple)record)[_correlationIdInputFieldPosition];
			Guid correlationId = Guid.Empty;
			if (val != null)
			{
				correlationId = (val.GuidValue.HasValue ? val.GuidValue.Value : Guid.Empty);
			}
			QueryConfiguration queryConfiguration = null;
			QueryExecutionContext queryExecutionContext = base.QueryPipelineService.GetQueryExecutionContext(correlationId);
			bool flag = false;
			if (queryExecutionContext != null)
			{
				queryConfiguration = queryExecutionContext.Configuration;
				flag = queryExecutionContext.Configuration.BypassResultTypes;
			}
			ResultTableCollection val2 = (ResultTableCollection)((IFieldTuple)record)[_resultFieldPosition].Value;
			if (val2 != null)
			{
				foreach (ResultTable nonInterleavedResultTable in val2.GetNonInterleavedResultTables())
				{
					string text = null;
					string text2 = null;
					if (nonInterleavedResultTable.Properties != null)
					{
						if (nonInterleavedResultTable.Properties.ContainsKey("QueryRuleId"))
						{
							nonInterleavedResultTable.Properties["QueryRuleId"]?.ToString();
						}
						if (nonInterleavedResultTable.Properties.ContainsKey("GroupTemplateId"))
						{
							object obj = nonInterleavedResultTable.Properties["GroupTemplateId"];
							if (obj != null)
							{
								text = obj.ToString();
								if (string.IsNullOrWhiteSpace(text))
								{
									text = null;
								}
							}
						}
						if (nonInterleavedResultTable.Properties.ContainsKey("ItemTemplateId"))
						{
							object obj2 = nonInterleavedResultTable.Properties["ItemTemplateId"];
							if (obj2 != null)
							{
								text2 = obj2.ToString();
								if (string.IsNullOrWhiteSpace(text2))
								{
									text2 = null;
								}
							}
						}
						if (text == null)
						{
							text = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Group_Default.js";
						}
						if (!nonInterleavedResultTable.Properties.ContainsKey("RenderTemplateId") || nonInterleavedResultTable.Properties["RenderTemplateId"] == null || string.IsNullOrWhiteSpace(nonInterleavedResultTable.Properties["RenderTemplateId"].ToString()))
						{
							nonInterleavedResultTable.Properties["RenderTemplateId"] = text;
						}
					}
					if (VariantConfiguration.IsFeatureEnabled((ExpFeatureId)95) && !(nonInterleavedResultTable.TableType != KnownTableTypes.RelevantResults) && flag)
					{
						continue;
					}
					if (!nonInterleavedResultTable.Table.Columns.Contains("RenderTemplateId"))
					{
						nonInterleavedResultTable.AddColumn("RenderTemplateId");
					}
					foreach (DataRow row in nonInterleavedResultTable.Table.Rows)
					{
						string value = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Default.js";
						int result = 0;
						if (text2 != null)
						{
							value = text2;
						}
						else if (nonInterleavedResultTable.TableType == KnownTableTypes.SpecialTermResults)
						{
							value = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_BestBet.js";
						}
						else if (nonInterleavedResultTable.TableType == KnownTableTypes.PersonalFavoriteResults)
						{
							value = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_PersonalFavorite.js";
						}
						else
						{
							if (nonInterleavedResultTable.Table.Columns.Contains("ResultTypeId"))
							{
								object obj3 = row["ResultTypeId"];
								if (obj3 != null)
								{
									int.TryParse(obj3.ToString(), out result);
								}
							}
							if (queryConfiguration != null && result > 0)
							{
								ResultItemType resultItemType = queryConfiguration.GetResultItemType(result);
								if (resultItemType != null)
								{
									value = resultItemType.DisplayTemplateUrl;
								}
								else
								{
									ULS.SendTraceTag(5644319u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "Unknown result type id: {0}", new object[1] { result });
								}
							}
						}
						if (row["RenderTemplateId"] == null || string.IsNullOrWhiteSpace(row["RenderTemplateId"].ToString()))
						{
							row["RenderTemplateId"] = value;
						}
					}
				}
			}
			_resultField.ResultTableCollectionValue = val2;
			((TransformationBasedProducer<LayoutsSelectorOperator>)this).SetNextRecord();
		}
	}

	internal LayoutsSelectorEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(LayoutsSelectorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new LayoutsSelectorProducer(base.QueryPipelineService);
	}
}
