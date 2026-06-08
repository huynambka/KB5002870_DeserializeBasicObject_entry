using System;
using System.Collections.Generic;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.WorkflowActions;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public abstract class BaseAccessServicesSequenceActivity : CompositeActivity, IActivityEventListener<ActivityExecutionStatusChangedEventArgs>
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(BaseAccessServicesSequenceActivity));

	public static DependencyProperty __MacroExecutionContextProperty = DependencyProperty.Register("__MacroExecutionContext", typeof(MacroExecutionContext), typeof(BaseAccessServicesSequenceActivity));

	private int m_currentActivity;

	private bool m_disposed;

	[ValidationOption(ValidationOption.Required)]
	public WorkflowContext __Context
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (WorkflowContext)GetValue(__ContextProperty);
		}
		set
		{
			SetValue(__ContextProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public MacroExecutionContext __MacroExecutionContext
	{
		get
		{
			return (MacroExecutionContext)GetValue(__MacroExecutionContextProperty);
		}
		set
		{
			SetValue(__MacroExecutionContextProperty, value);
		}
	}

	public void OnEvent(object sender, ActivityExecutionStatusChangedEventArgs e)
	{
		bool flag = true;
		bool flag2 = false;
		if (sender == null)
		{
			ULS.SendTraceTag(926446701u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "sender must not be null");
			flag = false;
		}
		if (e == null)
		{
			ULS.SendTraceTag(926446702u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "e must not be null");
			flag = false;
		}
		ActivityExecutionContext activityExecutionContext = sender as ActivityExecutionContext;
		if (activityExecutionContext == null)
		{
			ULS.SendTraceTag(926446703u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "context must be ActivityExecutionContext");
			flag = false;
		}
		BaseAccessServicesSequenceActivity baseAccessServicesSequenceActivity = activityExecutionContext.Activity as BaseAccessServicesSequenceActivity;
		if (baseAccessServicesSequenceActivity == null)
		{
			ULS.SendTraceTag(926446704u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "executionContext.Activity has to be ContextAwareSequenceBase");
			flag = false;
		}
		try
		{
			MacroExecutionContextFrame macroExecutionContextFrame = __MacroExecutionContext.Stack.Peek();
			if (__MacroExecutionContext.MacroError.IsUnhandledError && __MacroExecutionContext.MacroError.CanErrorBeStopped() && macroExecutionContextFrame.OnErrorBehavior == OnErrorBehavior.OnErrorGoNext)
			{
				__MacroExecutionContext.MacroError.MarkErrorAsHandled();
			}
			if (!flag)
			{
				MacroExecutionException exception = MacroExecutionException.CreateMacroExecutionException(null, string.Empty, null, -20324, AccessServerMessageId.MacroExecutionException_ExecutionFailed);
				__MacroExecutionContext.MacroError.RaiseError(__MacroExecutionContext.GetFullMacroName(), exception);
			}
			else if (__MacroExecutionContext.MacroError.IsUnhandledError || macroExecutionContextFrame.NextInstructionBehavior != NextInstructionBehavior.NextStatement || (baseAccessServicesSequenceActivity.ExecutionStatus == ActivityExecutionStatus.Executing && !TryScheduleNextChild(activityExecutionContext)))
			{
				flag2 = true;
			}
		}
		catch (Exception ex)
		{
			flag2 = true;
			ULS.SendExceptionTag(1650948657u, ULSCat.msoulscat_ACCSRV14_Data, ex, "Exception trying to schedule next activity.");
			MacroExecutionException ex2 = MacroExecutionException.CreateMacroExecutionException(ex, null, null, -20324, AccessServerMessageId.MacroExecutionException_ExecutionFailed);
			MacroExecutionContext.HandleActivityException(ex2, __MacroExecutionContext);
		}
		finally
		{
			if (flag2)
			{
				OnStop();
				activityExecutionContext.CloseActivity();
			}
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		ActivityExecutionStatus activityExecutionStatus = ActivityExecutionStatus.Closed;
		if (executionContext == null)
		{
			ULS.SendTraceTag(926446705u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "executionContext must not be null");
		}
		else if (base.EnabledActivities.Count > 0)
		{
			try
			{
				activityExecutionStatus = OnStart(executionContext);
				if (activityExecutionStatus == ActivityExecutionStatus.Executing)
				{
					m_currentActivity = 0;
					base.EnabledActivities[m_currentActivity].RegisterForStatusChange(Activity.ClosedEvent, this);
					executionContext.ExecuteActivity(base.EnabledActivities[m_currentActivity]);
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1650948658u, ULSCat.msoulscat_ACCSRV14_Data, ex, "BaseAccessServicesSequenceActivity.TrySchedulingNextChild: exception when trying to execute sequence activity {0}", base.Name);
				MacroExecutionException ex2 = MacroExecutionException.CreateMacroExecutionException(ex, null, null, -20324, AccessServerMessageId.MacroExecutionException_ExecutionFailed);
				MacroExecutionContext.HandleActivityException(ex2, __MacroExecutionContext);
				activityExecutionStatus = ActivityExecutionStatus.Closed;
			}
		}
		return activityExecutionStatus;
	}

	protected abstract ActivityExecutionStatus OnStart(ActivityExecutionContext executionContext);

	protected abstract void OnStop();

	protected override void Dispose(bool disposing)
	{
		if (!m_disposed)
		{
			m_disposed = true;
		}
		base.Dispose(disposing);
	}

	private bool TryScheduleNextChild(ActivityExecutionContext executionContext)
	{
		IList<Activity> enabledActivities = base.EnabledActivities;
		m_currentActivity++;
		if (enabledActivities.Count == 0 || m_currentActivity >= enabledActivities.Count)
		{
			return false;
		}
		try
		{
			enabledActivities[m_currentActivity].RegisterForStatusChange(Activity.ClosedEvent, this);
			executionContext.ExecuteActivity(enabledActivities[m_currentActivity]);
		}
		catch (Exception ex)
		{
			MacroExecutionException exception = MacroExecutionException.CreateMacroExecutionException(null, string.Empty, null, -20324, AccessServerMessageId.MacroExecutionException_ExecutionFailed);
			__MacroExecutionContext.MacroError.RaiseError(__MacroExecutionContext.GetFullMacroName(), exception);
			ULS.SendExceptionTag(926446706u, ULSCat.msoulscat_ACCSRV14_Data, ex, "BaseAccessServicesSequenceActivity.TrySchedulingNextChild: an atempt to schedule child {0} in sequence activity {1} failed.", m_currentActivity, base.Name);
			return false;
		}
		return true;
	}
}
