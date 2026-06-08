using System;
using System.Collections;
using System.ComponentModel;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E9E RID: 11934
	internal sealed class ParametersInProviderConnectionAgent : ConnectionAgent, IConnector, IParametersInConsumer, IWebPartParameters
	{
		// Token: 0x140000BE RID: 190
		// (add) Token: 0x0601CDDE RID: 118238 RVA: 0x009DC42C File Offset: 0x009DA62C
		// (remove) Token: 0x0601CDDF RID: 118239 RVA: 0x009DC464 File Offset: 0x009DA664
		public event ParametersInConsumerInitEventHandler ParametersInConsumerInit;

		// Token: 0x0601CDE0 RID: 118240 RVA: 0x009DC499 File Offset: 0x009DA699
		public ParametersInProviderConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
			: base(spWebPart, interfaceProperties)
		{
			base.IsAspProvider = true;
			this.m_callbacks = new ArrayList();
		}

		// Token: 0x0601CDE1 RID: 118241 RVA: 0x009DC4C0 File Offset: 0x009DA6C0
		public ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.Server;
		}

		// Token: 0x0601CDE2 RID: 118242 RVA: 0x009DC4C4 File Offset: 0x009DA6C4
		public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
		{
			if (this.m_connectionAgentInterfaceProperties == null)
			{
				this.m_connectionAgentInterfaceProperties = new InterfaceProperties("ParametersInConsumer", "IParametersInConsumer", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
			}
			return this.m_connectionAgentInterfaceProperties;
		}

		// Token: 0x0601CDE3 RID: 118243 RVA: 0x009DC502 File Offset: 0x009DA702
		public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
		}

		// Token: 0x0601CDE4 RID: 118244 RVA: 0x009DC504 File Offset: 0x009DA704
		public void PartCommunicationInit()
		{
			if (this.ParametersInConsumerInit != null)
			{
				ParametersInConsumerInitEventArgs e = new ParametersInConsumerInitEventArgs();
				e.ParameterInProperties = new ParameterInProperty[this.m_consumerSchema.Count];
				for (int i = 0; i < this.m_consumerSchema.Count; i++)
				{
					e.ParameterInProperties[i] = new ParameterInProperty();
					e.ParameterInProperties[i].Description = this.m_consumerSchema[i].Description;
					e.ParameterInProperties[i].ParameterDisplayName = this.m_consumerSchema[i].DisplayName;
					e.ParameterInProperties[i].ParameterName = this.m_consumerSchema[i].Name;
					e.ParameterInProperties[i].Required = false;
				}
				this.ParametersInConsumerInit(this, e);
			}
		}

		// Token: 0x0601CDE5 RID: 118245 RVA: 0x009DC5D3 File Offset: 0x009DA7D3
		public void PartCommunicationMain()
		{
		}

		// Token: 0x0601CDE6 RID: 118246 RVA: 0x009DC5D8 File Offset: 0x009DA7D8
		public void ParametersInReady(object sender, ParametersInReadyEventArgs parametersInReadyEventArgs)
		{
			this.m_parametersInReadyCalled = true;
			if (!this.m_noParametersInCalled)
			{
				if (parametersInReadyEventArgs.ParameterValues != null)
				{
					this.m_paramterValues = parametersInReadyEventArgs.ParameterValues;
					this.m_paramterValuesString = ConnectionAgent.CreateStringFromStringArray(this.m_paramterValues);
					base.SPWebPart.SetPreviousParameterValues(base.SPWebPartInterfaceProperties.InterfaceName, this.m_paramterValuesString);
				}
				this.m_parametersData = ConnectionAgent.CreateParametersData(this.m_consumerSchema, this.m_paramterValues);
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

		// Token: 0x0601CDE7 RID: 118247 RVA: 0x009DC6B4 File Offset: 0x009DA8B4
		public void NoParametersIn(object sender, EventArgs eventArgs)
		{
			this.m_noParametersInCalled = true;
			if (!this.m_parametersInReadyCalled)
			{
				this.m_paramterValuesString = base.SPWebPart.GetPreviousParameterValues(base.SPWebPartInterfaceProperties.InterfaceName);
				this.m_paramterValues = ConnectionAgent.CreateStringArrayFromString(this.m_paramterValuesString);
				this.m_parametersData = ConnectionAgent.CreateParametersData(this.m_consumerSchema, this.m_paramterValues);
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

		// Token: 0x0601CDE8 RID: 118248 RVA: 0x009DC77C File Offset: 0x009DA97C
		[ConnectionProvider("ParametersIn", "ParametersIn")]
		public IWebPartParameters GetConnectionInterface()
		{
			return this;
		}

		// Token: 0x0601CDE9 RID: 118249 RVA: 0x009DC77F File Offset: 0x009DA97F
		void IWebPartParameters.GetParametersData(ParametersCallback callback)
		{
			if (this.m_parametersInReadyCalled || this.m_noParametersInCalled)
			{
				callback(this.m_parametersData);
				return;
			}
			this.m_callbacks.Add(callback);
		}

		// Token: 0x1700959F RID: 38303
		// (get) Token: 0x0601CDEA RID: 118250 RVA: 0x009DC7AB File Offset: 0x009DA9AB
		PropertyDescriptorCollection IWebPartParameters.Schema
		{
			get
			{
				return this.m_consumerSchema;
			}
		}

		// Token: 0x0601CDEB RID: 118251 RVA: 0x009DC7B3 File Offset: 0x009DA9B3
		void IWebPartParameters.SetConsumerSchema(PropertyDescriptorCollection schema)
		{
			this.m_consumerSchema = schema;
		}

		// Token: 0x0401808F RID: 98447
		private const string m_consumerInterfaceName = "ParametersInConsumer";

		// Token: 0x04018091 RID: 98449
		private InterfaceProperties m_connectionAgentInterfaceProperties;

		// Token: 0x04018092 RID: 98450
		private string[] m_paramterValues;

		// Token: 0x04018093 RID: 98451
		private string m_paramterValuesString = string.Empty;

		// Token: 0x04018094 RID: 98452
		private IDictionary m_parametersData;

		// Token: 0x04018095 RID: 98453
		private PropertyDescriptorCollection m_consumerSchema;

		// Token: 0x04018096 RID: 98454
		private ArrayList m_callbacks;

		// Token: 0x04018097 RID: 98455
		private bool m_parametersInReadyCalled;

		// Token: 0x04018098 RID: 98456
		private bool m_noParametersInCalled;
	}
}
