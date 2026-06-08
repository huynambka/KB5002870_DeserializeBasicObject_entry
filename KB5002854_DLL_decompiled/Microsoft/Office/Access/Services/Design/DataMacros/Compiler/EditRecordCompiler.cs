using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler;

internal class EditRecordCompiler : AxlFragmentCompiler
{
	private static string ActionName => StringManager.GetString(StringManager.StringId.MacroAction_EditRecord);

	public override SqlString CompileXmlChunk(AxlToTSqlContext context, XElement editRecordNode)
	{
		context.AliasForEditRecord = MacroCompilationUtility.GetAliasFromDataNode(editRecordNode);
		DataContextFrame defaultFrame = context.GetDefaultFrame(context.AliasForEditRecord);
		defaultFrame.ResetVariablesIsSetFieldTarget();
		if (!context.VariableList.IsDeclaredLocalVar("_dm_cancelRecordChange"))
		{
			TypeInformation typeInfo = new TypeInformation(SqlDbType.Bit, string.Empty);
			context.VariableList.AddLocalVar("_dm_cancelRecordChange", typeInfo);
		}
		XElement singleChildByName = MacroCompilationUtility.GetSingleChildByName(editRecordNode, "Statements");
		SqlString sqlString = AxlFragmentCompiler.GetFragmentCompiler("Statements").CompileXmlChunk(context, singleChildByName);
		SqlString whereCondition = defaultFrame.WhereCondition;
		string source = defaultFrame.TableOrQuerySource;
		SqlString sqlString2 = MacroCompilationUtility.SetActionRunning(ActionName);
		SqlString traceStatement = MacroCompilationUtility.GetTraceStatement(ActionName);
		MacroCompilationUtility.CheckPseudoTableOperation(context, defaultFrame, ref source, ref whereCondition);
		if (SqlString.IsNullOrEmpty(whereCondition))
		{
			ULS.SendTraceTag(2412812u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "EditRecord cannot be operated against '{0}', because cannot determine a Primary Key to identify the record to edit.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_UpdateOnReadonlyQuery, context.MacroNameLocalized, defaultFrame.TableOrQuerySource);
		}
		context.AliasForEditRecord = null;
		return SqlString.Format("SET @{0} = 0\r\n{1}\r\n{2}\r\n{3}\r\nIF @{0} = 0\r\n  BEGIN\r\n{4}\r\n{5}\r\n  END", SqlString.Constant("_dm_cancelRecordChange"), traceStatement, sqlString, sqlString2, MacroCompilationUtility.AddIndent(GetImageDeleteStatement(source, whereCondition, context, defaultFrame)), MacroCompilationUtility.AddIndent(GetUpdateStatement(source, whereCondition, context, defaultFrame)));
	}

	private static SqlString GetImageDeleteStatement(string source, SqlString whereCondition, AxlToTSqlContext context, DataContextFrame frame)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder();
		string tableName = (MacroCompilationUtility.IsNullOrPseudoTableName(frame.TableOrQuerySource) ? frame.Alias : frame.TableOrQuerySource);
		SqlString sqlString = SqlString.QualifiedIdentifier("Access", ImageDataProvider.GetImageTableName(tableName));
		foreach (KeyValuePair<string, TempVariable> tempVariable in frame.TempVariables)
		{
			if (tempVariable.Value.isSetFieldTarget)
			{
				Column field = MacroCompilationUtility.GetField(context, frame.TableOrQuerySource, tempVariable.Key);
				if (field.Properties.Image)
				{
					sqlStringBuilder.Append(SqlString.Format(" DELETE FROM {0} WHERE [ID] IN (SELECT {1} FROM {2} {3}); ", sqlString, SqlString.Identifier(field.Name), MacroCompilationUtility.GetSourceWithParameters(source, frame.QueryParameters), whereCondition));
				}
			}
		}
		return sqlStringBuilder.ToString();
	}

	private static SqlString GetUpdateStatement(string source, SqlString whereCondition, AxlToTSqlContext context, DataContextFrame frame)
	{
		return SqlString.Format("UPDATE\r\n{0}\r\nSET\r\n{1}\r\n{2}", MacroCompilationUtility.AddIndent(MacroCompilationUtility.GetSourceWithParameters(source, frame.QueryParameters)), MacroCompilationUtility.AddIndent(GetFieldAndValueListForUpdate(context, frame)), whereCondition);
	}

	private static SqlString GetFieldAndValueListForUpdate(AxlToTSqlContext context, DataContextFrame frame)
	{
		IList<SqlString> list = new List<SqlString>();
		foreach (KeyValuePair<string, TempVariable> tempVariable in frame.TempVariables)
		{
			if (tempVariable.Value.isSetFieldTarget)
			{
				Column field = MacroCompilationUtility.GetField(context, frame.TableOrQuerySource, tempVariable.Key);
				if (!field.IsUpdatable)
				{
					ULS.SendTraceTag(2131988u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "The column '{0}' specified in <SetField> action is not updatable.");
					throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_UpdateOnReadonlyField, context.MacroNameLocalized, field.Name);
				}
				list.Add(SqlScript.EqualsClause(SqlString.Identifier(tempVariable.Key), SqlString.Ampersat + tempVariable.Value.Name));
			}
		}
		if (list.Count <= 0)
		{
			ULS.SendTraceTag(262814u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Missing <SetField> action inside <EditRecord> block.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		return list.SeparateBy(",\r\n");
	}
}
