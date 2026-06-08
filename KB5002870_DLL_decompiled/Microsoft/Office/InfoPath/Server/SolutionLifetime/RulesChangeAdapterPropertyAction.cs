using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class RulesChangeAdapterPropertyAction : RuleAction
{
	private string _adapter;

	private string _adapterProperty;

	private ParsedXPath _expression;

	internal string Adapter => _adapter;

	internal ParsedXPath Expression => _expression;

	internal RulesChangeAdapterPropertyAction(ParsedXPath condition, string adapter, string adapterProperty, ParsedXPath expression, RulesRuleSet rulesSet, string ruleCaption)
		: base(condition, RulesType.RulesChangeAdapterPropertyAction, rulesSet, ruleCaption)
	{
		_adapter = adapter;
		_adapterProperty = adapterProperty;
		_expression = expression;
	}

	internal RulesChangeAdapterPropertyAction(EnhancedBinaryReader reader, Solution solution, RulesRuleSet rulesSet)
	{
		ParsedXPath condition = ParsedXPath.SerializationHelper.Deserialize(reader, solution.XPathManager);
		ParsedXPath expression = ParsedXPath.SerializationHelper.Deserialize(reader, solution.XPathManager);
		string adapter = reader.ReadStringOrNull();
		string ruleCaption = reader.ReadStringOrNull();
		string adapterProperty = reader.ReadStringOrNull();
		_condition = condition;
		_expression = expression;
		_type = RulesType.RulesChangeAdapterPropertyAction;
		_rulesSet = rulesSet;
		_adapter = adapter;
		_ruleCaption = ruleCaption;
		_adapterProperty = adapterProperty;
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write((int)_type);
		ParsedXPath.SerializationHelper.Serialize(writer, _condition);
		ParsedXPath.SerializationHelper.Serialize(writer, _expression);
		writer.WriteStringOrNull(_adapter);
		writer.WriteStringOrNull(_ruleCaption);
		writer.WriteStringOrNull(_adapterProperty);
	}
}
