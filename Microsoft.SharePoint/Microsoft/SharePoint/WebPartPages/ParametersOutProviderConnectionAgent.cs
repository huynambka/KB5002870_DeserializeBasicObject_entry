using System;
using System.Collections;
using System.ComponentModel;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EA0 RID: 11936
	internal sealed class ParametersOutProviderConnectionAgent : ConnectionAgent, IConnector, IParametersOutConsumer, IWebPartParameters
	{
		// Token: 0x0601CDFB RID: 118267 RVA: 0x009DCBDB File Offset: 0x009DADDB
		public ParametersOutProviderConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
			: base(spWebPart, interfaceProperties)
		{
			base.IsAspProvider = true;
			this.m_callbacks = new ArrayList();
		}

		// Token: 0x0601CDFC RID: 118268 RVA: 0x009DCC02 File Offset: 0x009DAE02
		public ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.Server;
		}

		// Token: 0x0601CDFD RID: 118269 RVA: 0x009DCC08 File Offset: 0x009DAE08
		public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
		{
			if (this.m_connectionAgentInterfaceProperties == null)
			{
				this.m_connectionAgentInterfaceProperties = new InterfaceProperties("ParametersOutConsumer", "IParametersOutConsumer", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
			}
			return this.m_connectionAgentInterfaceProperties;
		}

		// Token: 0x0601CDFE RID: 118270 RVA: 0x009DCC46 File Offset: 0x009DAE46
		public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
		}

		// Token: 0x0601CDFF RID: 118271 RVA: 0x009DCC48 File Offset: 0x009DAE48
		public void ParametersOutProviderInit(object sender, ParametersOutProviderInitEventArgs parametersOutProviderInitEventArgs)
		{
			ParameterOutProperty[] parameterOutProperties = parametersOutProviderInitEventArgs.ParameterOutProperties;
			if (parameterOutProperties != null)
			{
				this.m_fieldNames = new string[parameterOutProperties.Length];
				this.m_fieldDisplayNames = new string[parameterOutProperties.Length];
				this.m_fieldDescriptions = new string[parameterOutProperties.Length];
				for (int i = 0; i < parameterOutProperties.Length; i++)
				{
					this.m_fieldNames[i] = parameterOutProperties[i].ParameterName;
					this.m_fieldDisplayNames[i] = parameterOutProperties[i].ParameterDisplayName;
					this.m_fieldDescriptions[i] = parameterOutProperties[i].Description;
				}
				this.m_providerSchema = SPWebPartConnection.CreateSchemaFromStringArrays(this.m_fieldNames, this.m_fieldDisplayNames, this.m_fieldDescriptions);
			}
		}

		// Token: 0x0601CE00 RID: 118272 RVA: 0x009DCCE7 File Offset: 0x009DAEE7
		public void PartCommunicationInit()
		{
		}

		// Token: 0x0601CE01 RID: 118273 RVA: 0x009DCCE9 File Offset: 0x009DAEE9
		public void PartCommunicationMain()
		{
		}

		// Token: 0x0601CE02 RID: 118274 RVA: 0x009DCCEC File Offset: 0x009DAEEC
		public void ParametersOutReady(object sender, ParametersOutReadyEventArgs parametersOutReadyEventArgs)
		{
			this.m_parametersOutReadyCalled = true;
			if (!this.m_noParametersOutCalled)
			{
				if (parametersOutReadyEventArgs.ParameterValues != null)
				{
					this.m_paramterValues = parametersOutReadyEventArgs.ParameterValues;
					this.m_paramterValuesString = ConnectionAgent.CreateStringFromStringArray(this.m_paramterValues);
					base.SPWebPart.SetPreviousParameterValues(base.SPWebPartInterfaceProperties.InterfaceName, this.m_paramterValuesString);
				}
				this.m_parametersData = ConnectionAgent.CreateParametersData(this.m_providerSchema, this.m_paramterValues);
				if (this.m_callbacks != null)
				{
					foreach (object obj in this.m_callbacks)
					{
						ParametersCallback parametersCallback = (ParametersCallback)obj;
						parametersCallback(this.m_parametersData);
					}
					this.m_callbacks.Clear();
				}
			}
		}

		// Token: 0x0601CE03 RID: 118275 RVA: 0x009DCDC8 File Offset: 0x009DAFC8
		public void NoParametersOut(object sender, EventArgs eventArgs)
		{
			this.m_noParametersOutCalled = true;
			if (!this.m_parametersOutReadyCalled)
			{
				this.m_paramterValuesString = base.SPWebPart.GetPreviousParameterValues(base.SPWebPartInterfaceProperties.InterfaceName);
				this.m_paramterValues = ConnectionAgent.CreateStringArrayFromString(this.m_paramterValuesString);
				this.m_parametersData = ConnectionAgent.CreateParametersData(this.m_providerSchema, this.m_paramterValues);
				if (this.m_callbacks != null)
				{
					foreach (object obj in this.m_callbacks)
					{
						ParametersCallback parametersCallback = (ParametersCallback)obj;
						parametersCallback(this.m_parametersData);
					}
					this.m_callbacks.Clear();
				}
			}
		}

		// Token: 0x0601CE04 RID: 118276 RVA: 0x009DCE90 File Offset: 0x009DB090
		[ConnectionProvider("ParametersOut", "ParametersOut")]
		public IWebPartParameters GetConnectionInterface()
		{
			return this;
		}

		// Token: 0x0601CE05 RID: 118277 RVA: 0x009DCE93 File Offset: 0x009DB093
		void IWebPartParameters.GetParametersData(ParametersCallback callback)
		{
			if (this.m_parametersOutReadyCalled || this.m_noParametersOutCalled)
			{
				callback(this.m_parametersData);
				return;
			}
			this.m_callbacks.Add(callback);
		}

		// Token: 0x170095A0 RID: 38304
		// (get) Token: 0x0601CE06 RID: 118278 RVA: 0x009DCEBF File Offset: 0x009DB0BF
		PropertyDescriptorCollection IWebPartParameters.Schema
		{
			get
			{
				return this.m_providerSchema;
			}
		}

		// Token: 0x0601CE07 RID: 118279 RVA: 0x009DCEC7 File Offset: 0x009DB0C7
		void IWebPartParameters.SetConsumerSchema(PropertyDescriptorCollection schema)
		{
		}

		// Token: 0x040180A6 RID: 98470
		private const string m_consumerInterfaceName = "ParametersOutConsumer";

		// Token: 0x040180A7 RID: 98471
		private string[] m_fieldNames;

		// Token: 0x040180A8 RID: 98472
		private string[] m_fieldDisplayNames;

		// Token: 0x040180A9 RID: 98473
		private string[] m_fieldDescriptions;

		// Token: 0x040180AA RID: 98474
		private string[] m_paramterValues;

		// Token: 0x040180AB RID: 98475
		private string m_paramterValuesString = string.Empty;

		// Token: 0x040180AC RID: 98476
		private InterfaceProperties m_connectionAgentInterfaceProperties;

		// Token: 0x040180AD RID: 98477
		private IDictionary m_parametersData;

		// Token: 0x040180AE RID: 98478
		private PropertyDescriptorCollection m_providerSchema;

		// Token: 0x040180AF RID: 98479
		private ArrayList m_callbacks;

		// Token: 0x040180B0 RID: 98480
		private bool m_parametersOutReadyCalled;

		// Token: 0x040180B1 RID: 98481
		private bool m_noParametersOutCalled;
	}
}
