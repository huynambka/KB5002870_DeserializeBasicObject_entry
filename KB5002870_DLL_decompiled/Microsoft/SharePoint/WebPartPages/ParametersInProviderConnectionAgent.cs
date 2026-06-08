using System;
using System.Collections;
using System.ComponentModel;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class ParametersInProviderConnectionAgent : ConnectionAgent, IConnector, IParametersInConsumer, IWebPartParameters
{
	private const string m_consumerInterfaceName = "ParametersInConsumer";

	private InterfaceProperties m_connectionAgentInterfaceProperties;

	private string[] m_paramterValues;

	private string m_paramterValuesString = string.Empty;

	private IDictionary m_parametersData;

	private PropertyDescriptorCollection m_consumerSchema;

	private ArrayList m_callbacks;

	private bool m_parametersInReadyCalled;

	private bool m_noParametersInCalled;

	PropertyDescriptorCollection IWebPartParameters.Schema => m_consumerSchema;

	public event ParametersInConsumerInitEventHandler ParametersInConsumerInit;

	public ParametersInProviderConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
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
			m_connectionAgentInterfaceProperties = new InterfaceProperties("ParametersInConsumer", "IParametersInConsumer", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
		}
		return m_connectionAgentInterfaceProperties;
	}

	public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
	{
	}

	public void PartCommunicationInit()
	{
		if (this.ParametersInConsumerInit != null)
		{
			ParametersInConsumerInitEventArgs e = new ParametersInConsumerInitEventArgs();
			e.ParameterInProperties = new ParameterInProperty[m_consumerSchema.Count];
			for (int i = 0; i < m_consumerSchema.Count; i++)
			{
				e.ParameterInProperties[i] = new ParameterInProperty();
				e.ParameterInProperties[i].Description = m_consumerSchema[i].Description;
				e.ParameterInProperties[i].ParameterDisplayName = m_consumerSchema[i].DisplayName;
				e.ParameterInProperties[i].ParameterName = m_consumerSchema[i].Name;
				e.ParameterInProperties[i].Required = false;
			}
			this.ParametersInConsumerInit(this, e);
		}
	}

	public void PartCommunicationMain()
	{
	}

	public void ParametersInReady(object sender, ParametersInReadyEventArgs parametersInReadyEventArgs)
	{
		m_parametersInReadyCalled = true;
		if (m_noParametersInCalled)
		{
			return;
		}
		if (parametersInReadyEventArgs.ParameterValues != null)
		{
			m_paramterValues = parametersInReadyEventArgs.ParameterValues;
			m_paramterValuesString = ConnectionAgent.CreateStringFromStringArray(m_paramterValues);
			base.SPWebPart.SetPreviousParameterValues(base.SPWebPartInterfaceProperties.InterfaceName, m_paramterValuesString);
		}
		m_parametersData = ConnectionAgent.CreateParametersData(m_consumerSchema, m_paramterValues);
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

	public void NoParametersIn(object sender, EventArgs eventArgs)
	{
		m_noParametersInCalled = true;
		if (m_parametersInReadyCalled)
		{
			return;
		}
		m_paramterValuesString = base.SPWebPart.GetPreviousParameterValues(base.SPWebPartInterfaceProperties.InterfaceName);
		m_paramterValues = ConnectionAgent.CreateStringArrayFromString(m_paramterValuesString);
		m_parametersData = ConnectionAgent.CreateParametersData(m_consumerSchema, m_paramterValues);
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

	[ConnectionProvider("ParametersIn", "ParametersIn")]
	public IWebPartParameters GetConnectionInterface()
	{
		return this;
	}

	void IWebPartParameters.GetParametersData(ParametersCallback callback)
	{
		if (m_parametersInReadyCalled || m_noParametersInCalled)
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
		m_consumerSchema = schema;
	}
}
