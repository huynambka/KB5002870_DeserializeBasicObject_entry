using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler.Actions;

internal class SetFieldActionCompiler : ActionCompilerBase
{
	private const string FieldActionArgumentName = "Field";

	private const string ValueActionArgumentName = "Value";

	private static Dictionary<string, ActionArgument> s_takenArguments = new Dictionary<string, ActionArgument>
	{
		{
			"Field",
			new ActionArgument("Field", isRequired: true)
		},
		{
			"Value",
			new ActionArgument("Value", isRequired: true)
		}
	};

	public override Dictionary<string, ActionArgument> TakenArguments => s_takenArguments;

	public override string ActionNameLocalized => StringManager.GetString(StringManager.StringId.MacroAction_SetField);

	public override void EnsureArgumentsAreValid(Dictionary<string, ActionArgumentValue> givenArguments)
	{
		base.EnsureArgumentsAreValid(givenArguments);
		if (givenArguments["Field"] is ActionArgumentExpressionValue)
		{
			string value = ((ActionArgumentExpressionValue)givenArguments["Field"]).Value.Value;
			ULS.SendTraceTag(3012802u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Unexpected, "Could not validate field name '{0}', expressions cannot be used for field name.", value);
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgument, "Field", ActionNameLocalized);
		}
		string value2 = ((ActionArgumentStringValue)givenArguments["Field"]).Value;
		try
		{
			ActionFragmentCompiler.ValidateFieldOrVariableName(value2, allowProperties: true);
		}
		catch
		{
			ULS.SendTraceTag(128456u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Unexpected, "Could not validate variable name '{0}'", value2);
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgument, "Field", ActionNameLocalized);
		}
	}

	public override SqlString CompileAction(AxlToTSqlContext context, Dictionary<string, ActionArgumentValue> arguments)
	{
		string value = ((ActionArgumentStringValue)arguments["Field"]).Value;
		TypeInformation typeInfo;
		SqlString sqlString = context.ProcessFieldReference(value, isSetFieldTarget: true, out typeInfo);
		SqlString sqlString2 = SqlString.Constant("");
		XElement value2 = ((ActionArgumentExpressionValue)arguments["Value"]).Value;
		SqlString sqlString3 = context.ProcessExpression(value2).GetSqlExpression();
		if (typeInfo.IsImage)
		{
			SqlString sqlString4 = SqlString.Format("@{0}", SqlString.ValueAsConstant(Guid.NewGuid().ToByteArray()));
			SqlString sqlString5 = SqlString.Format("@{0}", SqlString.ValueAsConstant(Guid.NewGuid().ToByteArray()));
			string imageTemporaryVariableSourceTable = context.GetImageTemporaryVariableSourceTable(sqlString3);
			if (imageTemporaryVariableSourceTable != null)
			{
				SqlString sqlString6 = SqlString.QualifiedIdentifier("Access", ImageDataProvider.GetImageTableName(imageTemporaryVariableSourceTable));
				DataContextFrame topDataContextFrame = context.GetTopDataContextFrame();
				string imageTableName = ImageDataProvider.GetImageTableName(MacroCompilationUtility.IsNullOrPseudoTableName(topDataContextFrame.TableOrQuerySource) ? topDataContextFrame.Alias : topDataContextFrame.TableOrQuerySource);
				SqlString sqlString7 = SqlString.QualifiedIdentifier("Access", imageTableName);
				sqlString2 = SqlString.Format("DECLARE {0} varbinary(max); DECLARE {1} int; set {1} = NULL; set {0} = (SELECT ([Image]) FROM {3} WHERE {3}.[ID] = {4}); IF {0} IS NOT NULL BEGIN INSERT INTO {2} ([Image]) VALUES ({0}); set {1} = (SELECT MAX (ID) FROM {2}); END ", sqlString4, sqlString5, sqlString7, sqlString6, sqlString3);
				sqlString3 = sqlString5;
			}
		}
		SqlString sqlString8 = MacroCompilationUtility.SetActionRunning(ActionNameLocalized);
		SqlString traceStatement = MacroCompilationUtility.GetTraceStatement(ActionNameLocalized, value, SqlString.Ampersat + sqlString);
		return SqlString.Format("{0}\r\n{1}\r\nSET @{2} = {3}\r\n{4}", sqlString8, sqlString2, sqlString, sqlString3, traceStatement);
	}
}
