using System.ComponentModel;
using System.Drawing;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityToolboxDisplay("VSTTSharePointItem", false)]
[ActivityValidator(typeof(CopyItemActivityValidator))]
[PersistOnClose]
[ToolboxBitmap(typeof(CopyItemActivity), "Resources.CopyItemActivity.bmp")]
[ToolboxItem(false)]
public class CopyItemActivity : Activity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(CopyItemActivity));

	public static DependencyProperty ListIdProperty = DependencyProperty.Register("ListId", typeof(string), typeof(CopyItemActivity));

	public static DependencyProperty ListItemProperty = DependencyProperty.Register("ListItem", typeof(int), typeof(CopyItemActivity));

	public static DependencyProperty ToListIdProperty = DependencyProperty.Register("ToListId", typeof(string), typeof(CopyItemActivity));

	public static DependencyProperty OverwriteProperty = DependencyProperty.Register("Overwrite", typeof(bool), typeof(CopyItemActivity));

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
			return GetValue(ListIdProperty) as string;
		}
		set
		{
			SetValue(ListIdProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public int ListItem
	{
		get
		{
			return (int)GetValue(ListItemProperty);
		}
		set
		{
			SetValue(ListItemProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string ToListId
	{
		get
		{
			return GetValue(ToListIdProperty) as string;
		}
		set
		{
			SetValue(ToListIdProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public bool Overwrite
	{
		get
		{
			return (bool)GetValue(OverwriteProperty);
		}
		set
		{
			SetValue(OverwriteProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext context)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		Helper.CopyListItem(Helper.GetHostInterface<IListItemService>(context), __Context, ListId, ToListId, new SPItemKey(ListItem), Overwrite);
		return ActivityExecutionStatus.Closed;
	}
}
