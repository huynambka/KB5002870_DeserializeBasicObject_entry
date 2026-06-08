using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.Office.Server.Search.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

internal class QueryPropertyExpressionCalculator : PropertyBasedExpressionCalculator<object>
{
	protected class QueryPropertyExpressionRecord : ExpressionRecord
	{
		internal string propertyName;

		internal QueryPropertyExpressionRecord(Guid id, string propertyName, Func<IFieldTuple, object> function, bool isUnsafeInSpo)
			: base(id, function, isUnsafeInSpo)
		{
			this.propertyName = propertyName;
		}
	}

	private QueryPipelineCacheManager _cacheManager;

	internal QueryPropertyExpressionCalculator(QueryPipelineCacheManager cacheManager)
	{
		_cacheManager = cacheManager;
	}

	protected QueryPropertyExpressionCalculator(QueryPropertyExpressionCalculator master)
		: base((PropertyBasedExpressionCalculator<object>)master)
	{
		_cacheManager = null;
	}

	internal void Compile(Dictionary<Guid, QueryPropertyExpression> rules, bool alwaysAllowInSpo)
	{
		Dictionary<string, ITypeDescriptor> dictionary = new Dictionary<string, ITypeDescriptor>();
		foreach (KeyValuePair<Guid, QueryPropertyExpression> rule in rules)
		{
			HashSet<string> identifiers = ExpressionCompiler<object>.GetIdentifiers(rule.Value.Expression);
			foreach (string item2 in identifiers)
			{
				ITypeDescriptor fieldType = PropertyBasedExpression<object>.GetFieldType(item2, rule.Value.GetInputParameters());
				if (fieldType != null)
				{
					ITypeDescriptor value = null;
					dictionary.TryGetValue(item2, out value);
					if (value != null && value.FieldType != fieldType.FieldType)
					{
						ULS.SendTraceTag(2232412u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ExpressionList: Field {0} is already used by another context condition and is of different type. ContextCondition Id: {1}", item2, rule.Value.Id);
					}
					else if (value == null)
					{
						dictionary.Add(item2, fieldType);
					}
				}
			}
		}
		IRecordTypeDescriptor val = (((ExpressionBaseCompatibleRec<object>)this).CompatibleRecDescr = ExpressionCompiler<object>.BuildDescriptor(dictionary));
		_Expressions = new List<Tuple<ExpressionRecord, bool>>();
		foreach (KeyValuePair<Guid, QueryPropertyExpression> rule2 in rules)
		{
			Func<IFieldTuple, object> func = null;
			try
			{
				func = ExpressionCompiler<object>.Compile(rule2.Value.Expression, val);
			}
			catch (SearchObjectExpressionException)
			{
				func = null;
			}
			if (func != null)
			{
				bool isUnsafeInSpo = SPSearchUtility.ShouldBlockExpressionEvaluationInSPO(alwaysAllowInSpo, rule2.Value.Expression);
				ExpressionRecord item = new QueryPropertyExpressionRecord(rule2.Key, rule2.Value.PropertyName, func, isUnsafeInSpo);
				_Expressions.Add(Tuple.Create(item, item2: true));
			}
		}
	}

	protected override IExpression<object> CreateWorkerImpl()
	{
		return (IExpression<object>)(object)new QueryPropertyExpressionCalculator(this);
	}

	internal void Compile(QueryTransform queryTransform, bool alwaysAllowInSpo)
	{
		Dictionary<Guid, QueryPropertyExpression> rules = ((IEnumerable<QueryPropertyExpression>)queryTransform.QueryPropertyExpressions).ToDictionary((QueryPropertyExpression expression) => expression.Id, (QueryPropertyExpression expression) => expression);
		Compile(rules, alwaysAllowInSpo);
	}

	public bool Execute(QueryProperties properties)
	{
		if (!((ExpressionBaseCompatibleRec<object>)this).PrepareExecution((IReadOnlyPropertyCollection)(object)properties))
		{
			return false;
		}
		for (int i = 0; i < _Expressions.Count; i++)
		{
			ExpressionRecord item = _Expressions[i].Item1;
			try
			{
				if (SPSearchUtility.IsNonDefaultTenant(properties.PartitionId) && item.IsUnsafeInSpo)
				{
					ULS.SendTraceTag(2888348u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Skipping expression execution as it contains unsafe spo functions. Expression Id: {0}, Property Name: {1}", item.id, ((QueryPropertyExpressionRecord)item).propertyName);
					continue;
				}
				object obj = item.function((IFieldTuple)(object)((ExpressionBaseCompatibleRec<object>)this).CompatibleRec);
				if (obj != null)
				{
					string propertyName = ((QueryPropertyExpressionRecord)item).propertyName;
					if (!string.IsNullOrEmpty(propertyName))
					{
						properties[propertyName] = obj;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2232413u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Expression failed to execute. Expression Id: {0}, Property Name: {1}, Exception: {2}", item.id, ((QueryPropertyExpressionRecord)item).propertyName, Logs.ExceptionInfo(ex));
			}
		}
		return false;
	}

	protected override object Execute()
	{
		throw new NotImplementedException();
	}
}
