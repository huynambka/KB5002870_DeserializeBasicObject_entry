using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E65 RID: 11877
	internal sealed class ListProviderConnectionAgent : ConnectionAgent, IConnector, IListConsumer, IWebPartTable
	{
		// Token: 0x0601CB01 RID: 117505 RVA: 0x009C94E4 File Offset: 0x009C76E4
		public ListProviderConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
			: base(spWebPart, interfaceProperties)
		{
			base.IsAspProvider = true;
			this.m_callbacks = new ArrayList();
		}

		// Token: 0x0601CB02 RID: 117506 RVA: 0x009C9500 File Offset: 0x009C7700
		public ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.Server;
		}

		// Token: 0x0601CB03 RID: 117507 RVA: 0x009C9504 File Offset: 0x009C7704
		public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
		{
			if (this.m_connectionAgentInterfaceProperties == null)
			{
				this.m_connectionAgentInterfaceProperties = new InterfaceProperties("ListConsumer", "IListConsumer", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
			}
			return this.m_connectionAgentInterfaceProperties;
		}

		// Token: 0x0601CB04 RID: 117508 RVA: 0x009C9542 File Offset: 0x009C7742
		public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
		}

		// Token: 0x0601CB05 RID: 117509 RVA: 0x009C9544 File Offset: 0x009C7744
		public void PartCommunicationInit()
		{
		}

		// Token: 0x0601CB06 RID: 117510 RVA: 0x009C9546 File Offset: 0x009C7746
		public void PartCommunicationMain()
		{
		}

		// Token: 0x0601CB07 RID: 117511 RVA: 0x009C9548 File Offset: 0x009C7748
		public void ListProviderInit(object sender, ListProviderInitEventArgs ListProviderInitEventArgs)
		{
			if (ListProviderInitEventArgs != null)
			{
				this.m_listNames = ListProviderInitEventArgs.FieldList;
				this.m_listDisplayNames = ListProviderInitEventArgs.FieldDisplayList;
				SPWebPartConnection.CreateSchemaAndTableFromStringArrays(this.m_listNames, this.m_listDisplayNames, null, out this.m_schema, out this.m_table);
				this.m_partialTable = this.m_table.Clone();
			}
		}

		// Token: 0x0601CB08 RID: 117512 RVA: 0x009C95A0 File Offset: 0x009C77A0
		public void ListReady(object sender, ListReadyEventArgs listReadyEventArgs)
		{
			this.m_listReadyCalled = true;
			if (!this.m_partialListReadyCalled)
			{
				if (listReadyEventArgs != null)
				{
					DataTable list = listReadyEventArgs.List;
					this.CopyDataTableValues(list, this.m_table);
				}
				if (this.m_table != null && this.m_table.Rows.Count > 0)
				{
					this.m_tableData = this.m_table.DefaultView;
				}
				if (this.m_callbacks != null)
				{
					foreach (object obj in this.m_callbacks)
					{
						TableCallback tableCallback = (TableCallback)obj;
						tableCallback(this.m_tableData);
					}
					this.m_callbacks.Clear();
				}
			}
		}

		// Token: 0x0601CB09 RID: 117513 RVA: 0x009C9668 File Offset: 0x009C7868
		public void PartialListReady(object sender, PartialListReadyEventArgs partialListReadyEventArgs)
		{
			this.m_partialListReadyCalled = true;
			if (!this.m_listReadyCalled)
			{
				if (partialListReadyEventArgs != null)
				{
					DataTable list = partialListReadyEventArgs.List;
					this.CopyDataTableValues(list, this.m_table);
				}
				if (this.m_table != null && this.m_table.Rows.Count > 0)
				{
					this.m_tableData = this.m_table.DefaultView;
				}
				if (this.m_callbacks != null)
				{
					foreach (object obj in this.m_callbacks)
					{
						TableCallback tableCallback = (TableCallback)obj;
						tableCallback(this.m_tableData);
					}
					this.m_callbacks.Clear();
				}
			}
		}

		// Token: 0x0601CB0A RID: 117514 RVA: 0x009C9730 File Offset: 0x009C7930
		private void CopyDataTableValues(DataTable source, DataTable destination)
		{
			if (destination != null)
			{
				destination.Clear();
				if (source != null)
				{
					int count = source.Rows.Count;
					int count2 = source.Columns.Count;
					for (int i = 0; i < count; i++)
					{
						DataRow dataRow = destination.NewRow();
						for (int j = 0; j < count2; j++)
						{
							dataRow[source.Columns[j].ColumnName] = source.Rows[i][j];
						}
						destination.Rows.Add(dataRow);
					}
				}
			}
		}

		// Token: 0x0601CB0B RID: 117515 RVA: 0x009C97BB File Offset: 0x009C79BB
		[ConnectionProvider("Table", "Table")]
		public IWebPartTable GetConnectionInterface()
		{
			return this;
		}

		// Token: 0x0601CB0C RID: 117516 RVA: 0x009C97BE File Offset: 0x009C79BE
		void IWebPartTable.GetTableData(TableCallback callback)
		{
			if (this.m_listReadyCalled || this.m_partialListReadyCalled)
			{
				callback(this.m_tableData);
				return;
			}
			this.m_callbacks.Add(callback);
		}

		// Token: 0x170094DD RID: 38109
		// (get) Token: 0x0601CB0D RID: 117517 RVA: 0x009C97EA File Offset: 0x009C79EA
		PropertyDescriptorCollection IWebPartTable.Schema
		{
			get
			{
				return this.m_schema;
			}
		}

		// Token: 0x04017EF8 RID: 98040
		private const string m_consumerInterfaceName = "ListConsumer";

		// Token: 0x04017EF9 RID: 98041
		private InterfaceProperties m_connectionAgentInterfaceProperties;

		// Token: 0x04017EFA RID: 98042
		private string[] m_listNames;

		// Token: 0x04017EFB RID: 98043
		private string[] m_listDisplayNames;

		// Token: 0x04017EFC RID: 98044
		private DataTable m_table;

		// Token: 0x04017EFD RID: 98045
		private DataTable m_partialTable;

		// Token: 0x04017EFE RID: 98046
		private PropertyDescriptorCollection m_schema;

		// Token: 0x04017EFF RID: 98047
		private DataView m_tableData;

		// Token: 0x04017F00 RID: 98048
		private ArrayList m_callbacks;

		// Token: 0x04017F01 RID: 98049
		private bool m_listReadyCalled;

		// Token: 0x04017F02 RID: 98050
		private bool m_partialListReadyCalled;
	}
}
