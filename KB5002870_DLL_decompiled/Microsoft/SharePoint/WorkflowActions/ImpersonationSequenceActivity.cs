using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(ImpersonationSequenceActivityCompositeActivityValidator))]
[PersistOnClose]
[ToolboxItem(false)]
public class ImpersonationSequenceActivity : SequenceActivity, IActivityEventListener<ActivityExecutionStatusChangedEventArgs>
{
	private static readonly DependencyProperty SequenceFaultingProperty = DependencyProperty.Register("SequenceFaulting", typeof(bool), typeof(ImpersonationSequenceActivity));

	private static readonly DependencyProperty ActiveChildQualifiedNameProperty = DependencyProperty.Register("ActiveChildQualifiedName", typeof(string), typeof(ImpersonationSequenceActivity));

	public static DependencyProperty RunAsProperty = DependencyProperty.Register("RunAs", typeof(SPWorkflowUserContext), typeof(ImpersonationSequenceActivity));

	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(ImpersonationSequenceActivity));

	[NonSerialized]
	private bool activeChildRemovedInDynamicUpdate = false;

	private bool bRestoreRunAsUser = false;

	private SPWorkflowUserContext m_oldRunAs;

	[ValidationOption(ValidationOption.Required)]
	public SPWorkflowUserContext RunAs
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			return (SPWorkflowUserContext)GetValue(RunAsProperty);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			SetValue(RunAsProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public WorkflowContext __Context
	{
		get
		{
			return (WorkflowContext)GetValue(__ContextProperty);
		}
		set
		{
			SetValue(__ContextProperty, value);
		}
	}

	public ImpersonationSequenceActivity()
	{
	}

	public ImpersonationSequenceActivity(string name)
		: base(name)
	{
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (executionContext == null)
		{
			throw new ArgumentNullException("executionContext");
		}
		if (base.EnabledActivities.Count == 0)
		{
			OnSequenceComplete(executionContext);
			return ActivityExecutionStatus.Closed;
		}
		m_oldRunAs = __Context.RunAsUser;
		base.EnabledActivities[0].RegisterForStatusChange(Activity.ClosedEvent, this);
		base.EnabledActivities[0].RegisterForStatusChange(Activity.ExecutingEvent, this);
		executionContext.ExecuteActivity(base.EnabledActivities[0]);
		SetValue(ActiveChildQualifiedNameProperty, base.EnabledActivities[0].QualifiedName);
		return ActivityExecutionStatus.Executing;
	}

	protected override ActivityExecutionStatus Cancel(ActivityExecutionContext executionContext)
	{
		if (executionContext == null)
		{
			throw new ArgumentNullException("executionContext");
		}
		for (int num = base.EnabledActivities.Count - 1; num >= 0; num--)
		{
			Activity activity = base.EnabledActivities[num];
			if (activity.ExecutionStatus == ActivityExecutionStatus.Executing)
			{
				executionContext.CancelActivity(activity);
				return ActivityExecutionStatus.Canceling;
			}
			if (activity.ExecutionStatus == ActivityExecutionStatus.Canceling || activity.ExecutionStatus == ActivityExecutionStatus.Faulting)
			{
				return ActivityExecutionStatus.Canceling;
			}
			if (activity.ExecutionStatus == ActivityExecutionStatus.Closed)
			{
				RemoveProperty(ActiveChildQualifiedNameProperty);
				return ActivityExecutionStatus.Closed;
			}
		}
		return ActivityExecutionStatus.Closed;
	}

	protected override ActivityExecutionStatus HandleFault(ActivityExecutionContext executionContext, Exception exception)
	{
		SetValue(SequenceFaultingProperty, true);
		ActivityExecutionStatus activityExecutionStatus = base.HandleFault(executionContext, exception);
		if (activityExecutionStatus == ActivityExecutionStatus.Closed)
		{
			RemoveProperty(SequenceFaultingProperty);
		}
		return activityExecutionStatus;
	}

	protected override void OnActivityExecutionContextLoad(IServiceProvider provider)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		base.OnActivityExecutionContextLoad(provider);
		if (__Context != null && bRestoreRunAsUser)
		{
			__Context.RunAsUser = RunAs;
		}
	}

	void IActivityEventListener<ActivityExecutionStatusChangedEventArgs>.OnEvent(object sender, ActivityExecutionStatusChangedEventArgs e)
	{
		if (sender == null)
		{
			throw new ArgumentNullException("sender");
		}
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		if (!(sender is ActivityExecutionContext activityExecutionContext))
		{
			throw new ArgumentException();
		}
		e.Activity.UnregisterForStatusChange(Activity.ClosedEvent, this);
		e.Activity.UnregisterForStatusChange(Activity.ExecutingEvent, this);
		if (!(activityExecutionContext.Activity is SequenceActivity sequenceActivity))
		{
			throw new ArgumentException("sender");
		}
		if (sequenceActivity.ExecutionStatus == ActivityExecutionStatus.Canceling || (sequenceActivity.ExecutionStatus == ActivityExecutionStatus.Faulting && (bool)GetValue(SequenceFaultingProperty)))
		{
			if (sequenceActivity.ExecutionStatus == ActivityExecutionStatus.Faulting)
			{
				RemoveProperty(SequenceFaultingProperty);
			}
			RemoveProperty(ActiveChildQualifiedNameProperty);
			activityExecutionContext.CloseActivity();
		}
		else if (sequenceActivity.ExecutionStatus == ActivityExecutionStatus.Executing && !TryScheduleNextChild(activityExecutionContext))
		{
			OnSequenceComplete(activityExecutionContext);
			activityExecutionContext.CloseActivity();
		}
	}

	private bool TryScheduleNextChild(ActivityExecutionContext executionContext)
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		if (executionContext == null)
		{
			throw new ArgumentNullException("executionContext");
		}
		IList<Activity> enabledActivities = base.EnabledActivities;
		if (enabledActivities.Count == 0)
		{
			return false;
		}
		int index = 0;
		for (int num = enabledActivities.Count - 1; num >= 0; num--)
		{
			if (enabledActivities[num].ExecutionStatus == ActivityExecutionStatus.Closed)
			{
				if (num == enabledActivities.Count - 1)
				{
					return false;
				}
				index = num + 1;
				break;
			}
		}
		enabledActivities[index].RegisterForStatusChange(Activity.ClosedEvent, this);
		enabledActivities[index].RegisterForStatusChange(Activity.ExecutingEvent, this);
		if (enabledActivities[index].ExecutionStatus == ActivityExecutionStatus.Executing)
		{
			__Context.RunAsUser = RunAs;
			bRestoreRunAsUser = true;
		}
		else
		{
			executionContext.ExecuteActivity(enabledActivities[index]);
			SetValue(ActiveChildQualifiedNameProperty, enabledActivities[index].QualifiedName);
		}
		return true;
	}

	protected override void OnSequenceComplete(ActivityExecutionContext executionContext)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (executionContext == null)
		{
			throw new ArgumentNullException("executionContext");
		}
		__Context.RunAsUser = m_oldRunAs;
		bRestoreRunAsUser = false;
		RemoveProperty(ActiveChildQualifiedNameProperty);
	}

	protected override void OnActivityChangeRemove(ActivityExecutionContext executionContext, Activity removedActivity)
	{
		string value = GetValue(ActiveChildQualifiedNameProperty) as string;
		if (removedActivity.QualifiedName.Equals(value))
		{
			activeChildRemovedInDynamicUpdate = true;
		}
		base.OnActivityChangeRemove(executionContext, removedActivity);
	}

	protected override void OnWorkflowChangesCompleted(ActivityExecutionContext executionContext)
	{
		if (GetValue(ActiveChildQualifiedNameProperty) is string && activeChildRemovedInDynamicUpdate)
		{
			if (base.ExecutionStatus == ActivityExecutionStatus.Canceling || (base.ExecutionStatus == ActivityExecutionStatus.Faulting && (bool)GetValue(SequenceFaultingProperty)))
			{
				if (base.ExecutionStatus == ActivityExecutionStatus.Faulting)
				{
					RemoveProperty(SequenceFaultingProperty);
				}
				RemoveProperty(ActiveChildQualifiedNameProperty);
				executionContext.CloseActivity();
			}
			else if (base.ExecutionStatus == ActivityExecutionStatus.Executing && !TryScheduleNextChild(executionContext))
			{
				OnSequenceComplete(executionContext);
				executionContext.CloseActivity();
			}
		}
		activeChildRemovedInDynamicUpdate = false;
		base.OnWorkflowChangesCompleted(executionContext);
	}

	internal static bool IsParentOfActivity(Activity activity)
	{
		bool result = false;
		if (activity != null)
		{
			Activity activity2 = activity.Parent;
			if (activity2 != null)
			{
				while (activity2 != null)
				{
					if (activity2 is ImpersonationSequenceActivity)
					{
						result = true;
						break;
					}
					activity2 = activity2.Parent;
				}
			}
		}
		return result;
	}
}
