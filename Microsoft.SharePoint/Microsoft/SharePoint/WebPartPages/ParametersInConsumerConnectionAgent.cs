using System;
using System.Collections;
using System.ComponentModel;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E9D RID: 11933
	internal sealed class ParametersInConsumerConnectionAgent : ConnectionAgent, IConnector, IParametersInProvider
	{
		// Token: 0x140000BC RID: 188
		// (add) Token: 0x0601CDD0 RID: 118224 RVA: 0x009DC078 File Offset: 0x009DA278
		// (remove) Token: 0x0601CDD1 RID: 118225 RVA: 0x009DC0B0 File Offset: 0x009DA2B0
		public event ParametersInReadyEventHandler ParametersInReady;

		// Token: 0x140000BD RID: 189
		// (add) Token: 0x0601CDD2 RID: 118226 RVA: 0x009DC0E8 File Offset: 0x009DA2E8
		// (remove) Token: 0x0601CDD3 RID: 118227 RVA: 0x009DC120 File Offset: 0x009DA320
		public event NoParametersInEventHandler NoParametersIn;

		// Token: 0x0601CDD4 RID: 118228 RVA: 0x009DC155 File Offset: 0x009DA355
		public ParametersInConsumerConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
			: base(spWebPart, interfaceProperties)
		{
			base.IsAspProvider = false;
		}

		// Token: 0x0601CDD5 RID: 118229 RVA: 0x009DC166 File Offset: 0x009DA366
		public ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.Server;
		}

		// Token: 0x0601CDD6 RID: 118230 RVA: 0x009DC16C File Offset: 0x009DA36C
		public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
		{
			if (this.m_connectionAgentInterfaceProperties == null)
			{
				this.m_connectionAgentInterfaceProperties = new InterfaceProperties("ParametersInProvider", "IParametersInProvider", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
			}
			return this.m_connectionAgentInterfaceProperties;
		}

		// Token: 0x0601CDD7 RID: 118231 RVA: 0x009DC1AA File Offset: 0x009DA3AA
		public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
		}

		// Token: 0x0601CDD8 RID: 118232 RVA: 0x009DC1AC File Offset: 0x009DA3AC
		public void ParametersInConsumerInit(object sender, ParametersInConsumerInitEventArgs parametersInConsumerInitEventArgs)
		{
			ParameterInProperty[] parameterInProperties = parametersInConsumerInitEventArgs.ParameterInProperties;
			if (parameterInProperties != null)
			{
				this.m_fieldNames = new string[parameterInProperties.Length];
				this.m_fieldDisplayNames = new string[parameterInProperties.Length];
				this.m_fieldDescriptions = new string[parameterInProperties.Length];
				for (int i = 0; i < parameterInProperties.Length; i++)
				{
					this.m_fieldNames[i] = parameterInProperties[i].ParameterName;
					this.m_fieldDisplayNames[i] = parameterInProperties[i].ParameterDisplayName;
					this.m_fieldDescriptions[i] = parameterInProperties[i].Description;
				}
				if (this.m_aspProviderWebPart != null)
				{
					this.m_consumerSchema = SPWebPartConnection.CreateSchemaFromStringArrays(this.m_fieldNames, this.m_fieldDisplayNames, this.m_fieldDescriptions);
					this.m_aspProviderWebPart.SetConsumerSchema(this.m_consumerSchema);
					this.m_providerSchema = this.m_aspProviderWebPart.Schema;
					this.m_aspProviderWebPart.GetParametersData(new ParametersCallback(this.SetParametersInData));
				}
			}
		}

		// Token: 0x0601CDD9 RID: 118233 RVA: 0x009DC28C File Offset: 0x009DA48C
		private void SetParametersInData(IDictionary parametersData)
		{
			this.m_parametersData = parametersData;
			if (this.m_parametersData != null && this.m_parametersData.Count > 0 && this.m_providerSchema != null && this.m_providerSchema.Count > 0)
			{
				this.m_parametersInReadyEventArgs = new ParametersInReadyEventArgs();
				this.m_parametersInReadyEventArgs.ParameterValues = new string[this.m_providerSchema.Count];
				for (int i = 0; i < this.m_providerSchema.Count; i++)
				{
					string text = ((this.m_providerSchema[i].Name == null) ? string.Empty : this.m_providerSchema[i].Name);
					object obj = ((text == null) ? null : this.m_parametersData[text]);
					string text2 = ((obj == null) ? string.Empty : obj.ToString());
					this.m_parametersInReadyEventArgs.ParameterValues[i] = text2;
				}
			}
			if (this.m_partCommunicationMainCalled)
			{
				this.FireParametersInEvent();
			}
			this.m_gotData = true;
		}

		// Token: 0x0601CDDA RID: 118234 RVA: 0x009DC388 File Offset: 0x009DA588
		private void FireParametersInEvent()
		{
			if (this.m_parametersInReadyEventArgs != null && this.m_parametersInReadyEventArgs.ParameterValues.Length > 0)
			{
				if (this.ParametersInReady != null && !this.m_parametersInReadyFired)
				{
					this.ParametersInReady(this, this.m_parametersInReadyEventArgs);
					this.m_parametersInReadyFired = true;
					return;
				}
			}
			else if (this.NoParametersIn != null && !this.m_noParametersInFired)
			{
				this.NoParametersIn(this, new EventArgs());
				this.m_noParametersInFired = true;
			}
		}

		// Token: 0x0601CDDB RID: 118235 RVA: 0x009DC3FF File Offset: 0x009DA5FF
		public void PartCommunicationInit()
		{
		}

		// Token: 0x0601CDDC RID: 118236 RVA: 0x009DC401 File Offset: 0x009DA601
		public void PartCommunicationMain()
		{
			this.m_partCommunicationMainCalled = true;
			if (this.m_aspProviderWebPart != null && this.m_gotData)
			{
				this.FireParametersInEvent();
			}
		}

		// Token: 0x0601CDDD RID: 118237 RVA: 0x009DC420 File Offset: 0x009DA620
		[ConnectionConsumer("ParametersIn", "ParametersIn")]
		public void SetConnectionInterface(IWebPartParameters provider)
		{
			this.m_aspProviderWebPart = provider;
		}

		// Token: 0x0401807F RID: 98431
		private const string m_providerInterfaceName = "ParametersInProvider";

		// Token: 0x04018082 RID: 98434
		private InterfaceProperties m_connectionAgentInterfaceProperties;

		// Token: 0x04018083 RID: 98435
		private string[] m_fieldNames;

		// Token: 0x04018084 RID: 98436
		private string[] m_fieldDisplayNames;

		// Token: 0x04018085 RID: 98437
		private string[] m_fieldDescriptions;

		// Token: 0x04018086 RID: 98438
		private ParametersInReadyEventArgs m_parametersInReadyEventArgs;

		// Token: 0x04018087 RID: 98439
		private IDictionary m_parametersData;

		// Token: 0x04018088 RID: 98440
		private PropertyDescriptorCollection m_providerSchema;

		// Token: 0x04018089 RID: 98441
		private PropertyDescriptorCollection m_consumerSchema;

		// Token: 0x0401808A RID: 98442
		private IWebPartParameters m_aspProviderWebPart;

		// Token: 0x0401808B RID: 98443
		private bool m_parametersInReadyFired;

		// Token: 0x0401808C RID: 98444
		private bool m_noParametersInFired;

		// Token: 0x0401808D RID: 98445
		private bool m_partCommunicationMainCalled;

		// Token: 0x0401808E RID: 98446
		private bool m_gotData;
	}
}
