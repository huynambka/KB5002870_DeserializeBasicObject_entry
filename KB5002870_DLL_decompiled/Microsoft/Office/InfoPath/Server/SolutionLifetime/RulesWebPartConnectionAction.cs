using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class RulesWebPartConnectionAction : RuleAction
{
	internal RulesWebPartConnectionAction(ParsedXPath condition, RulesRuleSet rulesSet, string ruleCaption)
		: base(condition, RulesType.RulesWebPartConnectionAction, rulesSet, ruleCaption)
	{
	}

	internal RulesWebPartConnectionAction(EnhancedBinaryReader reader, Solution solution, RulesRuleSet rulesSet)
	{
		ParsedXPath condition = ParsedXPath.SerializationHelper.Deserialize(reader, solution.XPathManager);
		string ruleCaption = reader.ReadStringOrNull();
		_condition = condition;
		_type = RulesType.RulesWebPartConnectionAction;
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
