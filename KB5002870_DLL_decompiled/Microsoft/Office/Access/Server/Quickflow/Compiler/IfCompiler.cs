using System.CodeDom;
using System.Collections.Generic;
using System.Workflow.Activities.Rules;
using System.Xml;
using Microsoft.Office.Access.Server.Macro;
using Microsoft.Office.Access.Server.Macro.Compiler;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Quickflow.Compiler;

internal class IfCompiler : QuickflowCompilerBase
{
	public override List<CodeStatement> CompileXmlChunk(XmlReader axlReader, QuickflowCompilationContext compilationContext)
	{
		string text = null;
		axlReader.ReadStartElement();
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
			ULS.SendTraceTag(880441199u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Condition is required in If clause");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		string text2 = compilationContext.GenerateNewRulesetName();
		List<CodeStatement> list = new List<CodeStatement>(1);
		list.Add(ConditionalBlockCompiler.GenerateRulesetCall(text2));
		Rule rule = MacroCompilationUtility.CreateRuleWithCondition(text, text2);
		List<CodeStatement> list2 = quickflowCompilerBase.CompileXmlChunk(axlReader, compilationContext);
		foreach (CodeStatement item in list2)
		{
			rule.ThenActions.Add(new RuleStatementAction(item));
		}
		axlReader.ReadEndElement();
		RuleSet ruleSet = compilationContext.ConditionalBlocksStack.Peek().RuleSetsStack.Peek();
		ruleSet.Name = text2;
		ruleSet.Rules.Add(rule);
		return list;
	}
}
