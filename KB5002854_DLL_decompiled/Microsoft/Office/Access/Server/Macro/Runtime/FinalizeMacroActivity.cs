using System;
using System.Workflow.ComponentModel;
using Microsoft.Office.Access.Server.Application;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class FinalizeMacroActivity : BaseAccessServicesActionActivity
{
	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		try
		{
			bool flag = DataMacrosHelper.GetMacroStateDelegate != null;
			DataMacroInstanceState dataMacroInstanceState = null;
			ULS.PerfmonIncrement(PCID.As14MacrosRunning, -1L);
			PerfmonUtilities.SetDurationTicks(PCID.As14MacroExecutionTimeAvg, PCID.As14MacroExecutionTimeAvgBase, base.__MacroExecutionContext.CreationTicks);
			using (new DataMacroHttpContext(base.__Context.Web, base.__MacroExecutionContext.MacroLimit, base.__MacroExecutionContext.SessionId))
			{
				if (flag)
				{
					dataMacroInstanceState = MacroExecutionHelper.GetMacroInstance(base.__MacroExecutionContext);
				}
				if (dataMacroInstanceState == null)
				{
					dataMacroInstanceState = new DataMacroInstanceState();
					dataMacroInstanceState.State = DataMacroState.Error;
				}
				bool allowUnsafeUpdates = base.__Context.Web.AllowUnsafeUpdates;
				try
				{
					if (base.__MacroExecutionContext.MacroError.IsUnhandledError)
					{
						ULS.PerfmonEvent(PCID.As14MacrosFailingPerSecond);
						dataMacroInstanceState.ErrorNumber = base.__MacroExecutionContext.MacroError.Number;
						dataMacroInstanceState.ErrorDescription = base.__MacroExecutionContext.MacroError.ErrorMessage;
						dataMacroInstanceState.State = DataMacroState.Error;
						if (base.__MacroExecutionContext.MacroError.CanErrorBeStopped())
						{
							base.__Context.Web.AllowUnsafeUpdates = true;
							MacroExecutionHelper.LogMacroErrorEvent(base.__Context.Web, base.__MacroExecutionContext, base.__MacroExecutionContext.MacroError.Number, base.__MacroExecutionContext.MacroError.ErrorMessage, base.__MacroExecutionContext.MacroError.ActionName + " " + base.__MacroExecutionContext.MacroError.ActionArguments);
						}
					}
					else
					{
						dataMacroInstanceState.ReturnVars = AccessServerSession.CreateArrayFromDictionary(base.__MacroExecutionContext.Stack.Peek().ReturnVarsBlock);
						dataMacroInstanceState.State = DataMacroState.Complete;
					}
				}
				finally
				{
					base.__Context.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
					if (flag)
					{
						ULS.SendTraceTag(1718838838u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Placing final execution state '{0}' for macro with instance ID '{1}' on ADS session.", dataMacroInstanceState.State.ToString(), base.__MacroExecutionContext.MacroInstanceId);
						DataMacrosHelper.UpdateMacroStateDelegate(base.__MacroExecutionContext.SessionId, base.__MacroExecutionContext.MacroInstanceId, dataMacroInstanceState);
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1650948662u, ULSCat.msoulscat_ACCSRV14_Data, ex, "FinalizeMacroActivity failed: activity {0}", base.Name);
		}
		return ActivityExecutionStatus.Closed;
	}
}
