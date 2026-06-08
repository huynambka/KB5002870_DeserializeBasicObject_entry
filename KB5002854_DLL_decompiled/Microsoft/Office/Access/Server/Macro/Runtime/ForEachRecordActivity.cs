using System;
using System.Collections.Generic;
using System.Data;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.WorkflowActions;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class ForEachRecordActivity : CompositeActivity, IActivityEventListener<ActivityExecutionStatusChangedEventArgs>
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(ForEachRecordActivity));

	public static DependencyProperty __MacroExecutionContextProperty = DependencyProperty.Register("__MacroExecutionContext", typeof(MacroExecutionContext), typeof(ForEachRecordActivity));

	public static DependencyProperty AliasProperty = DependencyProperty.Register("Alias", typeof(string), typeof(ForEachRecordActivity));

	public static DependencyProperty QueryProperty = DependencyProperty.Register("Query", typeof(string), typeof(ForEachRecordActivity));

	public static DependencyProperty ListNameProperty = DependencyProperty.Register("ListName", typeof(string), typeof(ForEachRecordActivity));

	public static DependencyProperty WhereConditionProperty = DependencyProperty.Register("WhereCondition", typeof(string), typeof(ForEachRecordActivity));

	public static DependencyProperty ParametersProperty = DependencyProperty.Register("Parameters", typeof(string), typeof(ForEachRecordActivity));

	private DataItemStackEntry m_stackEntry;

	private int m_totalItems;

	private int m_currentActivity = -1;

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

	[ValidationOption(ValidationOption.Required)]
	public string Query
	{
		get
		{
			return (string)GetValue(QueryProperty);
		}
		set
		{
			SetValue(QueryProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string ListName
	{
		get
		{
			return (string)GetValue(ListNameProperty);
		}
		set
		{
			SetValue(ListNameProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string WhereCondition
	{
		get
		{
			return (string)GetValue(WhereConditionProperty);
		}
		set
		{
			SetValue(WhereConditionProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string Parameters
	{
		get
		{
			return (string)GetValue(ParametersProperty);
		}
		set
		{
			SetValue(ParametersProperty, value);
		}
	}

	internal int CurrentActivity => m_currentActivity;

	internal int CurrentItem => m_stackEntry.CurrentItem;

	public void OnEvent(object sender, ActivityExecutionStatusChangedEventArgs e)
	{
		ActivityExecutionContext activityExecutionContext = sender as ActivityExecutionContext;
		if (sender == null || activityExecutionContext == null)
		{
			ULS.SendTraceTag(880441397u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "sender cannot be null and context must be ActivityExecutionContext");
			throw MacroExecutionException.CreateMacroExecutionException(-20324, AccessServerMessageId.MacroExecutionException_ExecutionFailed);
		}
		if (e == null || e.Activity == null)
		{
			ULS.SendTraceTag(880441398u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "e cannot be null and must have valid Activity");
			throw MacroExecutionException.CreateMacroExecutionException(-20324, AccessServerMessageId.MacroExecutionException_ExecutionFailed);
		}
		if (!(activityExecutionContext.Activity is ForEachRecordActivity forEachRecordActivity))
		{
			ULS.SendTraceTag(880441399u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "executionContext.Activity has to be ForEachRecordActivity");
			throw MacroExecutionException.CreateMacroExecutionException(-20324, AccessServerMessageId.MacroExecutionException_ExecutionFailed);
		}
		e.Activity.UnregisterForStatusChange(Activity.ClosedEvent, this);
		ActivityExecutionContextManager executionContextManager = activityExecutionContext.ExecutionContextManager;
		executionContextManager.CompleteExecutionContext(executionContextManager.GetExecutionContext(e.Activity));
		m_currentActivity = forEachRecordActivity.CurrentActivity;
		try
		{
			bool flag = false;
			if (m_currentActivity == base.EnabledActivities.Count - 1)
			{
				if (CurrentItem < m_totalItems - 1)
				{
					m_stackEntry.MoveNext(__Context.Web, __MacroExecutionContext);
				}
				else
				{
					flag = true;
				}
				m_currentActivity = 0;
			}
			else
			{
				m_currentActivity++;
			}
			if (flag || (forEachRecordActivity.ExecutionStatus == ActivityExecutionStatus.Executing && !TryScheduleCurrentChild(activityExecutionContext)) || forEachRecordActivity.__MacroExecutionContext.Stack.Peek().NextInstructionBehavior != NextInstructionBehavior.NextStatement)
			{
				__MacroExecutionContext.ItemStack.Pop();
				if (__MacroExecutionContext.Stack.Peek().NextInstructionBehavior == NextInstructionBehavior.ExitLoop)
				{
					__MacroExecutionContext.Stack.Peek().NextInstructionBehavior = NextInstructionBehavior.NextStatement;
				}
				activityExecutionContext.CloseActivity();
			}
		}
		catch (Exception ex)
		{
			MacroExecutionHelper.LogActivityFailureIntoUls(ex, "Exception in ForEachRecordActivity {0} when trying to schedule activity {1} on iteration {2}", base.Name, m_currentActivity, m_stackEntry.CurrentItem);
			MacroExecutionContext.HandleActivityException(__MacroExecutionContext, ex, StringManager.StringId.DataMacroActionName_ForEachRecord, new List<string>(3)
			{
				string.IsNullOrEmpty(Query) ? ListName : Query,
				WhereCondition,
				Alias
			}, -3204, AccessServerMessageId.MacroExecutionException_FailedMoveToNextItem);
			activityExecutionContext.CloseActivity();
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
		string text = Query;
		bool flag = false;
		DataTable dataTable = null;
		CachedRowItemStackEntry cachedRowItemStackEntry = null;
		ActivityExecutionStatus activityExecutionStatus = ActivityExecutionStatus.Closed;
		AdsSessionManager adsSessionManager = null;
		ULS.SendTraceTag(1718105954u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "ForEachRecordActivity.Execute: Iterating over records in macro instance '{0}'.", __MacroExecutionContext.MacroInstanceId);
		try
		{
			string text2 = (string.IsNullOrEmpty(Alias) ? null : Alias.Trim());
			__MacroExecutionContext.EnsureNoEditableEntry(StringManager.StringId.DataMacroActionName_ForEachRecord);
			if (string.IsNullOrEmpty(text))
			{
				text = ListName;
				if (string.IsNullOrEmpty(text2))
				{
					text2 = ListName;
				}
			}
			adsSessionManager = new AdsSessionManager(__Context, base.Name);
			using (new DataMacroHttpContext(__Context.Web, __MacroExecutionContext.MacroLimit, __MacroExecutionContext.SessionId))
			{
				dataTable = adsSessionManager.ExecuteQuery(text, WhereCondition, text2, Parameters, __Context.Web, __MacroExecutionContext);
				if (dataTable.Rows.Count > 0)
				{
					m_totalItems = dataTable.Rows.Count;
					flag = true;
					cachedRowItemStackEntry = new CachedRowItemStackEntry(__Context.Web, text, WhereCondition, Parameters, dataTable, text2, adsSessionManager);
				}
				m_currentActivity = 0;
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1650948664u, ULSCat.msoulscat_ACCSRV14_Data, ex, "ForEachRecordActivity {0} failed. Executing query {1}", base.Name, text);
			MacroExecutionException ex2 = null;
			ex2 = (string.IsNullOrEmpty(ListName) ? MacroExecutionException.CreateMacroExecutionException(ex, StringManager.StringId.DataMacroActionName_ForEachRecord, new List<string>(3) { Query, WhereCondition, Alias }, -3204, AccessServerMessageId.MacroExecutionException_FailedToExecuteQuery, Query) : MacroExecutionException.CreateMacroExecutionException(ex, StringManager.StringId.DataMacroActionName_ForEachRecord, new List<string>(3) { ListName, WhereCondition, Alias }, -3204, AccessServerMessageId.MacroExecutionException_FailedToEnumerateList, ListName));
			MacroExecutionContext.HandleActivityException(ex2, __MacroExecutionContext);
			flag = false;
		}
		finally
		{
			if (!flag || !TryScheduleCurrentChild(executionContext))
			{
				if (cachedRowItemStackEntry != null)
				{
					cachedRowItemStackEntry.Dispose();
				}
				else
				{
					adsSessionManager?.Dispose();
				}
				activityExecutionStatus = ActivityExecutionStatus.Closed;
			}
			else
			{
				m_stackEntry = cachedRowItemStackEntry;
				__MacroExecutionContext.ItemStack.Push(cachedRowItemStackEntry, isForEachRecord: true);
				activityExecutionStatus = ActivityExecutionStatus.Executing;
			}
		}
		return activityExecutionStatus;
	}

	private bool TryScheduleCurrentChild(ActivityExecutionContext executionContext)
	{
		ForEachRecordActivity forEachRecordActivity = executionContext.Activity as ForEachRecordActivity;
		NextInstructionBehavior nextInstructionBehavior = forEachRecordActivity.__MacroExecutionContext.Stack.Peek().NextInstructionBehavior;
		if (nextInstructionBehavior != NextInstructionBehavior.NextStatement)
		{
			if (nextInstructionBehavior == NextInstructionBehavior.ExitLoop)
			{
				forEachRecordActivity.__MacroExecutionContext.Stack.Peek().NextInstructionBehavior = NextInstructionBehavior.NextStatement;
			}
			return false;
		}
		Activity activity = base.EnabledActivities[m_currentActivity];
		ActivityExecutionContext activityExecutionContext = executionContext.ExecutionContextManager.CreateExecutionContext(activity);
		activityExecutionContext.Activity.RegisterForStatusChange(Activity.ClosedEvent, this);
		activityExecutionContext.ExecuteActivity(activityExecutionContext.Activity);
		return true;
	}
}
