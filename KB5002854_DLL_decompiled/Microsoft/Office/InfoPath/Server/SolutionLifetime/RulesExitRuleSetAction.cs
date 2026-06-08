using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class RulesExitRuleSetAction : RuleAction
{
	internal RulesExitRuleSetAction(ParsedXPath condition, RulesRuleSet rulesSet, string ruleCaption)
		: base(condition, RulesType.RulesExitRuleSet, rulesSet, ruleCaption)
	{
	}

	internal RulesExitRuleSetAction(EnhancedBinaryReader reader, Solution solution, RulesRuleSet ruleSet)
	{
		ParsedXPath condition = ParsedXPath.SerializationHelper.Deserialize(reader, solution.XPathManager);
		string ruleCaption = reader.ReadStringOrNull();
		_condition = condition;
		_type = RulesType.RulesExitRuleSet;
		_rulesSet = ruleSet;
		_ruleCaption = ruleCaption;
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write((int)_type);
		ParsedXPath.SerializationHelper.Serialize(writer, _condition);
		writer.WriteStringOrNull(_ruleCaption);
	}
}
