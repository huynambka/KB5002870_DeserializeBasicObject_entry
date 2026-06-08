using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Expressions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler.Actions;

internal class RaiseErrorActionCompiler : ActionCompilerBase
{
	private const string DescriptionArgumentName = "Description";

	private static Dictionary<string, ActionArgument> s_takenArguments = new Dictionary<string, ActionArgument> { 
	{
		"Description",
		new ActionArgument("Description", isRequired: true)
	} };

	public override Dictionary<string, ActionArgument> TakenArguments => s_takenArguments;

	public override string ActionNameLocalized => StringManager.GetString(StringManager.StringId.MacroAction_RaiseError);

	public override SqlString CompileAction(AxlToTSqlContext context, Dictionary<string, ActionArgumentValue> arguments)
	{
		SqlString sqlString = SqlString.Empty;
		SqlString sqlString2;
		if (arguments["Description"] is ActionArgumentExpressionValue)
		{
			XElement value = ((ActionArgumentExpressionValue)arguments["Description"]).Value;
			Expression expression = context.ProcessExpression(value);
			if (!context.VariableList.IsDeclaredLocalVar("_dm_raiseErrorMessage"))
			{
				TypeInformation typeInfo = new TypeInformation(SqlDbType.NVarChar, SqlUtil.GetWidthStringForSqlDbType(SqlDbType.NVarChar));
				context.VariableList.AddLocalVar("_dm_raiseErrorMessage", typeInfo);
			}
			if (!expression.GetSqlType(context.ActiveCommand).Equals(SqlDbType.NVarChar))
			{
				ULS.SendTraceTag(1450719u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "The expression used in RaiseError action is not of text type, need to be converted.");
				sqlString = SqlScript.SetClauseWithAmphere(SqlString.Constant("_dm_raiseErrorMessage"), SqlString.Format("REPLACE(CAST({0} AS NVARCHAR(Max)), N'%', N'%%')", expression.GetSqlExpression())) + SqlString.LineBreak;
			}
			else
			{
				sqlString = SqlScript.SetClauseWithAmphere(SqlString.Constant("_dm_raiseErrorMessage"), SqlString.Format("REPLACE({0}, N'%', N'%%')", expression.GetSqlExpression())) + SqlString.LineBreak;
			}
			sqlString2 = SqlString.Ampersat + SqlString.Constant("_dm_raiseErrorMessage");
		}
		else
		{
			sqlString2 = SqlString.Value(((ActionArgumentStringValue)arguments["Description"]).Value.Replace("%", "%%"));
		}
		SqlString traceStatement = MacroCompilationUtility.GetTraceStatement(ActionNameLocalized, string.Empty, SqlString.EscapedEmptyValue, null, sqlString2);
		return sqlString + traceStatement + SqlString.Semicolon + SqlString.LineBreak + SqlScript.ThrowStatement(50000, sqlString2, 1);
	}
}
