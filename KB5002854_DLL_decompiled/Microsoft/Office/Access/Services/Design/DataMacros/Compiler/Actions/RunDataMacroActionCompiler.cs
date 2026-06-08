using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.Expressions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler.Actions;

internal class RunDataMacroActionCompiler : ActionCompilerBase
{
	private static Dictionary<string, ActionArgument> s_takenArguments = new Dictionary<string, ActionArgument> { 
	{
		"MacroName",
		new ActionArgument("MacroName", isRequired: true)
	} };

	public override Dictionary<string, ActionArgument> TakenArguments => s_takenArguments;

	public override string ActionNameLocalized => StringManager.GetString(StringManager.StringId.MacroAction_RunDataMacro);

	public override SqlString CompileAction(AxlToTSqlContext context, Dictionary<string, ActionArgumentValue> arguments)
	{
		return CompileAction(context, arguments, null);
	}

	public override SqlString CompileAction(AxlToTSqlContext context, Dictionary<string, ActionArgumentValue> arguments, XElement parameterList)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(4096);
		sqlStringBuilder.Append(DeclareOutputParameters(context, ((ActionArgumentStringValue)arguments["MacroName"]).Value, parameterList));
		string value = ((ActionArgumentStringValue)arguments["MacroName"]).Value;
		SqlString sqlString = MacroCompilationUtility.SetActionRunning(ActionNameLocalized);
		SqlString traceStatement = MacroCompilationUtility.GetTraceStatement(ActionNameLocalized, value);
		SqlString tempVarSetup;
		SqlString parametersForExecProc = GetParametersForExecProc(context, parameterList, out tempVarSetup);
		sqlStringBuilder.AppendFormat("{0}\r\n{1}\r\n{2}\r\nEXEC {3}{4}\r\n", sqlString, traceStatement, tempVarSetup, SqlString.QualifiedIdentifier("Access", value), parametersForExecProc);
		return sqlStringBuilder.ToString();
	}

	public static SqlString DeclareOutputParameters(AxlToTSqlContext context, string procName, XElement parameterList)
	{
		context.OutputFromRunDataMacro.Clear();
		RetrieveProcOutputParameters(context, procName, parameterList);
		return SqlString.Concat(from pair in context.OutputFromRunDataMacro
			where !context.VariableList.IsDeclaredLocalVar(pair.Value.Name.ToString())
			select SqlScript.DeclareClause(SqlString.Ampersat + pair.Value.Name, SqlString.ValueAsConstant(pair.Value.TypeInfo)) + SqlString.LineBreak);
	}

	private static SqlString GetParametersForExecProc(AxlToTSqlContext context, XElement parameterList, out SqlString tempVarSetup)
	{
		SqlString inputParametersForExecProc = GetInputParametersForExecProc(context, parameterList, out tempVarSetup);
		SqlString outputParametersForExecProc = GetOutputParametersForExecProc(context);
		return SqlString.Format((SqlString.IsNullOrEmpty(outputParametersForExecProc) ? "" : "\r\n") + "{0}" + ((SqlString.IsNullOrEmpty(outputParametersForExecProc) || SqlString.IsNullOrEmpty(inputParametersForExecProc)) ? "" : ",") + (SqlString.IsNullOrEmpty(inputParametersForExecProc) ? "" : "\r\n") + "{1}", MacroCompilationUtility.AddIndent(outputParametersForExecProc), MacroCompilationUtility.AddIndent(inputParametersForExecProc));
	}

	public static SqlString GetInputParametersForExecProc(AxlToTSqlContext context, XElement parameterList, out SqlString tempVarSetup)
	{
		tempVarSetup = SqlString.Empty;
		if (parameterList == null)
		{
			return SqlString.Empty;
		}
		XName name = Axl.AxlNamespace + "Parameter";
		IEnumerable<XElement> enumerable = parameterList.Elements(name);
		if (enumerable.Count() == 0)
		{
			return SqlString.Empty;
		}
		IList<SqlString> list = new List<SqlString>();
		foreach (XElement item in enumerable)
		{
			string attribute = MacroCompilationUtility.GetAttribute(item, "Name");
			XElement singleChildByName = MacroCompilationUtility.GetSingleChildByName(item, "Expression", isRequired: true);
			Expression expression = context.ProcessExpression(singleChildByName);
			TypeInformation typeInformation = new TypeInformation(expression.GetSqlType());
			TempVariable tempVariable = new TempVariable(context.GetNewTempVarName(), typeInformation);
			tempVarSetup += SqlScript.DeclareClause(SqlString.Ampersat + tempVariable.Name, SqlString.ValueAsConstant(typeInformation)) + SqlString.LineBreak + SqlScript.SetClause(SqlString.Ampersat + tempVariable.Name, expression.GetSqlExpression()) + SqlString.LineBreak;
			list.Add(SqlScript.EqualsClause(SqlString.Ampersat + SqlString.SafeVariableName(attribute), SqlString.Ampersat + tempVariable.Name));
		}
		if (list.Count > 0)
		{
			return list.SeparateBy(",\r\n");
		}
		ULS.SendTraceTag(128454u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "No valid parameter could be found.");
		throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
	}

	public static SqlString GetOutputParametersForExecProc(AxlToTSqlContext context)
	{
		if (context.OutputFromRunDataMacro.Count > 0)
		{
			IEnumerable<SqlString> enumerable = context.OutputFromRunDataMacro.Select((KeyValuePair<string, TempVariable> pair) => SqlString.Ampersat + pair.Value.Name + SqlString.Constant(" OUTPUT"));
			if (enumerable.Count() > 0)
			{
				return enumerable.SeparateBy(",\r\n");
			}
			ULS.SendTraceTag(128455u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "No valid parameter could be found.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		return SqlString.Empty;
	}

	public static void RetrieveProcOutputParameters(AxlToTSqlContext context, string procName, XElement parameterList)
	{
		AccessObjectSchema schemaFromCache = MacroCompilationUtility.GetSchemaFromCache(context, procName);
		foreach (SqlParameter item in schemaFromCache.Parameters.Where((SqlParameter p) => p.Direction == ParameterDirection.Output))
		{
			SqlDbType sqlDbType = item.SqlDbType;
			string text = item.ParameterName.Remove(0, 1);
			TypeInformation typeInformation = new TypeInformation(sqlDbType, SqlUtil.GetWidthStringForSqlDbType(sqlDbType));
			SqlString empty = SqlString.Empty;
			string givenNameForOutputParameter = GetGivenNameForOutputParameter(text, parameterList);
			if (!string.IsNullOrEmpty(givenNameForOutputParameter))
			{
				if (!context.VariableList.LocalVars.TryGetValue(givenNameForOutputParameter, out var _))
				{
					if (!DesignUtilities.IsValidAxlName(givenNameForOutputParameter) || !SqlSecurity.IsSafeVariableName(givenNameForOutputParameter))
					{
						ULS.SendTraceTag(870546u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Cannot use '{0}' as local var name", givenNameForOutputParameter);
						throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidParameter, givenNameForOutputParameter, context.DataMacro.Name);
					}
					context.VariableList.AddLocalVar(givenNameForOutputParameter, typeInformation);
				}
				empty = SqlString.SafeVariableName(givenNameForOutputParameter);
			}
			else
			{
				empty = context.GetNewTempVarName();
			}
			TempVariable value2 = new TempVariable(empty, typeInformation);
			context.OutputFromRunDataMacro.Add(text, value2);
		}
	}

	public static string GetGivenNameForOutputParameter(string parameterName, XElement parameterList)
	{
		if (parameterList == null)
		{
			return string.Empty;
		}
		foreach (XElement item in parameterList.Elements())
		{
			string attribute = MacroCompilationUtility.GetAttribute(item, "Name");
			if (attribute == parameterName)
			{
				return MacroCompilationUtility.GetAttribute(item, "LocalVarName");
			}
		}
		return string.Empty;
	}
}
