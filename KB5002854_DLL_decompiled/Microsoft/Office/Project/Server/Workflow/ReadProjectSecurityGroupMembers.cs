using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using System.Workflow.ComponentModel.Design;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Workflow;

[ActivityValidator(typeof(ReadProjectSecurityGroupMembersValidator))]
[Designer(typeof(ActivityDesigner), typeof(IDesigner))]
[DesignerCategory("code")]
[PersistOnClose]
[SRDescription("ACTIVITY_DESC_READ_PROJECT_SECURITY_GROUP_MEMBERS")]
[ToolboxBitmap(typeof(ReadProjectSecurityGroupMembers), "Resources.ReadProjectSecurityGroupMembers.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public sealed class ReadProjectSecurityGroupMembers : System.Workflow.ComponentModel.Activity
{
	public static DependencyProperty WorkflowContextProperty = DependencyProperty.Register("WorkflowContext", typeof(ProjectWorkflowContext), typeof(ReadProjectSecurityGroupMembers));

	public static DependencyProperty SecurityGroupUidProperty = DependencyProperty.Register("SecurityGroupUid", typeof(Guid), typeof(ReadProjectSecurityGroupMembers));

	public static DependencyProperty DepartmentFilterProperty = DependencyProperty.Register("DepartmentFilter", typeof(bool), typeof(ReadProjectSecurityGroupMembers));

	public static DependencyProperty GroupMembersLoginNamesProperty = DependencyProperty.Register("GroupMembersLoginNames", typeof(string[]), typeof(ReadProjectSecurityGroupMembers));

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
	[SRDescription("PROPERTY_READ_SECURITY_GROUP_GROUP")]
	public Guid SecurityGroupUid
	{
		get
		{
			return (Guid)GetValue(SecurityGroupUidProperty);
		}
		set
		{
			SetValue(SecurityGroupUidProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_PROPERTIES")]
	[SRDescription("PROPERTY_READ_SECURITY_GROUP_BY_DEPARTMENT")]
	public bool DepartmentFilter
	{
		get
		{
			return (bool)GetValue(DepartmentFilterProperty);
		}
		set
		{
			SetValue(DepartmentFilterProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[SRCategory("CATEGORY_OUTPUT_VALUES")]
	[SRDescription("PROPERTY_READ_SECURITY_GROUP_MEMBERS")]
	public string[] GroupMembersLoginNames
	{
		get
		{
			return (string[])GetValue(GroupMembersLoginNamesProperty);
		}
		set
		{
			SetValue(GroupMembersLoginNamesProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext context)
	{
		IPSWorkflowService service = WorkflowHelper.GetService<IPSWorkflowService>(context);
		GroupMembersLoginNames = service.ReadProjectSecurityGroupMembers(WorkflowContext, SecurityGroupUid, DepartmentFilter);
		return ActivityExecutionStatus.Closed;
	}
}
