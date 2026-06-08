using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class FilterConsumerConnectionAgent : ConnectionAgent, IConnector, IFilterProvider
{
	private const string m_providerInterfaceName = "FilterProvider";

	private InterfaceProperties m_connectionAgentInterfaceProperties;

	private string[] m_fieldNames;

	private string[] m_fieldDisplayNames;

	private string m_filterExpression = string.Empty;

	private IDictionary m_filterData;

	private PropertyDescriptorCollection m_providerSchema;

	private PropertyDescriptorCollection m_consumerSchema;

	private IWebPartParameters m_aspProviderWebPart;

	private bool m_setFilterFired;

	private bool m_clearFilterFired;

	private bool m_partCommunicationMainCalled;

	private bool m_gotData;

	public event SetFilterEventHandler SetFilter;

	public event ClearFilterEventHandler ClearFilter;

	public event NoFilterEventHandler NoFilter;

	public FilterConsumerConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
		: base(spWebPart, interfaceProperties)
	{
		base.IsAspProvider = false;
	}

	public ConnectionRunAt CanRunAt()
	{
		return ConnectionRunAt.Server;
	}

	public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
	{
		if (m_connectionAgentInterfaceProperties == null)
		{
			m_connectionAgentInterfaceProperties = new InterfaceProperties("FilterProvider", "IFilterProvider", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
		}
		return m_connectionAgentInterfaceProperties;
	}

	public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
	{
	}

	public void FilterConsumerInit(object sender, FilterConsumerInitEventArgs filterConsumerInitEventArgs)
	{
		if (filterConsumerInitEventArgs.FieldList != null)
		{
			m_fieldNames = filterConsumerInitEventArgs.FieldList;
		}
		else
		{
			m_fieldNames = null;
		}
		if (filterConsumerInitEventArgs.FieldDisplayList != null)
		{
			m_fieldDisplayNames = filterConsumerInitEventArgs.FieldDisplayList;
		}
		else
		{
			m_fieldDisplayNames = null;
		}
		if (m_aspProviderWebPart != null)
		{
			m_consumerSchema = SPWebPartConnection.CreateSchemaFromStringArrays(m_fieldNames, m_fieldDisplayNames, null);
			m_aspProviderWebPart.SetConsumerSchema(m_consumerSchema);
			m_providerSchema = m_aspProviderWebPart.Schema;
			m_aspProviderWebPart.GetParametersData(SetFilterData);
		}
	}

	private void SetFilterData(IDictionary parametersData)
	{
		m_filterData = parametersData;
		StringBuilder stringBuilder = new StringBuilder();
		if (m_providerSchema != null && m_providerSchema.Count > 0 && m_filterData != null && m_filterData.Count > 0)
		{
			for (int i = 0; i < m_providerSchema.Count; i++)
			{
				if (i != 0)
				{
					stringBuilder.Append("&");
				}
				string text = ((m_providerSchema[i].Name == null) ? string.Empty : m_providerSchema[i].Name);
				object obj = ((text == null) ? null : m_filterData[text]);
				string text2 = ((obj == null) ? string.Empty : obj.ToString());
				if (m_filterData.Contains(m_providerSchema[i].Name))
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "FilterField{0}={1}&FilterValue{2}={3}", (i + 1).ToString(CultureInfo.InvariantCulture), text, (i + 1).ToString(CultureInfo.InvariantCulture), text2);
				}
			}
		}
		m_filterExpression = stringBuilder.ToString();
		if (m_partCommunicationMainCalled)
		{
			FireFilterEvent();
		}
		m_gotData = true;
	}

	private void FireFilterEvent()
	{
		if (m_filterExpression != null && m_filterExpression.Length > 0)
		{
			if (this.SetFilter != null && !m_setFilterFired)
			{
				SetFilterEventArgs e = new SetFilterEventArgs();
				e.FilterExpression = m_filterExpression;
				this.SetFilter(this, e);
				m_setFilterFired = true;
			}
		}
		else if (this.ClearFilter != null && !m_clearFilterFired)
		{
			this.ClearFilter(this, new EventArgs());
			m_clearFilterFired = true;
		}
		_ = this.NoFilter;
	}

	public void PartCommunicationInit()
	{
	}

	public void PartCommunicationMain()
	{
		m_partCommunicationMainCalled = true;
		if (m_aspProviderWebPart != null && m_gotData)
		{
			FireFilterEvent();
		}
	}

	[ConnectionConsumer("Filter", "Filter")]
	public void SetConnectionInterface(IWebPartParameters provider)
	{
		m_aspProviderWebPart = provider;
	}
}
