using System;
using Microsoft.Office.Access.Server.Application;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Macro.Execution;

internal static class DataMacroUIStateHelper
{
	public static DataMacroInstanceState GetDataMacroState(string sessionId, string macroInstanceId)
	{
		DataMacroInstanceState instance = null;
		AccessServerSession accessServerSession = AccessServerSession.OpenExistingSession(sessionId);
		accessServerSession.GetMacroState(macroInstanceId, out instance);
		ULS.SendTraceTag(1731228021u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Retrieving state: Session '{0}', MacroInstanceId '{1}' , State '{2}'.", macroInstanceId, sessionId, (instance != null) ? Enum.GetName(typeof(DataMacroState), instance.State) : "<not retrieved>");
		return instance;
	}

	internal static DataMacroInstanceToken RunDataMacro(AccessServerSession session, string macro, KeyValuePair[] macroParameters)
	{
		ObjectCompilationEngine.ThrowForCompilation(SPContext.Current.Web);
		ULS.SendTraceTag(5275744u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "DataMacroUIStateHelper.RunDataMacro - Checking compatibility of compile version for app.");
		if (ObjectCompilationEngine.HasIncompatibleCompileVersion(SPContext.Current.Web))
		{
			LoggingTable.LogEvent(SPContext.Current.Web, LoggingCategory.Execution, AccessServerObjectType.Macro, macro, StringManager.StringId.CompilationInProgress);
			throw new AccessWebServiceException(AccessServerMessageId.CompilationInProgress);
		}
		StringUtilities.ParseObjectAndProperty(macro, out var objectName, out var propertyName);
		ULS.SendTraceTag(1731228022u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "RunDataMacro called: Session '{0}', MacroName: '{1}'.", session.SessionId, macro);
		if (DataMacrosHelper.IsAfterEventMacro(propertyName) || DataMacrosHelper.IsBeforeEventMacro(propertyName))
		{
			LoggingTable.LogEvent(SPContext.Current.Web, LoggingCategory.Execution, AccessServerObjectType.Macro, macro, StringManager.StringId.MacroExecutionException_CannotStartEventMacro);
			throw new AccessWebServiceException(AccessServerMessageId.MacroExecutionException_CannotStartEventMacro);
		}
		string text = null;
		try
		{
			text = DataMacrosHelper.GenerateMacroInstanceId();
			ULS.SendTraceTag(1731228023u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Calling ADS to start the data macro: Session '{0}', MacroName: '{1}', MacroInstanceId '{2}'.", session.SessionId, macro, text);
			session.RunDataMacro(SPContext.Current.Web.Url, objectName, propertyName, -1, null, null, macroParameters, text);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1731228024u, ULSCat.msoulscat_ACCSRV14_Data, ex, "RunDataMacro call to ADS failed: Session '{0}', MacroName: '{1}', MacroInstanceId '{2}'.", session.SessionId, macro, text);
			throw;
		}
		return new DataMacroInstanceToken(session.SessionId, text);
	}

	internal static AccessServerSession PrepareSession(AccessServerSession session, string sessionId)
	{
		try
		{
			try
			{
				if (session == null && sessionId != null)
				{
					session = (AccessServerSession)AccessServerSession.GetServerBySessionId(sessionId);
				}
				session?.KeepAlive();
			}
			catch (AccessServerSessionException ex)
			{
				session = null;
				ULS.SendTraceTag(1731426677u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "DataMacroUIStateHelper.PrepareSession: Session passed in is no longer available. Session id: {0}. {{{1}}}", (session == null) ? sessionId : session.SessionId, ex);
			}
			if (session == null)
			{
				session = AccessServerSession.CreateNewSession();
				ULS.SendTraceTag(1731426678u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "DataMacroUIStateHelper.PrepareSession: A new ADS session is opened. Session id: {0}.", session.SessionId);
			}
			ULS.SendTraceTag(1731426679u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "DataMacroUIStateHelper.PrepareSession: Obtained a live session. Session id: {0}.", session.SessionId);
			return session;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1731426680u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.High, "DataMacroUIStateHelper.PrepareSession: Cannot open a new ADS session. {{{0}}}.", ex2);
			throw;
		}
	}
}
