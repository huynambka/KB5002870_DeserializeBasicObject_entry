using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Web;
using System.Web.Services.Protocols;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.Runtime;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.Project.Server.Workflow;

internal class WorkflowHelper
{
	private static ResourceManager resourceManager;

	private static ResourceManager Resources
	{
		get
		{
			if (resourceManager == null)
			{
				AssemblyName name = Assembly.GetExecutingAssembly().GetName();
				AssemblyName assemblyName = new AssemblyName();
				assemblyName.Name = "Microsoft.Office.Project.Server.Workflow.Intl";
				assemblyName.Version = name.Version;
				assemblyName.SetPublicKey(name.GetPublicKey());
				assemblyName.CultureInfo = CultureInfo.InvariantCulture;
				Assembly assembly = Assembly.Load(assemblyName);
				resourceManager = new ResourceManager(assemblyName.Name, assembly);
			}
			return resourceManager;
		}
	}

	private WorkflowHelper()
	{
	}

	internal static Guid CreateExternalEventSubscription(ActivityExecutionContext context, Guid workflowInstanceId, Type interfaceType, string eventName, string[] correlationTokenNames, object[] correlationValues, out WorkflowQueue queue)
	{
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
		MessageEventSubscription messageEventSubscription = new MessageEventSubscription(queueName, workflowInstanceId);
		messageEventSubscription.InterfaceType = interfaceType;
		messageEventSubscription.MethodName = eventName;
		WorkflowSubscriptionService workflowSubscriptionService = (WorkflowSubscriptionService)context.GetService(typeof(WorkflowSubscriptionService));
		if (workflowSubscriptionService != null)
		{
			if (correlationValues != null)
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

	internal static void DeleteExternalEventSubscription(ActivityExecutionContext context, IActivityEventListener<QueueEventArgs> targetActivity, IComparable queueId, Guid subscriptionId, bool deleteQueue)
	{
		WorkflowQueuingService service = context.GetService<WorkflowQueuingService>();
		if (service.Exists(queueId))
		{
			WorkflowQueue workflowQueue = service.GetWorkflowQueue(queueId);
			workflowQueue.UnregisterForQueueItemAvailable(targetActivity);
			if (deleteQueue)
			{
				service.DeleteWorkflowQueue(queueId);
			}
		}
		((WorkflowSubscriptionService)context.GetService(typeof(WorkflowSubscriptionService)))?.DeleteSubscription(subscriptionId);
	}

	internal static T GetService<T>(ActivityExecutionContext context)
	{
		T service = context.GetService<T>();
		if (service == null)
		{
			throw new InvalidOperationException();
		}
		return service;
	}

	internal static void LogToHistoryList(ActivityExecutionContext context, Guid instanceId, SPWorkflowHistoryEventType eventId, string description)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		HttpContext current = HttpContext.Current;
		try
		{
			HttpContext.Current = null;
			ISharePointService service = GetService<ISharePointService>(context);
			service.LogToHistoryList(instanceId, eventId, -1, TimeSpan.Zero, string.Empty, description, string.Empty);
		}
		finally
		{
			HttpContext.Current = current;
		}
	}

	internal static void CloseActivity(ActivityExecutionContext context)
	{
		context?.CloseActivity();
	}

	internal static void RegisterForEvent(ActivityExecutionContext context, ProjectWorkflowContext workflowContext, Guid instanceUid, string eventName, Guid correlationId, Guid subscriptionUid)
	{
		IPSWorkflowService service = GetService<IPSWorkflowService>(context);
		service.RegisterForEvent(workflowContext, instanceUid, eventName, correlationId, subscriptionUid);
	}

	internal static void UnregisterForEvent(ActivityExecutionContext context, ProjectWorkflowContext workflowContext, Guid subscriptionUid)
	{
		IPSWorkflowService service = GetService<IPSWorkflowService>(context);
		service.UnregisterForEvent(workflowContext, subscriptionUid);
	}

	internal static int GetEventSubscriptionCount(ActivityExecutionContext context, ProjectWorkflowContext workflowContext, Guid instanceUid, string eventName, Guid correlationId)
	{
		IPSWorkflowService service = GetService<IPSWorkflowService>(context);
		return service.GetEventSubscriptionCount(workflowContext, instanceUid, eventName, correlationId);
	}

	internal static Guid CreateTimeoutEventSubscription(ActivityExecutionContext context, IActivityEventListener<QueueEventArgs> listener, Guid instance, DateTime nextRun)
	{
		Guid guid = PSUtility.NewSequentialUid();
		WorkflowQueuingService service = context.GetService<WorkflowQueuingService>();
		System.Workflow.ComponentModel.Activity activity = listener as System.Workflow.ComponentModel.Activity;
		TimerEventSubscription item = new TimerEventSubscription(guid, instance, nextRun);
		WorkflowQueue workflowQueue = service.CreateWorkflowQueue(guid, transactional: false);
		workflowQueue.RegisterForQueueItemAvailable(listener, activity.QualifiedName);
		System.Workflow.ComponentModel.Activity workflowRoot = GetWorkflowRoot(activity);
		TimerEventSubscriptionCollection timerEventSubscriptionCollection = (TimerEventSubscriptionCollection)workflowRoot.GetValue(TimerEventSubscriptionCollection.TimerCollectionProperty);
		timerEventSubscriptionCollection.Add(item);
		return guid;
	}

	internal static void DeleteTimeoutEventSubscription(ActivityExecutionContext context, IActivityEventListener<QueueEventArgs> listener, Guid subscriptionId)
	{
		WorkflowQueuingService service = context.GetService<WorkflowQueuingService>();
		WorkflowQueue workflowQueue = null;
		try
		{
			workflowQueue = service.GetWorkflowQueue(subscriptionId);
		}
		catch (InvalidOperationException)
		{
		}
		if (workflowQueue != null && workflowQueue.Count != 0)
		{
			workflowQueue.Dequeue();
		}
		System.Workflow.ComponentModel.Activity workflowRoot = GetWorkflowRoot(listener as System.Workflow.ComponentModel.Activity);
		TimerEventSubscriptionCollection timerEventSubscriptionCollection = (TimerEventSubscriptionCollection)workflowRoot.GetValue(TimerEventSubscriptionCollection.TimerCollectionProperty);
		timerEventSubscriptionCollection.Remove(subscriptionId);
		if (workflowQueue != null)
		{
			workflowQueue.UnregisterForQueueItemAvailable(listener);
			service.DeleteWorkflowQueue(subscriptionId);
		}
	}

	internal static string GetErrorString(SoapException e)
	{
		PSClientError pSClientError = new PSClientError(e);
		PSErrorInfo[] allErrors = pSClientError.GetAllErrors();
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < allErrors.Length; i++)
		{
			stringBuilder.Append(((i > 0) ? Environment.NewLine : string.Empty) + allErrors[i].ErrId);
		}
		return stringBuilder.ToString();
	}

	internal static bool ContainsError(SoapException e, PSErrorID error)
	{
		PSErrorInfo[] allErrors = new PSClientError(e).GetAllErrors();
		for (int i = 0; i < allErrors.Length; i++)
		{
			if (allErrors[i].ErrId == error)
			{
				return true;
			}
		}
		return false;
	}

	internal static string GetString(CultureInfo culture, string name, params object[] args)
	{
		string text = Resources.GetString(name, culture);
		if (text == null)
		{
			throw new ArgumentException("Count not find resource string");
		}
		if (args != null && args.Length > 0)
		{
			return string.Format(CultureInfo.InvariantCulture, text, args);
		}
		return text;
	}

	internal static string GetString(CultureInfo culture, string name)
	{
		return Resources.GetString(name, culture);
	}

	internal static System.Workflow.ComponentModel.Activity GetWorkflowRoot(System.Workflow.ComponentModel.Activity activity)
	{
		System.Workflow.ComponentModel.Activity activity2 = activity;
		while (activity2.Parent != null)
		{
			activity2 = activity2.Parent;
		}
		return activity2;
	}

	internal static System.Workflow.ComponentModel.Activity GetTemplate(System.Workflow.ComponentModel.Activity activity)
	{
		if (activity.IsDynamicActivity)
		{
			return GetWorkflowRoot(activity).GetActivityByName(activity.QualifiedName);
		}
		return activity;
	}
}
