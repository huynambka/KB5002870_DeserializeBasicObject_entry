using System.CodeDom;
using System.Workflow.Activities;
using System.Workflow.Activities.Rules;
using System.Workflow.ComponentModel;
using System.Xml;
using Microsoft.Office.Access.Server.Macro.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.WorkflowActions;

namespace Microsoft.Office.Access.Server.Macro.Compiler;

internal class IfElseFragmentCompiler : AxlFragmentCompiler
{
	public override Activity CompileXmlChunk(AxlMacroCompilationContext context, XmlReader axlReader)
	{
		if (axlReader.Name != "If" && axlReader.Name != "ElseIf" && axlReader.Name != "Else")
		{
			ULS.SendTraceTag(880441185u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "If, ElseIf or Else clauses are expected to be inside ConditionalBlock");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_UnexpectedAxlElement, axlReader.Name);
		}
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
		AxlFragmentCompiler fragmentCompiler = AxlFragmentCompiler.GetFragmentCompiler(name);
		IfElseBranchActivity ifElseBranchActivity = new IfElseBranchActivity();
		ifElseBranchActivity.Name = context.GetNextActivityID();
		if (text != null)
		{
			ifElseBranchActivity.Condition = new RuleConditionReference();
			((RuleConditionReference)ifElseBranchActivity.Condition).ConditionName = GenerateRuleMarkup(context.RulesDefinitions, ifElseBranchActivity.Name, text);
		}
		Activity item = fragmentCompiler.CompileXmlChunk(context, axlReader);
		ifElseBranchActivity.Activities.Add(item);
		axlReader.ReadEndElement();
		return ifElseBranchActivity;
	}

	private static string GenerateRuleMarkup(RuleDefinitions ruleDefs, string actionID, string condition)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		RuleExpressionCondition ruleExpressionCondition = new RuleExpressionCondition();
		ruleExpressionCondition.Name = "__Rule_" + actionID;
		CodeBinaryOperatorExpression codeBinaryOperatorExpression = new CodeBinaryOperatorExpression();
		codeBinaryOperatorExpression.Operator = CodeBinaryOperatorType.ValueEquality;
		CodeMethodInvokeExpression codeMethodInvokeExpression = new CodeMethodInvokeExpression();
		CodeFieldReferenceExpression value = new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), "__context");
		CodeFieldReferenceExpression value2 = new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), "__list");
		CodeFieldReferenceExpression value3 = new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), "__item");
		CodeFieldReferenceExpression value4 = new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), "__macroExecutionContext");
		CodePrimitiveExpression codePrimitiveExpression = new CodePrimitiveExpression();
		codePrimitiveExpression.Value = condition;
		codeMethodInvokeExpression.Method.MethodName = "EvaluateBooleanExpression";
		WorkflowCodeTypeReferenceExpression val = new WorkflowCodeTypeReferenceExpression();
		((CodeTypeReferenceExpression)(object)val).Type = new CodeTypeReference(typeof(ConditionExpressionEvaluator));
		val.QualifiedName = typeof(ConditionExpressionEvaluator).AssemblyQualifiedName;
		codeMethodInvokeExpression.Method.TargetObject = (CodeExpression)(object)val;
		codeMethodInvokeExpression.Parameters.Add(value);
		codeMethodInvokeExpression.Parameters.Add(value2);
		codeMethodInvokeExpression.Parameters.Add(value3);
		codeMethodInvokeExpression.Parameters.Add(value4);
		codeMethodInvokeExpression.Parameters.Add(codePrimitiveExpression);
		codeBinaryOperatorExpression.Left = codeMethodInvokeExpression;
		codeBinaryOperatorExpression.Right = new CodePrimitiveExpression(true);
		ruleExpressionCondition.Expression = codeBinaryOperatorExpression;
		ruleDefs.Conditions.Add(ruleExpressionCondition);
		return ruleExpressionCondition.Name;
	}
}
