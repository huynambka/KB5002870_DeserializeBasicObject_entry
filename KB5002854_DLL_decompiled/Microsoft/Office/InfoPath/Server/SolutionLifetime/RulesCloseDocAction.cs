using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class RulesCloseDocAction : RuleAction
{
	internal RulesCloseDocAction(ParsedXPath condition, RulesRuleSet rulesSet, string ruleCaption)
		: base(condition, RulesType.RulesCloseDocAction, rulesSet, ruleCaption)
	{
	}

	internal RulesCloseDocAction(EnhancedBinaryReader reader, Solution solution, RulesRuleSet rulesSet)
	{
		ParsedXPath condition = ParsedXPath.SerializationHelper.Deserialize(reader, solution.XPathManager);
		string ruleCaption = reader.ReadStringOrNull();
		_condition = condition;
		_type = RulesType.RulesCloseDocAction;
		_rulesSet = rulesSet;
		_ruleCaption = ruleCaption;
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write((int)_type);
		ParsedXPath.SerializationHelper.Serialize(writer, _condition);
		writer.WriteStringOrNull(_ruleCaption);
	}
}
