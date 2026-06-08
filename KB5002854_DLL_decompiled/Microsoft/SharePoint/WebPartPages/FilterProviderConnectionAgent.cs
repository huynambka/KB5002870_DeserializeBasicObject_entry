using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class FilterProviderConnectionAgent : ConnectionAgent, IConnector, IFilterConsumer, IWebPartParameters
{
	private const string m_consumerInterfaceName = "FilterConsumer";

	private InterfaceProperties m_connectionAgentInterfaceProperties;

	private string[] m_fieldNames;

	private string[] m_fieldDisplayNames;

	private string m_fieldLabel = "FilterField";

	private string m_valueLabel = "FilterValue";

	private string m_filterExpression = string.Empty;

	private IDictionary m_filterData;

	private PropertyDescriptorCollection m_providerSchema;

	private PropertyDescriptorCollection m_consumerSchema;

	private ArrayList m_callbacks;

	private bool m_setFilterCalled;

	private bool m_clearFilterCalled;

	private bool m_noFilterCalled;

	PropertyDescriptorCollection IWebPartParameters.Schema => m_providerSchema;

	public event FilterConsumerInitEventHandler FilterConsumerInit;

	public FilterProviderConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
		: base(spWebPart, interfaceProperties)
	{
		base.IsAspProvider = true;
		m_callbacks = new ArrayList();
	}

	public ConnectionRunAt CanRunAt()
	{
		return ConnectionRunAt.Server;
	}

	public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
	{
		if (m_connectionAgentInterfaceProperties == null)
		{
			m_connectionAgentInterfaceProperties = new InterfaceProperties("FilterConsumer", "IFilterConsumer", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
		}
		return m_connectionAgentInterfaceProperties;
	}

	public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
	{
	}

	public void PartCommunicationInit()
	{
		if (this.FilterConsumerInit != null)
		{
			FilterConsumerInitEventArgs e = new FilterConsumerInitEventArgs();
			e.FieldList = m_fieldNames;
			e.FieldDisplayList = m_fieldDisplayNames;
			this.FilterConsumerInit(this, e);
		}
	}

	public void PartCommunicationMain()
	{
	}

	private void CreateFilterDataAndSchema(string filterExpression, PropertyDescriptorCollection consumerSchema, out IDictionary filterData, out PropertyDescriptorCollection providerSchema)
	{
		filterData = new ListDictionary();
		providerSchema = new PropertyDescriptorCollection(null);
		if (filterExpression == null || filterExpression.Length <= 0)
		{
			return;
		}
		string[] array = filterExpression.Split('&');
		if (array.Length <= 1)
		{
			return;
		}
		int num = 1;
		string empty = string.Empty;
		string empty2 = string.Empty;
		int num2;
		for (num2 = 0; num2 < array.Length; num2++)
		{
			empty = string.Empty;
			empty2 = string.Empty;
			string oldValue = m_fieldLabel + num + "=";
			string oldValue2 = m_valueLabel + num + "=";
			num++;
			empty += array[num2].Replace(oldValue, string.Empty);
			num2++;
			empty2 += array[num2].Replace(oldValue2, string.Empty);
			filterData[empty] = empty2;
			for (int i = 0; i < consumerSchema.Count; i++)
			{
				if (m_consumerSchema[i].Name == empty)
				{
					providerSchema.Add(consumerSchema[i]);
					break;
				}
			}
		}
	}

	public void SetFilter(object sender, SetFilterEventArgs setFilterEventArgs)
	{
		m_setFilterCalled = true;
		if (m_clearFilterCalled || m_noFilterCalled)
		{
			return;
		}
		if (setFilterEventArgs != null && setFilterEventArgs.FilterExpression != null && setFilterEventArgs.FilterExpression.Length > 0)
		{
			m_filterExpression = setFilterEventArgs.FilterExpression;
			base.SPWebPart.SetPreviousFilterExpression(base.SPWebPartInterfaceProperties.InterfaceName, m_filterExpression);
		}
		CreateFilterDataAndSchema(m_filterExpression, m_consumerSchema, out m_filterData, out m_providerSchema);
		if (m_callbacks == null)
		{
			return;
		}
		foreach (ParametersCallback callback in m_callbacks)
		{
			callback(m_filterData);
		}
		m_callbacks.Clear();
	}

	public void ClearFilter(object sender, EventArgs eventArgs)
	{
		m_clearFilterCalled = true;
		if (m_setFilterCalled || m_noFilterCalled)
		{
			return;
		}
		base.SPWebPart.SetPreviousFilterExpression(base.SPWebPartInterfaceProperties.InterfaceName, null);
		m_filterData = new ListDictionary();
		m_providerSchema = new PropertyDescriptorCollection(null);
		if (m_callbacks == null)
		{
			return;
		}
		foreach (ParametersCallback callback in m_callbacks)
		{
			callback(m_filterData);
		}
		m_callbacks.Clear();
	}

	public void NoFilter(object sender, EventArgs eventArgs)
	{
		m_noFilterCalled = true;
		if (m_setFilterCalled || m_clearFilterCalled)
		{
			return;
		}
		m_filterExpression = base.SPWebPart.GetPreviousFilterExpression(base.SPWebPartInterfaceProperties.InterfaceName);
		CreateFilterDataAndSchema(m_filterExpression, m_consumerSchema, out m_filterData, out m_providerSchema);
		if (m_callbacks == null)
		{
			return;
		}
		foreach (ParametersCallback callback in m_callbacks)
		{
			callback(m_filterData);
		}
		m_callbacks.Clear();
	}

	[ConnectionProvider("Filter", "Filter")]
	public IWebPartParameters GetConnectionInterface()
	{
		return this;
	}

	void IWebPartParameters.GetParametersData(ParametersCallback callback)
	{
		if (m_setFilterCalled || m_clearFilterCalled || m_noFilterCalled)
		{
			callback(m_filterData);
		}
		else
		{
			m_callbacks.Add(callback);
		}
	}

	void IWebPartParameters.SetConsumerSchema(PropertyDescriptorCollection schema)
	{
		m_consumerSchema = schema;
		m_fieldNames = new string[m_consumerSchema.Count];
		m_fieldDisplayNames = new string[m_consumerSchema.Count];
		for (int i = 0; i < m_consumerSchema.Count; i++)
		{
			m_fieldNames[i] = m_consumerSchema[i].Name;
			m_fieldDisplayNames[i] = m_consumerSchema[i].DisplayName;
		}
	}
}
