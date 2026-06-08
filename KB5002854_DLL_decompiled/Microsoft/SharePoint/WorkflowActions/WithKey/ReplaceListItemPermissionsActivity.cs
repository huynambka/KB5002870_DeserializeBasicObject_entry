using System;
using System.Collections;
using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions.WithKey;

[ActivityValidator(typeof(ReplaceListItemPermissionsActivityValidator))]
[PersistOnClose]
[ToolboxItem(false)]
public class ReplaceListItemPermissionsActivity : WaitForDocumentUnlockActivity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(ReplaceListItemPermissionsActivity));

	public static DependencyProperty UsersProperty = DependencyProperty.Register("Users", typeof(ArrayList), typeof(ReplaceListItemPermissionsActivity));

	public static DependencyProperty RolesProperty = DependencyProperty.Register("Roles", typeof(ArrayList), typeof(ReplaceListItemPermissionsActivity));

	public static DependencyProperty ListIdProperty = DependencyProperty.Register("ListId", typeof(string), typeof(ReplaceListItemPermissionsActivity));

	public static DependencyProperty ListItemProperty = DependencyProperty.Register("ListItem", typeof(SPItemKey), typeof(ReplaceListItemPermissionsActivity));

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
	public ArrayList Users
	{
		get
		{
			return (ArrayList)GetValue(UsersProperty);
		}
		set
		{
			SetValue(UsersProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public ArrayList Roles
	{
		get
		{
			return (ArrayList)GetValue(RolesProperty);
		}
		set
		{
			SetValue(RolesProperty, value);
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
		PermissionsHelper.ReplacePermissions(Helper.GetHostInterface<IListItemByKeyService>(provider), __Context, Users, Roles, ListId, ListItem);
	}
}
