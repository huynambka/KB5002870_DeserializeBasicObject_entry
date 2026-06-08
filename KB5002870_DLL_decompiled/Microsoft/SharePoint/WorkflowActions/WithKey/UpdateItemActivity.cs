using System;
using System.Collections;
using System.Drawing;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions.WithKey;

[ActivityToolboxDisplay("VSTTSharePointItem", true)]
[ActivityValidator(typeof(UpdateItemActivityValidator))]
[ToolboxBitmap(typeof(UpdateItemActivity), "Resources.UpdateItemActivity.bmp")]
public class UpdateItemActivity : WaitForDocumentUnlockActivity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(UpdateItemActivity));

	public static DependencyProperty ListIdProperty = DependencyProperty.Register("ListId", typeof(string), typeof(UpdateItemActivity));

	public static DependencyProperty ListItemProperty = DependencyProperty.Register("ListItem", typeof(SPItemKey), typeof(UpdateItemActivity));

	public static DependencyProperty ItemPropertiesProperty = DependencyProperty.Register("ItemProperties", typeof(Hashtable), typeof(UpdateItemActivity));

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

	[SRDescription("UpdateItemListIdDesc")]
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

	[SRDescription("UpdateListItemDesc")]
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

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext provider)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		if (null == provider)
		{
			throw new ArgumentNullException("provider");
		}
		Guid listGuid = Helper.GetListGuid(__Context, ListId);
		Initialize(__Context, listGuid, ListItem);
		SPList val = __Context.Web.Lists[listGuid];
		if (val.HasExternalDataSource)
		{
			SPServiceContextNoHttpScope val2 = new SPServiceContextNoHttpScope(SPServiceContext.GetContext(val.ParentWeb.Site));
			ActivityExecutionStatus result;
			try
			{
				if (!BdcClientUtil.CheckSupportedAuthConfiguration(val.DataSource.LobSystemInstance))
				{
					ULS.SendTraceTag(1731604588u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Workflow, (ULSTraceLevel)50, "The security configuration of the LobSystemInstance does not permit running a workflow activity. Use Secure Store credentials for this LobSystemInstance to enable this scenario.");
					throw new NotSupportedException();
				}
				result = base.Execute(provider);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			return result;
		}
		return base.Execute(provider);
	}

	protected override void DoUpdate(ActivityExecutionContext provider)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Invalid comparison between Unknown and I4
		if (null == provider)
		{
			throw new ArgumentNullException("provider");
		}
		IListItemService val = (IListItemService)provider.GetService(typeof(IListItemService));
		if (val == null)
		{
			throw new InvalidOperationException();
		}
		Guid listGuid = Helper.GetListGuid(__Context, ListId);
		SPItemKey listItem = ListItem;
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
		if (__Context == null || null == hashtable)
		{
			return;
		}
		SPWeb web = __Context.Web;
		if (null != web)
		{
			SPList val2 = web.Lists[listGuid];
			IDictionaryEnumerator enumerator = hashtable.GetEnumerator();
			while (enumerator.MoveNext())
			{
				string fieldname = enumerator.Key as string;
				__Context.CacheFieldValue(val2, listItem, fieldname, enumerator.Value);
			}
			if (val2.HasExternalDataSource)
			{
				base.UserData[typeof(PersistOnCloseAttribute)] = true;
			}
		}
	}
}
