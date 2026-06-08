using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler;

internal class ConditionalBlockCompiler : AxlFragmentCompiler
{
	public override SqlString CompileXmlChunk(AxlToTSqlContext context, XElement conditionBlock)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder();
		XElement singleChildByName = MacroCompilationUtility.GetSingleChildByName(conditionBlock, "If");
		sqlStringBuilder.AppendLine(MacroCompilationUtility.SetActionRunning(StringManager.GetString(StringManager.StringId.MacroAction_If)));
		sqlStringBuilder.Append(CompileBranchChunk("If", StringManager.StringId.MacroAction_If, context, singleChildByName, isConditionRequired: true));
		IEnumerable<XElement> enumerable = from p in conditionBlock.Elements()
			where string.Equals(p.Name.LocalName, "ElseIf", StringComparison.OrdinalIgnoreCase)
			select p;
		foreach (XElement item in enumerable)
		{
			sqlStringBuilder.AppendLine();
			sqlStringBuilder.Append(CompileBranchChunk("ElseIf", StringManager.StringId.MacroAction_ElseIf, context, item, isConditionRequired: true));
		}
		IEnumerable<XElement> source = from p in conditionBlock.Elements()
			where string.Equals(p.Name.LocalName, "Else", StringComparison.OrdinalIgnoreCase)
			select p;
		if (source.Count() > 0)
		{
			if (source.Count() != 1)
			{
				ULS.SendTraceTag(128416u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Only one <ELSE/> clause is expected.");
				throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
			}
			sqlStringBuilder.AppendLine();
			sqlStringBuilder.Append(CompileBranchChunk("Else", StringManager.StringId.MacroAction_Else, context, source.First(), isConditionRequired: false));
		}
		return sqlStringBuilder.ToString();
	}

	private static SqlString CompileBranchChunk(string start, StringManager.StringId actionStringId, AxlToTSqlContext context, XElement node, bool isConditionRequired)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(1024);
		string operand = string.Empty;
		if (isConditionRequired)
		{
			XElement singleChildByName = MacroCompilationUtility.GetSingleChildByName(node, "Condition");
			XElement singleChildByName2 = MacroCompilationUtility.GetSingleChildByName(singleChildByName, "Expression");
			operand = MacroCompilationUtility.GetSingleChildByName(singleChildByName2, "Original").Value;
			SqlString sqlExpression = context.ProcessExpression(singleChildByName2).GetSqlExpression();
			sqlStringBuilder.Append(SqlString.Constant((start == "If") ? "IF " : "ELSE IF "));
			sqlStringBuilder.AppendLine(sqlExpression);
		}
		else
		{
			sqlStringBuilder.AppendLine(SqlString.Constant("ELSE"));
		}
		SqlString traceStatement = MacroCompilationUtility.GetTraceStatement(StringManager.GetString(actionStringId), operand);
		SqlString sqlString = (start.Equals("Else") ? SqlString.Empty : MacroCompilationUtility.SetActionRunning(StringManager.GetString(StringManager.StringId.MacroAction_ElseIf)));
		XElement singleChildByName3 = MacroCompilationUtility.GetSingleChildByName(node, "Statements");
		if (!MacroCompilationUtility.HasActions(singleChildByName3))
		{
			ULS.SendTraceTag(561750u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Conditional block is required to contain actionable statements");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_EmptyConditionalBlock);
		}
		SqlString sqlString2 = MacroCompilationUtility.AddIndent(AxlFragmentCompiler.GetFragmentCompiler(singleChildByName3.Name.LocalName.ToString()).CompileXmlChunk(context, singleChildByName3));
		sqlStringBuilder.AppendFormat("BEGIN\r\n{0}\r\n{1}\r\n{2}END", MacroCompilationUtility.AddIndent(traceStatement), sqlString2, SqlString.IsNullOrEmpty(sqlString) ? SqlString.Empty : (MacroCompilationUtility.AddIndent(sqlString) + SqlString.LineBreak));
		return sqlStringBuilder.ToString();
	}
}
