using System.Collections.Generic;
using System.Globalization;
using System.Workflow.Activities.Rules;

namespace Microsoft.Office.Access.Server.Quickflow.Compiler;

internal class QuickflowCompilationContext
{
	private List<RuleSet> m_listRuleSets;

	private Stack<ConditionalBlockStackFrame> m_conditionalBlockStack;

	private string m_macroName;

	private int m_newRulesetID;

	private bool m_inLookupRecord;

	public Stack<ConditionalBlockStackFrame> ConditionalBlocksStack
	{
		get
		{
			if (m_conditionalBlockStack == null)
			{
				m_conditionalBlockStack = new Stack<ConditionalBlockStackFrame>();
			}
			return m_conditionalBlockStack;
		}
	}

	public List<RuleSet> RuleSets
	{
		get
		{
			if (m_listRuleSets == null)
			{
				m_listRuleSets = new List<RuleSet>();
			}
			return m_listRuleSets;
		}
	}

	public string MacroName => m_macroName;

	public bool InLookupRecord
	{
		get
		{
			return m_inLookupRecord;
		}
		set
		{
			m_inLookupRecord = value;
		}
	}

	public QuickflowCompilationContext(string macroName)
	{
		m_macroName = macroName;
	}

	public string GenerateNewRulesetName()
	{
		m_newRulesetID++;
		return string.Format(CultureInfo.InvariantCulture, "__ConditionRuleset_{0}_{1}", new string[2]
		{
			m_macroName,
			m_newRulesetID.ToString(CultureInfo.InvariantCulture)
		});
	}
}
