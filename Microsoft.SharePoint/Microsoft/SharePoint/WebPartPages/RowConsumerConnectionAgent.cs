using System;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EB9 RID: 11961
	internal sealed class RowConsumerConnectionAgent : ConnectionAgent, IConnector, IRowProvider
	{
		// Token: 0x140000C6 RID: 198
		// (add) Token: 0x0601CED5 RID: 118485 RVA: 0x009E3CE0 File Offset: 0x009E1EE0
		// (remove) Token: 0x0601CED6 RID: 118486 RVA: 0x009E3D18 File Offset: 0x009E1F18
		public event RowProviderInitEventHandler RowProviderInit;

		// Token: 0x140000C7 RID: 199
		// (add) Token: 0x0601CED7 RID: 118487 RVA: 0x009E3D50 File Offset: 0x009E1F50
		// (remove) Token: 0x0601CED8 RID: 118488 RVA: 0x009E3D88 File Offset: 0x009E1F88
		public event RowReadyEventHandler RowReady;

		// Token: 0x0601CED9 RID: 118489 RVA: 0x009E3DBD File Offset: 0x009E1FBD
		public RowConsumerConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
			: base(spWebPart, interfaceProperties)
		{
			base.IsAspProvider = false;
		}

		// Token: 0x0601CEDA RID: 118490 RVA: 0x009E3DCE File Offset: 0x009E1FCE
		public ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.Server;
		}

		// Token: 0x0601CEDB RID: 118491 RVA: 0x009E3DD4 File Offset: 0x009E1FD4
		public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
		{
			if (this.m_connectionAgentInterfaceProperties == null)
			{
				this.m_connectionAgentInterfaceProperties = new InterfaceProperties("RowProvider", "IRowProvider", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
			}
			return this.m_connectionAgentInterfaceProperties;
		}

		// Token: 0x0601CEDC RID: 118492 RVA: 0x009E3E12 File Offset: 0x009E2012
		public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
		}

		// Token: 0x0601CEDD RID: 118493 RVA: 0x009E3E14 File Offset: 0x009E2014
		public void PartCommunicationInit()
		{
			if (this.m_aspProviderWebPart != null && this.RowProviderInit != null)
			{
				RowProviderInitEventArgs e = new RowProviderInitEventArgs();
				e.FieldList = this.m_fieldNames;
				e.FieldDisplayList = this.m_fieldDisplayNames;
				this.RowProviderInit(this, e);
			}
		}

		// Token: 0x0601CEDE RID: 118494 RVA: 0x009E3E5C File Offset: 0x009E205C
		public void PartCommunicationMain()
		{
			this.m_partCommunicationMainCalled = true;
			if (this.m_aspProviderWebPart != null && this.m_gotData)
			{
				this.FireRowEvent();
			}
		}

		// Token: 0x0601CEDF RID: 118495 RVA: 0x009E3E7B File Offset: 0x009E207B
		[ConnectionConsumer("Row", "Row")]
		public void SetConnectionInterface(IWebPartRow provider)
		{
			if (provider != null)
			{
				this.m_aspProviderWebPart = provider;
				this.m_schema = provider.Schema;
				this.TransformAspToSPRowSchema();
				provider.GetRowData(new RowCallback(this.SetRowData));
			}
		}

		// Token: 0x0601CEE0 RID: 118496 RVA: 0x009E3EAC File Offset: 0x009E20AC
		private void SetRowData(object rowData)
		{
			DataRow[] array = new DataRow[1];
			string text = string.Empty;
			this.m_table.Clear();
			if (this.m_schema != null && this.m_schema.Count > 0 && rowData != null)
			{
				DataRow dataRow = this.m_table.NewRow();
				for (int i = 0; i < this.m_schema.Count; i++)
				{
					dataRow[this.m_fieldNames[i]] = this.m_schema[i].GetValue(rowData);
				}
				this.m_table.Rows.Add(dataRow);
				array[0] = this.m_table.Rows[0];
				text = "Standard";
			}
			else
			{
				text = "None";
			}
			this.m_rowReadyEventArgs = new RowReadyEventArgs();
			this.m_rowReadyEventArgs.Rows = array;
			this.m_rowReadyEventArgs.SelectionStatus = text;
			if (this.m_partCommunicationMainCalled)
			{
				this.FireRowEvent();
			}
			this.m_gotData = true;
		}

		// Token: 0x0601CEE1 RID: 118497 RVA: 0x009E3F9A File Offset: 0x009E219A
		private void FireRowEvent()
		{
			if (this.RowReady != null && !this.m_rowReadyFired)
			{
				this.RowReady(this, this.m_rowReadyEventArgs);
				this.m_rowReadyFired = true;
			}
		}

		// Token: 0x0601CEE2 RID: 118498 RVA: 0x009E3FC8 File Offset: 0x009E21C8
		private void TransformAspToSPRowSchema()
		{
			if (this.m_schema != null && this.m_schema.Count > 0)
			{
				this.m_table = new DataTable();
				this.m_table.Locale = CultureInfo.InvariantCulture;
				this.m_fieldNames = new string[this.m_schema.Count];
				this.m_fieldDisplayNames = new string[this.m_schema.Count];
				int count = this.m_schema.Count;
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

		// Token: 0x0401814D RID: 98637
		private const string m_providerInterfaceName = "RowProvider";

		// Token: 0x04018150 RID: 98640
		private InterfaceProperties m_connectionAgentInterfaceProperties;

		// Token: 0x04018151 RID: 98641
		private string[] m_fieldNames;

		// Token: 0x04018152 RID: 98642
		private string[] m_fieldDisplayNames;

		// Token: 0x04018153 RID: 98643
		private RowReadyEventArgs m_rowReadyEventArgs;

		// Token: 0x04018154 RID: 98644
		private DataTable m_table;

		// Token: 0x04018155 RID: 98645
		private PropertyDescriptorCollection m_schema;

		// Token: 0x04018156 RID: 98646
		private IWebPartRow m_aspProviderWebPart;

		// Token: 0x04018157 RID: 98647
		private bool m_rowReadyFired;

		// Token: 0x04018158 RID: 98648
		private bool m_partCommunicationMainCalled;

		// Token: 0x04018159 RID: 98649
		private bool m_gotData;
	}
}
