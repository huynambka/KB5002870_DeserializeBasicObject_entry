using System;
using System.Collections.Generic;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.Runtime;

namespace Microsoft.SharePoint.WorkflowActions;

internal class ExternalEventSubscriptionHelper
{
	internal static Guid CreateExternalEventSubscription(ActivityExecutionContext context, Guid workflowInstanceID, Type interfaceType, string eventName, string[] correlationTokenNames, object[] correlationValues, out WorkflowQueue queue)
	{
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		if (0 == workflowInstanceID.CompareTo(Guid.Empty))
		{
			throw new ArgumentException("workflowInstanceID");
		}
		if (null == interfaceType)
		{
			throw new ArgumentNullException("interfaceType");
		}
		if (string.IsNullOrEmpty(eventName))
		{
			throw new ArgumentException("eventName");
		}
		if (0 == correlationTokenNames.Length)
		{
			throw new ArgumentException("correlationTokenNames");
		}
		if (0 == correlationValues.Length)
		{
			throw new ArgumentException("correlationValues");
		}
		WorkflowQueuingService service = context.GetService<WorkflowQueuingService>();
		List<CorrelationProperty> list = new List<CorrelationProperty>();
		for (int i = 0; i < correlationTokenNames.Length; i++)
		{
			list.Add(new CorrelationProperty(correlationTokenNames[i], correlationValues[i]));
		}
		EventQueueName queueName = new EventQueueName(interfaceType, eventName, list);
		if (!service.Exists(queueName))
		{
			queue = service.CreateWorkflowQueue(queueName, transactional: true);
		}
		else
		{
			queue = service.GetWorkflowQueue(queueName);
		}
		MessageEventSubscription messageEventSubscription = new MessageEventSubscription(queueName, workflowInstanceID);
		messageEventSubscription.InterfaceType = interfaceType;
		messageEventSubscription.MethodName = eventName;
		WorkflowSubscriptionService workflowSubscriptionService = (WorkflowSubscriptionService)context.GetService(typeof(WorkflowSubscriptionService));
		if (null != workflowSubscriptionService)
		{
			if (null != correlationValues)
			{
				foreach (CorrelationProperty item in list)
				{
					messageEventSubscription.CorrelationProperties.Add(item);
				}
			}
			workflowSubscriptionService.CreateSubscription(messageEventSubscription);
		}
		return messageEventSubscription.SubscriptionId;
	}

	internal static void DeleteExternalEventSubscription(ActivityExecutionContext context, IActivityEventListener<QueueEventArgs> activityEventListener, IComparable queueID, Guid subscriptionID)
	{
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		if (null == activityEventListener)
		{
			throw new ArgumentNullException("activityEventListener");
		}
		if (null == queueID)
		{
			throw new ArgumentNullException("queueID");
		}
		if (0 == subscriptionID.CompareTo(Guid.Empty))
		{
			throw new ArgumentException("subscriptionID");
		}
		WorkflowQueuingService service = context.GetService<WorkflowQueuingService>();
		if (service.Exists(queueID))
		{
			WorkflowQueue workflowQueue = service.GetWorkflowQueue(queueID);
			workflowQueue.UnregisterForQueueItemAvailable(activityEventListener);
			service.DeleteWorkflowQueue(queueID);
		}
		WorkflowSubscriptionService workflowSubscriptionService = (WorkflowSubscriptionService)context.GetService(typeof(WorkflowSubscriptionService));
		if (null != workflowSubscriptionService)
		{
			workflowSubscriptionService.DeleteSubscription(subscriptionID);
		}
	}
}
