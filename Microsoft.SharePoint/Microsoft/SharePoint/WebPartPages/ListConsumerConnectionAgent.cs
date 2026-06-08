using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E64 RID: 11876
	internal sealed class ListConsumerConnectionAgent : ConnectionAgent, IConnector, IListProvider
	{
		// Token: 0x140000B1 RID: 177
		// (add) Token: 0x0601CAF1 RID: 117489 RVA: 0x009C9064 File Offset: 0x009C7264
		// (remove) Token: 0x0601CAF2 RID: 117490 RVA: 0x009C909C File Offset: 0x009C729C
		public event ListProviderInitEventHandler ListProviderInit;

		// Token: 0x140000B2 RID: 178
		// (add) Token: 0x0601CAF3 RID: 117491 RVA: 0x009C90D4 File Offset: 0x009C72D4
		// (remove) Token: 0x0601CAF4 RID: 117492 RVA: 0x009C910C File Offset: 0x009C730C
		public event ListReadyEventHandler ListReady;

		// Token: 0x140000B3 RID: 179
		// (add) Token: 0x0601CAF5 RID: 117493 RVA: 0x009C9144 File Offset: 0x009C7344
		// (remove) Token: 0x0601CAF6 RID: 117494 RVA: 0x009C917C File Offset: 0x009C737C
		public event PartialListReadyEventHandler PartialListReady;

		// Token: 0x0601CAF7 RID: 117495 RVA: 0x009C91B1 File Offset: 0x009C73B1
		public ListConsumerConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
			: base(spWebPart, interfaceProperties)
		{
			base.IsAspProvider = false;
		}

		// Token: 0x0601CAF8 RID: 117496 RVA: 0x009C91C2 File Offset: 0x009C73C2
		public ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.Server;
		}

		// Token: 0x0601CAF9 RID: 117497 RVA: 0x009C91C8 File Offset: 0x009C73C8
		public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
		{
			if (this.m_connectionAgentInterfaceProperties == null)
			{
				this.m_connectionAgentInterfaceProperties = new InterfaceProperties("ListProvider", "IListProvider", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
			}
			return this.m_connectionAgentInterfaceProperties;
		}

		// Token: 0x0601CAFA RID: 117498 RVA: 0x009C9206 File Offset: 0x009C7406
		public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
		}

		// Token: 0x0601CAFB RID: 117499 RVA: 0x009C9208 File Offset: 0x009C7408
		public void PartCommunicationInit()
		{
			if (this.m_aspProviderWebPart != null && this.ListProviderInit != null)
			{
				ListProviderInitEventArgs e = new ListProviderInitEventArgs();
				e.FieldList = this.m_fieldNames;
				e.FieldDisplayList = this.m_fieldDisplayNames;
				this.ListProviderInit(this, e);
			}
		}

		// Token: 0x0601CAFC RID: 117500 RVA: 0x009C9250 File Offset: 0x009C7450
		public void PartCommunicationMain()
		{
			this.m_partCommunicationMainCalled = true;
			if (this.m_aspProviderWebPart != null && this.m_gotData)
			{
				this.FireListEvent();
			}
		}

		// Token: 0x0601CAFD RID: 117501 RVA: 0x009C926F File Offset: 0x009C746F
		[ConnectionConsumer("Table", "Table")]
		public void SetConnectionInterface(IWebPartTable provider)
		{
			if (provider != null)
			{
				this.m_aspProviderWebPart = provider;
				this.m_schema = provider.Schema;
				this.TransformAspToSPTableSchema();
				provider.GetTableData(new TableCallback(this.SetTableData));
			}
		}

		// Token: 0x0601CAFE RID: 117502 RVA: 0x009C92A0 File Offset: 0x009C74A0
		private void SetTableData(ICollection tableData)
		{
			this.m_table.Clear();
			if (this.m_schema != null && this.m_schema.Count > 0 && tableData != null && tableData.Count > 0)
			{
				foreach (object obj in tableData)
				{
					DataRow dataRow = this.m_table.NewRow();
					for (int i = 0; i < this.m_schema.Count; i++)
					{
						dataRow[this.m_fieldNames[i]] = this.m_schema[i].GetValue(obj);
					}
					this.m_table.Rows.Add(dataRow);
				}
			}
			this.m_listReadyEventArgs = new ListReadyEventArgs();
			this.m_listReadyEventArgs.List = this.m_table;
			if (this.m_partCommunicationMainCalled)
			{
				this.FireListEvent();
			}
			this.m_gotData = true;
		}

		// Token: 0x0601CAFF RID: 117503 RVA: 0x009C93A8 File Offset: 0x009C75A8
		private void FireListEvent()
		{
			if (this.ListReady != null && !this.m_listReadyFired)
			{
				this.ListReady(this, this.m_listReadyEventArgs);
				this.m_listReadyFired = true;
			}
			PartialListReadyEventHandler partialListReady = this.PartialListReady;
		}

		// Token: 0x0601CB00 RID: 117504 RVA: 0x009C93DC File Offset: 0x009C75DC
		private void TransformAspToSPTableSchema()
		{
			if (this.m_schema != null && this.m_schema.Count > 0)
			{
				this.m_table = new DataTable();
				this.m_table.Locale = CultureInfo.InvariantCulture;
				this.m_fieldNames = new string[this.m_schema.Count];
				this.m_fieldDisplayNames = new string[this.m_schema.Count];
				for (int i = 0; i < this.m_schema.Count; i++)
				{
					this.m_fieldNames[i] = this.m_schema[i].Name;
					this.m_fieldDisplayNames[i] = this.m_schema[i].DisplayName;
					DataColumn dataColumn = new DataColumn();
					dataColumn.DataType = this.m_schema[i].PropertyType;
					dataColumn.ColumnName = this.m_fieldNames[i];
					dataColumn.Caption = this.m_fieldDisplayNames[i];
					this.m_table.Columns.Add(dataColumn);
				}
			}
		}

		// Token: 0x04017EEA RID: 98026
		private const string m_providerInterfaceName = "ListProvider";

		// Token: 0x04017EEE RID: 98030
		private InterfaceProperties m_connectionAgentInterfaceProperties;

		// Token: 0x04017EEF RID: 98031
		private string[] m_fieldNames;

		// Token: 0x04017EF0 RID: 98032
		private string[] m_fieldDisplayNames;

		// Token: 0x04017EF1 RID: 98033
		private ListReadyEventArgs m_listReadyEventArgs;

		// Token: 0x04017EF2 RID: 98034
		private DataTable m_table;

		// Token: 0x04017EF3 RID: 98035
		private PropertyDescriptorCollection m_schema;

		// Token: 0x04017EF4 RID: 98036
		private IWebPartTable m_aspProviderWebPart;

		// Token: 0x04017EF5 RID: 98037
		private bool m_listReadyFired;

		// Token: 0x04017EF6 RID: 98038
		private bool m_partCommunicationMainCalled;

		// Token: 0x04017EF7 RID: 98039
		private bool m_gotData;
	}
}
