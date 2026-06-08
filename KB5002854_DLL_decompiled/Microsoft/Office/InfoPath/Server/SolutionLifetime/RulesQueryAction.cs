using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class RulesQueryAction : RuleAction
{
	private string _queryAdapter;

	internal string QueryAdapter => _queryAdapter;

	internal RulesQueryAction(ParsedXPath condition, string queryAdapter, RulesRuleSet rulesSet, string ruleCaption)
		: base(condition, RulesType.RulesQueryAction, rulesSet, ruleCaption)
	{
		_queryAdapter = queryAdapter;
	}

	internal RulesQueryAction(EnhancedBinaryReader reader, Solution solution, RulesRuleSet rulesSet)
	{
		ParsedXPath condition = ParsedXPath.SerializationHelper.Deserialize(reader, solution.XPathManager);
		string queryAdapter = reader.ReadStringOrNull();
		string ruleCaption = reader.ReadStringOrNull();
		_condition = condition;
		_type = RulesType.RulesQueryAction;
		_rulesSet = rulesSet;
		_queryAdapter = queryAdapter;
		_ruleCaption = ruleCaption;
	}

	internal void ExecuteRule(Document document)
	{
		Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter dataAdapter = document.DataAdapters[QueryAdapter];
		if (document.AllowXmlEventPropagation)
		{
			dataAdapter.Execute();
			return;
		}
		Microsoft.Office.InfoPath.Server.DocumentLifetime.DataObject dataObject = null;
		foreach (Microsoft.Office.InfoPath.Server.DocumentLifetime.DataObject dataObject2 in document.DataObjects)
		{
			if (dataObject2.QueryAdapterName == dataAdapter.Name)
			{
				dataObject = dataObject2;
				break;
			}
		}
		if (dataObject != null)
		{
			dataObject.IsEventHookupDisable = true;
			dataObject.UnhookupEvents();
		}
		try
		{
			dataAdapter.Execute();
		}
		finally
		{
			if (dataObject != null)
			{
				dataObject.IsEventHookupDisable = false;
				dataObject.HookupEvents();
			}
		}
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write((int)_type);
		ParsedXPath.SerializationHelper.Serialize(writer, _condition);
		writer.WriteStringOrNull(_queryAdapter);
		writer.WriteStringOrNull(base.RuleCaption);
	}
}
