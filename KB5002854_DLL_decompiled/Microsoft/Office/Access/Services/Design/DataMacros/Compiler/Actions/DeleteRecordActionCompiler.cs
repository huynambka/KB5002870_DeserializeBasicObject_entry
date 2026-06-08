using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler.Actions;

internal class DeleteRecordActionCompiler : ActionCompilerBase
{
	public override Dictionary<string, ActionArgument> TakenArguments => ActionCompilerBase.s_optionalAliasArgumentList;

	public override string ActionNameLocalized => StringManager.GetString(StringManager.StringId.MacroAction_DeleteRecord);

	public override SqlString CompileAction(AxlToTSqlContext context, Dictionary<string, ActionArgumentValue> arguments)
	{
		string alias = (arguments.ContainsKey("Alias") ? ((ActionArgumentStringValue)arguments["Alias"]).Value : null);
		DataContextFrame defaultFrame = context.GetDefaultFrame(alias);
		SqlString whereCondition = defaultFrame.WhereCondition;
		string source = defaultFrame.TableOrQuerySource;
		MacroCompilationUtility.CheckPseudoTableOperation(context, defaultFrame, ref source, ref whereCondition);
		if (SqlString.IsNullOrEmpty(whereCondition))
		{
			ULS.SendTraceTag(2412814u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "DeleteRecord cannot be operated against '{0}', because cannot determine a Primary Key to identify the record to delete.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_UpdateOnReadonlyQuery, context.MacroNameLocalized, defaultFrame.TableOrQuerySource);
		}
		SqlString sqlString = MacroCompilationUtility.SetActionRunning(ActionNameLocalized);
		SqlString traceStatement = MacroCompilationUtility.GetTraceStatement(ActionNameLocalized);
		string text = (MacroCompilationUtility.IsNullOrPseudoTableName(defaultFrame.TableOrQuerySource) ? defaultFrame.Alias : defaultFrame.TableOrQuerySource);
		AccessObjectSchema objectSchema = context.ObjectSchemaCache.GetObjectSchema(text);
		IEnumerable<Column> enumerable = objectSchema.Columns.Values.Where((Column col) => col.Properties.Image);
		if (enumerable.Count() > 0)
		{
			SqlStringBuilder sqlStringBuilder = new SqlStringBuilder();
			sqlStringBuilder.Append(sqlString);
			sqlStringBuilder.Append(ImageDataProvider.GetDeleteImagesAfterDeleteCommandText(enumerable, text, whereCondition));
			sqlStringBuilder.Append(traceStatement);
			return sqlStringBuilder.ToString();
		}
		return SqlString.Format("{0}\r\nDELETE FROM\r\n{1}{2}\r\n{3}", sqlString, MacroCompilationUtility.AddIndent(MacroCompilationUtility.GetSourceWithParameters(source, defaultFrame.QueryParameters)), SqlString.IsNullOrEmpty(whereCondition) ? SqlString.Empty : (SqlString.LineBreak + whereCondition), traceStatement);
	}
}
