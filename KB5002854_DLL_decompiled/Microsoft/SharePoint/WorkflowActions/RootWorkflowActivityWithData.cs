using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Reflection;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

[DesignerSerializer(typeof(RootWorkflowActivityWithDataCodeDomSerializer), typeof(TypeCodeDomSerializer))]
[ToolboxItem(false)]
public class RootWorkflowActivityWithData : SequentialWorkflowActivity
{
	public static readonly DependencyProperty WorkflowFieldsProperty = DependencyProperty.Register("WorkflowFields", typeof(WorkflowDataFieldsCollection), typeof(RootWorkflowActivityWithData), new PropertyMetadata(DependencyPropertyOptions.ReadOnly | DependencyPropertyOptions.Metadata, new BrowsableAttribute(browsable: false), new DesignerSerializationVisibilityAttribute(DesignerSerializationVisibility.Content)));

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public WorkflowDataFieldsCollection WorkflowFields => GetValue(WorkflowFieldsProperty) as WorkflowDataFieldsCollection;

	public RootWorkflowActivityWithData()
	{
		SetReadOnlyPropertyValue(WorkflowFieldsProperty, new WorkflowDataFieldsCollection(this));
	}

	protected override ActivityExecutionStatus HandleFault(ActivityExecutionContext executionContext, Exception exception)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		if (executionContext == null)
		{
			throw new ArgumentNullException("executionContext");
		}
		if (exception == null)
		{
			throw new ArgumentNullException("exception");
		}
		string message = "";
		if (Helper.ExceptionDoesNotDisableWorkflow(exception, ref message) || (exception.InnerException != null && Helper.ExceptionDoesNotDisableWorkflow(exception.InnerException, ref message)))
		{
			ISharePointService val = (ISharePointService)executionContext.GetService(typeof(ISharePointService));
			if (val == null)
			{
				throw new InvalidOperationException();
			}
			val.SetState(base.WorkflowInstanceId, 0, 15);
			if (!string.IsNullOrEmpty(message))
			{
				val.LogToHistoryList(base.WorkflowInstanceId, (SPWorkflowHistoryEventType)10, -1, TimeSpan.MaxValue, "", message, (string)null);
			}
			SetValue(ActivityExecutionContext.CurrentExceptionProperty, null);
			return ActivityExecutionStatus.Closed;
		}
		return base.HandleFault(executionContext, exception);
	}

	protected override void OnActivityExecutionContextLoad(IServiceProvider provider)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		base.OnActivityExecutionContextLoad(provider);
		FieldInfo field;
		if ((field = GetType().GetField("__context")) != null && field.GetValue(this) is WorkflowContext workflowContext)
		{
			workflowContext.WorkflowWebProvider = (IWorkflowWebProvider)provider.GetService(typeof(IWorkflowWebProvider));
		}
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (!disposing)
		{
			return;
		}
		FieldInfo[] fields = GetType().GetFields();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (fieldInfo.GetValue(this) is WorkflowContext workflowContext)
			{
				workflowContext.Dispose();
			}
		}
	}
}
