using System;
using System.Data;
using System.Globalization;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E67 RID: 11879
	internal class ListFormRowProviderInterface : ListPartInterfaceBase, IRowProvider
	{
		// Token: 0x170094E8 RID: 38120
		// (get) Token: 0x0601CB29 RID: 117545 RVA: 0x009C9987 File Offset: 0x009C7B87
		// (set) Token: 0x0601CB2A RID: 117546 RVA: 0x009C998F File Offset: 0x009C7B8F
		public string RowSchemaXml
		{
			get
			{
				return this._rowSchemaXml;
			}
			set
			{
				this._rowSchemaXml = value;
			}
		}

		// Token: 0x170094E9 RID: 38121
		// (get) Token: 0x0601CB2B RID: 117547 RVA: 0x009C9998 File Offset: 0x009C7B98
		// (set) Token: 0x0601CB2C RID: 117548 RVA: 0x009C99A0 File Offset: 0x009C7BA0
		public string RowDataXml
		{
			get
			{
				return this._rowDataXml;
			}
			set
			{
				this._rowDataXml = value;
			}
		}

		// Token: 0x170094EA RID: 38122
		// (get) Token: 0x0601CB2D RID: 117549 RVA: 0x009C99A9 File Offset: 0x009C7BA9
		// (set) Token: 0x0601CB2E RID: 117550 RVA: 0x009C99B1 File Offset: 0x009C7BB1
		public SPContext ItemContext
		{
			get
			{
				return this._itemContext;
			}
			set
			{
				this._itemContext = value;
			}
		}

		// Token: 0x0601CB2F RID: 117551 RVA: 0x009C99BA File Offset: 0x009C7BBA
		public void SetDataTable(DataTable dt)
		{
			this.dataTable = dt;
		}

		// Token: 0x140000B4 RID: 180
		// (add) Token: 0x0601CB30 RID: 117552 RVA: 0x009C99C4 File Offset: 0x009C7BC4
		// (remove) Token: 0x0601CB31 RID: 117553 RVA: 0x009C99FC File Offset: 0x009C7BFC
		public event RowProviderInitEventHandler RowProviderInit;

		// Token: 0x140000B5 RID: 181
		// (add) Token: 0x0601CB32 RID: 117554 RVA: 0x009C9A34 File Offset: 0x009C7C34
		// (remove) Token: 0x0601CB33 RID: 117555 RVA: 0x009C9A6C File Offset: 0x009C7C6C
		public event RowReadyEventHandler RowReady;

		// Token: 0x0601CB34 RID: 117556 RVA: 0x009C9AA4 File Offset: 0x009C7CA4
		public ListFormRowProviderInterface(WebPart parentWebPart)
		{
			if (parentWebPart != null)
			{
				this.myParentWebPart = parentWebPart;
				base.InterfaceName = "ListFormRowProvider_WPQ_";
				base.InterfaceType = "IRowProvider";
				base.InterfaceParameter = "ROWCONNECT";
				base.MenuName = WebPartPageResource.GetString("RowProviderMenuName");
				base.Description = WebPartPageResource.GetString("RowProviderDescription");
				this.maxConnections = -1;
			}
		}

		// Token: 0x170094EB RID: 38123
		// (get) Token: 0x0601CB35 RID: 117557 RVA: 0x009C9B0C File Offset: 0x009C7D0C
		private RowProviderInitEventArgs InitArgs
		{
			get
			{
				if (this.rowProviderInitArgs != null)
				{
					return this.rowProviderInitArgs;
				}
				int num = this.ItemContext.Fields.Count;
				int num2 = 0;
				if (num == 0)
				{
					return null;
				}
				this.rowProviderInitArgs = new RowProviderInitEventArgs();
				foreach (object obj in this.ItemContext.Fields)
				{
					SPField spfield = (SPField)obj;
					if (spfield.InternalName == "ID")
					{
						this.m_idFieldFound = true;
						break;
					}
				}
				if (!this.m_idFieldFound)
				{
					num++;
				}
				this.rowProviderInitArgs.FieldList = new string[num];
				this.rowProviderInitArgs.FieldDisplayList = new string[num];
				if (!this.m_idFieldFound)
				{
					this.rowProviderInitArgs.FieldList[num2] = "ID";
					this.rowProviderInitArgs.FieldDisplayList[num2] = "ID";
					num2++;
				}
				foreach (object obj2 in this.ItemContext.Fields)
				{
					SPField spfield2 = (SPField)obj2;
					this.rowProviderInitArgs.FieldList[num2] = spfield2.InternalName;
					this.rowProviderInitArgs.FieldDisplayList[num2] = spfield2.Title;
					num2++;
				}
				return this.rowProviderInitArgs;
			}
		}

		// Token: 0x0601CB36 RID: 117558 RVA: 0x009C9C94 File Offset: 0x009C7E94
		public override InitEventArgs GetInitEventArgs()
		{
			return this.InitArgs;
		}

		// Token: 0x0601CB37 RID: 117559 RVA: 0x009C9C9C File Offset: 0x009C7E9C
		public override void FireInitIfAppropriate()
		{
			if (base.ConnectionCount > 0 && base.RunAt == ConnectionRunAt.Server)
			{
				this.RowProviderInit(this, this.InitArgs);
			}
		}

		// Token: 0x0601CB38 RID: 117560 RVA: 0x009C9CC4 File Offset: 0x009C7EC4
		public override void FireMainIfAppropriate()
		{
			if (base.ConnectionCount > 0 && base.RunAt == ConnectionRunAt.Server && !this.rowReadyFired)
			{
				RowReadyEventArgs e = new RowReadyEventArgs();
				e.SelectionStatus = "Standard";
				e.Rows = new DataRow[1];
				DataTable dataTable = new DataTable();
				dataTable.Locale = CultureInfo.InvariantCulture;
				if (!this.m_idFieldFound)
				{
					DataColumn dataColumn = new DataColumn("ID");
					dataTable.Columns.Add(dataColumn);
				}
				for (int i = 0; i < this.ItemContext.Fields.Count; i++)
				{
					DataColumn dataColumn2 = new DataColumn(this.ItemContext.Fields[i].InternalName);
					dataTable.Columns.Add(dataColumn2);
				}
				DataRow dataRow = dataTable.NewRow();
				int num = 0;
				if (!this.m_idFieldFound)
				{
					dataRow[num] = this.ItemContext.ItemId;
					num++;
				}
				foreach (object obj in this.ItemContext.Fields)
				{
					SPField spfield = (SPField)obj;
					Guid id = spfield.Id;
					dataRow[num] = this.ItemContext.ListItem[id];
					num++;
				}
				e.Rows[0] = dataRow;
				this.RowReady(this, e);
				this.rowReadyFired = true;
			}
		}

		// Token: 0x04017F0F RID: 98063
		private string _rowSchemaXml;

		// Token: 0x04017F10 RID: 98064
		private string _rowDataXml;

		// Token: 0x04017F11 RID: 98065
		private SPContext _itemContext;

		// Token: 0x04017F12 RID: 98066
		private DataTable dataTable;

		// Token: 0x04017F13 RID: 98067
		private bool rowReadyFired;

		// Token: 0x04017F16 RID: 98070
		private bool m_idFieldFound;

		// Token: 0x04017F17 RID: 98071
		private RowProviderInitEventArgs rowProviderInitArgs;
	}
}
