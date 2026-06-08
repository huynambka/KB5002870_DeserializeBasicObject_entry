using System;
using System.Collections;
using System.ComponentModel;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class ParametersInConsumerConnectionAgent : ConnectionAgent, IConnector, IParametersInProvider
{
	private const string m_providerInterfaceName = "ParametersInProvider";

	private InterfaceProperties m_connectionAgentInterfaceProperties;

	private string[] m_fieldNames;

	private string[] m_fieldDisplayNames;

	private string[] m_fieldDescriptions;

	private ParametersInReadyEventArgs m_parametersInReadyEventArgs;

	private IDictionary m_parametersData;

	private PropertyDescriptorCollection m_providerSchema;

	private PropertyDescriptorCollection m_consumerSchema;

	private IWebPartParameters m_aspProviderWebPart;

	private bool m_parametersInReadyFired;

	private bool m_noParametersInFired;

	private bool m_partCommunicationMainCalled;

	private bool m_gotData;

	public event ParametersInReadyEventHandler ParametersInReady;

	public event NoParametersInEventHandler NoParametersIn;

	public ParametersInConsumerConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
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
			m_connectionAgentInterfaceProperties = new InterfaceProperties("ParametersInProvider", "IParametersInProvider", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
		}
		return m_connectionAgentInterfaceProperties;
	}

	public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
	{
	}

	public void ParametersInConsumerInit(object sender, ParametersInConsumerInitEventArgs parametersInConsumerInitEventArgs)
	{
		ParameterInProperty[] parameterInProperties = parametersInConsumerInitEventArgs.ParameterInProperties;
		if (parameterInProperties != null)
		{
			m_fieldNames = new string[parameterInProperties.Length];
			m_fieldDisplayNames = new string[parameterInProperties.Length];
			m_fieldDescriptions = new string[parameterInProperties.Length];
			for (int i = 0; i < parameterInProperties.Length; i++)
			{
				m_fieldNames[i] = parameterInProperties[i].ParameterName;
				m_fieldDisplayNames[i] = parameterInProperties[i].ParameterDisplayName;
				m_fieldDescriptions[i] = parameterInProperties[i].Description;
			}
			if (m_aspProviderWebPart != null)
			{
				m_consumerSchema = SPWebPartConnection.CreateSchemaFromStringArrays(m_fieldNames, m_fieldDisplayNames, m_fieldDescriptions);
				m_aspProviderWebPart.SetConsumerSchema(m_consumerSchema);
				m_providerSchema = m_aspProviderWebPart.Schema;
				m_aspProviderWebPart.GetParametersData(SetParametersInData);
			}
		}
	}

	private void SetParametersInData(IDictionary parametersData)
	{
		m_parametersData = parametersData;
		if (m_parametersData != null && m_parametersData.Count > 0 && m_providerSchema != null && m_providerSchema.Count > 0)
		{
			m_parametersInReadyEventArgs = new ParametersInReadyEventArgs();
			m_parametersInReadyEventArgs.ParameterValues = new string[m_providerSchema.Count];
			for (int i = 0; i < m_providerSchema.Count; i++)
			{
				string text = ((m_providerSchema[i].Name == null) ? string.Empty : m_providerSchema[i].Name);
				object obj = ((text == null) ? null : m_parametersData[text]);
				string text2 = ((obj == null) ? string.Empty : obj.ToString());
				m_parametersInReadyEventArgs.ParameterValues[i] = text2;
			}
		}
		if (m_partCommunicationMainCalled)
		{
			FireParametersInEvent();
		}
		m_gotData = true;
	}

	private void FireParametersInEvent()
	{
		if (m_parametersInReadyEventArgs != null && m_parametersInReadyEventArgs.ParameterValues.Length > 0)
		{
			if (this.ParametersInReady != null && !m_parametersInReadyFired)
			{
				this.ParametersInReady(this, m_parametersInReadyEventArgs);
				m_parametersInReadyFired = true;
			}
		}
		else if (this.NoParametersIn != null && !m_noParametersInFired)
		{
			this.NoParametersIn(this, new EventArgs());
			m_noParametersInFired = true;
		}
	}

	public void PartCommunicationInit()
	{
	}

	public void PartCommunicationMain()
	{
		m_partCommunicationMainCalled = true;
		if (m_aspProviderWebPart != null && m_gotData)
		{
			FireParametersInEvent();
		}
	}

	[ConnectionConsumer("ParametersIn", "ParametersIn")]
	public void SetConnectionInterface(IWebPartParameters provider)
	{
		m_aspProviderWebPart = provider;
	}
}
