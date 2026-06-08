using System;
using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions.WithKey;

[ActivityValidator(typeof(UndoCheckOutItemActivityValidator))]
[ToolboxItem(false)]
public class UndoCheckOutItemActivity : Activity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(UndoCheckOutItemActivity));

	public static DependencyProperty ListIdProperty = DependencyProperty.Register("ListId", typeof(string), typeof(UndoCheckOutItemActivity));

	public static DependencyProperty ListItemProperty = DependencyProperty.Register("ListItem", typeof(SPItemKey), typeof(UndoCheckOutItemActivity));

	[ValidationOption(ValidationOption.Optional)]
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

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext context)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		IListItemService val = (IListItemService)context.GetService(typeof(IListItemService));
		if (val == null)
		{
			throw new InvalidOperationException();
		}
		Guid listGuid = Helper.GetListGuid(__Context, ListId);
		if (!__Context.Web.Lists[listGuid].HasExternalDataSource)
		{
			val.UndoCheckOutListItem(Guid.Empty, listGuid, ListItem.Id);
			__Context.SetCheckOutType(__Context.Web.Lists[listGuid], ListItem, (SPCheckOutType)2);
			return ActivityExecutionStatus.Closed;
		}
		throw new NotSupportedException();
	}
}
