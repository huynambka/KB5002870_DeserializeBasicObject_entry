using System;
using System.Data;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E6D RID: 11885
	internal class ListViewListProviderInterface : ListPartInterfaceBase, IListProvider
	{
		// Token: 0x0601CBBA RID: 117690 RVA: 0x009CD1DC File Offset: 0x009CB3DC
		public void SetDataTable(DataTable dt)
		{
			this.dataTable = dt;
		}

		// Token: 0x17009515 RID: 38165
		// (get) Token: 0x0601CBBB RID: 117691 RVA: 0x009CD1E5 File Offset: 0x009CB3E5
		// (set) Token: 0x0601CBBC RID: 117692 RVA: 0x009CD1ED File Offset: 0x009CB3ED
		public string ListSchemaXml
		{
			get
			{
				return this._listSchemaXml;
			}
			set
			{
				this._listSchemaXml = value;
			}
		}

		// Token: 0x17009516 RID: 38166
		// (get) Token: 0x0601CBBD RID: 117693 RVA: 0x009CD1F6 File Offset: 0x009CB3F6
		// (set) Token: 0x0601CBBE RID: 117694 RVA: 0x009CD1FE File Offset: 0x009CB3FE
		public string ListDataXml
		{
			get
			{
				return this._listDataXml;
			}
			set
			{
				this._listDataXml = value;
			}
		}

		// Token: 0x140000B8 RID: 184
		// (add) Token: 0x0601CBBF RID: 117695 RVA: 0x009CD208 File Offset: 0x009CB408
		// (remove) Token: 0x0601CBC0 RID: 117696 RVA: 0x009CD240 File Offset: 0x009CB440
		public event ListProviderInitEventHandler ListProviderInit;

		// Token: 0x140000B9 RID: 185
		// (add) Token: 0x0601CBC1 RID: 117697 RVA: 0x009CD278 File Offset: 0x009CB478
		// (remove) Token: 0x0601CBC2 RID: 117698 RVA: 0x009CD2B0 File Offset: 0x009CB4B0
		public event ListReadyEventHandler ListReady;

		// Token: 0x140000BA RID: 186
		// (add) Token: 0x0601CBC3 RID: 117699 RVA: 0x009CD2E8 File Offset: 0x009CB4E8
		// (remove) Token: 0x0601CBC4 RID: 117700 RVA: 0x009CD320 File Offset: 0x009CB520
		public event PartialListReadyEventHandler PartialListReady;

		// Token: 0x0601CBC5 RID: 117701 RVA: 0x009CD358 File Offset: 0x009CB558
		public ListViewListProviderInterface(WebPart parentWebPart)
		{
			if (parentWebPart != null)
			{
				this.myParentWebPart = parentWebPart;
				base.InterfaceName = "ListViewListProvider_WPQ_";
				base.InterfaceType = "IListProvider";
				base.InterfaceParameter = "LISTCONNECT";
				base.MenuName = WebPartPageResource.GetString("ListProviderMenuName");
				base.Description = WebPartPageResource.GetString("ListProviderDescription");
				this.maxConnections = -1;
			}
		}

		// Token: 0x17009517 RID: 38167
		// (get) Token: 0x0601CBC6 RID: 117702 RVA: 0x009CD3C0 File Offset: 0x009CB5C0
		private ListProviderInitEventArgs InitArgs
		{
			get
			{
				if (this.listProviderInitArgs != null)
				{
					return this.listProviderInitArgs;
				}
				if (this.viewFieldsCache == null)
				{
					return null;
				}
				int num = this.viewFieldsCache.Count;
				int num2 = 0;
				if (num == 0)
				{
					return null;
				}
				foreach (object obj in this.viewFieldsCache)
				{
					string text = (string)obj;
					if (ListPartInterfaceBase.FieldShouldBeHidden(text))
					{
						num--;
					}
				}
				this.listProviderInitArgs = new ListProviderInitEventArgs();
				this.listProviderInitArgs.FieldList = new string[num];
				this.listProviderInitArgs.FieldDisplayList = new string[num];
				foreach (object obj2 in this.viewFieldsCache)
				{
					string text2 = (string)obj2;
					if (!ListPartInterfaceBase.FieldShouldBeHidden(text2))
					{
						SPField field = this.list.Fields.GetField(text2);
						this.listProviderInitArgs.FieldList[num2] = field.InternalName;
						this.listProviderInitArgs.FieldDisplayList[num2] = field.Title;
						num2++;
					}
				}
				return this.listProviderInitArgs;
			}
		}

		// Token: 0x0601CBC7 RID: 117703 RVA: 0x009CD514 File Offset: 0x009CB714
		public override InitEventArgs GetInitEventArgs()
		{
			return this.InitArgs;
		}

		// Token: 0x0601CBC8 RID: 117704 RVA: 0x009CD51C File Offset: 0x009CB71C
		public override void FireInitIfAppropriate()
		{
			if (base.ConnectionCount > 0 && base.RunAt == ConnectionRunAt.Server)
			{
				this.ListProviderInit(this, this.InitArgs);
			}
		}

		// Token: 0x0601CBC9 RID: 117705 RVA: 0x009CD544 File Offset: 0x009CB744
		public override void FireMainIfAppropriate()
		{
			if (base.ConnectionCount > 0 && base.RunAt == ConnectionRunAt.Server && !this.listReadyFired)
			{
				ListReadyEventArgs e = new ListReadyEventArgs();
				base.MatchViewToData(ref this.dataTable);
				e.List = this.dataTable;
				this.ListReady(this, e);
				this.listReadyFired = true;
			}
		}

		// Token: 0x04017F7D RID: 98173
		private string _listSchemaXml;

		// Token: 0x04017F7E RID: 98174
		private string _listDataXml;

		// Token: 0x04017F7F RID: 98175
		private DataTable dataTable;

		// Token: 0x04017F80 RID: 98176
		private bool listReadyFired;

		// Token: 0x04017F84 RID: 98180
		private ListProviderInitEventArgs listProviderInitArgs;
	}
}
