using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;
using Microsoft.Office.Server.Search.Query.Pipeline.Utilities;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class ContextConditionCalculatorEvaluator : QueryPipelineEvaluatorBase<ContextConditionCalculatorOperator>
{
	private sealed class ContextCalculatorProducer : QueryPipelineProducerBase<ContextConditionCalculatorOperator>
	{
		private int _correlationIdInputFieldPosition;

		private int _SourceIdFieldPosition;

		internal ContextCalculatorProducer(IQueryPipelineService service)
			: base(service)
		{
		}

		protected override void Initialize(TransformationHandler handler)
		{
			_correlationIdInputFieldPosition = ((RecordProducerBase<ContextConditionCalculatorOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<ContextConditionCalculatorOperator>)(object)this).Operator.CorrelationIdFieldName);
			_SourceIdFieldPosition = ((RecordProducerBase<ContextConditionCalculatorOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<ContextConditionCalculatorOperator>)(object)this).Operator.SourceIdFieldName);
		}

		public override void ProcessRecordCore(IRecord record)
		{
			DoWork(record);
			((TransformationBasedProducer<ContextConditionCalculatorOperator>)this).SetNextRecord();
		}

		private void DoWork(IRecord record)
		{
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Invalid comparison between Unknown and I4
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a9: Invalid comparison between Unknown and I4
			//IL_0397: Unknown result type (might be due to invalid IL or missing references)
			//IL_039a: Unknown result type (might be due to invalid IL or missing references)
			//IL_039c: Invalid comparison between Unknown and I4
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_042e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0431: Unknown result type (might be due to invalid IL or missing references)
			//IL_0433: Invalid comparison between Unknown and I4
			//IL_0546: Unknown result type (might be due to invalid IL or missing references)
			//IL_0548: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_0309: Unknown result type (might be due to invalid IL or missing references)
			//IL_029e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0351: Unknown result type (might be due to invalid IL or missing references)
			//IL_0354: Unknown result type (might be due to invalid IL or missing references)
			//IL_0355: Unknown result type (might be due to invalid IL or missing references)
			//IL_0372: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Unknown result type (might be due to invalid IL or missing references)
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_040d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0410: Unknown result type (might be due to invalid IL or missing references)
			//IL_0411: Unknown result type (might be due to invalid IL or missing references)
			//IL_0391: Unknown result type (might be due to invalid IL or missing references)
			//IL_0394: Unknown result type (might be due to invalid IL or missing references)
			//IL_0395: Unknown result type (might be due to invalid IL or missing references)
			Guid guid = Guid.Empty;
			IField obj = ((IFieldTuple)record)[_correlationIdInputFieldPosition];
			IGuidField val = (IGuidField)(object)((obj is IGuidField) ? obj : null);
			if (val != null)
			{
				Guid? guidValue = val.GuidValue;
				guid = (guidValue.HasValue ? guidValue.Value : Guid.Empty);
			}
			QueryExecutionContext queryExecutionContext = base.QueryPipelineService.GetQueryExecutionContext(guid);
			if (queryExecutionContext == null)
			{
				ULS.SendTraceTag(922575u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ContextConditionCalculatorEvaluator: Query execution context is null for CorrelationId={0}. Pass the input record through.", guid);
				return;
			}
			QueryConfiguration configuration = queryExecutionContext.Configuration;
			Guid key = Guid.Empty;
			if (configuration.QueryProperties.ContainsKey("SourceId"))
			{
				key = (Guid)configuration.QueryProperties["SourceId"];
			}
			Guid guid2 = GuidPropertyValue(configuration, new string[2] { "Term.Id", "TermId" });
			Guid guid3 = GuidPropertyValue(configuration, new string[2] { "TermSet.Id", "TermSetId" });
			HashSet<Guid> hashSet = null;
			List<Guid> list = new List<Guid>();
			if (configuration.QueryProperties.ContainsKey("UserSegmentTerms"))
			{
				hashSet = new HashSet<Guid>();
				IEnumerable<string> enumerable = (IEnumerable<string>)configuration.QueryProperties["UserSegmentTerms"];
				foreach (string item in enumerable)
				{
					Guid result = Guid.Empty;
					if (Guid.TryParse(item, out result))
					{
						hashSet.Add(result);
					}
				}
				MatchUserSegments(hashSet, configuration, list);
			}
			foreach (QueryRuleEvaluationRecord queryRuleEvaluationRecord in queryExecutionContext.QueryRuleEvaluationRecords)
			{
				List<ContextCondition> list2 = new List<ContextCondition>();
				if (!queryRuleEvaluationRecord.NeedContextConditionEvaluation)
				{
					continue;
				}
				QueryRule queryRule = configuration.GetQueryRule(queryRuleEvaluationRecord.QueryRule.Id);
				if (queryRule == null)
				{
					queryRuleEvaluationRecord.CompleteContextConditionEvaluation(fail: true, null);
					ULS.SendTraceTag(922577u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ContextConditionCalculatorEvaluator: Cannot retrieve QueryRule. QueryRule Id: {0}", queryRuleEvaluationRecord.QueryRule.Id);
					continue;
				}
				ContextConditionEvaluationType requiredEvaluation = queryRule.ContextConditions.RequiredEvaluation;
				ContextConditionEvaluationType val2 = (ContextConditionEvaluationType)0;
				if ((requiredEvaluation & 2) == 2)
				{
					ContextCondition value = null;
					if (queryRule.ContextConditions.SourceConditions.TryGetValue(key, out value))
					{
						list2.Add(value);
						val2 = (ContextConditionEvaluationType)(val2 | 2);
					}
					else if (!KillSwitch.IsActivated(QueryPipelineConstants.ExtendedBestBetSourceKillswitch, "1/30/2018", "ExtendedBestBetSourceKillswitch") && queryRule.AssignBestBetsAction != null && (Guid)configuration.QueryProperties["SourceId"] == QueryPipelineConstants.BestBetsSourceId)
					{
						list2.Add(value);
						val2 = (ContextConditionEvaluationType)(val2 | 2);
					}
				}
				if ((requiredEvaluation & 4) == 4)
				{
					Dictionary<Guid, ContextCondition> value2;
					if (queryExecutionContext.EvaluationOnly)
					{
						value2 = queryRule.ContextConditions.CategoryConditions.Values.Where((Dictionary<Guid, ContextCondition> x) => x.Count > 0).FirstOrDefault();
						if (value2 != null)
						{
							list2.AddRange(value2.Values);
							val2 = (ContextConditionEvaluationType)(val2 | 4);
						}
					}
					else if (guid3 != Guid.Empty && queryRule.ContextConditions.CategoryConditions.TryGetValue(guid3, out value2))
					{
						if (guid2 == Guid.Empty)
						{
							list2.AddRange(value2.Values);
							val2 = (ContextConditionEvaluationType)(val2 | 4);
						}
						else
						{
							ContextCondition value3 = null;
							if (value2.TryGetValue(guid2, out value3))
							{
								list2.Add(value3);
								val2 = (ContextConditionEvaluationType)(val2 | 4);
							}
							if (value2.TryGetValue(Guid.Empty, out value3))
							{
								list2.Add(value3);
								val2 = (ContextConditionEvaluationType)(val2 | 4);
							}
						}
					}
				}
				if ((requiredEvaluation & 8) == 8)
				{
					ContextCondition value4 = null;
					if (queryExecutionContext.EvaluationOnly)
					{
						value4 = queryRule.ContextConditions.UserSegmentConditions.Values.FirstOrDefault();
						if (value4 != null)
						{
							list2.Add(value4);
							val2 = (ContextConditionEvaluationType)(val2 | 8);
						}
					}
					else
					{
						foreach (Guid item2 in list)
						{
							if (queryRule.ContextConditions.UserSegmentConditions.TryGetValue(item2, out value4))
							{
								list2.Add(value4);
								val2 = (ContextConditionEvaluationType)(val2 | 8);
								break;
							}
						}
					}
				}
				if ((requiredEvaluation & 1) == 1)
				{
					ContextCondition val3 = null;
					ContextConditionCalculator contextConditionCalculator = configuration.GetContextConditionCalculator(queryRule.Id);
					if (contextConditionCalculator == null)
					{
						queryRuleEvaluationRecord.CompleteContextConditionEvaluation(fail: true, null);
						ULS.SendTraceTag(922576u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ContextConditionCalculatorEvaluator: Cannot retrieve ContextConditionCalculator for QueryRule. QueryRule Id: {0}.", queryRuleEvaluationRecord.QueryRule.Id);
						continue;
					}
					Guid ContextConditionId = Guid.Empty;
					if (contextConditionCalculator.Execute(configuration.QueryProperties, out ContextConditionId))
					{
						val3 = ((IEnumerable<ContextCondition>)queryRule.ContextConditions).Where((ContextCondition i) => i.Id == ContextConditionId).FirstOrDefault();
						if (val3 != null)
						{
							list2.Add(val3);
							val2 = (ContextConditionEvaluationType)(val2 | 1);
						}
						else
						{
							ULS.SendTraceTag(922578u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ContextConditionCalculatorEvaluator: Cannot retrieve ContextCondition for QueryRule. QueryRule Id: {0}, ContextCondition Id: {1}", queryRuleEvaluationRecord.QueryRule.Id, ContextConditionId);
						}
					}
				}
				queryRuleEvaluationRecord.CompleteContextConditionEvaluation(requiredEvaluation != val2, list2);
			}
		}

		private static Guid GuidPropertyValue(QueryConfiguration queryConfiguration, string[] names)
		{
			foreach (string name in names)
			{
				Guid guid = GuidPropertyValue(queryConfiguration, name);
				if (guid != Guid.Empty)
				{
					return guid;
				}
			}
			return Guid.Empty;
		}

		private static Guid GuidPropertyValue(QueryConfiguration queryConfiguration, string name)
		{
			Guid result = Guid.Empty;
			if (queryConfiguration.QueryProperties.ContainsKey(name))
			{
				object obj = queryConfiguration.QueryProperties[name];
				if (obj == null)
				{
					ULS.SendTraceTag(2232456u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, $"ContextCalculatorProducer: Query property {name} is null");
				}
				else
				{
					Type type = obj.GetType();
					if (type == typeof(Guid))
					{
						result = (Guid)obj;
					}
					else if (type == typeof(Guid?))
					{
						result = ((Guid?)obj) ?? Guid.Empty;
					}
					else if (type == typeof(string))
					{
						string text = (string)obj;
						bool flag = false;
						if (text == null || text.Length < 2)
						{
							flag = true;
						}
						else if (text[0] == '#')
						{
							text = text.Substring(1);
							if (!Guid.TryParse(text, out result))
							{
								if (text[0] == '0')
								{
									text = text.Substring(1);
									if (!Guid.TryParse(text, out result))
									{
										flag = true;
									}
								}
								else
								{
									flag = true;
								}
							}
						}
						else if (!Guid.TryParse(text, out result))
						{
							flag = true;
						}
						if (flag)
						{
							ULS.SendTraceTag(2232457u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, $"ContextCalculatorProducer: Query property {name} value '{(string)obj}' does not represent Guid");
						}
					}
					else
					{
						ULS.SendTraceTag(2232458u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, $"ContextCalculatorProducer: Query property {name} is neither Guid nor string");
					}
				}
			}
			else
			{
				ULS.SendTraceTag(2232459u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, $"ContextCalculatorProducer: Query properties does not contain {name}");
			}
			return result;
		}
	}

	internal ContextConditionCalculatorEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(ContextConditionCalculatorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new ContextCalculatorProducer(base.QueryPipelineService);
	}

	private static void MatchUserSegments(HashSet<Guid> userSegmentTerms, QueryConfiguration queryConfiguration, List<Guid> matchedUserSegments)
	{
		IEnumerable<Guid> enumerable = queryConfiguration.QueryRules.SelectMany((QueryRule i) => i.ContextConditions.UserSegmentConditions.Keys.ToList()).Distinct();
		foreach (Guid item in enumerable)
		{
			UserSegment userSegment = queryConfiguration.GetUserSegment(item);
			if (userSegment == null || userSegmentTerms.Count < userSegment.Terms.Count)
			{
				continue;
			}
			bool flag = true;
			foreach (Guid term in userSegment.Terms)
			{
				if (!userSegmentTerms.Contains(term))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				matchedUserSegments.Add(userSegment.Id);
			}
		}
	}
}
