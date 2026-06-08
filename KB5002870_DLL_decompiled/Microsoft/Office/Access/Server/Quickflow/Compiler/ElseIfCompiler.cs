using System.CodeDom;
using System.Collections.Generic;
using System.Workflow.Activities.Rules;
using System.Xml;
using Microsoft.Office.Access.Server.Macro;
using Microsoft.Office.Access.Server.Macro.Compiler;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Quickflow.Compiler;

internal class ElseIfCompiler : QuickflowCompilerBase
{
	public override List<CodeStatement> CompileXmlChunk(XmlReader axlReader, QuickflowCompilationContext compilationContext)
	{
		axlReader.ReadStartElement();
		string text = null;
		if (axlReader.Name == "Condition")
		{
			XmlReader xmlReader = null;
			try
			{
				xmlReader = axlReader.ReadSubtree();
				xmlReader.ReadStartElement();
				text = xmlReader.Value;
			}
			finally
			{
				if (xmlReader != null)
				{
					xmlReader.Close();
					axlReader.ReadEndElement();
				}
			}
		}
		string name = axlReader.Name;
		QuickflowCompilerBase quickflowCompilerBase = QuickflowCompilerBase.QuickflowCompilers[name];
		if (text == null)
		{
			ULS.SendTraceTag(880441198u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Condition is required in ElseIf clause");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		List<CodeStatement> list = quickflowCompilerBase.CompileXmlChunk(axlReader, compilationContext);
		RuleSet ruleSet = compilationContext.ConditionalBlocksStack.Peek().RuleSetsStack.Peek();
		Rule[] array = new Rule[1];
		ruleSet.Rules.CopyTo(array, 0);
		string text2 = compilationContext.GenerateNewRulesetName();
		CodeStatement codeDomStatement = ConditionalBlockCompiler.GenerateRulesetCall(text2);
		array[0].ElseActions.Add(new RuleStatementAction(codeDomStatement));
		RuleSet ruleSet2 = new RuleSet();
		ruleSet2.Name = text2;
		compilationContext.ConditionalBlocksStack.Peek().RuleSetsStack.Push(ruleSet2);
		Rule rule = MacroCompilationUtility.CreateRuleWithCondition(text, text2);
		foreach (CodeStatement item in list)
		{
			rule.ThenActions.Add(new RuleStatementAction(item));
		}
		ruleSet2.Rules.Add(rule);
		axlReader.ReadEndElement();
		return null;
	}
}
