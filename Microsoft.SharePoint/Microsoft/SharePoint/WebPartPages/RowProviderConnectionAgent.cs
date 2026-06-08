using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EBA RID: 11962
	internal sealed class RowProviderConnectionAgent : ConnectionAgent, IConnector, IRowConsumer, IWebPartRow
	{
		// Token: 0x0601CEE3 RID: 118499 RVA: 0x009E40DC File Offset: 0x009E22DC
		public RowProviderConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
			: base(spWebPart, interfaceProperties)
		{
			base.IsAspProvider = true;
			this.m_callbacks = new ArrayList();
		}

		// Token: 0x0601CEE4 RID: 118500 RVA: 0x009E4103 File Offset: 0x009E2303
		public ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.Server;
		}

		// Token: 0x0601CEE5 RID: 118501 RVA: 0x009E4108 File Offset: 0x009E2308
		public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
		{
			if (this.m_connectionAgentInterfaceProperties == null)
			{
				this.m_connectionAgentInterfaceProperties = new InterfaceProperties("RowConsumer", "IRowConsumer", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
			}
			return this.m_connectionAgentInterfaceProperties;
		}

		// Token: 0x0601CEE6 RID: 118502 RVA: 0x009E4146 File Offset: 0x009E2346
		public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
		}

		// Token: 0x0601CEE7 RID: 118503 RVA: 0x009E4148 File Offset: 0x009E2348
		public void PartCommunicationInit()
		{
		}

		// Token: 0x0601CEE8 RID: 118504 RVA: 0x009E414A File Offset: 0x009E234A
		public void PartCommunicationMain()
		{
		}

		// Token: 0x0601CEE9 RID: 118505 RVA: 0x009E414C File Offset: 0x009E234C
		public void RowProviderInit(object sender, RowProviderInitEventArgs RowProviderInitEventArgs)
		{
			if (RowProviderInitEventArgs != null)
			{
				this.m_rowNames = RowProviderInitEventArgs.FieldList;
				this.m_rowDisplayNames = RowProviderInitEventArgs.FieldDisplayList;
				SPWebPartConnection.CreateSchemaAndTableFromStringArrays(this.m_rowNames, this.m_rowDisplayNames, null, out this.m_schema, out this.m_table);
			}
		}

		// Token: 0x0601CEEA RID: 118506 RVA: 0x009E4188 File Offset: 0x009E2388
		public void RowReady(object sender, RowReadyEventArgs rowReadyEventArgs)
		{
			this.m_rowReadyCalled = true;
			if (rowReadyEventArgs != null && rowReadyEventArgs.Rows != null && rowReadyEventArgs.Rows.Length >= 1)
			{
				this.m_selectionStatus = rowReadyEventArgs.SelectionStatus;
				if (this.m_selectionStatus == "Standard" && this.m_rowNames != null && this.m_rowNames.Length > 0)
				{
					this.m_table.Clear();
					DataRow dataRow = this.m_table.NewRow();
					for (int i = 0; i < this.m_rowNames.Length; i++)
					{
						dataRow[i] = rowReadyEventArgs.Rows[0][i];
					}
					this.m_table.Rows.Add(dataRow);
					this.m_rowView = this.m_table.DefaultView[0];
				}
			}
			if (this.m_callbacks != null)
			{
				foreach (object obj in this.m_callbacks)
				{
					RowCallback rowCallback = (RowCallback)obj;
					rowCallback(this.m_rowView);
				}
				this.m_callbacks.Clear();
			}
		}

		// Token: 0x0601CEEB RID: 118507 RVA: 0x009E42BC File Offset: 0x009E24BC
		[ConnectionProvider("Row", "Row")]
		public IWebPartRow GetConnectionInterface()
		{
			return this;
		}

		// Token: 0x0601CEEC RID: 118508 RVA: 0x009E42BF File Offset: 0x009E24BF
		void IWebPartRow.GetRowData(RowCallback callback)
		{
			if (this.m_rowReadyCalled)
			{
				callback(this.m_rowView);
				return;
			}
			this.m_callbacks.Add(callback);
		}

		// Token: 0x170095BC RID: 38332
		// (get) Token: 0x0601CEED RID: 118509 RVA: 0x009E42E3 File Offset: 0x009E24E3
		PropertyDescriptorCollection IWebPartRow.Schema
		{
			get
			{
				return this.m_schema;
			}
		}

		// Token: 0x0401815A RID: 98650
		private const string m_consumerInterfaceName = "RowConsumer";

		// Token: 0x0401815B RID: 98651
		private InterfaceProperties m_connectionAgentInterfaceProperties;

		// Token: 0x0401815C RID: 98652
		private DataTable m_table;

		// Token: 0x0401815D RID: 98653
		private string[] m_rowNames;

		// Token: 0x0401815E RID: 98654
		private string[] m_rowDisplayNames;

		// Token: 0x0401815F RID: 98655
		private string m_selectionStatus = string.Empty;

		// Token: 0x04018160 RID: 98656
		private DataRowView m_rowView;

		// Token: 0x04018161 RID: 98657
		private PropertyDescriptorCollection m_schema;

		// Token: 0x04018162 RID: 98658
		private ArrayList m_callbacks;

		// Token: 0x04018163 RID: 98659
		private bool m_rowReadyCalled;
	}
}
