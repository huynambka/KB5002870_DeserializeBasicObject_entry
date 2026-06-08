using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Expressions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler.Actions;

internal class SetLocalVarActionCompiler : ActionCompilerBase
{
	private const string NameArgumentName = "Name";

	private const string ValueArgumentName = "Value";

	private static Dictionary<string, ActionArgument> s_takenArguments = new Dictionary<string, ActionArgument>
	{
		{
			"Name",
			new ActionArgument("Name", isRequired: true)
		},
		{
			"Value",
			new ActionArgument("Value", isRequired: true)
		}
	};

	public override Dictionary<string, ActionArgument> TakenArguments => s_takenArguments;

	public override string ActionNameLocalized => StringManager.GetString(StringManager.StringId.MacroAction_SetLocalVar);

	public override void EnsureArgumentsAreValid(Dictionary<string, ActionArgumentValue> givenArguments)
	{
		base.EnsureArgumentsAreValid(givenArguments);
		if (givenArguments["Name"] is ActionArgumentExpressionValue)
		{
			string value = ((ActionArgumentExpressionValue)givenArguments["Name"]).Value.Value;
			ULS.SendTraceTag(3012803u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Could not validate variable name '{0}', expressions cannot be used for variable name.", value);
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidVariableName, value);
		}
		string value2 = ((ActionArgumentStringValue)givenArguments["Name"]).Value;
		if (value2.StartsWith("_dm_", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(128457u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Could not use the reserved prefix '{0}' for variable name '{1}'", "_dm_", value2);
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidVariableName, value2);
		}
		if (!DesignUtilities.IsValidAxlName(value2) || !SqlSecurity.IsSafeVariableName(value2))
		{
			ULS.SendTraceTag(808906u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Cannot use '{0}' as local var name", value2);
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidVariableName, value2);
		}
		try
		{
			ActionFragmentCompiler.ValidateFieldOrVariableName(value2, allowProperties: false);
		}
		catch
		{
			ULS.SendTraceTag(128458u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Unexpected, "Could not validate variable name '{0}'.", value2);
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidVariableName, value2);
		}
	}

	public override SqlString CompileAction(AxlToTSqlContext context, Dictionary<string, ActionArgumentValue> arguments)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder();
		string value = ((ActionArgumentStringValue)arguments["Name"]).Value;
		XElement value2 = ((ActionArgumentExpressionValue)arguments["Value"]).Value;
		Expression expression = context.ProcessExpression(value2);
		SqlDbType sqlType = expression.GetSqlType(context.ActiveCommand);
		TypeInformation typeInfo = new TypeInformation(sqlType, SqlUtil.GetWidthStringForSqlDbType(sqlType));
		if (!context.VariableList.IsDeclaredLocalVar(value))
		{
			if (context.VariableList.IsDeclaredInputParameter(value) || context.VariableList.IsDeclaredReturnVar(value))
			{
				ULS.SendTraceTag(565838u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Local variable '{0}' is not allowed to share the same name as input parameters or output parameters", value);
				throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_VariableNameCollision);
			}
			if (expression.IsNullLiteral)
			{
				return SqlString.Empty;
			}
			string imageTemporaryVariableSourceTable = context.GetImageTemporaryVariableSourceTable(expression.GetSqlExpression());
			context.VariableList.AddLocalVar(value, typeInfo, imageTemporaryVariableSourceTable);
		}
		sqlStringBuilder.AppendLine(MacroCompilationUtility.SetActionRunning(ActionNameLocalized));
		SqlString sqlString = SqlString.SafeVariableName(value);
		sqlStringBuilder.Append(SqlScript.SetClauseWithAmphere(sqlString, expression.GetSqlExpression()));
		sqlStringBuilder.AppendLine();
		sqlStringBuilder.AppendLine(MacroCompilationUtility.GetTraceStatement(ActionNameLocalized, value, SqlString.Ampersat + sqlString));
		return sqlStringBuilder.ToString();
	}
}
