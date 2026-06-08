using System;
using System.Collections.Generic;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.WorkflowActions;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class EditRecordActivity : CompositeActivity, IActivityEventListener<ActivityExecutionStatusChangedEventArgs>
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(EditRecordActivity));

	public static DependencyProperty __MacroExecutionContextProperty = DependencyProperty.Register("__MacroExecutionContext", typeof(MacroExecutionContext), typeof(EditRecordActivity));

	public static DependencyProperty AliasProperty = DependencyProperty.Register("Alias", typeof(string), typeof(EditRecordActivity));

	private int m_currentActivity = -1;

	private int m_currentUpdateAttempt;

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

	[ValidationOption(ValidationOption.Required)]
	public string Alias
	{
		get
		{
			return (string)GetValue(AliasProperty);
		}
		set
		{
			SetValue(AliasProperty, value);
		}
	}

	internal int CurrentActivity => m_currentActivity;

	public void OnEvent(object sender, ActivityExecutionStatusChangedEventArgs e)
	{
		ActivityExecutionContext activityExecutionContext = sender as ActivityExecutionContext;
		if (sender == null || activityExecutionContext == null)
		{
			ULS.SendTraceTag(1667657273u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "sender cannot be null and context must be ActivityExecutionContext");
			throw MacroExecutionException.CreateMacroExecutionException(-20324, AccessServerMessageId.MacroExecutionException_ExecutionFailed);
		}
		if (e == null || e.Activity == null)
		{
			ULS.SendTraceTag(1667657520u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "e cannot be null and must have valid Activity");
			throw MacroExecutionException.CreateMacroExecutionException(-20324, AccessServerMessageId.MacroExecutionException_ExecutionFailed);
		}
		if (!(activityExecutionContext.Activity is EditRecordActivity editRecordActivity))
		{
			ULS.SendTraceTag(1667657521u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "executionContext.Activity has to be EditRecordActivity");
			throw MacroExecutionException.CreateMacroExecutionException(-20324, AccessServerMessageId.MacroExecutionException_ExecutionFailed);
		}
		bool flag = false;
		bool flag2 = false;
		DataItemStackEntry dataItemStackEntry = null;
		try
		{
			e.Activity.UnregisterForStatusChange(Activity.ClosedEvent, this);
			ActivityExecutionContextManager executionContextManager = activityExecutionContext.ExecutionContextManager;
			executionContextManager.CompleteExecutionContext(executionContextManager.GetExecutionContext(e.Activity));
			m_currentActivity = editRecordActivity.CurrentActivity;
			try
			{
				if (m_currentActivity == base.EnabledActivities.Count - 1)
				{
					dataItemStackEntry = __MacroExecutionContext.GetItemStackEntry(__Context.Web, Alias) as DataItemStackEntry;
					ULS.ShipAssertTag(1731737910u, ULSCat.msoulscat_ACCSRV14_Data, !DataMacrosHelper.TryGetExceptionFromCurrentContext(out var exception), "We should not have an error on HttpContext.Current before performing the update.");
					if (!__MacroExecutionContext.MacroError.IsUnhandledError)
					{
						dataItemStackEntry.UpdateItem(__Context.Web, __MacroExecutionContext);
						flag = true;
						__MacroExecutionContext.ListItemsChanged = true;
						ULS.SendTraceTag(1735157046u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Resyncing entry {0} after commit.", dataItemStackEntry.Alias);
						dataItemStackEntry.ResyncEntry(__Context.Web, __MacroExecutionContext);
						if (DataMacrosHelper.TryGetExceptionFromCurrentContext(out exception))
						{
							throw exception;
						}
					}
				}
				else
				{
					m_currentActivity++;
				}
			}
			catch (UpdateConflictException ex)
			{
				HandleConflictException(dataItemStackEntry, ex);
			}
			if (flag || __MacroExecutionContext.MacroError.IsUnhandledError || m_currentUpdateAttempt > 5 || (editRecordActivity.ExecutionStatus == ActivityExecutionStatus.Executing && !TryScheduleCurrentChild(activityExecutionContext)) || editRecordActivity.__MacroExecutionContext.Stack.Peek().NextInstructionBehavior != NextInstructionBehavior.NextStatement)
			{
				dataItemStackEntry.LockForEdit();
				flag2 = true;
			}
		}
		catch (Exception ex2)
		{
			MacroExecutionHelper.LogMacroRecursionLimitException(__Context.Web, __MacroExecutionContext, Alias, ex2);
			MacroExecutionHelper.LogActivityFailureIntoUls(ex2, "Exception in EditRecord activity {0} when trying to schedule activity {1} on update attempt {2}", base.Name, m_currentActivity, m_currentUpdateAttempt);
			MacroExecutionContext.HandleActivityException(__MacroExecutionContext, ex2, StringManager.StringId.DataMacroActionName_EditRecord, new List<string>(1) { Alias }, -20324, AccessServerMessageId.MacroExecutionException_FailedToExecuteEditRecord, Alias);
			dataItemStackEntry?.LockForEdit();
			flag2 = true;
			try
			{
				if (dataItemStackEntry != null)
				{
					ULS.SendTraceTag(1735157047u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Resyncing entry {0} after exception in EditRecord.", dataItemStackEntry.Alias);
					dataItemStackEntry.ResyncEntry(__Context.Web, __MacroExecutionContext);
				}
			}
			catch (Exception ex3)
			{
				MacroExecutionHelper.LogActivityFailureIntoUls(ex3, "Exception in EditRecord activity when trying to resync record after earlier exception");
			}
		}
		finally
		{
			if (flag2)
			{
				if (__MacroExecutionContext.Stack.Peek().NextInstructionBehavior == NextInstructionBehavior.CancelRecordChange)
				{
					__MacroExecutionContext.Stack.Peek().NextInstructionBehavior = NextInstructionBehavior.NextStatement;
				}
				activityExecutionContext.CloseActivity();
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (!m_disposed)
			{
				m_disposed = true;
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		ActivityExecutionStatus activityExecutionStatus = ActivityExecutionStatus.Closed;
		DataItemStackEntry dataItemStackEntry = null;
		try
		{
			dataItemStackEntry = __MacroExecutionContext.GetModifiableItemStackEntry(__Context.Web, Alias);
			if (!__MacroExecutionContext.ItemStack.IsEditOk(dataItemStackEntry))
			{
				throw MacroExecutionException.CreateMacroExecutionException(-20339, AccessServerMessageId.MacroExecutionException_InvalidEditInForEachRecord);
			}
			if (dataItemStackEntry is NewListItemStackEntry)
			{
				throw MacroExecutionException.CreateMacroExecutionException(-8420, AccessServerMessageId.MacroExecutionException_CannotUpdateReadOnlyItem, MacroExecutionHelper.FormatAliasArgument(Alias));
			}
			m_currentActivity = 0;
			dataItemStackEntry.UnlockForEdit();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1667657524u, ULSCat.msoulscat_ACCSRV14_Data, ex, "Attempt to enter EditRecord block failed.");
			MacroExecutionException ex2 = MacroExecutionException.CreateMacroExecutionException(ex, StringManager.StringId.DataMacroActionName_EditRecord, new List<string>(1) { Alias }, -20324, AccessServerMessageId.MacroExecutionException_FailedToStartEditRecord, Alias);
			MacroExecutionContext.HandleActivityException(ex2, __MacroExecutionContext);
		}
		finally
		{
			if (__MacroExecutionContext.MacroError.IsUnhandledError || !TryScheduleCurrentChild(executionContext))
			{
				dataItemStackEntry?.LockForEdit();
				activityExecutionStatus = ActivityExecutionStatus.Closed;
			}
			else
			{
				activityExecutionStatus = ActivityExecutionStatus.Executing;
			}
		}
		return activityExecutionStatus;
	}

	private void HandleConflictException(DataItemStackEntry entry, UpdateConflictException ex)
	{
		ULS.SendTraceTag(1718969656u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Change conflict encountered on entry with alias '{0}'. Current attempt: {1}", entry.Alias, m_currentUpdateAttempt);
		m_currentUpdateAttempt++;
		if (m_currentUpdateAttempt <= 5)
		{
			m_currentActivity = 0;
			entry.ResyncEntry(__Context.Web, __MacroExecutionContext);
			return;
		}
		ULS.SendTraceTag(1718969657u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Allowed retry attempt count on entry with alias '{0}' is exceeded. Failing operation.", entry.Alias);
		MacroExecutionException ex2 = MacroExecutionException.CreateMacroExecutionException(ex, StringManager.StringId.DataMacroActionName_EditRecord, new List<string>(1) { Alias }, -20334, AccessServerMessageId.MacroExecutionException_ChangeConflict);
		throw ex2;
	}

	private bool TryScheduleCurrentChild(ActivityExecutionContext executionContext)
	{
		EditRecordActivity editRecordActivity = executionContext.Activity as EditRecordActivity;
		if (editRecordActivity.__MacroExecutionContext.Stack.Peek().NextInstructionBehavior != NextInstructionBehavior.NextStatement)
		{
			return false;
		}
		Activity activity = base.EnabledActivities[m_currentActivity];
		ActivityExecutionContext activityExecutionContext = executionContext.ExecutionContextManager.CreateExecutionContext(activity);
		activityExecutionContext.Activity.RegisterForStatusChange(Activity.ClosedEvent, this);
		activityExecutionContext.ExecuteActivity(activityExecutionContext.Activity);
		return true;
	}
}
