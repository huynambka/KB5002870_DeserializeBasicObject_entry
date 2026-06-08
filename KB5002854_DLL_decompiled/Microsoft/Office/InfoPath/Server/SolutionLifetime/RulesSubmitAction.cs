using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class RulesSubmitAction : RuleAction
{
	private string _submitAdapter;

	internal string SubmitAdapter => _submitAdapter;

	internal RulesSubmitAction(ParsedXPath condition, string submitAdapter, RulesRuleSet rulesSet, string ruleCaption)
		: base(condition, RulesType.RulesSubmitAction, rulesSet, ruleCaption)
	{
		_submitAdapter = submitAdapter;
	}

	internal RulesSubmitAction(EnhancedBinaryReader reader, Solution solution, RulesRuleSet rulesSet)
	{
		ParsedXPath condition = ParsedXPath.SerializationHelper.Deserialize(reader, solution.XPathManager);
		string submitAdapter = reader.ReadStringOrNull();
		string ruleCaption = reader.ReadStringOrNull();
		_condition = condition;
		_submitAdapter = submitAdapter;
		_type = RulesType.RulesSubmitAction;
		_rulesSet = rulesSet;
		_ruleCaption = ruleCaption;
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write((int)_type);
		ParsedXPath.SerializationHelper.Serialize(writer, _condition);
		writer.WriteStringOrNull(_submitAdapter);
		writer.WriteStringOrNull(base.RuleCaption);
	}
}
