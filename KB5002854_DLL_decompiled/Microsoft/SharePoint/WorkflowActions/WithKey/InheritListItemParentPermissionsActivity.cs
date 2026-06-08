using System;
using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions.WithKey;

[ActivityValidator(typeof(InheritListItemPermissionsActivityValidator))]
[PersistOnClose]
[ToolboxItem(false)]
public class InheritListItemParentPermissionsActivity : WaitForDocumentUnlockActivity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(InheritListItemParentPermissionsActivity));

	public static DependencyProperty ListIdProperty = DependencyProperty.Register("ListId", typeof(string), typeof(InheritListItemParentPermissionsActivity));

	public static DependencyProperty ListItemProperty = DependencyProperty.Register("ListItem", typeof(SPItemKey), typeof(InheritListItemParentPermissionsActivity));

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

	[ValidationOption(ValidationOption.Required)]
	public string ListId
	{
		get
		{
			return (string)GetValue(ListIdProperty);
		}
		set
		{
			SetValue(ListIdProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public SPItemKey ListItem
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			return (SPItemKey)GetValue(ListItemProperty);
		}
		set
		{
			SetValue(ListItemProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext provider)
	{
		if (null == provider)
		{
			throw new ArgumentNullException("provider");
		}
		Guid listGuid = Helper.GetListGuid(__Context, ListId);
		Initialize(__Context, listGuid, ListItem);
		return base.Execute(provider);
	}

	protected override void DoUpdate(ActivityExecutionContext provider)
	{
		if (null == provider)
		{
			throw new ArgumentNullException("provider");
		}
		PermissionsHelper.InheritListItemParentPermissions(Helper.GetHostInterface<IListItemByKeyService>(provider), __Context, ListId, ListItem);
	}
}
