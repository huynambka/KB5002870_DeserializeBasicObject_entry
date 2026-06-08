using System;
using System.Collections.Generic;
using System.Data;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler.Actions;

internal class SendEmailActionCompiler : ActionCompilerBase
{
	internal const string ToArgumentName = "To";

	internal const string CcArgumentName = "Cc";

	internal const string BccArgumentName = "Bcc";

	internal const string SubjectArgumentName = "Subject";

	internal const string BodyArgumentName = "Body";

	private static Dictionary<string, ActionArgument> s_takenArguments = new Dictionary<string, ActionArgument>
	{
		{
			"To",
			new ActionArgument("To", isRequired: true)
		},
		{
			"Cc",
			new ActionArgument("Cc", isRequired: false)
		},
		{
			"Bcc",
			new ActionArgument("Bcc", isRequired: false)
		},
		{
			"Subject",
			new ActionArgument("Subject", isRequired: true)
		},
		{
			"Body",
			new ActionArgument("Body", isRequired: true)
		}
	};

	public override Dictionary<string, ActionArgument> TakenArguments => s_takenArguments;

	public override string ActionNameLocalized => StringManager.GetString(StringManager.StringId.MacroAction_SendEmail);

	public override void EnsureArgumentsAreValid(Dictionary<string, ActionArgumentValue> givenArguments)
	{
		base.EnsureArgumentsAreValid(givenArguments);
	}

	public override SqlString CompileAction(AxlToTSqlContext context, Dictionary<string, ActionArgumentValue> arguments)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder();
		SqlString argumentSqlString = GetArgumentSqlString(context, arguments, "To");
		SqlString argumentSqlString2 = GetArgumentSqlString(context, arguments, "Cc");
		SqlString argumentSqlString3 = GetArgumentSqlString(context, arguments, "Bcc");
		SqlString argumentSqlString4 = GetArgumentSqlString(context, arguments, "Subject");
		SqlString argumentSqlString5 = GetArgumentSqlString(context, arguments, "Body");
		sqlStringBuilder.AppendLine(MacroCompilationUtility.SetActionRunning(ActionNameLocalized));
		sqlStringBuilder.AppendLine();
		sqlStringBuilder.AppendLine(SqlString.Format("INSERT INTO [Access].[{0}] ([Type], [Status], [CreatedOn]) VALUES ({1}, {2}, SYSUTCDATETIME())", SqlString.Constant("ActionEvents?"), SqlString.ValueAsConstant(0), SqlString.ValueAsConstant(0)));
		TempVariable tempVariable = new TempVariable(varType: new TypeInformation(SqlDbType.Int), varName: context.GetNewTempVarName());
		sqlStringBuilder.AppendLine(SqlString.Format("DECLARE @{0} {1}", tempVariable.Name, SqlString.ValueAsConstant(tempVariable.TypeInfo)));
		sqlStringBuilder.AppendLine(SqlString.Format("SET @{0} = SCOPE_IDENTITY()", tempVariable.Name));
		sqlStringBuilder.Append(GetArgumentInsertStatement(tempVariable.Name, SqlString.Constant("To"), argumentSqlString, SqlString.ValueAsConstant(1)));
		sqlStringBuilder.Append(GetArgumentInsertStatement(tempVariable.Name, SqlString.Constant("Cc"), argumentSqlString2, SqlString.ValueAsConstant(1)));
		sqlStringBuilder.Append(GetArgumentInsertStatement(tempVariable.Name, SqlString.Constant("Bcc"), argumentSqlString3, SqlString.ValueAsConstant(1)));
		sqlStringBuilder.Append(GetArgumentInsertStatement(tempVariable.Name, SqlString.Constant("Subject"), argumentSqlString4, SqlString.ValueAsConstant(1)));
		sqlStringBuilder.Append(GetArgumentInsertStatement(tempVariable.Name, SqlString.Constant("Body"), argumentSqlString5, SqlString.ValueAsConstant(1)));
		sqlStringBuilder.AppendLine();
		sqlStringBuilder.AppendLine(MacroCompilationUtility.SetActionEventTriggered());
		GenerateTraceTableLog(sqlStringBuilder, arguments);
		return sqlStringBuilder.ToString();
	}

	private void GenerateTraceTableLog(SqlStringBuilder tsqlSendEmail, IDictionary<string, ActionArgumentValue> arguments)
	{
		SqlString argumentSqlStringForTraceTable = GetArgumentSqlStringForTraceTable(arguments, "To");
		tsqlSendEmail.AppendLine((argumentSqlStringForTraceTable == null) ? MacroCompilationUtility.GetTraceStatement(ActionNameLocalized) : MacroCompilationUtility.GetTraceStatement(ActionNameLocalized, "To", argumentSqlStringForTraceTable));
	}

	private static SqlString GetArgumentSqlString(AxlToTSqlContext context, IDictionary<string, ActionArgumentValue> arguments, string argumentName)
	{
		return GetArgumentSqlStringCore(arguments, argumentName, (ActionArgumentValue argumentValue) => argumentValue.GetSqlString(context));
	}

	private static SqlString GetArgumentSqlStringForTraceTable(IDictionary<string, ActionArgumentValue> arguments, string argumentName)
	{
		return GetArgumentSqlStringCore(arguments, argumentName, (ActionArgumentValue argumentValue) => argumentValue.GetSqlStringForTraceTable());
	}

	private static SqlString GetArgumentSqlStringCore(IDictionary<string, ActionArgumentValue> arguments, string argumentName, Func<ActionArgumentValue, SqlString> operation)
	{
		if (!arguments.TryGetValue(argumentName, out var value))
		{
			return null;
		}
		return operation(value);
	}

	private static SqlString GetArgumentInsertStatement(SqlString eventIdVar, SqlString argumentName, SqlString argumentValue, SqlString argumentDataType)
	{
		if (!(argumentValue == null))
		{
			return SqlString.Format("INSERT INTO [Access].[ActionEventArguments?] ([EventId], [Key], [Value], [DataType]) VALUES (@{0}, N'{1}', {2}, {3}){4}", eventIdVar, argumentName, argumentValue, argumentDataType, SqlString.LineBreak);
		}
		return SqlString.Empty;
	}
}
