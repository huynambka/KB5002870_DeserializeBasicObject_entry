using System.Collections.Generic;
using System.Workflow.Activities.Rules;

namespace Microsoft.Office.Access.Server.Quickflow.Compiler;

internal class ConditionalBlockStackFrame
{
	private Stack<RuleSet> m_callingRulesets;

	public Stack<RuleSet> RuleSetsStack => m_callingRulesets;

	public ConditionalBlockStackFrame()
	{
		m_callingRulesets = new Stack<RuleSet>();
		m_callingRulesets.Push(new RuleSet());
	}
}
