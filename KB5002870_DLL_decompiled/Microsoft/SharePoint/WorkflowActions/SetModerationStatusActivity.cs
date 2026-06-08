using System.ComponentModel;
using System.Drawing;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

[ToolboxBitmap(typeof(SetModerationStatusActivity), "Resources.SetModerationStatusActivity.bmp")]
[ToolboxItem(false)]
public class SetModerationStatusActivity : Activity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(SetModerationStatusActivity));

	public static DependencyProperty __ListIdProperty = DependencyProperty.Register("__ListId", typeof(string), typeof(SetModerationStatusActivity));

	public static DependencyProperty __ListItemProperty = DependencyProperty.Register("__ListItem", typeof(int), typeof(SetModerationStatusActivity));

	public static DependencyProperty ModerationStatusProperty = DependencyProperty.Register("ModerationStatus", typeof(string), typeof(SetModerationStatusActivity));

	public static DependencyProperty CommentsProperty = DependencyProperty.Register("Comments", typeof(string), typeof(SetModerationStatusActivity));

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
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

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Optional)]
	public string __ListId
	{
		get
		{
			return (string)GetValue(__ListIdProperty);
		}
		set
		{
			SetValue(__ListIdProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Optional)]
	public int __ListItem
	{
		get
		{
			return (int)GetValue(__ListItemProperty);
		}
		set
		{
			SetValue(__ListItemProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Optional)]
	public string ModerationStatus
	{
		get
		{
			return (string)GetValue(ModerationStatusProperty);
		}
		set
		{
			SetValue(ModerationStatusProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Optional)]
	public string Comments
	{
		get
		{
			return (string)GetValue(CommentsProperty);
		}
		set
		{
			SetValue(CommentsProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext provider)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		Helper.SetModerationStatus(Helper.GetHostInterface<IListItemService>(provider), __Context, __ListId, new SPItemKey(__ListItem), ModerationStatus, Comments);
		return ActivityExecutionStatus.Closed;
	}
}
