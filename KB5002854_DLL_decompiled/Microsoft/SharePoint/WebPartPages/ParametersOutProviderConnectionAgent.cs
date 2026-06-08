using System;
using System.Collections;
using System.ComponentModel;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class ParametersOutProviderConnectionAgent : ConnectionAgent, IConnector, IParametersOutConsumer, IWebPartParameters
{
	private const string m_consumerInterfaceName = "ParametersOutConsumer";

	private string[] m_fieldNames;

	private string[] m_fieldDisplayNames;

	private string[] m_fieldDescriptions;

	private string[] m_paramterValues;

	private string m_paramterValuesString = string.Empty;

	private InterfaceProperties m_connectionAgentInterfaceProperties;

	private IDictionary m_parametersData;

	private PropertyDescriptorCollection m_providerSchema;

	private ArrayList m_callbacks;

	private bool m_parametersOutReadyCalled;

	private bool m_noParametersOutCalled;

	PropertyDescriptorCollection IWebPartParameters.Schema => m_providerSchema;

	public ParametersOutProviderConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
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
			m_connectionAgentInterfaceProperties = new InterfaceProperties("ParametersOutConsumer", "IParametersOutConsumer", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
		}
		return m_connectionAgentInterfaceProperties;
	}

	public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
	{
	}

	public void ParametersOutProviderInit(object sender, ParametersOutProviderInitEventArgs parametersOutProviderInitEventArgs)
	{
		ParameterOutProperty[] parameterOutProperties = parametersOutProviderInitEventArgs.ParameterOutProperties;
		if (parameterOutProperties != null)
		{
			m_fieldNames = new string[parameterOutProperties.Length];
			m_fieldDisplayNames = new string[parameterOutProperties.Length];
			m_fieldDescriptions = new string[parameterOutProperties.Length];
			for (int i = 0; i < parameterOutProperties.Length; i++)
			{
				m_fieldNames[i] = parameterOutProperties[i].ParameterName;
				m_fieldDisplayNames[i] = parameterOutProperties[i].ParameterDisplayName;
				m_fieldDescriptions[i] = parameterOutProperties[i].Description;
			}
			m_providerSchema = SPWebPartConnection.CreateSchemaFromStringArrays(m_fieldNames, m_fieldDisplayNames, m_fieldDescriptions);
		}
	}

	public void PartCommunicationInit()
	{
	}

	public void PartCommunicationMain()
	{
	}

	public void ParametersOutReady(object sender, ParametersOutReadyEventArgs parametersOutReadyEventArgs)
	{
		m_parametersOutReadyCalled = true;
		if (m_noParametersOutCalled)
		{
			return;
		}
		if (parametersOutReadyEventArgs.ParameterValues != null)
		{
			m_paramterValues = parametersOutReadyEventArgs.ParameterValues;
			m_paramterValuesString = ConnectionAgent.CreateStringFromStringArray(m_paramterValues);
			base.SPWebPart.SetPreviousParameterValues(base.SPWebPartInterfaceProperties.InterfaceName, m_paramterValuesString);
		}
		m_parametersData = ConnectionAgent.CreateParametersData(m_providerSchema, m_paramterValues);
		if (m_callbacks == null)
		{
			return;
		}
		foreach (ParametersCallback callback in m_callbacks)
		{
			callback(m_parametersData);
		}
		m_callbacks.Clear();
	}

	public void NoParametersOut(object sender, EventArgs eventArgs)
	{
		m_noParametersOutCalled = true;
		if (m_parametersOutReadyCalled)
		{
			return;
		}
		m_paramterValuesString = base.SPWebPart.GetPreviousParameterValues(base.SPWebPartInterfaceProperties.InterfaceName);
		m_paramterValues = ConnectionAgent.CreateStringArrayFromString(m_paramterValuesString);
		m_parametersData = ConnectionAgent.CreateParametersData(m_providerSchema, m_paramterValues);
		if (m_callbacks == null)
		{
			return;
		}
		foreach (ParametersCallback callback in m_callbacks)
		{
			callback(m_parametersData);
		}
		m_callbacks.Clear();
	}

	[ConnectionProvider("ParametersOut", "ParametersOut")]
	public IWebPartParameters GetConnectionInterface()
	{
		return this;
	}

	void IWebPartParameters.GetParametersData(ParametersCallback callback)
	{
		if (m_parametersOutReadyCalled || m_noParametersOutCalled)
		{
			callback(m_parametersData);
		}
		else
		{
			m_callbacks.Add(callback);
		}
	}

	void IWebPartParameters.SetConsumerSchema(PropertyDescriptorCollection schema)
	{
	}
}
