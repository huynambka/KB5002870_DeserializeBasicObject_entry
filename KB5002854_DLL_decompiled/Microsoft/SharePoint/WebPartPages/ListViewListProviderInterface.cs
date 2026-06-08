using System.Data;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

internal class ListViewListProviderInterface : ListPartInterfaceBase, IListProvider
{
	private string _listSchemaXml;

	private string _listDataXml;

	private DataTable dataTable;

	private bool listReadyFired;

	private ListProviderInitEventArgs listProviderInitArgs;

	public string ListSchemaXml
	{
		get
		{
			return _listSchemaXml;
		}
		set
		{
			_listSchemaXml = value;
		}
	}

	public string ListDataXml
	{
		get
		{
			return _listDataXml;
		}
		set
		{
			_listDataXml = value;
		}
	}

	private ListProviderInitEventArgs InitArgs
	{
		get
		{
			if (listProviderInitArgs != null)
			{
				return listProviderInitArgs;
			}
			if (viewFieldsCache == null)
			{
				return null;
			}
			int num = viewFieldsCache.Count;
			int num2 = 0;
			if (num == 0)
			{
				return null;
			}
			foreach (string item in viewFieldsCache)
			{
				if (ListPartInterfaceBase.FieldShouldBeHidden(item))
				{
					num--;
				}
			}
			listProviderInitArgs = new ListProviderInitEventArgs();
			listProviderInitArgs.FieldList = new string[num];
			listProviderInitArgs.FieldDisplayList = new string[num];
			foreach (string item2 in viewFieldsCache)
			{
				if (!ListPartInterfaceBase.FieldShouldBeHidden(item2))
				{
					SPField field = list.Fields.GetField(item2);
					listProviderInitArgs.FieldList[num2] = field.InternalName;
					listProviderInitArgs.FieldDisplayList[num2] = field.Title;
					num2++;
				}
			}
			return listProviderInitArgs;
		}
	}

	public event ListProviderInitEventHandler ListProviderInit;

	public event ListReadyEventHandler ListReady;

	public event PartialListReadyEventHandler PartialListReady;

	public void SetDataTable(DataTable dt)
	{
		dataTable = dt;
	}

	public ListViewListProviderInterface(WebPart parentWebPart)
	{
		if (parentWebPart != null)
		{
			myParentWebPart = parentWebPart;
			base.InterfaceName = "ListViewListProvider_WPQ_";
			base.InterfaceType = "IListProvider";
			base.InterfaceParameter = "LISTCONNECT";
			base.MenuName = WebPartPageResource.GetString("ListProviderMenuName");
			base.Description = WebPartPageResource.GetString("ListProviderDescription");
			maxConnections = -1;
		}
	}

	public override InitEventArgs GetInitEventArgs()
	{
		return InitArgs;
	}

	public override void FireInitIfAppropriate()
	{
		if (base.ConnectionCount > 0 && base.RunAt == ConnectionRunAt.Server)
		{
			this.ListProviderInit(this, InitArgs);
		}
	}

	public override void FireMainIfAppropriate()
	{
		if (base.ConnectionCount > 0 && base.RunAt == ConnectionRunAt.Server && !listReadyFired)
		{
			ListReadyEventArgs e = new ListReadyEventArgs();
			MatchViewToData(ref dataTable);
			e.List = dataTable;
			this.ListReady(this, e);
			listReadyFired = true;
		}
	}
}
