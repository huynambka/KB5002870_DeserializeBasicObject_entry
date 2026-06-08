using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Binding;

internal class RulesTargetDataAction : TargetDataAction
{
	private RuleAction _ruleAction;

	private bool _bound;

	internal RulesTargetDataAction(string expressionId, RuleAction rule, bool bound)
		: base(expressionId)
	{
		_ruleAction = rule;
		_bound = bound;
	}

	internal override void WriteToScript(ScriptWriter scriptWriter)
	{
		scriptWriter.WriteStartArray();
		scriptWriter.WriteLiteralValue(ScriptWriter.Literal.False);
		scriptWriter.WriteVariableReference(_expressionId);
		scriptWriter.WriteValue((int)_ruleAction.Type);
		scriptWriter.WriteValue(_bound);
		scriptWriter.WriteValue(_ruleAction.RuleCaption);
		if (_ruleAction.Type == RulesType.RulesAssignmentAction)
		{
			RulesAssignmentAction rulesAssignmentAction = (RulesAssignmentAction)_ruleAction;
			scriptWriter.WriteVariableReference(rulesAssignmentAction.AssignmentExpressionName);
			scriptWriter.WriteValue(rulesAssignmentAction.TargetFieldViewPaths.Count);
			foreach (ViewPath targetFieldViewPath in rulesAssignmentAction.TargetFieldViewPaths)
			{
				targetFieldViewPath.WriteToScript(scriptWriter);
			}
		}
		scriptWriter.WriteEndArray();
	}
}
