using System;
using System.Collections;
using System.Drawing;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions.WithKey;

[ActivityToolboxDisplay("VSTTSharePointItem", true)]
[ActivityValidator(typeof(CreateItemActivityValidator))]
[ToolboxBitmap(typeof(CreateItemActivity), "Resources.CreateItemActivity.bmp")]
public class CreateItemActivity : Activity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(CreateItemActivity));

	public static DependencyProperty ListIdProperty = DependencyProperty.Register("ListId", typeof(string), typeof(CreateItemActivity));

	public static DependencyProperty ItemPropertiesProperty = DependencyProperty.Register("ItemProperties", typeof(Hashtable), typeof(CreateItemActivity));

	public static DependencyProperty OverwriteProperty = DependencyProperty.Register("Overwrite", typeof(bool), typeof(CreateItemActivity));

	public static DependencyProperty NewItemIdProperty = DependencyProperty.Register("NewItemId", typeof(SPItemKey), typeof(CreateItemActivity));

	[SRDescription("ContextDesc")]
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

	[SRDescription("CreateItemListIdDesc")]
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

	[SRDescription("ItemPropertiesDesc")]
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

	[SRDescription("OverwriteDesc")]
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

	[SRDescription("CreateItemNewItemIdDesc")]
	[ValidationOption(ValidationOption.Required)]
	public SPItemKey NewItemId
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			return (SPItemKey)GetValue(NewItemIdProperty);
		}
		set
		{
			SetValue(NewItemIdProperty, value);
		}
	}

	protected override void Initialize(IServiceProvider serviceProvider)
	{
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext context)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Invalid comparison between Unknown and I4
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected O, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		Guid listGuid = Helper.GetListGuid(__Context, ListId);
		SPList val = __Context.Web.Lists[listGuid];
		Hashtable itemProperties = ItemProperties;
		SPItemKey empty = SPItemKey.Empty;
		bool flag = false;
		string text = null;
		Guid guid = Guid.NewGuid();
		if (val.Fields.ContainsField("GUID"))
		{
			itemProperties["GUID"] = guid;
		}
		if ((int)val.BaseType == 1)
		{
			IListItemService val2 = (IListItemService)context.GetService(typeof(IListItemService));
			if (val2 == null)
			{
				throw new InvalidOperationException();
			}
			int num = -1;
			text = GetRealFileName(listGuid, itemProperties);
			if (!string.IsNullOrEmpty(text))
			{
				num = ExistingItemId(listGuid, text);
			}
			if (num > 0 && Overwrite)
			{
				DoOverwrite(val, num, itemProperties, val2);
				empty = new SPItemKey(num);
			}
			else
			{
				int num2 = val2.CreateDocument(guid, listGuid, -1, itemProperties, (byte[])null);
				empty = new SPItemKey(num2);
				flag = true;
			}
		}
		else
		{
			IListItemByKeyService val3 = (IListItemByKeyService)context.GetService(typeof(IListItemByKeyService));
			if (val3 == null)
			{
				throw new InvalidOperationException();
			}
			if (val.HasExternalDataSource)
			{
				base.UserData[typeof(PersistOnCloseAttribute)] = true;
			}
			empty = val3.CreateListItem(guid, listGuid, empty, itemProperties);
			flag = true;
		}
		if (!SPItemKey.IsEmpty(empty) && flag)
		{
			if (!itemProperties.ContainsKey("ContentTypeId"))
			{
				SPContentTypeId defaultContentTypeId = Helper.GetDefaultContentTypeId(val);
				if (defaultContentTypeId != SPContentTypeId.Empty)
				{
					itemProperties["ContentTypeId"] = defaultContentTypeId;
				}
			}
			__Context.CacheUnsavedListItem(val, empty, itemProperties, text);
		}
		NewItemId = empty;
		return ActivityExecutionStatus.Closed;
	}

	private void DoOverwrite(SPList theList, int itemId, Hashtable values, IListItemService hostInterface)
	{
		Guid iD = theList.ID;
		hostInterface.UpdateDocument(Guid.Empty, iD, itemId, values, true, (byte[])null);
		if (__Context == null || null == values)
		{
			return;
		}
		SPWeb web = __Context.Web;
		if (null != web)
		{
			IDictionaryEnumerator enumerator = values.GetEnumerator();
			while (enumerator.MoveNext())
			{
				string fieldname = enumerator.Key as string;
				__Context.CacheFieldValue(theList, itemId, fieldname, enumerator.Value);
			}
		}
	}

	private string GetRealFileName(Guid listId, Hashtable values)
	{
		object obj = values["FileLeafRef"];
		if (obj == null)
		{
			obj = values[SPBuiltInFieldId.FileLeafRef];
		}
		if (obj == null)
		{
			return null;
		}
		string text = obj.ToString();
		SPList val = __Context.Web.Lists[listId];
		string text2 = WorkflowUtils.DetermineTemplateUrl(val, values);
		return WorkflowUtils.FixFileExtension(text, text2);
	}

	private int ExistingItemId(Guid listId, string realFileName)
	{
		return Helper.FindValue(__Context, listId, "FileLeafRef", realFileName);
	}
}
