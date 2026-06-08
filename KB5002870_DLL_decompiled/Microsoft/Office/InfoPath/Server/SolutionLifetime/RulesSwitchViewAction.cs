using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class RulesSwitchViewAction : RuleAction
{
	private string _view;

	internal string View => _view;

	internal RulesSwitchViewAction(ParsedXPath condition, string view, RulesRuleSet rulesSet, string ruleCaption)
		: base(condition, RulesType.RulesSwitchViewAction, rulesSet, ruleCaption)
	{
		_view = view;
	}

	internal RulesSwitchViewAction(EnhancedBinaryReader reader, Solution solution, RulesRuleSet rulesSet)
	{
		ParsedXPath condition = ParsedXPath.SerializationHelper.Deserialize(reader, solution.XPathManager);
		string view = reader.ReadStringOrNull();
		string ruleCaption = reader.ReadStringOrNull();
		_condition = condition;
		_type = RulesType.RulesSwitchViewAction;
		_view = view;
		_type = RulesType.RulesSwitchViewAction;
		_rulesSet = rulesSet;
		_ruleCaption = ruleCaption;
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write((int)_type);
		ParsedXPath.SerializationHelper.Serialize(writer, _condition);
		writer.WriteStringOrNull(_view);
		writer.WriteStringOrNull(base.RuleCaption);
	}
}
