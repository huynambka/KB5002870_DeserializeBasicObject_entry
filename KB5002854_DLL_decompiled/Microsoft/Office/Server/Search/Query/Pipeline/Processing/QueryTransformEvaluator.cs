using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;
using Microsoft.Office.Server.Search.Query.Pipeline.Utilities;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.Office.Server.Search.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class QueryTransformEvaluator : QueryPipelineEvaluatorBase<QueryTransformOperator>
{
	private sealed class QueryTransformProducer : QueryPipelineProducerBase<QueryTransformOperator>
	{
		private const string SortListPropertyName = "SortList";

		private static readonly Guid DisableSortSpecOverridesFor3SRoutedQueriesKillswitch = new Guid("B76505FE-FC6E-4A20-B8F1-6F4DDF9D3818");

		private int _correlationIdInputFieldPosition;

		private int _queryTextInputFieldPosition;

		private int _queryIdFieldPosition;

		private int _sourceIdFieldPosition;

		private static readonly Guid BestBetsSourceId = new Guid("88279E87-6B55-4CD7-99A3-2CC5CC2E4924");

		internal QueryTransformProducer(IQueryPipelineService service)
			: base(service)
		{
		}

		protected override void Initialize(TransformationHandler handler)
		{
			_correlationIdInputFieldPosition = ((RecordProducerBase<QueryTransformOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QueryTransformOperator>)(object)this).Operator.CorrelationIdFieldName);
			_queryTextInputFieldPosition = ((RecordProducerBase<QueryTransformOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QueryTransformOperator>)(object)this).Operator.QueryTextFieldName);
			_queryIdFieldPosition = ((RecordProducerBase<QueryTransformOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QueryTransformOperator>)(object)this).Operator.QueryIdFieldName);
			_sourceIdFieldPosition = ((RecordProducerBase<QueryTransformOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QueryTransformOperator>)(object)this).Operator.SourceIdFieldName);
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected O, but got Unknown
			IGuidField val = (IGuidField)((IFieldTuple)record)[_correlationIdInputFieldPosition];
			QueryExecutionContext queryExecutionContext = null;
			if (((IField)val).IsNull())
			{
				ULS.SendTraceTag(922591u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryTransformEvaluator: Cannot retrieve query execution context. CorrelationId is null.");
				((TransformationBasedProducer<QueryTransformOperator>)this).SetNextRecord();
				return;
			}
			Guid guid = Guid.Empty;
			if (val.GuidValue.HasValue)
			{
				guid = val.GuidValue.Value;
			}
			ITextualField queryTextField = (ITextualField)((IFieldTuple)record)[_queryTextInputFieldPosition];
			queryExecutionContext = base.QueryPipelineService.GetQueryExecutionContext(guid);
			if (queryExecutionContext == null)
			{
				ULS.SendTraceTag(922592u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryTransformProducer: Cannot retrieve query execution context for CorrelationId={0}", guid);
				((TransformationBasedProducer<QueryTransformOperator>)this).SetNextRecord();
				return;
			}
			List<QueryRuleEvaluationRecord> list = new List<QueryRuleEvaluationRecord>(SelectRulesToExecute(queryExecutionContext));
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(6324292u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "The {0} triggered rules are:\n{1}", list.Count, string.Join("\n", list.Select((QueryRuleEvaluationRecord t) => t.QueryRule.Id.ToString())));
			}
			else if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium))
			{
				if (list.Count == 0)
				{
					ULS.SendTraceTag(6324293u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "There are no triggered query rules");
				}
				else
				{
					ULS.SendTraceTag(6324294u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "The {0} triggered rules are:{1}", list.Count, string.Join(",", list.Select((QueryRuleEvaluationRecord t) => " Id:" + t.QueryRule.Id.ToString())));
				}
			}
			if (!KillSwitch.IsActivated(QueryPipelineConstants.ExtendedBestBetSourceKillswitch, "1/30/2018", "ExtendedBestBetSourceKillswitch") && (Guid)queryExecutionContext.Configuration.QueryProperties["SourceId"] == BestBetsSourceId)
			{
				CreateRecordForBestBetQuery(list, queryTextField, queryExecutionContext);
				((TransformationBasedProducer<QueryTransformOperator>)this).SetNextRecord();
				return;
			}
			if (list.Any())
			{
				CreateRecordsForResultBlockQueries(list, queryExecutionContext);
			}
			CreateRecordForBestBetQuery(list, queryTextField, queryExecutionContext);
			CreateRecordForPersonalFavoritesQuery(list, queryExecutionContext);
			CreateRecordForSubstrateQuery(list, queryExecutionContext);
			CreateRecordForFillInQuery(queryExecutionContext);
			if (!queryExecutionContext.EvaluationOnly)
			{
				RemoveDuplicateQueries(queryExecutionContext.QueryRoutingRecords, queryExecutionContext);
			}
			((TransformationBasedProducer<QueryTransformOperator>)this).SetNextRecord();
		}

		private IEnumerable<QueryRuleEvaluationRecord> SelectRulesToExecute(QueryExecutionContext executionContext)
		{
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			if (!executionContext.Configuration.QueryProperties.ContainsKey("EnableQueryRules") || !(((bool?)executionContext.Configuration.QueryProperties["EnableQueryRules"]) ?? false))
			{
				return new List<QueryRuleEvaluationRecord>();
			}
			IEnumerable<QueryRuleEvaluationRecord> enumerable = from record in executionContext.QueryRuleEvaluationRecords
				where record.Triggered && record.QueryRule.GroupId.HasValue && record.QueryRule.GroupId.Value != Guid.Empty
				orderby record.QueryRule.GroupId.Value, record.QueryRule.OrderInGroup
				select record;
			if (!executionContext.EvaluationOnly)
			{
				Guid guid = Guid.Empty;
				GroupProcessingDirective val = (GroupProcessingDirective)1;
				foreach (QueryRuleEvaluationRecord item in enumerable)
				{
					QueryRule queryRule = item.QueryRule;
					if (!queryRule.GroupId.HasValue)
					{
						continue;
					}
					if (queryRule.GroupId.Value == guid)
					{
						if ((int)val == 0)
						{
							item.ExcludeEvaluation();
							ULS.SendTraceTag(922593u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryTransformEvaluator: Excluded Query Rule {0} from triggered rules based on group membership", queryRule.Id);
						}
						else
						{
							val = queryRule.ProcessingDirective;
						}
					}
					else
					{
						guid = queryRule.GroupId.Value;
						val = queryRule.ProcessingDirective;
					}
				}
			}
			IEnumerable<QueryRuleEvaluationRecord> enumerable2 = executionContext.QueryRuleEvaluationRecords.Where((QueryRuleEvaluationRecord i) => i.Triggered);
			if (!executionContext.EvaluationOnly && (!IsCurrentUserWithEcal() || SearchAdminUtils.IsSPFSKU()))
			{
				enumerable2 = enumerable2.Where((QueryRuleEvaluationRecord evalRec) => !evalRec.QueryRule.IsEnterpriseOnly);
			}
			if (!executionContext.EvaluationOnly)
			{
				DateTime now = DateTime.Now;
				DateTime dateTime = new DateTime(now.Year, now.Month, now.Day);
				DateTime dateTime2 = dateTime.AddDays(1.0);
				DateTime todaysDateInUtc = dateTime.ToUniversalTime();
				DateTime tommorrowsDateInUtc = dateTime2.ToUniversalTime();
				enumerable2 = enumerable2.Where((QueryRuleEvaluationRecord evalRec) => (!evalRec.QueryRule.StartDate.HasValue || evalRec.QueryRule.StartDate.Value < tommorrowsDateInUtc) && (!evalRec.QueryRule.EndDate.HasValue || evalRec.QueryRule.EndDate.Value >= todaysDateInUtc));
			}
			return enumerable2;
		}

		private bool IsCurrentUserWithEcal()
		{
			if ((SPPersistedObject)(object)base.QueryPipelineService.SearchApplication == (SPPersistedObject)null || (SPPersistedObject)(object)((SPServiceApplication)base.QueryPipelineService.SearchApplication).Service == (SPPersistedObject)null)
			{
				return true;
			}
			return ((SPServiceApplication)base.QueryPipelineService.SearchApplication).Service.IsUserLicensedForEntity("EntSearch");
		}

		private bool DisableResultBlockAction(CreateResultBlockAction queryAction, IReadOnlyPropertyCollection queryProperties)
		{
			bool? flag = null;
			if (queryProperties.ContainsKey("EnableResultBlocksOnAllPages"))
			{
				flag = (bool?)queryProperties["EnableResultBlocksOnAllPages"];
			}
			bool? flag2 = null;
			if (queryProperties.ContainsKey("EnableResultBlocksOnRefinement"))
			{
				flag2 = (bool?)queryProperties["EnableResultBlocksOnRefinement"];
			}
			if (QueryPipelineProducerBase<QueryTransformOperator>.IsNextPageQuery(queryProperties) && ((!flag.HasValue && !queryAction.EnableOnAllPages) || (flag.HasValue && !flag.Value)))
			{
				return true;
			}
			if (QueryPipelineProducerBase<QueryTransformOperator>.IsRefinementQuery(queryProperties) && ((!flag2.HasValue && !queryAction.EnableOnRefinement) || (flag2.HasValue && !flag2.Value)))
			{
				return true;
			}
			if (QueryPipelineProducerBase<QueryTransformOperator>.IsMoreLinkQuery(queryProperties))
			{
				return true;
			}
			return false;
		}

		private bool DisableBestBetAction(AssignBestBetsAction queryAction, IReadOnlyPropertyCollection queryProperties)
		{
			if (QueryPipelineProducerBase<QueryTransformOperator>.IsNextPageQuery(queryProperties) && !queryAction.EnableOnAllPages)
			{
				return true;
			}
			if (QueryPipelineProducerBase<QueryTransformOperator>.IsRefinementQuery(queryProperties) && !queryAction.EnableOnRefinement)
			{
				return true;
			}
			if (QueryPipelineProducerBase<QueryTransformOperator>.IsMoreLinkQuery(queryProperties))
			{
				return true;
			}
			return false;
		}

		private void CreateRecordsForResultBlockQueries(IEnumerable<QueryRuleEvaluationRecord> triggeredRules, QueryExecutionContext executionContext)
		{
			if (executionContext.Configuration.QueryProperties.ContainsKey("MaxNumberOfQueriesToInterleave"))
			{
				_ = (int)executionContext.Configuration.QueryProperties["MaxNumberOfQueriesToInterleave"];
			}
			IEnumerable<QueryRuleEvaluationRecord> enumerable = from record in triggeredRules
				where ((OrderedCollectionBase<CreateResultBlockAction>)(object)record.QueryRule.CreateResultBlockActions).Count > 0
				orderby record.QueryRule.GroupId, record.QueryRule.OrderInGroup
				select record;
			int num = 0;
			int num2 = 0;
			foreach (QueryRuleEvaluationRecord item in enumerable)
			{
				QueryRule queryRule = item.QueryRule;
				foreach (CreateResultBlockAction item2 in (OrderedCollectionBase<CreateResultBlockAction>)(object)queryRule.CreateResultBlockActions)
				{
					if (!DisableResultBlockAction(item2, executionContext.Configuration.QueryProperties))
					{
						ResultBlockRoutingRecord resultBlockRoutingRecord = CreateQueryRoutingRecordForResultBlock(item2, item, executionContext);
						if (resultBlockRoutingRecord != null)
						{
							num2 = (resultBlockRoutingRecord.ResultBlockOrder = num2 + 1);
							ApplyReorderingRules(resultBlockRoutingRecord.Properties);
							executionContext.AddQueryRoutingRecord(resultBlockRoutingRecord.QueryId, resultBlockRoutingRecord);
							num++;
						}
					}
				}
			}
		}

		private void CreateRecordForBestBetQuery(IEnumerable<QueryRuleEvaluationRecord> triggeredRules, ITextualField queryTextField, QueryExecutionContext executionContext)
		{
			try
			{
				IEnumerable<QueryRuleEvaluationRecord> enumerable = triggeredRules.Where((QueryRuleEvaluationRecord i) => i.QueryRule.AssignBestBetsAction != null);
				IReadOnlyPropertyCollection queryProperties = executionContext.Configuration.QueryProperties;
				bool flag = true;
				bool propertyValue = QueryPipelineProducerBase<QueryTransformOperator>.GetPropertyValue(null, queryProperties, "EnableQueryRules", defaultValue: true);
				bool propertyValue2 = QueryPipelineProducerBase<QueryTransformOperator>.GetPropertyValue(null, queryProperties, "ProcessBestBets", defaultValue: true);
				if (!propertyValue || !propertyValue2)
				{
					Version version = new Version(QueryPipelineProducerBase<QueryTransformOperator>.GetPropertyValue(null, queryProperties, "PropertiesContractVersion", QueryPipelineConstants.PropertiesContractVersionDefault.ToString()));
					if (!SPSearchUtility.IsVersionO14(version) && !SPSearchUtility.IsVersionO14point5(version))
					{
						flag = false;
					}
				}
				if (!flag)
				{
					return;
				}
				BestBetRoutingRecord bestBetRoutingRecord = new BestBetRoutingRecord("BestBet Query", QueryRoutingRecord.QueryType.BestBet);
				foreach (QueryRuleEvaluationRecord item in enumerable)
				{
					if (!DisableBestBetAction(item.QueryRule.AssignBestBetsAction, queryProperties))
					{
						bestBetRoutingRecord.QueryRuleIds.Add(item.QueryRule.Id);
					}
				}
				if (bestBetRoutingRecord.QueryRuleIds.Count > 0 || (!QueryPipelineProducerBase<QueryTransformOperator>.IsNextPageQuery(queryProperties) && !QueryPipelineProducerBase<QueryTransformOperator>.IsRefinementQuery(queryProperties)))
				{
					bestBetRoutingRecord.QueryTextField = queryTextField;
					bestBetRoutingRecord.Properties = CopyQueryProperties(queryProperties);
					bestBetRoutingRecord.SourceId = Guid.Parse("88279E87-6B55-4CD7-99A3-2CC5CC2E4924");
					executionContext.AddQueryRoutingRecord(bestBetRoutingRecord.QueryId, bestBetRoutingRecord);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2172436u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception while creating record for best bet query id {0}: {1}", "BestBet Query", Logs.ExceptionInfo(ex));
				executionContext.AddQueryError("BestBet Query", ex);
			}
		}

		private void CreateRecordForPersonalFavoritesQuery(IEnumerable<QueryRuleEvaluationRecord> triggeredRules, QueryExecutionContext executionContext)
		{
			try
			{
				IReadOnlyPropertyCollection queryProperties = executionContext.Configuration.QueryProperties;
				if (QueryPipelineProducerBase<QueryTransformOperator>.GetPropertyValue(null, queryProperties, "ProcessPersonalFavorites", defaultValue: true) && !QueryPipelineProducerBase<QueryTransformOperator>.IsNextPageQuery(queryProperties) && !QueryPipelineProducerBase<QueryTransformOperator>.IsRefinementQuery(queryProperties))
				{
					QueryRoutingRecord queryRoutingRecord = new QueryRoutingRecord("PersonalFavorite Query", QueryRoutingRecord.QueryType.PersonalFavorite);
					queryRoutingRecord.Properties = CopyQueryProperties(executionContext.Configuration.QueryProperties);
					queryRoutingRecord.SourceId = Guid.Parse("CD0B4EA8-749C-4bcb-9C27-3CD8355BB774");
					executionContext.AddQueryRoutingRecord(queryRoutingRecord.QueryId, queryRoutingRecord);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2172437u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception while creating record for personal favorites query id {0}: {1}", "PersonalFavorite Query", Logs.ExceptionInfo(ex));
				executionContext.AddQueryError("PersonalFavorite Query", ex);
			}
		}

		private void CreateRecordForSubstrateQuery(IEnumerable<QueryRuleEvaluationRecord> triggeredRules, QueryExecutionContext executionContext)
		{
			//IL_0201: Expected O, but got Unknown
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				string queryId = (string)executionContext.Configuration.QueryProperties["Id"];
				_ = (Guid)executionContext.Configuration.QueryProperties["SourceId"];
				SubstrateRoutingRecord substrateRoutingRecord = new SubstrateRoutingRecord(queryId, QueryRoutingRecord.QueryType.Substrate);
				substrateRoutingRecord.Properties = CopyQueryProperties(executionContext.Configuration.QueryProperties);
				IEnumerable<QueryRuleEvaluationRecord> enumerable = triggeredRules.Where((QueryRuleEvaluationRecord i) => i.QueryRule.ChangeQueryAction != null);
				if (enumerable.Count() == 1 || (executionContext.EvaluationOnly && enumerable.Count() > 1))
				{
					QueryRuleEvaluationRecord ruleEvaluation = enumerable.First();
					ApplyChangeQueryActionTransformToSubstrate(substrateRoutingRecord, ruleEvaluation, executionContext.Configuration);
				}
				else if (enumerable.Count() > 1)
				{
					ULS.SendTraceTag(6324295u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ignoring query transformation rules because there are several ({0})", enumerable.Count());
				}
				ApplySourceTransform(substrateRoutingRecord, executionContext, isSubstrateRecord: true);
				ApplyReorderingRules(substrateRoutingRecord.Properties);
				executionContext.AddQueryRoutingRecord(substrateRoutingRecord.QueryId, substrateRoutingRecord);
				if (!executionContext.EvaluationOnly || enumerable.Count() <= 1)
				{
					return;
				}
				int num = 0;
				foreach (QueryRuleEvaluationRecord item in enumerable)
				{
					if (item.QueryRule.Id == substrateRoutingRecord.QueryRule.Id)
					{
						substrateRoutingRecord.UI_MatchedActionTooltip = StringResourceManager.GetString((LocStringId)4110);
						continue;
					}
					SubstrateRoutingRecord substrateRoutingRecord2 = new SubstrateRoutingRecord(queryId, QueryRoutingRecord.QueryType.Substrate);
					substrateRoutingRecord2.Properties = CopyQueryProperties(executionContext.Configuration.QueryProperties);
					ApplyChangeQueryActionTransformToSubstrate(substrateRoutingRecord2, item, executionContext.Configuration);
					ApplySourceTransform(substrateRoutingRecord2, executionContext, isSubstrateRecord: true);
					ApplyReorderingRules(substrateRoutingRecord2.Properties);
					substrateRoutingRecord2.UI_MatchedActionTooltip = StringResourceManager.GetString((LocStringId)4110);
					executionContext.AddQueryRoutingRecord($"{substrateRoutingRecord2.QueryId}-{num}", substrateRoutingRecord2);
					num++;
				}
			}
			catch (QueryTransformInvalidPropertyInternalException ex)
			{
				QueryTransformInvalidPropertyInternalException ex2 = ex;
				ULS.SendTraceTag(1978509u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryTransformEvaluator: Exception while transformating query, invalid property value for query property, Exception {0}", Logs.ExceptionInfo((Exception)(object)ex2));
				throw new QueryTransformInvalidPropertyException();
			}
		}

		private void ApplyChangeQueryActionTransformToSubstrate(SubstrateRoutingRecord routingRecord, QueryRuleEvaluationRecord ruleEvaluation, QueryConfiguration queryConfiguration)
		{
			QueryTransform queryTransform = ruleEvaluation.QueryRule.ChangeQueryAction.QueryTransform;
			if (queryTransform == null)
			{
				ULS.SendTraceTag(922594u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryTransformEvaluator: Cannot apply query transformation to the substrate. QueryTransform property is NULL. Query Rule Id : {0}, ChangeQueryAction Id: {1}.", ruleEvaluation.QueryRule.Id.ToString(), ((QueryAction)ruleEvaluation.QueryRule.ChangeQueryAction).Id.ToString());
			}
			else
			{
				ApplyQueryTransform((IReadOnlyPropertyCollection)(object)routingRecord.Properties, routingRecord.Properties, queryTransform, ruleEvaluation, queryConfiguration, isSubstrateRecord: true);
				routingRecord.QueryAction = (QueryAction)(object)ruleEvaluation.QueryRule.ChangeQueryAction;
				routingRecord.QueryRuleEvaluation = ruleEvaluation;
			}
		}

		private void ApplySourceTransform(QueryRoutingRecord routingRecord, QueryExecutionContext executionContext, bool isSubstrateRecord)
		{
			Guid sourceId = routingRecord.SourceId;
			ISource source = executionContext.Configuration.GetSource(sourceId);
			if (source != null && source.QueryTransform != null)
			{
				ApplyQueryTransform((IReadOnlyPropertyCollection)(object)routingRecord.Properties, routingRecord.Properties, source.QueryTransform, null, executionContext.Configuration, isSubstrateRecord, sourceId);
				if (routingRecord is SubstrateRoutingRecord)
				{
					SubstrateRoutingRecord substrateRoutingRecord = routingRecord as SubstrateRoutingRecord;
					substrateRoutingRecord.SourceQueryTranform = source.QueryTransform;
				}
			}
		}

		private void CreateRecordForFillInQuery(QueryExecutionContext executionContext)
		{
			try
			{
				if (executionContext.QueryRoutingRecords.Where((QueryRoutingRecord record) => record.Type == QueryRoutingRecord.QueryType.Substrate).Count() == 0 || !executionContext.Configuration.QueryProperties.ContainsKey("FillIn") || string.IsNullOrWhiteSpace((string)executionContext.Configuration.QueryProperties["FillIn"]) || !((string)executionContext.Configuration.QueryProperties["FillIn"]).ToLowerInvariant().Equals("f4ac6500-12eb-46aa-86d4-df3f82bc6130") || !executionContext.Configuration.QueryProperties.ContainsKey("FillInQueryText") || string.IsNullOrWhiteSpace((string)executionContext.Configuration.QueryProperties["FillInQueryText"]))
				{
					return;
				}
				string text = (string)executionContext.Configuration.QueryProperties["FillInQueryText"];
				text = QueryTemplateHelper.ReplaceParametersInTemplate(text, (Dictionary<string, object>)null, executionContext.Configuration.QueryProperties, false, (List<string>)null, (Guid?)null);
				string propertyValue = (executionContext.Configuration.QueryProperties.ContainsKey("FillInRelevanceModelId") ? ((string)executionContext.Configuration.QueryProperties["FillInRelevanceModelId"]) : string.Empty);
				string text2 = (string)executionContext.Configuration.QueryProperties["Id"];
				FillInRoutingRecord fillInRoutingRecord = new FillInRoutingRecord("f4ac6500-12eb-46aa-86d4-df3f82bc6130", QueryRoutingRecord.QueryType.FillIn);
				fillInRoutingRecord.Properties = CopyQueryProperties(executionContext.Configuration.QueryProperties);
				SetQueryProperty(fillInRoutingRecord.Properties._Properties, "QueryText", text);
				SetQueryProperty(fillInRoutingRecord.Properties._Properties, "RankingModelId", propertyValue);
				fillInRoutingRecord.SubstrateQueryId = text2;
				fillInRoutingRecord.SourceId = GetDefaultSourceIfEmpty(fillInRoutingRecord.Properties._Properties, executionContext.Configuration);
				QueryRoutingRecord queryRoutingRecord = executionContext.GetQueryRoutingRecord(text2);
				if (queryRoutingRecord != null)
				{
					SubstrateRoutingRecord substrateRoutingRecord = (SubstrateRoutingRecord)queryRoutingRecord;
					if (substrateRoutingRecord.Properties.ContainsKey("SelectProperties"))
					{
						InternalSetQueryProperty(fillInRoutingRecord.Properties._Properties, "SelectProperties", substrateRoutingRecord.Properties["SelectProperties"]);
					}
				}
				else if (executionContext.Configuration.QueryProperties.ContainsKey("SelectProperties"))
				{
					InternalSetQueryProperty(fillInRoutingRecord.Properties._Properties, "SelectProperties", executionContext.Configuration.QueryProperties["SelectProperties"]);
				}
				executionContext.AddQueryRoutingRecord(fillInRoutingRecord.QueryId, fillInRoutingRecord);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2172438u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception while creating record for fill in query id {0}: {1}", "f4ac6500-12eb-46aa-86d4-df3f82bc6130", Logs.ExceptionInfo(ex));
				executionContext.AddQueryError("f4ac6500-12eb-46aa-86d4-df3f82bc6130", ex);
			}
		}

		private Guid GetDefaultSourceIfEmpty(PropertyBag properties, QueryConfiguration queryConfiguration)
		{
			Guid guid = Guid.Empty;
			if (properties != null && properties.ContainsKey("SourceId"))
			{
				guid = (Guid)properties["SourceId"];
			}
			if (guid == Guid.Empty)
			{
				guid = (Guid)queryConfiguration.QueryProperties["SourceId"];
			}
			return guid;
		}

		private ResultBlockRoutingRecord CreateQueryRoutingRecordForResultBlock(CreateResultBlockAction resultBlockAction, QueryRuleEvaluationRecord ruleEvaluation, QueryExecutionContext executionContext)
		{
			ResultBlockRoutingRecord resultBlockRoutingRecord = null;
			QueryTransform queryTransform = resultBlockAction.QueryTransform;
			if (queryTransform == null)
			{
				ULS.SendTraceTag(922624u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryTransformEvaluator: Cannot create query for result block. QueryTransform property is NULL. Query Rule Id : {0}, CreateResultBlockAction Id: {1}.", ruleEvaluation.QueryRule.Id.ToString(), ((QueryAction)resultBlockAction).Id.ToString());
				return null;
			}
			try
			{
				resultBlockRoutingRecord = new ResultBlockRoutingRecord(queryTransform.Id.ToString(), QueryRoutingRecord.QueryType.ResultBlock);
				resultBlockRoutingRecord.Properties = CopyQueryProperties(executionContext.Configuration.QueryProperties);
				if (resultBlockRoutingRecord.Properties != null && resultBlockRoutingRecord.Properties.ContainsKey("OriginalQueryText"))
				{
					resultBlockRoutingRecord.Properties["QueryText"] = resultBlockRoutingRecord.Properties["OriginalQueryText"];
				}
				if (QueryPipelineProducerBase<QueryTransformOperator>.GetPropertyValue(null, executionContext.Configuration.QueryProperties, "EnableInterleaving", defaultValue: true))
				{
					resultBlockRoutingRecord.Properties["Refiners"] = null;
				}
				resultBlockRoutingRecord.Properties["StartRow"] = 0;
				ApplyQueryTransform(executionContext.Configuration.QueryProperties, resultBlockRoutingRecord.Properties, queryTransform, ruleEvaluation, executionContext.Configuration, isSubstrateRecord: false);
				Dictionary<string, object> dictionary = PopulateBoundVariables(ruleEvaluation, executionContext.Configuration.QueryProperties);
				int num = (int)executionContext.Configuration.QueryProperties["UILanguage"];
				string text = string.Empty;
				if (!resultBlockAction.ResultTitle.TryGetValueForLCID(num, ref text))
				{
					text = resultBlockAction.ResultTitle.DefaultLanguageString;
				}
				if (!string.IsNullOrEmpty(text))
				{
					resultBlockRoutingRecord.ResultTitle = QueryTemplateHelper.ReplaceParametersInTemplate(text, dictionary, executionContext.Configuration.QueryProperties, false, (List<string>)null, (Guid?)null);
				}
				if (!string.IsNullOrEmpty(resultBlockAction.ResultTitleUrl))
				{
					resultBlockRoutingRecord.ResultTitleUrl = QueryTemplateHelper.ReplaceParametersInTemplate(resultBlockAction.ResultTitleUrl, dictionary, executionContext.Configuration.QueryProperties, true, BuiltInQueryParameters.ResultTitleUrlTemplateParametersToIgnore, (Guid?)null);
				}
				resultBlockRoutingRecord.GroupTemplateId = resultBlockAction.GroupTemplateId;
				resultBlockRoutingRecord.ItemTemplateId = resultBlockAction.ItemTemplateId;
				resultBlockRoutingRecord.QueryAction = (QueryAction)(object)resultBlockAction;
				resultBlockRoutingRecord.QueryRuleEvaluation = ruleEvaluation;
				resultBlockRoutingRecord.AlwaysShow = resultBlockAction.AlwaysShow;
				resultBlockRoutingRecord.SourceId = GetDefaultSourceIfEmpty(resultBlockRoutingRecord.Properties._Properties, executionContext.Configuration);
				ApplySourceTransform(resultBlockRoutingRecord, executionContext, isSubstrateRecord: false);
				int num2 = CalculateNumberOfResultsForQuery((IReadOnlyPropertyCollection)(object)resultBlockRoutingRecord.Properties, executionContext.Configuration);
				SetQueryProperty(resultBlockRoutingRecord.Properties._Properties, "RowLimit", num2);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2172439u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception while creating record for result block query id {0}: {1}", queryTransform.Id.ToString(), Logs.ExceptionInfo(ex));
				executionContext.AddQueryError(queryTransform.Id.ToString(), ex);
				resultBlockRoutingRecord = null;
			}
			return resultBlockRoutingRecord;
		}

		private QueryProperties CopyQueryProperties(IReadOnlyPropertyCollection sourceProperties)
		{
			object obj = ((ICloneable)sourceProperties).Clone();
			return (QueryProperties)((obj is QueryProperties) ? obj : null);
		}

		private void ApplyQueryTransform(IReadOnlyPropertyCollection sourceProperties, QueryProperties targetProperties, QueryTransform queryTransform, QueryRuleEvaluationRecord ruleEvaluation, QueryConfiguration queryConfiguration, bool isSubstrateRecord, Guid? sourceId = null)
		{
			if (queryTransform.OverrideProperties != null && ((PropertyBag)queryTransform.OverrideProperties).ContainsKey("SourceId"))
			{
				Guid empty = Guid.Empty;
				empty = (Guid)((PropertyBag)queryTransform.OverrideProperties)["SourceId"];
				Guid value = empty;
				Guid? sourceId2 = queryTransform.SourceId;
				if (value != sourceId2)
				{
					((PropertyBag)queryTransform.OverrideProperties)["SourceId"] = queryTransform.SourceId;
				}
			}
			StringCollection stringCollection = null;
			if (targetProperties._Properties.ContainsKey("SelectProperties") && targetProperties._Properties["SelectProperties"] != null)
			{
				stringCollection = targetProperties._Properties["SelectProperties"] as StringCollection;
			}
			if (stringCollection == null)
			{
				stringCollection = new StringCollection();
			}
			if (queryTransform.OverrideProperties != null && ((PropertyBag)queryTransform.OverrideProperties).ContainsKey("SelectProperties"))
			{
				StringCollection stringCollection2 = (StringCollection)((PropertyBag)queryTransform.OverrideProperties)["SelectProperties"];
				if (stringCollection2 != null && stringCollection2.Count > 0)
				{
					StringEnumerator enumerator = stringCollection2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							string current = enumerator.Current;
							if (!stringCollection.Contains(current))
							{
								stringCollection.Add(current);
							}
						}
					}
					finally
					{
						if (enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
					}
				}
			}
			Guid guid = (Guid)sourceProperties["SourceId"];
			if (queryTransform.SourceId.HasValue)
			{
				Guid value2 = guid;
				Guid? sourceId3 = queryTransform.SourceId;
				if (value2 != sourceId3)
				{
					StringCollection providerDefaultSelectProperties = GetProviderDefaultSelectProperties(queryTransform, queryConfiguration);
					if (providerDefaultSelectProperties != null && providerDefaultSelectProperties.Count > 0)
					{
						StringEnumerator enumerator2 = providerDefaultSelectProperties.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								string current2 = enumerator2.Current;
								if (!stringCollection.Contains(current2))
								{
									stringCollection.Add(current2);
								}
							}
						}
						finally
						{
							if (enumerator2 is IDisposable disposable2)
							{
								disposable2.Dispose();
							}
						}
					}
				}
			}
			EnsurePathHandling(stringCollection);
			if (stringCollection.Count > 0)
			{
				InternalSetQueryProperty(targetProperties._Properties, "SelectProperties", stringCollection);
			}
			if (queryTransform.OverrideProperties != null)
			{
				foreach (KeyValuePair<string, object> item in (PropertyBag)queryTransform.OverrideProperties)
				{
					if (item.Key == "SelectProperties")
					{
						continue;
					}
					if (!SPKillSwitch.IsActivated(DisableSortSpecOverridesFor3SRoutedQueriesKillswitch, "2018-1-3", "DisableSortSpecOverridesFor3SRoutedQueriesKillswitch"))
					{
						if (isSubstrateRecord && string.Equals(item.Key, "SortList", StringComparison.Ordinal) && targetProperties.ContainsKey("3SRouted"))
						{
							ULS.SendTraceTag(34412117u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Skipping SortList property expression for 3SRouted queries.");
						}
						else
						{
							InternalSetQueryProperty(targetProperties._Properties, item.Key, item.Value);
						}
					}
					else
					{
						InternalSetQueryProperty(targetProperties._Properties, item.Key, item.Value);
					}
				}
			}
			targetProperties.Id = queryTransform.Id.ToString();
			if (queryTransform.SourceId.HasValue)
			{
				targetProperties.SourceId = queryTransform.SourceId.Value;
				ULS.SendTraceTag(6117147u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Setting source id based on the query transform to {0}.", targetProperties.SourceId);
			}
			ExecuteQueryPropertyExpressions(queryTransform, targetProperties, queryConfiguration);
			Dictionary<string, object> dictionary = PopulateBoundVariables(ruleEvaluation, sourceProperties);
			string propertyValue = QueryTemplateHelper.ReplaceParametersInTemplate(queryTransform.QueryTemplate, dictionary, sourceProperties, false, (List<string>)null, sourceId);
			SetQueryProperty(targetProperties._Properties, "QueryText", propertyValue);
			OverrideReorderingRules(queryTransform, targetProperties);
		}

		private StringCollection GetProviderDefaultSelectProperties(QueryTransform queryTransform, QueryConfiguration queryConfiguration)
		{
			Guid guid = Guid.Empty;
			if (queryTransform.SourceId.HasValue)
			{
				guid = queryTransform.SourceId.Value;
			}
			if (guid == Guid.Empty)
			{
				guid = GetDefaultSourceIfEmpty((PropertyBag)(object)queryTransform.OverrideProperties, queryConfiguration);
			}
			ISource source = queryConfiguration.GetSource(guid);
			if (source == null)
			{
				return null;
			}
			ISearchProvider searchProvider = (ISearchProvider)(object)queryConfiguration.GetSearchProvider(source.ProviderId);
			if (searchProvider == null)
			{
				return null;
			}
			StringCollection result = null;
			if (searchProvider.Id == SearchProvider.LocalSharePointProviderGuid)
			{
				result = Configuration.Properties;
			}
			else if (searchProvider.Id == SearchProvider.LocalPeopleProviderGuid)
			{
				result = Configuration.PeopleProperties;
			}
			return result;
		}

		private void ExecuteQueryPropertyExpressions(QueryTransform queryTransform, QueryProperties targetProperties, QueryConfiguration queryConfiguration)
		{
			//IL_001b: Expected O, but got Unknown
			QueryPropertyExpressionCalculator queryPropertyExpressionCalculator = queryConfiguration.GetQueryPropertyExpressionCalculator(queryTransform.Id);
			if (queryPropertyExpressionCalculator != null)
			{
				try
				{
					queryPropertyExpressionCalculator.Execute(targetProperties);
				}
				catch (SearchObjectExpressionException ex)
				{
					SearchObjectExpressionException ex2 = ex;
					ULS.SendTraceTag(2233797u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Query Property Expression failed to execute. Exception {0}", Logs.ExceptionInfo((Exception)(object)ex2));
				}
			}
		}

		private void OverrideReorderingRules(QueryTransform transform, QueryProperties targetProperties)
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected O, but got Unknown
			ReorderingRuleCollection val = null;
			if (transform.OverrideProperties != null && ((PropertyBag)transform.OverrideProperties).ContainsKey("RankRules") && ((PropertyBag)transform.OverrideProperties)["RankRules"] != null)
			{
				val = (ReorderingRuleCollection)((PropertyBag)transform.OverrideProperties)["RankRules"];
				KeywordQueryProperties val2 = (KeywordQueryProperties)(object)((targetProperties is KeywordQueryProperties) ? targetProperties : null);
				if (val2 != null)
				{
					val2.ReorderingRules = val;
				}
			}
		}

		private void ApplyReorderingRules(QueryProperties properties)
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Expected O, but got Unknown
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Expected O, but got Unknown
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Expected O, but got Unknown
			if (!properties.ContainsKey("QueryText") || string.IsNullOrEmpty((string)properties["QueryText"]) || !properties.ContainsKey("ReorderingRules") || properties["ReorderingRules"] == null)
			{
				return;
			}
			KeywordQueryProperties val = (KeywordQueryProperties)(object)((properties is KeywordQueryProperties) ? properties : null);
			if (val == null)
			{
				return;
			}
			ReorderingRuleCollection val2 = (ReorderingRuleCollection)properties["ReorderingRules"];
			StringBuilder stringBuilder = new StringBuilder((string)properties["QueryText"]);
			ReorderingRuleTransform val3 = new ReorderingRuleTransform();
			bool flag = true;
			foreach (ReorderingRule item in val2)
			{
				ReorderingRule val4 = item;
				if (flag)
				{
					flag = false;
					stringBuilder.Append(" ");
				}
				else
				{
					stringBuilder.Insert(0, '(');
					stringBuilder.Append(") ");
				}
				stringBuilder.Append(val3.GetXRank(val4, properties.Culture));
			}
			if (stringBuilder.Length > 0)
			{
				SetQueryProperty(properties._Properties, "QueryText", stringBuilder.ToString());
			}
		}

		private Dictionary<string, object> PopulateBoundVariables(QueryRuleEvaluationRecord ruleEvaluation, IReadOnlyPropertyCollection queryProperties)
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Invalid comparison between Unknown and I4
			Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
			if (ruleEvaluation != null && ruleEvaluation.MatchedQueryConditions != null)
			{
				QueryConditionEvaluationRecord queryConditionEvaluationRecord = ruleEvaluation.MatchedQueryConditions.FirstOrDefault();
				if (queryConditionEvaluationRecord != null)
				{
					foreach (BoundVariable boundVariable in queryConditionEvaluationRecord.BoundVariables)
					{
						if (boundVariable != null)
						{
							if ((int)boundVariable.Definition.Origin == 2 && boundVariable.TermIdValues != null)
							{
								dictionary.Add(boundVariable.Definition.Name, boundVariable.StringValue);
								dictionary.Add($"{boundVariable.Definition.Name}.TermId", boundVariable.TermIdValues);
							}
							else
							{
								dictionary.Add(boundVariable.Definition.Name, boundVariable.StringValue);
							}
						}
					}
				}
			}
			if (dictionary.Count == 0)
			{
				if (queryProperties != null && queryProperties.ContainsKey("OriginalQueryText") && !string.IsNullOrEmpty((string)queryProperties["OriginalQueryText"]))
				{
					dictionary.Add("subjectterms", (string)queryProperties["OriginalQueryText"]);
				}
				else if (queryProperties != null && queryProperties.ContainsKey("QueryText"))
				{
					dictionary.Add("subjectterms", (string)queryProperties["QueryText"]);
				}
			}
			return dictionary;
		}

		private int CalculateNumberOfResultsForQuery(IReadOnlyPropertyCollection resultBlockQueryProperties, QueryConfiguration queryConfiguration)
		{
			int num = (int)resultBlockQueryProperties["RowLimit"];
			_ = (int)resultBlockQueryProperties["RowsPerPage"];
			if (QueryPipelineProducerBase<QueryTransformOperator>.GetPropertyValue(null, queryConfiguration.QueryProperties, "EnableInterleaving", defaultValue: true))
			{
				num = QueryPipelineProducerBase<QueryTransformOperator>.GetPropertyValue(resultBlockQueryProperties, queryConfiguration.QueryProperties, "RowLimitInterleaved", num);
			}
			return num;
		}

		private bool RemoveDuplicateQueries(IEnumerable<QueryRoutingRecord> queryRecords, QueryExecutionContext executionContext)
		{
			Dictionary<string, Guid> dictionary = new Dictionary<string, Guid>();
			bool result = false;
			QueryRoutingRecord queryRoutingRecord = queryRecords.Where((QueryRoutingRecord record) => record.Type == QueryRoutingRecord.QueryType.Substrate).FirstOrDefault();
			_ = Guid.Empty;
			if (queryRoutingRecord != null)
			{
				string text = null;
				if (queryRoutingRecord.Properties.ContainsKey("QueryText") && !string.IsNullOrEmpty((string)queryRoutingRecord.Properties["QueryText"]))
				{
					text = ((string)queryRoutingRecord.Properties["QueryText"]).ToLowerInvariant();
					Guid value = (Guid)queryRoutingRecord.Properties["SourceId"];
					dictionary.Add(text, value);
				}
			}
			foreach (QueryRoutingRecord queryRecord in queryRecords)
			{
				if (queryRecord.Type != QueryRoutingRecord.QueryType.ResultBlock || queryRecord.QueryTranform.OverrideProperties != null)
				{
					continue;
				}
				string text2 = null;
				if (!queryRecord.Properties.ContainsKey("QueryText") || string.IsNullOrEmpty((string)queryRecord.Properties["QueryText"]))
				{
					continue;
				}
				text2 = ((string)queryRecord.Properties["QueryText"]).ToLowerInvariant();
				Guid guid = (Guid)queryRecord.Properties["SourceId"];
				if (dictionary.TryGetValue(text2, out var value2))
				{
					if (guid == value2)
					{
						executionContext.RemoveQueryRoutingRecord(queryRecord.QueryId);
						result = true;
					}
				}
				else
				{
					dictionary.Add(text2, guid);
				}
			}
			return result;
		}

		private void SetQueryProperty(PropertyBag propertyBag, string propertyName, object propertyValue)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if (propertyBag != null)
				{
					propertyBag[propertyName] = propertyValue;
				}
			}
			catch (ArgumentOutOfRangeException)
			{
				throw new QueryTransformInvalidPropertyInternalException(propertyName);
			}
		}

		private void InternalSetQueryProperty(PropertyBag propertyBag, string propertyName, object propertyValue)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if (propertyBag != null)
				{
					propertyBag.InternalSet(propertyName, propertyValue);
				}
			}
			catch (ArgumentOutOfRangeException)
			{
				throw new QueryTransformInvalidPropertyInternalException(propertyName);
			}
		}

		private void EnsurePathHandling(StringCollection selectProperties)
		{
			if (selectProperties == null)
			{
				return;
			}
			string text = string.Empty;
			string text2 = string.Empty;
			StringEnumerator enumerator = selectProperties.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					if ("OriginalPath".Equals(current, StringComparison.OrdinalIgnoreCase))
					{
						text = current;
					}
					else if ("Path".Equals(current, StringComparison.OrdinalIgnoreCase))
					{
						text2 = current;
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
			if (text2 != string.Empty && text == string.Empty)
			{
				selectProperties.Add("OriginalPath");
			}
		}
	}

	internal QueryTransformEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(QueryTransformOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new QueryTransformProducer(base.QueryPipelineService);
	}
}
