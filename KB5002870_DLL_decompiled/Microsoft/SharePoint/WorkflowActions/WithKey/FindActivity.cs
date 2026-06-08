using System;
using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions.WithKey;

[ActivityValidator(typeof(FindActivityValidator))]
[ToolboxItem(false)]
public class FindActivity : Activity
{
	public static DependencyProperty ReturnValueProperty = DependencyProperty.Register("ReturnValue", typeof(SPItemKey), typeof(FindActivity));

	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(FindActivity));

	public static DependencyProperty ListIdProperty = DependencyProperty.Register("ListId", typeof(string), typeof(FindActivity));

	public static DependencyProperty ListItemProperty = DependencyProperty.Register("ListItem", typeof(SPItemKey), typeof(FindActivity));

	public static DependencyProperty FieldNameProperty = DependencyProperty.Register("FieldName", typeof(string), typeof(FindActivity));

	public static DependencyProperty ExternalListIdProperty = DependencyProperty.Register("ExternalListId", typeof(string), typeof(FindActivity));

	public static DependencyProperty ExternalFieldNameProperty = DependencyProperty.Register("ExternalFieldName", typeof(string), typeof(FindActivity));

	[ValidationOption(ValidationOption.Required)]
	public SPItemKey ReturnValue
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			return (SPItemKey)GetValue(ReturnValueProperty);
		}
		set
		{
			SetValue(ReturnValueProperty, value);
		}
	}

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

	[ValidationOption(ValidationOption.Required)]
	public string FieldName
	{
		get
		{
			return (string)GetValue(FieldNameProperty);
		}
		set
		{
			SetValue(FieldNameProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string ExternalListId
	{
		get
		{
			return (string)GetValue(ExternalListIdProperty);
		}
		set
		{
			SetValue(ExternalListIdProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string ExternalFieldName
	{
		get
		{
			return (string)GetValue(ExternalFieldNameProperty);
		}
		set
		{
			SetValue(ExternalFieldNameProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext context)
	{
		try
		{
			ReturnValue = Helper.FindWithKey(__Context, ListId, ListItem, FieldName, ExternalListId, ExternalFieldName);
		}
		catch (NotImplementedException)
		{
			throw;
		}
		catch
		{
			ReturnValue = SPItemKey.Empty;
		}
		return ActivityExecutionStatus.Closed;
	}
}
