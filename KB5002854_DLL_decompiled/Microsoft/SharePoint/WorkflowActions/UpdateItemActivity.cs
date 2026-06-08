using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityToolboxDisplay("VSTTSharePointItem", false)]
[ActivityValidator(typeof(UpdateItemActivityValidator))]
[ToolboxBitmap(typeof(UpdateItemActivity), "Resources.UpdateItemActivity.bmp")]
[ToolboxItem(false)]
public class UpdateItemActivity : Activity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(UpdateItemActivity));

	public static DependencyProperty ListIdProperty = DependencyProperty.Register("ListId", typeof(string), typeof(UpdateItemActivity));

	public static DependencyProperty ListItemProperty = DependencyProperty.Register("ListItem", typeof(int), typeof(UpdateItemActivity));

	public static DependencyProperty ItemPropertiesProperty = DependencyProperty.Register("ItemProperties", typeof(Hashtable), typeof(UpdateItemActivity));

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
	public Hashtable ItemProperties
	{
		get
		{
			return (Hashtable)GetValue(ItemPropertiesProperty);
		}
		set
		{
			SetValue(ItemPropertiesProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext provider)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Invalid comparison between Unknown and I4
		IListItemService val = (IListItemService)provider.GetService(typeof(IListItemService));
		if (val == null)
		{
			throw new InvalidOperationException();
		}
		Guid listGuid = Helper.GetListGuid(__Context, ListId);
		int listItem = ListItem;
		Hashtable hashtable = new Hashtable();
		foreach (DictionaryEntry itemProperty in ItemProperties)
		{
			object obj = itemProperty.Value;
			string text = itemProperty.Key as string;
			if (!string.IsNullOrEmpty(text) && Contact.IsPersonXml(obj))
			{
				SPFieldType fieldType = Helper.GetFieldType(__Context, listGuid, text);
				if ((int)fieldType == 20)
				{
					obj = Contact.GetSharePointUserStringFromPersonXml((string)obj, __Context.Web);
				}
			}
			hashtable[itemProperty.Key] = obj;
		}
		ActivityHelper.DoCorrectUpdateMethod(__Context, listItem, listGuid, hashtable, val);
		if (__Context != null && null != hashtable)
		{
			SPWeb web = __Context.Web;
			if (null != web)
			{
				SPList list = web.Lists[listGuid];
				IDictionaryEnumerator enumerator = hashtable.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string fieldname = enumerator.Key as string;
					__Context.CacheFieldValue(list, listItem, fieldname, enumerator.Value);
				}
			}
		}
		return ActivityExecutionStatus.Closed;
	}
}
