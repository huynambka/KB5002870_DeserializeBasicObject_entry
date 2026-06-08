using System;
using System.Collections;
using System.ComponentModel;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D72 RID: 11634
	internal sealed class CellProviderConnectionAgent : ConnectionAgent, IConnector, ICellConsumer, IWebPartField
	{
		// Token: 0x1400008F RID: 143
		// (add) Token: 0x0601C31E RID: 115486 RVA: 0x0099AF28 File Offset: 0x00999128
		// (remove) Token: 0x0601C31F RID: 115487 RVA: 0x0099AF60 File Offset: 0x00999160
		public event CellConsumerInitEventHandler CellConsumerInit;

		// Token: 0x0601C320 RID: 115488 RVA: 0x0099AF95 File Offset: 0x00999195
		public CellProviderConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
			: base(spWebPart, interfaceProperties)
		{
			base.IsAspProvider = true;
			this.m_callbacks = new ArrayList();
		}

		// Token: 0x0601C321 RID: 115489 RVA: 0x0099AFC7 File Offset: 0x009991C7
		public ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.Server;
		}

		// Token: 0x0601C322 RID: 115490 RVA: 0x0099AFCC File Offset: 0x009991CC
		public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
		{
			if (this.m_connectionAgentInterfaceProperties == null)
			{
				this.m_connectionAgentInterfaceProperties = new InterfaceProperties("CellConsumer", "ICellConsumer", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
			}
			return this.m_connectionAgentInterfaceProperties;
		}

		// Token: 0x0601C323 RID: 115491 RVA: 0x0099B00A File Offset: 0x0099920A
		public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
		}

		// Token: 0x0601C324 RID: 115492 RVA: 0x0099B00C File Offset: 0x0099920C
		public void PartCommunicationInit()
		{
			if (this.CellConsumerInit != null)
			{
				CellConsumerInitEventArgs e = new CellConsumerInitEventArgs();
				e.FieldName = string.Empty;
				e.FieldDisplayName = string.Empty;
				this.CellConsumerInit(this, e);
			}
		}

		// Token: 0x0601C325 RID: 115493 RVA: 0x0099B04A File Offset: 0x0099924A
		public void PartCommunicationMain()
		{
		}

		// Token: 0x0601C326 RID: 115494 RVA: 0x0099B04C File Offset: 0x0099924C
		public void CellProviderInit(object sender, CellProviderInitEventArgs cellProviderInitEventArgs)
		{
			if (cellProviderInitEventArgs != null)
			{
				this.m_fieldName = cellProviderInitEventArgs.FieldName;
				this.m_fieldDisplayName = cellProviderInitEventArgs.FieldDisplayName;
				this.m_schema = this.TransformSPToAspCellSchema(this.m_fieldName, this.m_fieldDisplayName);
			}
		}

		// Token: 0x0601C327 RID: 115495 RVA: 0x0099B084 File Offset: 0x00999284
		public void CellReady(object sender, CellReadyEventArgs cellReadyEventArgs)
		{
			this.m_cellReadyCalled = true;
			if (cellReadyEventArgs.Cell != null)
			{
				this.m_fieldValue = cellReadyEventArgs.Cell;
			}
			if (this.m_callbacks != null)
			{
				foreach (object obj in this.m_callbacks)
				{
					FieldCallback fieldCallback = (FieldCallback)obj;
					fieldCallback(this.m_fieldValue);
				}
				this.m_callbacks.Clear();
			}
		}

		// Token: 0x0601C328 RID: 115496 RVA: 0x0099B110 File Offset: 0x00999310
		[ConnectionProvider("Field", "Field")]
		public IWebPartField GetConnectionInterface()
		{
			return this;
		}

		// Token: 0x0601C329 RID: 115497 RVA: 0x0099B113 File Offset: 0x00999313
		void IWebPartField.GetFieldValue(FieldCallback callback)
		{
			if (this.m_cellReadyCalled)
			{
				callback(this.m_fieldValue);
				return;
			}
			this.m_callbacks.Add(callback);
		}

		// Token: 0x170092C5 RID: 37573
		// (get) Token: 0x0601C32A RID: 115498 RVA: 0x0099B137 File Offset: 0x00999337
		PropertyDescriptor IWebPartField.Schema
		{
			get
			{
				return this.m_schema;
			}
		}

		// Token: 0x0601C32B RID: 115499 RVA: 0x0099B140 File Offset: 0x00999340
		internal PropertyDescriptor TransformSPToAspCellSchema(string propertyName, string propertyDisplayName)
		{
			PropertyDescriptor propertyDescriptor = null;
			if (propertyName != null && propertyName.Length > 0)
			{
				Attribute[] array = new Attribute[]
				{
					new DisplayNameAttribute(propertyDisplayName)
				};
				propertyDescriptor = TypeDescriptor.CreateProperty(typeof(object), propertyName, typeof(object), array);
			}
			return propertyDescriptor;
		}

		// Token: 0x040177F7 RID: 96247
		private const string m_consumerInterfaceName = "CellConsumer";

		// Token: 0x040177F9 RID: 96249
		private InterfaceProperties m_connectionAgentInterfaceProperties;

		// Token: 0x040177FA RID: 96250
		private string m_fieldName = string.Empty;

		// Token: 0x040177FB RID: 96251
		private string m_fieldDisplayName = string.Empty;

		// Token: 0x040177FC RID: 96252
		private PropertyDescriptor m_schema;

		// Token: 0x040177FD RID: 96253
		private object m_fieldValue;

		// Token: 0x040177FE RID: 96254
		private ArrayList m_callbacks;

		// Token: 0x040177FF RID: 96255
		private bool m_cellReadyCalled;
	}
}
