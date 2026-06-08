#define DEBUG
using System;
using System.Diagnostics;
using System.Workflow.ComponentModel;
using System.Workflow.Runtime;

namespace Microsoft.SharePoint.WorkflowActions;

internal class TimerEventSubscriptionHelper
{
	internal static Guid CreateTimerEventSubscription(ActivityExecutionContext context, Guid workflowInstanceID, DateTime expiresAt, out WorkflowQueue queue)
	{
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		if (0 == workflowInstanceID.CompareTo(Guid.Empty))
		{
			throw new ArgumentException("workflowInstanceID");
		}
		WorkflowQueuingService service = context.GetService<WorkflowQueuingService>();
		Guid guid = Guid.NewGuid();
		TimerEventSubscription timerEventSubscription = new TimerEventSubscription(guid, workflowInstanceID, expiresAt);
		queue = service.CreateWorkflowQueue(guid, transactional: false);
		Activity rootActivity = GetRootActivity(context.Activity);
		TimerEventSubscriptionCollection timerEventSubscriptionCollection = (TimerEventSubscriptionCollection)rootActivity.GetValue(TimerEventSubscriptionCollection.TimerCollectionProperty);
		Debug.Assert(null != timerEventSubscriptionCollection, "TimerEventSubscriptionCollection on root activity should never be null, but it was.");
		timerEventSubscriptionCollection.Add(timerEventSubscription);
		return timerEventSubscription.SubscriptionId;
	}

	internal static void DeleteTimerEventSubscription(ActivityExecutionContext context, IActivityEventListener<QueueEventArgs> activityEventListener, Guid subscriptionID)
	{
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		if (null == activityEventListener)
		{
			throw new ArgumentNullException("activityEventListener");
		}
		if (0 == subscriptionID.CompareTo(Guid.Empty))
		{
			throw new ArgumentException("subscriptionID");
		}
		WorkflowQueuingService service = context.GetService<WorkflowQueuingService>();
		WorkflowQueue workflowQueue = null;
		try
		{
			workflowQueue = service.GetWorkflowQueue(subscriptionID);
		}
		catch
		{
		}
		if (workflowQueue != null && 0 != workflowQueue.Count)
		{
			workflowQueue.Dequeue();
		}
		Activity rootActivity = GetRootActivity(context.Activity);
		TimerEventSubscriptionCollection timerEventSubscriptionCollection = (TimerEventSubscriptionCollection)rootActivity.GetValue(TimerEventSubscriptionCollection.TimerCollectionProperty);
		timerEventSubscriptionCollection.Remove(subscriptionID);
		if (null != workflowQueue)
		{
			workflowQueue.UnregisterForQueueItemAvailable(activityEventListener);
			service.DeleteWorkflowQueue(subscriptionID);
		}
	}

	private static Activity GetRootActivity(Activity activity)
	{
		if (null == activity)
		{
			throw new ArgumentNullException("activity");
		}
		Activity activity2 = activity;
		while (null != activity2.Parent)
		{
			activity2 = activity2.Parent;
		}
		return activity2;
	}
}
