using System;
using System.Collections;
using System.Web.UI;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E0E RID: 11790
	internal class WebPartConnector : Control, IConnector
	{
		// Token: 0x17009458 RID: 37976
		// (get) Token: 0x0601C8D6 RID: 116950 RVA: 0x009BFADA File Offset: 0x009BDCDA
		internal ArrayList InterfaceProperties
		{
			get
			{
				if (this._interfaceProperties == null)
				{
					this._interfaceProperties = new ArrayList();
				}
				if (!this._ensureInterfacesCalled)
				{
					this._ensureInterfacesCalled = true;
					this._webPart.EnsureInterfaces();
				}
				return this._interfaceProperties;
			}
		}

		// Token: 0x17009459 RID: 37977
		// (get) Token: 0x0601C8D7 RID: 116951 RVA: 0x009BFB0F File Offset: 0x009BDD0F
		internal WebPart WebPart
		{
			get
			{
				return this._webPart;
			}
		}

		// Token: 0x0601C8D8 RID: 116952 RVA: 0x009BFB17 File Offset: 0x009BDD17
		public WebPartConnector(WebPart webPart)
		{
			this._webPart = webPart;
		}

		// Token: 0x0601C8D9 RID: 116953 RVA: 0x009BFB28 File Offset: 0x009BDD28
		public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
		{
			if (this.InterfaceProperties != null && interfaceName != null)
			{
				foreach (object obj in this.InterfaceProperties)
				{
					InterfaceProperties interfaceProperties = (InterfaceProperties)obj;
					if (interfaceName == interfaceProperties.InterfaceName)
					{
						return interfaceProperties;
					}
				}
			}
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInterfaceNotFoundError", new object[]
			{
				WebPart.GetEffectiveTitleUnencoded(this._webPart),
				interfaceName
			}));
		}

		// Token: 0x0601C8DA RID: 116954 RVA: 0x009BFBC8 File Offset: 0x009BDDC8
		public virtual ConnectionRunAt CanRunAt()
		{
			return this._webPart.CanRunAt();
		}

		// Token: 0x0601C8DB RID: 116955 RVA: 0x009BFBD5 File Offset: 0x009BDDD5
		public virtual void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
			this._webPart.PartCommunicationConnect(interfaceName, connectedPart, connectedInterfaceName, runAt);
		}

		// Token: 0x0601C8DC RID: 116956 RVA: 0x009BFBE7 File Offset: 0x009BDDE7
		public virtual void PartCommunicationInit()
		{
			this._webPart.PartCommunicationInit();
		}

		// Token: 0x0601C8DD RID: 116957 RVA: 0x009BFBF4 File Offset: 0x009BDDF4
		public virtual void PartCommunicationMain()
		{
			this._webPart.PartCommunicationMain();
		}

		// Token: 0x04017CAF RID: 97455
		private bool _ensureInterfacesCalled;

		// Token: 0x04017CB0 RID: 97456
		private ArrayList _interfaceProperties;

		// Token: 0x04017CB1 RID: 97457
		private WebPart _webPart;
	}
}
