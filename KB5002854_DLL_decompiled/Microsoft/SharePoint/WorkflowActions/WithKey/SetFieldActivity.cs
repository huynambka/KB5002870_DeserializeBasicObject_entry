using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions.WithKey;

[ActivityToolboxDisplay("VSTTSharePointItem", false)]
[ActivityValidator(typeof(SetFieldActivityValidator))]
[ToolboxBitmap(typeof(SetFieldActivity), "Resources.SetFieldActivity.bmp")]
[ToolboxItem(false)]
public class SetFieldActivity : WaitForDocumentUnlockActivity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(SetFieldActivity));

	public static DependencyProperty __ListIdProperty = DependencyProperty.Register("__ListId", typeof(string), typeof(SetFieldActivity));

	public static DependencyProperty __ListItemProperty = DependencyProperty.Register("__ListItem", typeof(SPItemKey), typeof(SetFieldActivity));

	public static DependencyProperty FieldNameProperty = DependencyProperty.Register("FieldName", typeof(string), typeof(SetFieldActivity));

	public static DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(object), typeof(SetFieldActivity));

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

	[ValidationOption(ValidationOption.Required)]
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
	public object Value
	{
		get
		{
			return GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext provider)
	{
		if (null == provider)
		{
			throw new ArgumentNullException("provider");
		}
		Guid listGuid = Helper.GetListGuid(__Context, __ListId);
		SPList val = __Context.Web.Lists[listGuid];
		if (val.HasExternalDataSource)
		{
			base.UserData[typeof(PersistOnCloseAttribute)] = true;
		}
		Initialize(__Context, listGuid, __ListItem);
		return base.Execute(provider);
	}

	protected override void DoUpdate(ActivityExecutionContext provider)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Invalid comparison between Unknown and I4
		if (null == provider)
		{
			throw new ArgumentNullException("provider");
		}
		IListItemService val = (IListItemService)provider.GetService(typeof(IListItemService));
		if (val == null)
		{
			throw new InvalidOperationException();
		}
		Guid listGuid = Helper.GetListGuid(__Context, __ListId);
		SPItemKey _ListItem = __ListItem;
		string fieldName = FieldName;
		Hashtable hashtable = new Hashtable();
		object obj = Value;
		if (Contact.IsPersonXml(obj))
		{
			SPFieldType fieldType = Helper.GetFieldType(__Context, listGuid, fieldName);
			if ((int)fieldType == 20)
			{
				obj = Contact.GetSharePointUserStringFromPersonXml((string)obj, __Context.Web);
			}
		}
		hashtable.Add(fieldName, obj);
		ActivityHelper.DoCorrectUpdateMethod(__Context, _ListItem, listGuid, hashtable, val);
		if (null != __Context)
		{
			SPWeb web = __Context.Web;
			if (null != web)
			{
				SPList list = web.Lists[listGuid];
				__Context.CacheFieldValue(list, _ListItem, fieldName, obj);
			}
		}
	}
}
