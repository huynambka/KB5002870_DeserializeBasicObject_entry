using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Expressions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler.Actions;

internal class SetReturnVarActionCompiler : ActionCompilerBase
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

	public override string ActionNameLocalized => StringManager.GetString(StringManager.StringId.MacroAction_SetReturnVar);

	public override void EnsureArgumentsAreValid(Dictionary<string, ActionArgumentValue> givenArguments)
	{
		base.EnsureArgumentsAreValid(givenArguments);
		if (givenArguments["Name"] is ActionArgumentExpressionValue)
		{
			string value = ((ActionArgumentExpressionValue)givenArguments["Name"]).Value.Value;
			ULS.SendTraceTag(3012804u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Could not validate variable name '{0}', expressions cannot be used for variable name.", value);
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidVariableName, value);
		}
		string value2 = ((ActionArgumentStringValue)givenArguments["Name"]).Value;
		if (value2.StartsWith("_dm_", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(796879u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Could not use the reserved prefix '{0}' for variable name '{1}'", "_dm_", value2);
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidVariableName, value2);
		}
		if (!DesignUtilities.IsValidAxlName(value2) || !SqlSecurity.IsSafeVariableName(value2))
		{
			ULS.SendTraceTag(808907u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Cannot use '{0}' as return var name", value2);
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidVariableName, value2);
		}
		try
		{
			ActionFragmentCompiler.ValidateFieldOrVariableName(value2, allowProperties: false);
		}
		catch
		{
			ULS.SendTraceTag(128460u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Unexpected, "Could not validate variable name '{0}'.", value2);
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidVariableName, value2);
		}
	}

	public override SqlString CompileAction(AxlToTSqlContext context, Dictionary<string, ActionArgumentValue> arguments)
	{
		if (DataMacro.IsOnDeployMacro(context.DataMacro.Name))
		{
			ULS.SendTraceTag(4470369u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Access_OnDeploy Data Macro is not allowed to take return var.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_ParametersDisallowedInOnDeploy);
		}
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder();
		string value = ((ActionArgumentStringValue)arguments["Name"]).Value;
		XElement value2 = ((ActionArgumentExpressionValue)arguments["Value"]).Value;
		Expression expression = context.ProcessExpression(value2);
		SqlDbType sqlType = expression.GetSqlType(context.ActiveCommand);
		TypeInformation typeInfo = new TypeInformation(sqlType, SqlUtil.GetWidthStringForSqlDbType(sqlType));
		if (!context.VariableList.IsDeclaredReturnVar(value))
		{
			if (context.VariableList.IsDeclaredInputParameter(value) || context.VariableList.IsDeclaredLocalVar(value))
			{
				ULS.SendTraceTag(565839u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Return variable '{0}' is not allowed to share the same name as input parameters or local variables", value);
				throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_VariableNameCollision);
			}
			if (expression.IsNullLiteral)
			{
				return SqlString.Empty;
			}
			context.VariableList.AddReturnVar(value, typeInfo);
		}
		sqlStringBuilder.AppendLine(MacroCompilationUtility.SetActionRunning(ActionNameLocalized));
		SqlString sqlString = SqlString.SafeVariableName(value);
		sqlStringBuilder.Append(SqlScript.SetClauseWithAmphere(sqlString, expression.GetSqlExpression()));
		sqlStringBuilder.AppendLine();
		sqlStringBuilder.AppendLine(MacroCompilationUtility.GetTraceStatement(ActionNameLocalized, value, SqlString.Ampersat + sqlString));
		return sqlStringBuilder.ToString();
	}
}
