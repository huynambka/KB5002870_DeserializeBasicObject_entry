using System;
using System.Collections.Generic;
using System.Data;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

internal class ResultTypeCalculator : ExpressionList<int>
{
	internal sealed class RuleItemRec
	{
		internal int Id;

		internal List<string> Fields;

		internal string Rule;

		internal bool IncludeInAllResults;

		internal RuleItemRec(int id, List<string> fields, string rule, bool includeInAllResults)
		{
			Id = id;
			Fields = fields;
			Rule = rule;
			IncludeInAllResults = includeInAllResults;
		}
	}

	private GetFieldType<int> _getFieldTypeMethod;

	private Dictionary<int, List<string>> _displayFields;

	public List<string> AlwaysSelectFields { get; set; }

	internal ResultTypeCalculator(GetFieldType<int> getFieldTypeMethod)
	{
		_getFieldTypeMethod = getFieldTypeMethod;
		_displayFields = null;
	}

	protected ResultTypeCalculator(ResultTypeCalculator master)
		: base((ExpressionList<int>)master)
	{
		_getFieldTypeMethod = null;
		_displayFields = master._displayFields;
		AlwaysSelectFields = master.AlwaysSelectFields;
	}

	protected override IExpression<int> CreateWorkerImpl()
	{
		return (IExpression<int>)(object)new ResultTypeCalculator(this);
	}

	internal void Compile(List<RuleItemRec> rules)
	{
		List<KeyValuePair<int, Tuple<string, bool>>> list = new List<KeyValuePair<int, Tuple<string, bool>>>();
		for (int i = 0; i < rules.Count; i++)
		{
			RuleItemRec ruleItemRec = rules[i];
			list.Add(new KeyValuePair<int, Tuple<string, bool>>(ruleItemRec.Id, Tuple.Create(ruleItemRec.Rule, ruleItemRec.IncludeInAllResults)));
		}
		base.Compile(list, _getFieldTypeMethod);
		_displayFields = new Dictionary<int, List<string>>();
		for (int j = 0; j < rules.Count; j++)
		{
			RuleItemRec ruleItemRec2 = rules[j];
			if (ruleItemRec2.Fields != null && ruleItemRec2.Fields.Count > 0)
			{
				_displayFields.Add(ruleItemRec2.Id, ruleItemRec2.Fields);
			}
		}
	}

	internal List<string> GetDisplayFields(int id)
	{
		if (_displayFields.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public bool Execute(DataRow row, out int result)
	{
		if (!((ExpressionBaseCompatibleRec<int>)(object)this).PrepareExecution(row))
		{
			result = 0;
			return false;
		}
		return base.ExecuteInternal(ref result);
	}
}
