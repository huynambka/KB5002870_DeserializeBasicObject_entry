using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DEB RID: 11755
	internal sealed class FilterConsumerConnectionAgent : ConnectionAgent, IConnector, IFilterProvider
	{
		// Token: 0x140000A6 RID: 166
		// (add) Token: 0x0601C7FA RID: 116730 RVA: 0x009BC23C File Offset: 0x009BA43C
		// (remove) Token: 0x0601C7FB RID: 116731 RVA: 0x009BC274 File Offset: 0x009BA474
		public event SetFilterEventHandler SetFilter;

		// Token: 0x140000A7 RID: 167
		// (add) Token: 0x0601C7FC RID: 116732 RVA: 0x009BC2AC File Offset: 0x009BA4AC
		// (remove) Token: 0x0601C7FD RID: 116733 RVA: 0x009BC2E4 File Offset: 0x009BA4E4
		public event ClearFilterEventHandler ClearFilter;

		// Token: 0x140000A8 RID: 168
		// (add) Token: 0x0601C7FE RID: 116734 RVA: 0x009BC31C File Offset: 0x009BA51C
		// (remove) Token: 0x0601C7FF RID: 116735 RVA: 0x009BC354 File Offset: 0x009BA554
		public event NoFilterEventHandler NoFilter;

		// Token: 0x0601C800 RID: 116736 RVA: 0x009BC389 File Offset: 0x009BA589
		public FilterConsumerConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
			: base(spWebPart, interfaceProperties)
		{
			base.IsAspProvider = false;
		}

		// Token: 0x0601C801 RID: 116737 RVA: 0x009BC3A5 File Offset: 0x009BA5A5
		public ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.Server;
		}

		// Token: 0x0601C802 RID: 116738 RVA: 0x009BC3A8 File Offset: 0x009BA5A8
		public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
		{
			if (this.m_connectionAgentInterfaceProperties == null)
			{
				this.m_connectionAgentInterfaceProperties = new InterfaceProperties("FilterProvider", "IFilterProvider", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
			}
			return this.m_connectionAgentInterfaceProperties;
		}

		// Token: 0x0601C803 RID: 116739 RVA: 0x009BC3E6 File Offset: 0x009BA5E6
		public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
		}

		// Token: 0x0601C804 RID: 116740 RVA: 0x009BC3E8 File Offset: 0x009BA5E8
		public void FilterConsumerInit(object sender, FilterConsumerInitEventArgs filterConsumerInitEventArgs)
		{
			if (filterConsumerInitEventArgs.FieldList != null)
			{
				this.m_fieldNames = filterConsumerInitEventArgs.FieldList;
			}
			else
			{
				this.m_fieldNames = null;
			}
			if (filterConsumerInitEventArgs.FieldDisplayList != null)
			{
				this.m_fieldDisplayNames = filterConsumerInitEventArgs.FieldDisplayList;
			}
			else
			{
				this.m_fieldDisplayNames = null;
			}
			if (this.m_aspProviderWebPart != null)
			{
				this.m_consumerSchema = SPWebPartConnection.CreateSchemaFromStringArrays(this.m_fieldNames, this.m_fieldDisplayNames, null);
				this.m_aspProviderWebPart.SetConsumerSchema(this.m_consumerSchema);
				this.m_providerSchema = this.m_aspProviderWebPart.Schema;
				this.m_aspProviderWebPart.GetParametersData(new ParametersCallback(this.SetFilterData));
			}
		}

		// Token: 0x0601C805 RID: 116741 RVA: 0x009BC488 File Offset: 0x009BA688
		private void SetFilterData(IDictionary parametersData)
		{
			this.m_filterData = parametersData;
			StringBuilder stringBuilder = new StringBuilder();
			if (this.m_providerSchema != null && this.m_providerSchema.Count > 0 && this.m_filterData != null && this.m_filterData.Count > 0)
			{
				for (int i = 0; i < this.m_providerSchema.Count; i++)
				{
					if (i != 0)
					{
						stringBuilder.Append("&");
					}
					string text = ((this.m_providerSchema[i].Name == null) ? string.Empty : this.m_providerSchema[i].Name);
					object obj = ((text == null) ? null : this.m_filterData[text]);
					string text2 = ((obj == null) ? string.Empty : obj.ToString());
					if (this.m_filterData.Contains(this.m_providerSchema[i].Name))
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "FilterField{0}={1}&FilterValue{2}={3}", new object[]
						{
							(i + 1).ToString(CultureInfo.InvariantCulture),
							text,
							(i + 1).ToString(CultureInfo.InvariantCulture),
							text2
						});
					}
				}
			}
			this.m_filterExpression = stringBuilder.ToString();
			if (this.m_partCommunicationMainCalled)
			{
				this.FireFilterEvent();
			}
			this.m_gotData = true;
		}

		// Token: 0x0601C806 RID: 116742 RVA: 0x009BC5E8 File Offset: 0x009BA7E8
		private void FireFilterEvent()
		{
			if (this.m_filterExpression != null && this.m_filterExpression.Length > 0)
			{
				if (this.SetFilter != null && !this.m_setFilterFired)
				{
					SetFilterEventArgs e = new SetFilterEventArgs();
					e.FilterExpression = this.m_filterExpression;
					this.SetFilter(this, e);
					this.m_setFilterFired = true;
				}
			}
			else if (this.ClearFilter != null && !this.m_clearFilterFired)
			{
				this.ClearFilter(this, new EventArgs());
				this.m_clearFilterFired = true;
			}
			NoFilterEventHandler noFilter = this.NoFilter;
		}

		// Token: 0x0601C807 RID: 116743 RVA: 0x009BC672 File Offset: 0x009BA872
		public void PartCommunicationInit()
		{
		}

		// Token: 0x0601C808 RID: 116744 RVA: 0x009BC674 File Offset: 0x009BA874
		public void PartCommunicationMain()
		{
			this.m_partCommunicationMainCalled = true;
			if (this.m_aspProviderWebPart != null && this.m_gotData)
			{
				this.FireFilterEvent();
			}
		}

		// Token: 0x0601C809 RID: 116745 RVA: 0x009BC693 File Offset: 0x009BA893
		[ConnectionConsumer("Filter", "Filter")]
		public void SetConnectionInterface(IWebPartParameters provider)
		{
			this.m_aspProviderWebPart = provider;
		}

		// Token: 0x04017C28 RID: 97320
		private const string m_providerInterfaceName = "FilterProvider";

		// Token: 0x04017C2C RID: 97324
		private InterfaceProperties m_connectionAgentInterfaceProperties;

		// Token: 0x04017C2D RID: 97325
		private string[] m_fieldNames;

		// Token: 0x04017C2E RID: 97326
		private string[] m_fieldDisplayNames;

		// Token: 0x04017C2F RID: 97327
		private string m_filterExpression = string.Empty;

		// Token: 0x04017C30 RID: 97328
		private IDictionary m_filterData;

		// Token: 0x04017C31 RID: 97329
		private PropertyDescriptorCollection m_providerSchema;

		// Token: 0x04017C32 RID: 97330
		private PropertyDescriptorCollection m_consumerSchema;

		// Token: 0x04017C33 RID: 97331
		private IWebPartParameters m_aspProviderWebPart;

		// Token: 0x04017C34 RID: 97332
		private bool m_setFilterFired;

		// Token: 0x04017C35 RID: 97333
		private bool m_clearFilterFired;

		// Token: 0x04017C36 RID: 97334
		private bool m_partCommunicationMainCalled;

		// Token: 0x04017C37 RID: 97335
		private bool m_gotData;
	}
}
