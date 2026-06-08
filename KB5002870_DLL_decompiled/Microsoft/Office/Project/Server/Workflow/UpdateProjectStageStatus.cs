using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Web.Services.Protocols;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using System.Workflow.ComponentModel.Design;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.Project.Server.Workflow;

[ActivityValidator(typeof(UpdateProjectStageStatusValidator))]
[Designer(typeof(ActivityDesigner), typeof(IDesigner))]
[DesignerCategory("code")]
[SRDescription("ACTIVITY_DESC_UPDATE_PROJECT_STAGE_STATUS")]
[ToolboxBitmap(typeof(UpdateProjectStageStatus), "Resources.UpdateProjectStageStatus.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public class UpdateProjectStageStatus : System.Workflow.ComponentModel.Activity
{
	public static DependencyProperty WorkflowContextProperty = DependencyProperty.Register("WorkflowContext", typeof(ProjectWorkflowContext), typeof(UpdateProjectStageStatus));

	public static DependencyProperty StageUidProperty = DependencyProperty.Register("StageUid", typeof(Guid), typeof(UpdateProjectStageStatus));

	public static DependencyProperty StatusInformationProperty = DependencyProperty.Register("StatusInformation", typeof(string), typeof(UpdateProjectStageStatus));

	public static DependencyProperty AppendProperty = DependencyProperty.Register("Append", typeof(bool), typeof(UpdateProjectStageStatus));

	public static DependencyProperty UpdateProjectStageStatusFieldProperty = DependencyProperty.Register("UpdateProjectStageStatusField", typeof(UpdateProjectStageStatusFieldValue), typeof(UpdateProjectStageStatus));

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTIES")]
	[SRDescription("PROPERTY_WORKFLOW_CONTEXT")]
	public ProjectWorkflowContext WorkflowContext
	{
		get
		{
			return (ProjectWorkflowContext)GetValue(WorkflowContextProperty);
		}
		set
		{
			SetValue(WorkflowContextProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTIES")]
	[SRDescription("PROPERTY_STAGE_UID")]
	public Guid StageUid
	{
		get
		{
			return (Guid)GetValue(StageUidProperty);
		}
		set
		{
			SetValue(StageUidProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTIES")]
	[SRDescription("PROPERTY_STATUS_INFORMATION")]
	public string StatusInformation
	{
		get
		{
			return (string)GetValue(StatusInformationProperty);
		}
		set
		{
			SetValue(StatusInformationProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTIES")]
	[SRDescription("PROPERTY_STATUS_APPEND")]
	public bool Append
	{
		get
		{
			return (bool)GetValue(AppendProperty);
		}
		set
		{
			SetValue(AppendProperty, value);
		}
	}

	[Browsable(true)]
	[Description("UpdateStageStatusField")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTIES")]
	[TypeConverter(typeof(UpdateProjectStageStatusFieldDropDown))]
	public UpdateProjectStageStatusFieldValue UpdateProjectStageStatusField
	{
		get
		{
			return (UpdateProjectStageStatusFieldValue)GetValue(UpdateProjectStageStatusFieldProperty);
		}
		set
		{
			SetValue(UpdateProjectStageStatusFieldProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		PSWorkflowService service = executionContext.GetService<PSWorkflowService>();
		try
		{
			service.UpdateStageStatusInformation(WorkflowContext, StageUid, StatusInformation, UpdateProjectStageStatusField, Append);
		}
		catch (SoapException e)
		{
			WorkflowHelper.LogToHistoryList(executionContext, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)10, WorkflowHelper.GetString(WorkflowContext.LanguageCulture, "STATUS_FAILED_EXCEPTION", base.Name, WorkflowHelper.GetErrorString(e)));
			throw;
		}
		WorkflowHelper.LogToHistoryList(executionContext, base.WorkflowInstanceId, (SPWorkflowHistoryEventType)11, string.IsNullOrEmpty(StatusInformation) ? string.Empty : StatusInformation);
		return ActivityExecutionStatus.Closed;
	}
}
