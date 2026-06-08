using System;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

internal class ListViewFilterConsumerInterface : ListPartInterfaceBase, IFilterConsumer
{
	internal const string ListViewConsumerName = "ListViewFilterConsumer_WPQ_";

	private bool gotFilter;

	private FilterConsumerInitEventArgs filterConsumerInitArgs;

	public bool GotFilter => gotFilter;

	private FilterConsumerInitEventArgs InitArgs
	{
		get
		{
			if (filterConsumerInitArgs != null)
			{
				return filterConsumerInitArgs;
			}
			int num = viewFieldsCache.Count;
			int num2 = 0;
			foreach (string item in viewFieldsCache)
			{
				SPField field = list.Fields.GetField(item);
				if (CannotFilterOnField(field) || ListPartInterfaceBase.FieldShouldBeHidden(item))
				{
					num--;
				}
			}
			if (num > 0)
			{
				filterConsumerInitArgs = new FilterConsumerInitEventArgs();
				filterConsumerInitArgs.FieldList = new string[num];
				filterConsumerInitArgs.FieldDisplayList = new string[num];
				foreach (string item2 in viewFieldsCache)
				{
					SPField field2 = list.Fields.GetField(item2);
					if (!CannotFilterOnField(field2) && !ListPartInterfaceBase.FieldShouldBeHidden(item2))
					{
						filterConsumerInitArgs.FieldList[num2] = field2.InternalName;
						filterConsumerInitArgs.FieldDisplayList[num2] = field2.Title;
						num2++;
					}
				}
			}
			return filterConsumerInitArgs;
		}
	}

	public event FilterConsumerInitEventHandler FilterConsumerInit;

	public void SetFilter(object sender, SetFilterEventArgs setFilterArgs)
	{
		gotFilter = true;
		((ListViewWebPart)myParentWebPart).ConnectionFilterString = setFilterArgs.FilterExpression;
	}

	public void ClearFilter(object sender, EventArgs e)
	{
		gotFilter = true;
		((ListViewWebPart)myParentWebPart).ConnectionFilterString = string.Empty;
	}

	public void NoFilter(object sender, EventArgs e)
	{
		gotFilter = true;
		((ListViewWebPart)myParentWebPart).ConnectionFilterString = string.Empty;
	}

	public ListViewFilterConsumerInterface(WebPart parentWebPart)
	{
		if (parentWebPart != null)
		{
			myParentWebPart = parentWebPart;
			base.InterfaceName = "ListViewFilterConsumer_WPQ_";
			base.InterfaceType = "IFilterConsumer";
			base.InterfaceParameter = "FILTERCONNECT";
			base.MenuName = WebPartPageResource.GetString("FilterConsumerMenuName");
			base.Description = WebPartPageResource.GetString("FilterConsumerDescription");
			maxConnections = 1;
		}
	}

	public override InitEventArgs GetInitEventArgs()
	{
		return InitArgs;
	}

	public override void FireInitIfAppropriate()
	{
		if (base.ConnectionCount > 0)
		{
			this.FilterConsumerInit(this, InitArgs);
		}
	}

	private bool CannotFilterOnField(SPField field)
	{
		return field is SPFieldUrl || field is SPFieldMultiLineText || field is SPFieldMultiColumn || !field.Filterable;
	}
}
