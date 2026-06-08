using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Xml.Linq;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler;

internal class ForEachRecordCompiler : AxlFragmentCompiler
{
	private static string ActionName(bool isLookupRecord)
	{
		if (!isLookupRecord)
		{
			return StringManager.GetString(StringManager.StringId.MacroAction_ForEachRecord);
		}
		return StringManager.GetString(StringManager.StringId.MacroAction_LookupRecord);
	}

	public override SqlString CompileXmlChunk(AxlToTSqlContext context, XElement forEachRecordNode)
	{
		return CompileXmlChunk(context, forEachRecordNode, isLookupRecord: false);
	}

	public static SqlString CompileXmlChunk(AxlToTSqlContext context, XElement forEachRecordNode, bool isLookupRecord)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(2048);
		context.AddNewFrame(forEachRecordNode, isCursorNeeded: true);
		DataContextFrame topDataContextFrame = context.GetTopDataContextFrame();
		SqlString whereCondition = topDataContextFrame.WhereCondition;
		topDataContextFrame.WhereCondition = topDataContextFrame.GetWhereConditionFromPrimaryKey(context, MacroCompilationUtility.GetPrimaryKey(context, topDataContextFrame.TableOrQuerySource));
		SqlString whileLoopBody = GetWhileLoopBody(context, forEachRecordNode);
		sqlStringBuilder.AppendLine(MacroCompilationUtility.SetActionRunning(ActionName(isLookupRecord)));
		sqlStringBuilder.AppendLine(MacroCompilationUtility.GetTraceStatement(ActionName(isLookupRecord), topDataContextFrame.TableOrQuerySource + ";" + topDataContextFrame.OriginalWhereCondition));
		sqlStringBuilder.AppendLine(SqlUtil.SetTransactionLevel(IsolationLevel.Serializable));
		sqlStringBuilder.Append(GetWrapperBegin(topDataContextFrame, whereCondition, isLookupRecord, out var variables));
		SqlString fetchStatement = GetFetchStatement(topDataContextFrame, variables);
		sqlStringBuilder.AppendLine(fetchStatement);
		if (!context.VariableList.IsDeclaredLocalVar("_dm_targetRowInfo"))
		{
			TypeInformation typeInfo = new TypeInformation(SqlDbType.NVarChar, "(Max)");
			context.VariableList.AddLocalVar("_dm_targetRowInfo", typeInfo);
		}
		SqlString traceStatement = MacroCompilationUtility.GetTraceStatement(ActionName(isLookupRecord), string.Empty, SqlString.EscapedEmptyValue, topDataContextFrame.TempVariables);
		sqlStringBuilder.AppendFormat("WHILE @@FETCH_STATUS = 0\r\nBEGIN\r\n{0}\r\n{1}\r\n{2}\r\nEND\r\n{3}\r\n{4}", MacroCompilationUtility.AddIndent(traceStatement), MacroCompilationUtility.AddIndent(whileLoopBody), MacroCompilationUtility.AddIndent(fetchStatement), GetWrapperEnd(topDataContextFrame.Cursor), SqlUtil.SetTransactionLevel(IsolationLevel.ReadCommitted));
		context.PopupTopFrame();
		return sqlStringBuilder.ToString();
	}

	private static SqlString GetWhileLoopBody(AxlToTSqlContext context, XElement forEachRecordNode)
	{
		XElement singleChildByName = MacroCompilationUtility.GetSingleChildByName(forEachRecordNode, "Statements");
		return AxlFragmentCompiler.GetFragmentCompiler("Statements").CompileXmlChunk(context, singleChildByName);
	}

	private static SqlString GetReferredFieldList(DataContextFrame frame)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder();
		foreach (KeyValuePair<string, TempVariable> tempVariable in frame.TempVariables)
		{
			sqlStringBuilder.Append(SqlString.Identifier(tempVariable.Key));
			sqlStringBuilder.Append(SqlString.Constant(",\r\n"));
		}
		if (sqlStringBuilder.Length >= 3)
		{
			sqlStringBuilder.Length -= 3;
		}
		else if (sqlStringBuilder.Length == 0)
		{
			sqlStringBuilder.Append(SqlString.Constant("1"));
		}
		return sqlStringBuilder.ToString();
	}

	private static SqlString GetVariableDeclaration(DataContextFrame frame, out SqlString variables)
	{
		variables = frame.TempVariables.Select((KeyValuePair<string, TempVariable> pair) => SqlString.Ampersat + pair.Value.Name).SeparateBy(",\r\n");
		return SqlString.Concat(frame.TempVariables.Select((KeyValuePair<string, TempVariable> pair) => SqlScript.DeclareClause(SqlString.Ampersat + pair.Value.Name, SqlString.ValueAsConstant(pair.Value.TypeInfo)) + SqlString.LineBreak));
	}

	private static SqlString GetSelectStatement(DataContextFrame frame, SqlString loopCondition, bool isLookupRecord)
	{
		SqlString referredFieldList = GetReferredFieldList(frame);
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder();
		sqlStringBuilder.AppendFormat("SELECT{0}\r\n{1}\r\nFROM\r\n{2}\r\n{3}{4}", isLookupRecord ? SqlString.Constant(" TOP (1)") : SqlString.Empty, MacroCompilationUtility.AddIndent(referredFieldList), MacroCompilationUtility.AddIndent(MacroCompilationUtility.GetSourceWithParameters(frame.TableOrQuerySource, frame.QueryParameters)), loopCondition, SqlString.IsNullOrEmpty(frame.OrderByStatement) ? SqlString.Empty : (SqlString.LineBreak + frame.OrderByStatement));
		return sqlStringBuilder.ToString();
	}

	public static SqlString GetFetchStatement(DataContextFrame frame, SqlString variables)
	{
		SqlString sqlString = SqlString.Format("FETCH NEXT FROM\r\n{0}", MacroCompilationUtility.AddIndent(frame.Cursor));
		return sqlString + SqlString.Format("\r\nINTO\r\n{0}", SqlString.IsNullOrEmpty(variables) ? MacroCompilationUtility.AddIndent(SqlString.Ampersat + SqlString.Constant("_dm_temp_dummy")) : MacroCompilationUtility.AddIndent(variables));
	}

	public static SqlString GetWrapperBegin(DataContextFrame frame, SqlString loopCondition, out SqlString variables)
	{
		return GetWrapperBegin(frame, loopCondition, isLookupRecord: false, out variables);
	}

	public static SqlString GetWrapperBegin(DataContextFrame frame, SqlString loopCondition, bool isLookupRecord, out SqlString variables)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder();
		sqlStringBuilder.Append(GetVariableDeclaration(frame, out variables));
		SqlString cursor = frame.Cursor;
		sqlStringBuilder.AppendFormat("DECLARE {0} CURSOR LOCAL STATIC FOR\r\n{1}", cursor, MacroCompilationUtility.AddIndent(GetSelectStatement(frame, loopCondition, isLookupRecord)));
		sqlStringBuilder.AppendLine();
		sqlStringBuilder.AppendFormat("OPEN {0}", cursor);
		sqlStringBuilder.AppendLine();
		return sqlStringBuilder.ToString();
	}

	public static SqlString GetWrapperEnd(SqlString cursorName)
	{
		return SqlString.Format("CLOSE {0}\r\nDEALLOCATE {0}", cursorName);
	}
}
