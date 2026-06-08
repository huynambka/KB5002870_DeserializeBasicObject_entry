using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler;

internal class CreateRecordCompiler : AxlFragmentCompiler
{
	private static string ActionName => StringManager.GetString(StringManager.StringId.MacroAction_CreateRecord);

	public override SqlString CompileXmlChunk(AxlToTSqlContext context, XElement createRecordNode)
	{
		context.AddNewFrame(createRecordNode);
		DataContextFrame topDataContextFrame = context.GetTopDataContextFrame();
		if (!string.IsNullOrEmpty(topDataContextFrame.LastCreateRecordID) && !context.VariableList.IsDeclaredLocalVar(topDataContextFrame.LastCreateRecordID))
		{
			TypeInformation typeInfo = new TypeInformation(SqlDbType.Int, string.Empty);
			context.VariableList.AddLocalVar(topDataContextFrame.LastCreateRecordID, typeInfo);
		}
		if (!context.VariableList.IsDeclaredLocalVar("_dm_cancelRecordChange"))
		{
			TypeInformation typeInfo2 = new TypeInformation(SqlDbType.Bit, string.Empty);
			context.VariableList.AddLocalVar("_dm_cancelRecordChange", typeInfo2);
		}
		XElement singleChildByName = MacroCompilationUtility.GetSingleChildByName(createRecordNode, "Statements");
		SqlString sqlString = AxlFragmentCompiler.GetFragmentCompiler("Statements").CompileXmlChunk(context, singleChildByName);
		SqlString sqlString2 = MacroCompilationUtility.SetActionRunning(ActionName);
		SqlString traceStatement = MacroCompilationUtility.GetTraceStatement(ActionName);
		SqlString result = SqlString.Format("{0}\r\nSET @{1} = 0\r\n{2}\r\n{3}\r\n{4}\r\nIF @{1} = 0\r\nBEGIN\r\n{5}\r\n{6}END", topDataContextFrame.GetTempVariablesSetup(context), SqlString.Constant("_dm_cancelRecordChange"), traceStatement, sqlString, sqlString2, MacroCompilationUtility.AddIndent(GetInsertStatement(topDataContextFrame)), GetLastCreateRecordID(topDataContextFrame));
		context.PopupTopFrame();
		return result;
	}

	private static SqlString GetLastCreateRecordID(DataContextFrame frame)
	{
		if (string.IsNullOrEmpty(frame.LastCreateRecordID))
		{
			return SqlString.Empty;
		}
		return SqlString.Tab + SqlScript.SetClauseWithAmphere(SqlString.SafeVariableName(frame.LastCreateRecordID), SqlString.Constant("SCOPE_IDENTITY()")) + SqlString.LineBreak;
	}

	private static SqlString GetInsertStatement(DataContextFrame frame)
	{
		return SqlScript.Statement(SqlScript.InsertIntoClause(frame.TableOrQuerySource), GetFieldAndValueListForInsert(frame));
	}

	private static SqlString GetFieldAndValueListForInsert(DataContextFrame frame)
	{
		IList<SqlString> list = new List<SqlString>();
		IList<SqlString> list2 = new List<SqlString>();
		foreach (KeyValuePair<string, TempVariable> tempVariable in frame.TempVariables)
		{
			if (tempVariable.Value.isSetFieldTarget)
			{
				list.Add(SqlString.Identifier(tempVariable.Key));
				list2.Add(SqlString.Ampersat + tempVariable.Value.Name);
			}
		}
		if (list.Count <= 0)
		{
			ULS.SendTraceTag(128417u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Missing <SetField> action inside <CreateRecord> block.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		return SqlString.Format("(\r\n{0})\r\nVALUES (\r\n{1})", MacroCompilationUtility.AddIndent(list.SeparateBy(",\r\n")), MacroCompilationUtility.AddIndent(list2.SeparateBy(",\r\n")));
	}
}
