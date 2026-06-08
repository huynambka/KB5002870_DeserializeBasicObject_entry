using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.Office.Server.Search.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

internal class ContextConditionCalculator : PropertyBasedExpressionCalculator<bool?>
{
	private QueryPipelineCacheManager _cacheManager;

	internal ContextConditionCalculator(QueryPipelineCacheManager cacheManager)
	{
		_cacheManager = cacheManager;
	}

	protected ContextConditionCalculator(ContextConditionCalculator master)
		: base((PropertyBasedExpressionCalculator<bool?>)master)
	{
		_cacheManager = null;
	}

	internal void Compile(Dictionary<Guid, GenericContextCondition> rules, bool alwaysAllowInSpo)
	{
		Dictionary<string, ITypeDescriptor> dictionary = new Dictionary<string, ITypeDescriptor>();
		foreach (KeyValuePair<Guid, GenericContextCondition> rule in rules)
		{
			HashSet<string> identifiers = ExpressionCompiler<bool?>.GetIdentifiers(rule.Value.Expression);
			foreach (string item2 in identifiers)
			{
				ITypeDescriptor fieldType = PropertyBasedExpression<bool?>.GetFieldType(item2, rule.Value.GetInputParameters());
				if (fieldType != null)
				{
					ITypeDescriptor value = null;
					dictionary.TryGetValue(item2, out value);
					if (value != null && value.FieldType != fieldType.FieldType)
					{
						ULS.SendTraceTag(2233798u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ExpressionList: Field {0} is already used by another context condition and is of different type. ContextCondition Id: {1}", item2, ((ContextCondition)rule.Value).Id);
					}
					else if (value == null)
					{
						dictionary.Add(item2, fieldType);
					}
				}
			}
		}
		IRecordTypeDescriptor val = (((ExpressionBaseCompatibleRec<bool?>)this).CompatibleRecDescr = ExpressionCompiler<bool?>.BuildDescriptor(dictionary));
		_Expressions = new List<Tuple<ExpressionRecord, bool>>();
		foreach (KeyValuePair<Guid, GenericContextCondition> rule2 in rules)
		{
			Func<IFieldTuple, bool?> func = null;
			try
			{
				func = ExpressionCompiler<bool?>.Compile(rule2.Value.Expression, val);
			}
			catch (SearchObjectExpressionException)
			{
				func = null;
			}
			if (func != null)
			{
				bool isUnsafeInSpo = SPSearchUtility.ShouldBlockExpressionEvaluationInSPO(alwaysAllowInSpo, rule2.Value.Expression);
				ExpressionRecord item = new ExpressionRecord(rule2.Key, func, isUnsafeInSpo);
				_Expressions.Add(Tuple.Create(item, item2: true));
			}
		}
	}

	protected override IExpression<bool?> CreateWorkerImpl()
	{
		return (IExpression<bool?>)(object)new ContextConditionCalculator(this);
	}

	internal void Compile(QueryRule queryRule)
	{
		Dictionary<Guid, GenericContextCondition> rules = ((IEnumerable<ContextCondition>)queryRule.ContextConditions).Where((ContextCondition i) => (int)i.Type == 0).ToDictionary((Func<ContextCondition, Guid>)((ContextCondition condition) => condition.Id), (Func<ContextCondition, GenericContextCondition>)((ContextCondition condition) => (GenericContextCondition)condition));
		Compile(rules, queryRule.IsSystem);
	}

	public bool Execute(IReadOnlyPropertyCollection properties, out Guid result)
	{
		if (!((ExpressionBaseCompatibleRec<bool?>)this).PrepareExecution(properties))
		{
			result = Guid.Empty;
			return false;
		}
		for (int i = 0; i < _Expressions.Count; i++)
		{
			ExpressionRecord item = _Expressions[i].Item1;
			try
			{
				if (properties.ContainsKey("PartitionId") && SPSearchUtility.IsNonDefaultTenant((Guid)properties["PartitionId"]) && item.IsUnsafeInSpo)
				{
					ULS.SendTraceTag(2888347u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Skipping expression execution as it contains unsafe spo functions. Expression Id: {0}", item.id);
				}
				else if (item.function((IFieldTuple)(object)((ExpressionBaseCompatibleRec<bool?>)this).CompatibleRec) ?? false)
				{
					result = item.id;
					return true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2233799u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Expression did not execute throwing exception {0}", Logs.ExceptionInfo(ex));
			}
		}
		result = Guid.Empty;
		return false;
	}

	protected override bool? Execute()
	{
		throw new NotImplementedException();
	}
}
