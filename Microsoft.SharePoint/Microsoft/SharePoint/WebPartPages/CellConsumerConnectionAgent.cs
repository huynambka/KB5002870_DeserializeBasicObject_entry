using System;
using System.ComponentModel;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D70 RID: 11632
	internal sealed class CellConsumerConnectionAgent : ConnectionAgent, IConnector, ICellProvider
	{
		// Token: 0x1400008C RID: 140
		// (add) Token: 0x0601C30B RID: 115467 RVA: 0x0099ACC0 File Offset: 0x00998EC0
		// (remove) Token: 0x0601C30C RID: 115468 RVA: 0x0099ACF8 File Offset: 0x00998EF8
		public event CellProviderInitEventHandler CellProviderInit;

		// Token: 0x1400008D RID: 141
		// (add) Token: 0x0601C30D RID: 115469 RVA: 0x0099AD30 File Offset: 0x00998F30
		// (remove) Token: 0x0601C30E RID: 115470 RVA: 0x0099AD68 File Offset: 0x00998F68
		public event CellReadyEventHandler CellReady;

		// Token: 0x0601C30F RID: 115471 RVA: 0x0099AD9D File Offset: 0x00998F9D
		public CellConsumerConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
			: base(spWebPart, interfaceProperties)
		{
			base.IsAspProvider = false;
		}

		// Token: 0x0601C310 RID: 115472 RVA: 0x0099ADAE File Offset: 0x00998FAE
		public ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.Server;
		}

		// Token: 0x0601C311 RID: 115473 RVA: 0x0099ADB4 File Offset: 0x00998FB4
		public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
		{
			if (this.m_connectionAgentInterfaceProperties == null)
			{
				this.m_connectionAgentInterfaceProperties = new InterfaceProperties("CellProvider", "ICellProvider", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
			}
			return this.m_connectionAgentInterfaceProperties;
		}

		// Token: 0x0601C312 RID: 115474 RVA: 0x0099ADF2 File Offset: 0x00998FF2
		public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
		}

		// Token: 0x0601C313 RID: 115475 RVA: 0x0099ADF4 File Offset: 0x00998FF4
		public void CellConsumerInit(object sender, CellConsumerInitEventArgs cellConsumerInitEventArgs)
		{
		}

		// Token: 0x0601C314 RID: 115476 RVA: 0x0099ADF8 File Offset: 0x00998FF8
		public void PartCommunicationInit()
		{
			if (this.m_aspProviderWebPart != null && this.CellProviderInit != null)
			{
				CellProviderInitEventArgs e = new CellProviderInitEventArgs();
				e.FieldName = this.m_fieldName;
				e.FieldDisplayName = this.m_fieldDisplayName;
				this.CellProviderInit(this, e);
			}
		}

		// Token: 0x0601C315 RID: 115477 RVA: 0x0099AE40 File Offset: 0x00999040
		public void PartCommunicationMain()
		{
			this.m_partCommunicationMainCalled = true;
			if (this.m_aspProviderWebPart != null && this.m_gotData)
			{
				this.FireCellEvent();
			}
		}

		// Token: 0x0601C316 RID: 115478 RVA: 0x0099AE5F File Offset: 0x0099905F
		[ConnectionConsumer("Field", "Field")]
		public void SetConnectionInterface(IWebPartField provider)
		{
			if (provider != null)
			{
				this.m_aspProviderWebPart = provider;
				this.m_schema = this.m_aspProviderWebPart.Schema;
				this.TransformAspToSPCellSchema();
				provider.GetFieldValue(new FieldCallback(this.SetFieldData));
			}
		}

		// Token: 0x0601C317 RID: 115479 RVA: 0x0099AE94 File Offset: 0x00999094
		private void SetFieldData(object fieldValue)
		{
			this.m_fieldValue = fieldValue;
			this.m_cellReadyEventArgs = new CellReadyEventArgs();
			this.m_cellReadyEventArgs.Cell = this.m_fieldValue;
			if (this.m_partCommunicationMainCalled)
			{
				this.FireCellEvent();
			}
			this.m_gotData = true;
		}

		// Token: 0x0601C318 RID: 115480 RVA: 0x0099AECE File Offset: 0x009990CE
		private void FireCellEvent()
		{
			if (this.CellReady != null && !this.m_cellReadyFired)
			{
				this.CellReady(this, this.m_cellReadyEventArgs);
				this.m_cellReadyFired = true;
			}
		}

		// Token: 0x0601C319 RID: 115481 RVA: 0x0099AEF9 File Offset: 0x009990F9
		private void TransformAspToSPCellSchema()
		{
			if (this.m_schema != null)
			{
				this.m_fieldName = this.m_schema.Name;
				this.m_fieldDisplayName = this.m_schema.DisplayName;
			}
		}

		// Token: 0x040177EA RID: 96234
		private const string m_providerInterfaceName = "CellProvider";

		// Token: 0x040177ED RID: 96237
		private InterfaceProperties m_connectionAgentInterfaceProperties;

		// Token: 0x040177EE RID: 96238
		private CellReadyEventArgs m_cellReadyEventArgs;

		// Token: 0x040177EF RID: 96239
		private string m_fieldName;

		// Token: 0x040177F0 RID: 96240
		private string m_fieldDisplayName;

		// Token: 0x040177F1 RID: 96241
		private object m_fieldValue;

		// Token: 0x040177F2 RID: 96242
		private PropertyDescriptor m_schema;

		// Token: 0x040177F3 RID: 96243
		private IWebPartField m_aspProviderWebPart;

		// Token: 0x040177F4 RID: 96244
		private bool m_cellReadyFired;

		// Token: 0x040177F5 RID: 96245
		private bool m_partCommunicationMainCalled;

		// Token: 0x040177F6 RID: 96246
		private bool m_gotData;
	}
}
