using System;
using System.Collections.Generic;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.Office.Access.Server.Macro.Execution;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class LogEventActivity : BaseAccessServicesActionActivity
{
	public static DependencyProperty DataMacroInstanceIDProperty = DependencyProperty.Register("DataMacroInstanceID", typeof(Guid), typeof(LogEventActivity));

	public static DependencyProperty EventDescriptionProperty = DependencyProperty.Register("EventDescription", typeof(string), typeof(LogEventActivity));

	[ValidationOption(ValidationOption.Required)]
	public Guid DataMacroInstanceID
	{
		get
		{
			return (Guid)GetValue(DataMacroInstanceIDProperty);
		}
		set
		{
			SetValue(DataMacroInstanceIDProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string EventDescription
	{
		get
		{
			return (string)GetValue(EventDescriptionProperty);
		}
		set
		{
			SetValue(EventDescriptionProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		bool allowUnsafeUpdates = base.__Context.Web.AllowUnsafeUpdates;
		try
		{
			string description = MacroExecutionHelper.EvaluateActionArgumentAsString(EventDescription, base.__Context.Web, base.__MacroExecutionContext);
			base.__Context.Web.AllowUnsafeUpdates = true;
			LoggingTable.LogEvent(base.__Context.Web, LoggingCategory.User, AccessServerObjectType.Macro, base.__MacroExecutionContext.GetFullMacroName(), description, base.__Context.WorkflowInstanceId, 1, string.Empty);
		}
		catch (Exception ex)
		{
			MacroExecutionHelper.LogActivityFailureIntoUls(ex, "LogEventActivity {0} failed trying to log event {1}", base.Name, EventDescription);
			MacroExecutionContext.HandleActivityException(base.__MacroExecutionContext, ex, StringManager.StringId.DataMacroActionName_LogEvent, new List<string>(1) { EventDescription }, -20324, AccessServerMessageId.MacroExecutionException_FailedToLogEvent, EventDescription);
		}
		finally
		{
			base.__Context.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
		return ActivityExecutionStatus.Closed;
	}
}
