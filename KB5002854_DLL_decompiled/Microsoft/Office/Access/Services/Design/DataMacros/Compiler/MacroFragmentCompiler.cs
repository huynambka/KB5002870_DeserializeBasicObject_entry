using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler;

internal class MacroFragmentCompiler : AxlFragmentCompiler
{
	public override SqlString CompileXmlChunk(AxlToTSqlContext context, XElement macroTree)
	{
		if (macroTree.Name.LocalName.ToString() != "DataMacro")
		{
			ULS.SendTraceTag(128419u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "<macro/> clause is expected.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		if (!context.VariableList.IsDeclaredLocalVar("_dm_temp_dummy"))
		{
			TypeInformation typeInfo = new TypeInformation(SqlDbType.Int);
			context.VariableList.AddLocalVar("_dm_temp_dummy", typeInfo);
		}
		string attribute = MacroCompilationUtility.GetAttribute(macroTree, "Event");
		if (attribute == null)
		{
			context.DataMacro.ObjectTypeDescription = SqlSourceType.Procedure;
			return CompileXmlChunkToProc(context, macroTree);
		}
		context.DataMacro.ObjectTypeDescription = SqlSourceType.Trigger;
		return CompileXmlChunkToTrigger(context, macroTree);
	}

	public static SqlString CompileXmlChunkToTrigger(AxlToTSqlContext context, XElement macroTree)
	{
		if (context.DataMacro.EventType == DataMacroEventType.None)
		{
			return null;
		}
		PrepareDataContext(context);
		context.MacroNameLocalized = string.Concat(str2: context.DataMacro.EventType switch
		{
			DataMacroEventType.AfterInsert => StringManager.GetString(StringManager.StringId.EventDataMacro_OnInsert), 
			DataMacroEventType.AfterUpdate => StringManager.GetString(StringManager.StringId.EventDataMacro_OnUpdate), 
			DataMacroEventType.AfterDelete => StringManager.GetString(StringManager.StringId.EventDataMacro_OnDelete), 
			_ => throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidEventName), 
		}, str0: context.HostingTableObject.Name, str1: ":");
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(GetBeginningForTrigger(context));
		XElement singleChildByName = MacroCompilationUtility.GetSingleChildByName(macroTree, "Statements");
		SqlString statementsBody = AxlFragmentCompiler.GetFragmentCompiler(singleChildByName.Name.LocalName.ToString()).CompileXmlChunk(context, singleChildByName);
		statementsBody = GetWrapperForMultiRowConsideration(context, statementsBody);
		SqlString originalString = SqlString.Format("BEGIN TRY\r\n{0}\r\n{1}\r\n{2}\r\nEND TRY\r\n{3}\r\n", MacroCompilationUtility.AddIndent(GetDeclaration(context.VariableList)), MacroCompilationUtility.AddIndent(statementsBody), MacroCompilationUtility.AddIndent(MacroCompilationUtility.GetDropContext()), GetCatchBlock());
		sqlStringBuilder.AppendFormat("{0}\r\nEND\r\n", MacroCompilationUtility.AddIndent(originalString));
		return sqlStringBuilder.ToString();
	}

	public static SqlString CompileXmlChunkToProc(AxlToTSqlContext context, XElement macroTree)
	{
		context.MacroNameLocalized = context.DataMacro.Name;
		ProcessInputParameters(context, macroTree);
		XElement singleChildByName = MacroCompilationUtility.GetSingleChildByName(macroTree, "Statements");
		SqlString originalString = AxlFragmentCompiler.GetFragmentCompiler(singleChildByName.Name.LocalName.ToString()).CompileXmlChunk(context, singleChildByName);
		SqlString originalString2 = SqlString.Format("BEGIN TRY\r\n{0}\r\n{1}\r\n{2}\r\nEND TRY\r\n{3}\r\n", MacroCompilationUtility.AddIndent(GetDeclaration(context.VariableList)), MacroCompilationUtility.AddIndent(originalString), MacroCompilationUtility.AddIndent(MacroCompilationUtility.GetCommitTran()), GetCatchBlock());
		return SqlString.Format("{0}{1}\r\nEND\r\n", GetBeginningForProc(context), MacroCompilationUtility.AddIndent(originalString2));
	}

	private static SqlString GetSetup()
	{
		return SqlString.Constant("SET NOCOUNT ON\r\nSET XACT_ABORT OFF\r\n\r\nDECLARE @_dm_actionRunning NVARCHAR(128)\r\nDECLARE @_dm_macroRunning NVARCHAR(128)\r\n\r\nDECLARE @_dm_traceOn BIT = 0\r\nIF AccessSystem.ApplicationPropertiesSelect('DataMacroTracing') IS NOT NULL\r\n\tSET @_dm_traceOn = 1\r\n\r\nDECLARE @_dm_lastLoggingID INT\r\nIF @_dm_traceOn > 0\r\n\tSELECT\r\n\t\t@_dm_lastLoggingID = COALESCE(Max(ID), 0)\r\n\tFROM\r\n\t\t[Access].[Trace]\r\n\r\nDECLARE @_dm_savePoint as VARCHAR(36)\r\nSET @_dm_savePoint = CONVERT(VARCHAR(36), NEWID())\r\n\r\nDECLARE @_dm_initialTranCount INT\r\nSET @_dm_initialTranCount = @@TRANCOUNT\r\nIF @_dm_initialTranCount > 0\r\n\tSAVE TRAN @_dm_savePoint\r\nELSE\r\n\tBEGIN TRAN\r\n\r\nDECLARE @_dm_isTransactionOwner BIT = 0\r\nIF OBJECT_ID('tempdb..#TransactionOwner') IS NULL\r\nBEGIN\r\n\tCREATE TABLE #TransactionOwner (ID INT PRIMARY KEY)\r\n\tSET @_dm_isTransactionOwner = 1\r\nEND");
	}

	private static SqlString GetExtraSetupForTrigger()
	{
		return SqlString.Constant("IF @_dm_isTransactionOwner > 0\r\n\tSET @_dm_initialTranCount = 0");
	}

	private static SqlString GetCatchBlock()
	{
		return SqlString.Format("BEGIN CATCH\r\n\tDECLARE @_dm_sqlException NVARCHAR(128) = {0}\r\n\tDECLARE @_dm_errorNumber INT = ERROR_NUMBER()\r\n\tDECLARE @_dm_errorMessage NVARCHAR(4000) = ERROR_MESSAGE()\r\n\r\n\tIF @_dm_TraceOn > 0\r\n\tBEGIN\r\n\t\t/* Before rollback happens, cache the tracing info so that we can refill later */\r\n\t\tDECLARE @tracingCache TABLE(\r\n\t\t\t[ID] INT IDENTITY PRIMARY KEY,\r\n\t\t\t[MacroName] nvarchar(128),\r\n\t\t\t[ActionName] nvarchar(128),\r\n\t\t\t[Operand] nvarchar(4000),\r\n\t\t\t[Output] nvarchar(max),\r\n\t\t\t[TargetRow] nvarchar(4000),\r\n\t\t\t[Timestamp] datetime2(3),\r\n\t\t\t[RuntimeErrorMessage] nvarchar(4000))\r\n\r\n\t\tINSERT INTO @tracingCache\r\n\t\t\tSELECT\r\n\t\t\t\t[MacroName],\r\n\t\t\t\t[ActionName],\r\n\t\t\t\t[Operand],\r\n\t\t\t\t[Output],\r\n\t\t\t\t[TargetRow],\r\n\t\t\t\t[Timestamp],\r\n\t\t\t\t[RuntimeErrorMessage]\r\n\t\t\tFROM\r\n\t\t\t\t[Access].[Trace]\r\n\t\t\tWHERE \r\n\t\t\t\t[ID] > @_dm_lastLoggingID \r\n\tEND;\r\n\r\n\tIF @_dm_initialTranCount > 0\r\n\tBEGIN\r\n\t\tIF XACT_STATE() <> -1\r\n\t\t\tROLLBACK TRAN @_dm_savepoint\r\n\tEND\r\n\tELSE\r\n\t\tROLLBACK TRAN\r\n\r\n\tIF @_dm_TraceOn > 0 AND XACT_STATE() <> -1\r\n\tBEGIN\r\n\t\t/* After rollback happens, refill the Tracing table with the cached info */\r\n\t\tINSERT INTO [Access].[Trace](\r\n\t\t\t[MacroName],\r\n\t\t\t[ActionName],\r\n\t\t\t[Operand],\r\n\t\t\t[Output],\r\n\t\t\t[TargetRow],\r\n\t\t\t[Timestamp],\r\n\t\t\t[RuntimeErrorMessage])\r\n\t\t\tSELECT\r\n\t\t\t\t[MacroName],\r\n\t\t\t\t[ActionName],\r\n\t\t\t\t[Operand],\r\n\t\t\t\t[Output],\r\n\t\t\t\t[TargetRow],\r\n\t\t\t\t[Timestamp],\r\n\t\t\t\t[RuntimeErrorMessage]\r\n\t\t\tFROM\r\n\t\t\t\t@tracingCache\r\n\r\n\t\t/* By default, RAISERROR raises an error message with an error number of 50000.\r\n\t\tIf the caught error's ID is 50000, then it is a user raised error\r\n\t\tElse the caught error is a SQL exception (the Error ID won't be 50000 for SQL exception) */\r\n\t\tIF @_dm_errorNumber <> 50000\r\n\t\t\t/* Log the current running macro/action with the SQL exception error */\r\n\t\t\tEXEC [AccessSystem].[LogActionTrace] @_dm_macroRunning, @_dm_actionRunning, '', '', '', @_dm_sqlException;\r\n\tEND;\r\n\r\n\tTHROW;\r\n\r\nEND CATCH", SqlString.Value(StringManager.GetString(StringManager.StringId.MacroError_SqlException)));
	}

	private static SqlString GetBeginningForTrigger(AxlToTSqlContext context)
	{
		string name = context.HostingTableObject.Name;
		DataMacroEventType eventType = context.DataMacro.EventType;
		string eventMacroName = MacroCompilationUtility.GetEventMacroName(name, eventType);
		context.DataMacro.Name = eventMacroName;
		return SqlString.Format("{0} TRIGGER {1}\r\nON {2}\r\nWITH EXECUTE AS 'AccessWriter'\r\n{3}\r\nAS\r\nBEGIN\r\n{4}\r\n{5}\r\n{6}\r\n", SqlString.Constant(context.IsNewMacro ? "CREATE" : "ALTER"), SqlString.QualifiedIdentifier("Access", eventMacroName), SqlString.QualifiedIdentifier("Access", name), GetTriggerEvent(eventType), MacroCompilationUtility.AddIndent(GetSetup()), MacroCompilationUtility.AddIndent(GetExtraSetupForTrigger()), MacroCompilationUtility.AddIndent(MacroCompilationUtility.SetMacroRunning(context)));
	}

	private static SqlString GetDeclaration(VariableList variableList)
	{
		return SqlString.Concat(variableList.LocalVars.Keys.Select((string key) => SqlScript.DeclareClause(SqlString.Ampersat + SqlString.SafeVariableName(key), SqlString.ValueAsConstant(variableList.LocalVars[key])) + SqlString.LineBreak));
	}

	private static SqlString GetTriggerEvent(DataMacroEventType eventType)
	{
		return eventType switch
		{
			DataMacroEventType.AfterInsert => SqlString.Constant("AFTER INSERT"), 
			DataMacroEventType.AfterUpdate => SqlString.Constant("AFTER UPDATE"), 
			DataMacroEventType.AfterDelete => SqlString.Constant("AFTER DELETE"), 
			_ => throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidEventName), 
		};
	}

	private static void PrepareDataContext(AxlToTSqlContext context)
	{
		string name = context.HostingTableObject.Name;
		DataMacroEventType eventType = context.DataMacro.EventType;
		if (eventType == DataMacroEventType.AfterDelete || eventType == DataMacroEventType.AfterUpdate)
		{
			DataContextFrame dataContextFrame = new DataContextFrame("DELETED", "old");
			dataContextFrame.Cursor = context.GetNewCursorName();
			context.PushToDataContextStack(dataContextFrame);
		}
		if (eventType == DataMacroEventType.AfterUpdate || eventType == DataMacroEventType.AfterInsert)
		{
			DataContextFrame dataContextFrame2 = new DataContextFrame("INSERTED", name);
			dataContextFrame2.Cursor = context.GetNewCursorName();
			context.PushToDataContextStack(dataContextFrame2);
		}
	}

	private static SqlString GetWrapperForMultiRowConsideration(AxlToTSqlContext context, SqlString statementsBody)
	{
		string name = context.HostingTableObject.Name;
		DataMacroEventType eventType = context.DataMacro.EventType;
		SqlString sqlString = SqlString.Empty;
		SqlString sqlString2 = SqlString.Empty;
		SqlString sqlString3 = SqlString.Empty;
		SqlString variables;
		if (eventType == DataMacroEventType.AfterDelete || eventType == DataMacroEventType.AfterUpdate)
		{
			DataContextFrame frameByAlias = context.GetFrameByAlias("old");
			sqlString = ForEachRecordCompiler.GetWrapperBegin(frameByAlias, null, out variables);
			sqlString2 = ForEachRecordCompiler.GetWrapperEnd(frameByAlias.Cursor);
			sqlString3 = ForEachRecordCompiler.GetFetchStatement(frameByAlias, variables);
		}
		if (eventType == DataMacroEventType.AfterUpdate)
		{
			sqlString2 += SqlString.LineBreak;
			sqlString3 += SqlString.LineBreak;
		}
		if (eventType == DataMacroEventType.AfterInsert || eventType == DataMacroEventType.AfterUpdate)
		{
			DataContextFrame frameByAlias = context.GetFrameByAlias(name);
			sqlString += ForEachRecordCompiler.GetWrapperBegin(frameByAlias, null, out variables);
			sqlString2 += ForEachRecordCompiler.GetWrapperEnd(frameByAlias.Cursor);
			sqlString3 += ForEachRecordCompiler.GetFetchStatement(frameByAlias, variables);
		}
		if (!SqlString.IsNullOrEmpty(sqlString))
		{
			statementsBody = SqlString.Format("{0}\r\n{1}\r\nWHILE @@FETCH_STATUS = 0\r\nBEGIN\r\n{2}\r\n{3}\r\nEND\r\n{4}", sqlString, sqlString3, MacroCompilationUtility.AddIndent(statementsBody), MacroCompilationUtility.AddIndent(sqlString3), sqlString2);
		}
		return statementsBody;
	}

	private static SqlString GetBeginningForProc(AxlToTSqlContext context)
	{
		if (string.IsNullOrEmpty(context.DataMacro.Name))
		{
			ULS.SendTraceTag(128448u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Named Data Macro is missing name.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		SqlString sqlString = SqlString.QualifiedIdentifier("Access", context.DataMacro.Name);
		return SqlString.Format("{0} PROCEDURE {1}{2}\r\nWITH EXECUTE AS 'AccessWriter'\r\nAS\r\nBEGIN\r\n{3}\r\n{4}\r\n", SqlString.Constant(context.IsNewMacro ? "CREATE" : "ALTER"), sqlString, GetParameterListDeclaration(context), MacroCompilationUtility.AddIndent(GetSetup()), MacroCompilationUtility.AddIndent(MacroCompilationUtility.SetMacroRunning(context)));
	}

	private static void ProcessInputParameters(AxlToTSqlContext context, XElement macroTree)
	{
		XElement singleChildByName = MacroCompilationUtility.GetSingleChildByName(macroTree, "Parameters");
		if (singleChildByName == null)
		{
			return;
		}
		if (DataMacro.IsOnDeployMacro(context.DataMacro.Name))
		{
			ULS.SendTraceTag(4470368u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Access_OnDeploy Data Macro cannot contain input parameters.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_ParametersDisallowedInOnDeploy);
		}
		foreach (XElement item in singleChildByName.Elements())
		{
			string attribute = MacroCompilationUtility.GetAttribute(item, "Name");
			if (attribute.StartsWith("_dm_", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(796878u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Could not use the reserved prefix '{0}' for parameter name '{1}'", "_dm_", attribute);
				throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidParameter, attribute, context.DataMacro.Name);
			}
			if (!DesignUtilities.IsValidAxlName(attribute) || !SqlSecurity.IsSafeVariableName(attribute))
			{
				ULS.SendTraceTag(808905u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Cannot use '{0}' as parameter name", attribute);
				throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidParameter, attribute, context.DataMacro.Name);
			}
			string attribute2 = MacroCompilationUtility.GetAttribute(item, "Type");
			if (string.IsNullOrEmpty(attribute2))
			{
				ULS.SendTraceTag(870545u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Type information is missing for parameter '{0}'", attribute);
				throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidParameter, attribute, context.DataMacro.Name);
			}
			TypeInformation typeInformationFromAxlTypeAttribute = DesignUtilities.GetTypeInformationFromAxlTypeAttribute(attribute2);
			if (!context.VariableList.IsDeclaredInputParameter(attribute))
			{
				context.VariableList.AddInputParameter(attribute, typeInformationFromAxlTypeAttribute);
				continue;
			}
			ULS.SendTraceTag(128449u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "There cannot be multiple input parameters sharing the same name {0}", attribute);
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidParameter, attribute, context.DataMacro.Name);
		}
	}

	private static SqlString GetParameterListDeclaration(AxlToTSqlContext context)
	{
		IEnumerable<SqlString> enumerable = context.VariableList.ReturnVars.Select((KeyValuePair<string, TypeInformation> returnVar) => SqlString.Ampersat + SqlString.SafeVariableName(returnVar.Key) + SqlString.Space + SqlString.ValueAsConstant(returnVar.Value) + SqlString.Space + SqlString.Constant("OUTPUT"));
		IEnumerable<SqlString> enumerable2 = context.VariableList.InputParameters.Select((KeyValuePair<string, TypeInformation> inputParameter) => SqlString.Ampersat + SqlString.SafeVariableName(inputParameter.Key) + SqlString.Space + SqlString.ValueAsConstant(inputParameter.Value));
		if (enumerable.Count() + enumerable2.Count() > 0)
		{
			return SqlString.LineBreak + MacroCompilationUtility.AddIndent(enumerable.Concat(enumerable2).SeparateBy(",\r\n"));
		}
		return SqlString.Empty;
	}
}
