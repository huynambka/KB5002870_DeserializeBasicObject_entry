using System;
using System.ComponentModel;
using System.Drawing;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions.WithKey;

[ToolboxBitmap(typeof(SetModerationStatusActivity), "Resources.SetModerationStatusActivity.bmp")]
[ToolboxItem(false)]
public class SetModerationStatusActivity : WaitForDocumentUnlockActivity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(SetModerationStatusActivity));

	public static DependencyProperty __ListIdProperty = DependencyProperty.Register("__ListId", typeof(string), typeof(SetModerationStatusActivity));

	public static DependencyProperty __ListItemProperty = DependencyProperty.Register("__ListItem", typeof(SPItemKey), typeof(SetModerationStatusActivity));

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
	public SPItemKey __ListItem
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			return (SPItemKey)GetValue(__ListItemProperty);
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
		if (null == provider)
		{
			throw new ArgumentNullException("provider");
		}
		Guid listGuid = Helper.GetListGuid(__Context, __ListId);
		Initialize(__Context, listGuid, __ListItem);
		return base.Execute(provider);
	}

	protected override void DoUpdate(ActivityExecutionContext provider)
	{
		if (null == provider)
		{
			throw new ArgumentNullException("provider");
		}
		Helper.SetModerationStatus(Helper.GetHostInterface<IListItemService>(provider), __Context, __ListId, __ListItem, ModerationStatus, Comments);
	}

	protected override bool IsDocumentLocked(SPFile file, SPUser currentUser)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		if (null == file)
		{
			throw new ArgumentNullException("file");
		}
		if (!file.Exists)
		{
			throw new ArgumentException("file");
		}
		if (currentUser == null)
		{
			throw new ArgumentNullException("currentUser");
		}
		if ((int)file.LockType == 2 && (int)file.CheckOutType == 2)
		{
			return false;
		}
		return true;
	}
}
