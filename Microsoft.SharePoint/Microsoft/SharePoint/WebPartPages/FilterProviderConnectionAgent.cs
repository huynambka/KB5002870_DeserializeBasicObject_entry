using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DEC RID: 11756
	internal sealed class FilterProviderConnectionAgent : ConnectionAgent, IConnector, IFilterConsumer, IWebPartParameters
	{
		// Token: 0x140000A9 RID: 169
		// (add) Token: 0x0601C80A RID: 116746 RVA: 0x009BC69C File Offset: 0x009BA89C
		// (remove) Token: 0x0601C80B RID: 116747 RVA: 0x009BC6D4 File Offset: 0x009BA8D4
		public event FilterConsumerInitEventHandler FilterConsumerInit;

		// Token: 0x0601C80C RID: 116748 RVA: 0x009BC709 File Offset: 0x009BA909
		public FilterProviderConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
			: base(spWebPart, interfaceProperties)
		{
			base.IsAspProvider = true;
			this.m_callbacks = new ArrayList();
		}

		// Token: 0x0601C80D RID: 116749 RVA: 0x009BC746 File Offset: 0x009BA946
		public ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.Server;
		}

		// Token: 0x0601C80E RID: 116750 RVA: 0x009BC74C File Offset: 0x009BA94C
		public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
		{
			if (this.m_connectionAgentInterfaceProperties == null)
			{
				this.m_connectionAgentInterfaceProperties = new InterfaceProperties("FilterConsumer", "IFilterConsumer", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
			}
			return this.m_connectionAgentInterfaceProperties;
		}

		// Token: 0x0601C80F RID: 116751 RVA: 0x009BC78A File Offset: 0x009BA98A
		public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
		}

		// Token: 0x0601C810 RID: 116752 RVA: 0x009BC78C File Offset: 0x009BA98C
		public void PartCommunicationInit()
		{
			if (this.FilterConsumerInit != null)
			{
				FilterConsumerInitEventArgs e = new FilterConsumerInitEventArgs();
				e.FieldList = this.m_fieldNames;
				e.FieldDisplayList = this.m_fieldDisplayNames;
				this.FilterConsumerInit(this, e);
			}
		}

		// Token: 0x0601C811 RID: 116753 RVA: 0x009BC7CC File Offset: 0x009BA9CC
		public void PartCommunicationMain()
		{
		}

		// Token: 0x0601C812 RID: 116754 RVA: 0x009BC7D0 File Offset: 0x009BA9D0
		private void CreateFilterDataAndSchema(string filterExpression, PropertyDescriptorCollection consumerSchema, out IDictionary filterData, out PropertyDescriptorCollection providerSchema)
		{
			filterData = new ListDictionary();
			providerSchema = new PropertyDescriptorCollection(null);
			if (filterExpression != null && filterExpression.Length > 0)
			{
				string[] array = filterExpression.Split(new char[] { '&' });
				if (array.Length > 1)
				{
					int num = 1;
					string text = string.Empty;
					string text2 = string.Empty;
					for (int i = 0; i < array.Length; i++)
					{
						text = string.Empty;
						text2 = string.Empty;
						string text3 = this.m_fieldLabel + num + "=";
						string text4 = this.m_valueLabel + num + "=";
						num++;
						text += array[i].Replace(text3, string.Empty);
						i++;
						text2 += array[i].Replace(text4, string.Empty);
						filterData[text] = text2;
						for (int j = 0; j < consumerSchema.Count; j++)
						{
							if (this.m_consumerSchema[j].Name == text)
							{
								providerSchema.Add(consumerSchema[j]);
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x0601C813 RID: 116755 RVA: 0x009BC904 File Offset: 0x009BAB04
		public void SetFilter(object sender, SetFilterEventArgs setFilterEventArgs)
		{
			this.m_setFilterCalled = true;
			if (!this.m_clearFilterCalled && !this.m_noFilterCalled)
			{
				if (setFilterEventArgs != null && setFilterEventArgs.FilterExpression != null && setFilterEventArgs.FilterExpression.Length > 0)
				{
					this.m_filterExpression = setFilterEventArgs.FilterExpression;
					base.SPWebPart.SetPreviousFilterExpression(base.SPWebPartInterfaceProperties.InterfaceName, this.m_filterExpression);
				}
				this.CreateFilterDataAndSchema(this.m_filterExpression, this.m_consumerSchema, out this.m_filterData, out this.m_providerSchema);
				if (this.m_callbacks != null)
				{
					foreach (object obj in this.m_callbacks)
					{
						ParametersCallback parametersCallback = (ParametersCallback)obj;
						parametersCallback(this.m_filterData);
					}
					this.m_callbacks.Clear();
				}
			}
		}

		// Token: 0x0601C814 RID: 116756 RVA: 0x009BC9F4 File Offset: 0x009BABF4
		public void ClearFilter(object sender, EventArgs eventArgs)
		{
			this.m_clearFilterCalled = true;
			if (!this.m_setFilterCalled && !this.m_noFilterCalled)
			{
				base.SPWebPart.SetPreviousFilterExpression(base.SPWebPartInterfaceProperties.InterfaceName, null);
				this.m_filterData = new ListDictionary();
				this.m_providerSchema = new PropertyDescriptorCollection(null);
				if (this.m_callbacks != null)
				{
					foreach (object obj in this.m_callbacks)
					{
						ParametersCallback parametersCallback = (ParametersCallback)obj;
						parametersCallback(this.m_filterData);
					}
					this.m_callbacks.Clear();
				}
			}
		}

		// Token: 0x0601C815 RID: 116757 RVA: 0x009BCAB0 File Offset: 0x009BACB0
		public void NoFilter(object sender, EventArgs eventArgs)
		{
			this.m_noFilterCalled = true;
			if (!this.m_setFilterCalled && !this.m_clearFilterCalled)
			{
				this.m_filterExpression = base.SPWebPart.GetPreviousFilterExpression(base.SPWebPartInterfaceProperties.InterfaceName);
				this.CreateFilterDataAndSchema(this.m_filterExpression, this.m_consumerSchema, out this.m_filterData, out this.m_providerSchema);
				if (this.m_callbacks != null)
				{
					foreach (object obj in this.m_callbacks)
					{
						ParametersCallback parametersCallback = (ParametersCallback)obj;
						parametersCallback(this.m_filterData);
					}
					this.m_callbacks.Clear();
				}
			}
		}

		// Token: 0x0601C816 RID: 116758 RVA: 0x009BCB78 File Offset: 0x009BAD78
		[ConnectionProvider("Filter", "Filter")]
		public IWebPartParameters GetConnectionInterface()
		{
			return this;
		}

		// Token: 0x0601C817 RID: 116759 RVA: 0x009BCB7B File Offset: 0x009BAD7B
		void IWebPartParameters.GetParametersData(ParametersCallback callback)
		{
			if (this.m_setFilterCalled || this.m_clearFilterCalled || this.m_noFilterCalled)
			{
				callback(this.m_filterData);
				return;
			}
			this.m_callbacks.Add(callback);
		}

		// Token: 0x1700941D RID: 37917
		// (get) Token: 0x0601C818 RID: 116760 RVA: 0x009BCBAF File Offset: 0x009BADAF
		PropertyDescriptorCollection IWebPartParameters.Schema
		{
			get
			{
				return this.m_providerSchema;
			}
		}

		// Token: 0x0601C819 RID: 116761 RVA: 0x009BCBB8 File Offset: 0x009BADB8
		void IWebPartParameters.SetConsumerSchema(PropertyDescriptorCollection schema)
		{
			this.m_consumerSchema = schema;
			this.m_fieldNames = new string[this.m_consumerSchema.Count];
			this.m_fieldDisplayNames = new string[this.m_consumerSchema.Count];
			for (int i = 0; i < this.m_consumerSchema.Count; i++)
			{
				this.m_fieldNames[i] = this.m_consumerSchema[i].Name;
				this.m_fieldDisplayNames[i] = this.m_consumerSchema[i].DisplayName;
			}
		}

		// Token: 0x04017C38 RID: 97336
		private const string m_consumerInterfaceName = "FilterConsumer";

		// Token: 0x04017C3A RID: 97338
		private InterfaceProperties m_connectionAgentInterfaceProperties;

		// Token: 0x04017C3B RID: 97339
		private string[] m_fieldNames;

		// Token: 0x04017C3C RID: 97340
		private string[] m_fieldDisplayNames;

		// Token: 0x04017C3D RID: 97341
		private string m_fieldLabel = "FilterField";

		// Token: 0x04017C3E RID: 97342
		private string m_valueLabel = "FilterValue";

		// Token: 0x04017C3F RID: 97343
		private string m_filterExpression = string.Empty;

		// Token: 0x04017C40 RID: 97344
		private IDictionary m_filterData;

		// Token: 0x04017C41 RID: 97345
		private PropertyDescriptorCollection m_providerSchema;

		// Token: 0x04017C42 RID: 97346
		private PropertyDescriptorCollection m_consumerSchema;

		// Token: 0x04017C43 RID: 97347
		private ArrayList m_callbacks;

		// Token: 0x04017C44 RID: 97348
		private bool m_setFilterCalled;

		// Token: 0x04017C45 RID: 97349
		private bool m_clearFilterCalled;

		// Token: 0x04017C46 RID: 97350
		private bool m_noFilterCalled;
	}
}
