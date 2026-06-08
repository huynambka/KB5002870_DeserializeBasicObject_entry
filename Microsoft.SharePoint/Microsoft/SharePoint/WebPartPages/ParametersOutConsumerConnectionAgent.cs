using System;
using System.Collections;
using System.ComponentModel;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E9F RID: 11935
	internal sealed class ParametersOutConsumerConnectionAgent : ConnectionAgent, IConnector, IParametersOutProvider
	{
		// Token: 0x140000BF RID: 191
		// (add) Token: 0x0601CDEC RID: 118252 RVA: 0x009DC7BC File Offset: 0x009DA9BC
		// (remove) Token: 0x0601CDED RID: 118253 RVA: 0x009DC7F4 File Offset: 0x009DA9F4
		public event ParametersOutProviderInitEventHandler ParametersOutProviderInit;

		// Token: 0x140000C0 RID: 192
		// (add) Token: 0x0601CDEE RID: 118254 RVA: 0x009DC82C File Offset: 0x009DAA2C
		// (remove) Token: 0x0601CDEF RID: 118255 RVA: 0x009DC864 File Offset: 0x009DAA64
		public event ParametersOutReadyEventHandler ParametersOutReady;

		// Token: 0x140000C1 RID: 193
		// (add) Token: 0x0601CDF0 RID: 118256 RVA: 0x009DC89C File Offset: 0x009DAA9C
		// (remove) Token: 0x0601CDF1 RID: 118257 RVA: 0x009DC8D4 File Offset: 0x009DAAD4
		public event NoParametersOutEventHandler NoParametersOut;

		// Token: 0x0601CDF2 RID: 118258 RVA: 0x009DC909 File Offset: 0x009DAB09
		public ParametersOutConsumerConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
			: base(spWebPart, interfaceProperties)
		{
			base.IsAspProvider = false;
		}

		// Token: 0x0601CDF3 RID: 118259 RVA: 0x009DC91A File Offset: 0x009DAB1A
		public ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.Server;
		}

		// Token: 0x0601CDF4 RID: 118260 RVA: 0x009DC920 File Offset: 0x009DAB20
		public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
		{
			if (this.m_connectionAgentInterfaceProperties == null)
			{
				this.m_connectionAgentInterfaceProperties = new InterfaceProperties("ParametersOutProvider", "IParametersOutProvider", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
			}
			return this.m_connectionAgentInterfaceProperties;
		}

		// Token: 0x0601CDF5 RID: 118261 RVA: 0x009DC95E File Offset: 0x009DAB5E
		public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
		}

		// Token: 0x0601CDF6 RID: 118262 RVA: 0x009DC960 File Offset: 0x009DAB60
		public void PartCommunicationInit()
		{
			if (this.ParametersOutProviderInit != null)
			{
				ParametersOutProviderInitEventArgs e = new ParametersOutProviderInitEventArgs();
				e.ParameterOutProperties = new ParameterOutProperty[this.m_providerSchema.Count];
				for (int i = 0; i < this.m_providerSchema.Count; i++)
				{
					e.ParameterOutProperties[i] = new ParameterOutProperty();
					e.ParameterOutProperties[i].Description = this.m_providerSchema[i].Description;
					e.ParameterOutProperties[i].ParameterDisplayName = this.m_providerSchema[i].DisplayName;
					e.ParameterOutProperties[i].ParameterName = this.m_providerSchema[i].Name;
				}
				this.ParametersOutProviderInit(this, e);
			}
		}

		// Token: 0x0601CDF7 RID: 118263 RVA: 0x009DCA1E File Offset: 0x009DAC1E
		public void PartCommunicationMain()
		{
			this.m_partCommunicationMainCalled = true;
			if (this.m_aspProviderWebPart != null && this.m_gotData)
			{
				this.FireParametersOutEvent();
			}
		}

		// Token: 0x0601CDF8 RID: 118264 RVA: 0x009DCA3D File Offset: 0x009DAC3D
		[ConnectionConsumer("ParametersOut", "ParametersOut")]
		public void SetConnectionInterface(IWebPartParameters provider)
		{
			if (provider != null)
			{
				this.m_aspProviderWebPart = provider;
				this.m_providerSchema = provider.Schema;
				provider.GetParametersData(new ParametersCallback(this.SetParametersOutData));
			}
		}

		// Token: 0x0601CDF9 RID: 118265 RVA: 0x009DCA68 File Offset: 0x009DAC68
		private void SetParametersOutData(IDictionary parametersData)
		{
			this.m_parametersData = parametersData;
			if (this.m_parametersData != null && this.m_parametersData.Count > 0 && this.m_providerSchema != null && this.m_providerSchema.Count > 0)
			{
				this.m_parametersOutReadyEventArgs = new ParametersOutReadyEventArgs();
				this.m_parametersOutReadyEventArgs.ParameterValues = new string[this.m_providerSchema.Count];
				for (int i = 0; i < this.m_providerSchema.Count; i++)
				{
					string text = ((this.m_providerSchema[i].Name == null) ? string.Empty : this.m_providerSchema[i].Name);
					object obj = ((text == null) ? null : this.m_parametersData[text]);
					string text2 = ((obj == null) ? string.Empty : obj.ToString());
					this.m_parametersOutReadyEventArgs.ParameterValues[i] = text2;
				}
			}
			if (this.m_partCommunicationMainCalled)
			{
				this.FireParametersOutEvent();
			}
			this.m_gotData = true;
		}

		// Token: 0x0601CDFA RID: 118266 RVA: 0x009DCB64 File Offset: 0x009DAD64
		private void FireParametersOutEvent()
		{
			if (this.m_parametersOutReadyEventArgs != null && this.m_parametersOutReadyEventArgs.ParameterValues.Length > 0)
			{
				if (this.ParametersOutReady != null && !this.m_parametersOutReadyFired)
				{
					this.ParametersOutReady(this, this.m_parametersOutReadyEventArgs);
					this.m_parametersOutReadyFired = true;
					return;
				}
			}
			else if (this.NoParametersOut != null && !this.m_noParametersOutFired)
			{
				this.NoParametersOut(this, new EventArgs());
				this.m_noParametersOutFired = true;
			}
		}

		// Token: 0x04018099 RID: 98457
		private const string m_providerInterfaceName = "ParametersOutProvider";

		// Token: 0x0401809D RID: 98461
		private InterfaceProperties m_connectionAgentInterfaceProperties;

		// Token: 0x0401809E RID: 98462
		private ParametersOutReadyEventArgs m_parametersOutReadyEventArgs;

		// Token: 0x0401809F RID: 98463
		private IDictionary m_parametersData;

		// Token: 0x040180A0 RID: 98464
		private PropertyDescriptorCollection m_providerSchema;

		// Token: 0x040180A1 RID: 98465
		private IWebPartParameters m_aspProviderWebPart;

		// Token: 0x040180A2 RID: 98466
		private bool m_parametersOutReadyFired;

		// Token: 0x040180A3 RID: 98467
		private bool m_noParametersOutFired;

		// Token: 0x040180A4 RID: 98468
		private bool m_partCommunicationMainCalled;

		// Token: 0x040180A5 RID: 98469
		private bool m_gotData;
	}
}
